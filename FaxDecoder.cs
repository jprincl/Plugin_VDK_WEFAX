using SDRSharp.Radio;
using System;
using System.IO;
using System.Threading;

namespace SDRSharp.WEFAX
{
    public enum FaxState
    {
        Idle,
        Phasing,
        Receiving
    }

    // The fax state machine on the video: start tone -> phasing -> receiving -> stop tone, the manual commands, the
    // recording of the video, the image and its PNG files. Every method runs on one thread at a time: the processor's
    // fax thread while the plugin is enabled, the UI thread otherwise. The read-outs (state, IOC, LPM, measured slant,
    // save status) are display values for the UI.
    public unsafe class FaxDecoder : IDisposable
    {
        public const int IOC576 = 576;
        public const int IOC288 = 288;
        public const int DefaultLPM = 120; // lines per minute
        private const int StartBlocks = 10; // tone blocks (ToneDetector.BlockTime each): 2 s of start tone starts a reception
        private const int StopBlocks = 10; // 2 s of stop tone ends it
        private const int MaxRunBlocks = 1000; // saturation of the tone run count
        private const int EndMisses = 2; // lines without a pulse that end the phasing after PhasingDetector.MinLines pulses
        private const int NoPhasingMisses = 4; // lines without a pulse that end the phasing before
        private const int MaxPhasingLines = PhasingDetector.MaxLines;

        private readonly ToneDetector _toneDetector = new ToneDetector();
        private readonly PhasingDetector _phasing = new PhasingDetector();
        private readonly VideoStore _store = new VideoStore();
        private readonly FaxImage _image = new FaxImage();
        private readonly ImageRenderer _renderer;
        private UnsafeBuffer _lineBuffer;
        private double _sampleRate;
        private int _lpm = DefaultLPM;
        private int _manualIOC = IOC576;
        private string _saveFolder = "";
        private double _lineLength;
        private double _origin;
        private bool _waitToneEnd;
        private Tone _startTone;
        private int _phasingLine;
        private int _misses;
        private Tone _runTone;
        private int _runBlocks;
        private int _runStart;
        private volatile FaxState _state;
        private volatile int _ioc = IOC576;
        private volatile int _sessionLPM = DefaultLPM;
        private volatile string _saveStatus;
        private double _measuredSlant = double.NaN;

        public FaxDecoder()
        {
            _renderer = new ImageRenderer(_store, _image);
        }

        public FaxImage Image => _image;

        public FaxState State => _state;

        // IOC and LPM of the current (or last) image.
        public int IOC => _ioc;

        public int SessionLPM => _sessionLPM;

        // ppm from the phasing lines of the current image; NaN when not measured.
        public double MeasuredSlant => Interlocked.CompareExchange(ref _measuredSlant, 0.0, 0.0);

        // Result of the last save; null before the first.
        public string SaveStatus => _saveStatus;

        public double SampleRate => _sampleRate;

        // Settings taken by the next reception.
        public int LPM
        {
            get { return _lpm; }
            set
            {
                _lpm = value;
            }
        }

        public int ManualIOC
        {
            get { return _manualIOC; }
            set
            {
                _manualIOC = value;
            }
        }

        public string SaveFolder
        {
            get { return _saveFolder; }
            set
            {
                _saveFolder = value;
            }
        }

        // Allocates the image; UI thread, before the decoder is used from another thread.
        public void AllocateImage()
        {
            _image.Allocate();
        }

        // sampleRate: S/s of the video. A reception in progress keeps its line length.
        public void Configure(double sampleRate)
        {
            _sampleRate = sampleRate;
            _toneDetector.Configure(sampleRate);
            _runTone = Tone.None;
            _runBlocks = 0;
        }

        public void SetRenderParameters(double manualSlant, double shift, bool autoSlant)
        {
            _renderer.SetParameters(manualSlant, shift, autoSlant);
        }

        // video: float, length samples.
        public void Process(UnsafeBuffer video, int length)
        {
            if (_toneDetector.BlockLength == 0)
            {
                return;
            }

            var offset = 0;
            while (offset < length)
            {
                var count = Math.Min(length - offset, _toneDetector.Remaining);
                if (_state != FaxState.Idle)
                {
                    if (_store.Append(video, offset, count) < count)
                    {
                        Finish(_store.Count, true);
                    }
                }
                if (_toneDetector.Add(video, offset, count))
                {
                    HandleTone(_toneDetector.Tone);
                }
                if (_state == FaxState.Phasing)
                {
                    AnalyzePhasing();
                }
                offset += count;
            }
        }

        // Draws the image lines received so far, again in full after a change of slant or shift.
        public void Render()
        {
            _renderer.Render();
        }

        public void StartManual()
        {
            if (_sampleRate <= 0.0)
            {
                return;
            }
            if (_state == FaxState.Receiving)
            {
                Finish(_store.Count, false);
            }
            BeginSession(_manualIOC, Tone.None);
        }

        public void StopManual()
        {
            if (_state != FaxState.Idle)
            {
                Finish(_store.Count, false);
            }
        }

        public void Reset()
        {
            _state = FaxState.Idle;
            _store.Reset();
            _renderer.Clear(_image.Width);
            Interlocked.Exchange(ref _measuredSlant, double.NaN);
        }

        // Writes the image as shown to SaveFolder.
        public void Save()
        {
            var pixels = _image.Pixels;
            var width = _image.Width;
            var lineCount = _image.LineCount;
            if (pixels == null || lineCount <= 0)
            {
                _saveStatus = "Nothing to save";
                return;
            }
            try
            {
                var name = "WEFAX_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss") + "Z";
                var path = Path.Combine(_saveFolder, name + ".png");
                for (var i = 2; i < 100 && File.Exists(path); i++)
                {
                    path = Path.Combine(_saveFolder, name + "_" + i + ".png");
                }
                ImageWriter.Save(pixels, width, lineCount, path);
                _saveStatus = "Saved " + Path.GetFileName(path);
            }
            catch (Exception ex)
            {
                _saveStatus = "Save failed: " + ex.Message;
            }
        }

        private void HandleTone(Tone tone)
        {
            var blockStart = Math.Max(_store.Count - _toneDetector.BlockLength, 0);
            if (tone == _runTone)
            {
                if (_runBlocks < MaxRunBlocks)
                {
                    _runBlocks++;
                }
            }
            else
            {
                _runTone = tone;
                _runBlocks = 1;
                _runStart = blockStart;
            }
            var isStart = tone == Tone.Start576 || tone == Tone.Start288;

            switch (_state)
            {
                case FaxState.Idle:
                    if (isStart && _runBlocks == StartBlocks)
                    {
                        BeginSession(tone == Tone.Start576 ? IOC576 : IOC288, tone);
                    }
                    break;

                case FaxState.Phasing:
                    if (_startTone != Tone.None && tone == _startTone && _phasing.Count == 0)
                    {
                        // the start tone is back after a block that missed it: wait for its end again
                        _waitToneEnd = true;
                        _phasingLine = 0;
                        _misses = 0;
                    }
                    else if (_waitToneEnd && tone != _startTone)
                    {
                        _waitToneEnd = false;
                        _origin = blockStart;
                    }
                    break;

                case FaxState.Receiving:
                    if (tone == Tone.Stop && _runBlocks == StopBlocks)
                    {
                        Finish(_runStart, true);
                    }
                    else if (isStart && _runBlocks == StartBlocks)
                    {
                        Finish(_runStart, true);
                        BeginSession(tone == Tone.Start576 ? IOC576 : IOC288, tone);
                    }
                    break;
            }
        }

        // startTone: the tone that started the reception, Tone.None for a manual start.
        private void BeginSession(int ioc, Tone startTone)
        {
            _store.Reset();
            _phasing.Reset();
            _phasingLine = 0;
            _misses = 0;
            _origin = 0.0;
            _startTone = startTone;
            _waitToneEnd = startTone != Tone.None;
            _ioc = ioc;
            _sessionLPM = _lpm;
            _lineLength = _sampleRate * 60.0 / _lpm;
            Interlocked.Exchange(ref _measuredSlant, double.NaN);
            _renderer.Clear((int)Math.Round(ioc * Math.PI));
            _state = FaxState.Phasing;
        }

        // Each complete line from the origin is tested for the phasing pulse; the phasing ends after EndMisses lines
        // without it (once MinLines pulses are found), after NoPhasingMisses lines without it (before), or after
        // MaxPhasingLines lines.
        private void AnalyzePhasing()
        {
            if (_waitToneEnd)
            {
                return;
            }
            var length = (int)_lineLength;
            while (_state == FaxState.Phasing)
            {
                var lineStart = _origin + _phasingLine * _lineLength;
                var first = (int)Math.Floor(lineStart);
                if (first + length > _store.Count)
                {
                    return;
                }
                if (_lineBuffer == null || _lineBuffer.Length < length)
                {
                    if (_lineBuffer != null)
                    {
                        _lineBuffer.Dispose();
                    }
                    _lineBuffer = UnsafeBuffer.Create(length, sizeof(float));
                }
                _store.Read(first, length, _lineBuffer, 0.0f);
                if (_phasing.Analyze(_lineBuffer, length, first - lineStart, _phasingLine))
                {
                    _misses = 0;
                }
                else if (_misses < NoPhasingMisses)
                {
                    _misses++;
                }

                var found = _phasing.Count >= PhasingDetector.MinLines;
                if ((found && _misses >= EndMisses) || (!found && _misses >= NoPhasingMisses))
                {
                    EndPhasing();
                }
                else if (_phasingLine < MaxPhasingLines - 1)
                {
                    _phasingLine++;
                }
                else
                {
                    EndPhasing();
                }
            }
        }

        private void EndPhasing()
        {
            double intercept;
            double slope;
            double width;
            int lastLine;
            double start;
            var measured = double.NaN;
            if (_phasing.Fit(_lineLength, out intercept, out slope, out width, out lastLine))
            {
                // the image starts where the pulse of the last phasing line ends
                measured = slope / _lineLength * 1e6;
                start = _origin + intercept + width * 0.5 + lastLine * (_lineLength + slope);
            }
            else
            {
                start = _origin;
            }
            Interlocked.Exchange(ref _measuredSlant, measured);
            _renderer.Begin(start, _lineLength, measured);
            _state = FaxState.Receiving;
        }

        // endIndex: store index where the image ends. autoSave: write the PNG.
        private void Finish(int endIndex, bool autoSave)
        {
            if (_state == FaxState.Receiving)
            {
                _renderer.End(endIndex);
                _renderer.Render();
                if (autoSave)
                {
                    Save();
                }
            }
            _state = FaxState.Idle;
        }

        public void Dispose()
        {
            _toneDetector.Dispose();
            _renderer.Dispose();
            if (_lineBuffer != null)
            {
                _lineBuffer.Dispose();
                _lineBuffer = null;
            }
        }
    }
}
