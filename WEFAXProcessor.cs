using SDRSharp.Radio;
using System;
using System.Threading;

namespace SDRSharp.WEFAX
{
    // DecimatedAndFilteredIQ hook. The channel IQ goes through a circular buffer to the demodulator thread, which
    // resamples it to VideoRate and demodulates the subcarrier into video; the video goes through a FIFO to the fax
    // thread, which runs the FaxDecoder (tones, phasing, recording, image, PNG). The fax thread is woken by new video
    // and by the UI (commands, slant, shift, save), so a change of slant or shift redraws the image while the stream
    // is stopped too.
    public unsafe class WEFAXProcessor : IIQProcessor, IDisposable
    {
        public const double MinSampleRate = 6000.0; // S/s: the resampler (0.45 x rate) must pass 1500 .. 2300 Hz with margin
        public const double MaxSlant = 1000.0; // ppm
        public const double MaxShift = 50.0; // % of a line
        public const double DefaultSlant = 0.0; // ppm
        public const double DefaultShift = 0.0; // % of a line
        public static readonly int[] LPMValues = new int[] { 120, 90, 60 };
        public static readonly int[] IOCValues = new int[] { FaxDecoder.IOC576, FaxDecoder.IOC288 };

        private const double VideoRate = 8000.0; // S/s
        private const int BlockLength = 1024;
        private const int SlotCount = 128;
        private const int ChunkLength = 4096; // video samples per FIFO read
        private const int MaxBacklog = 80000; // video samples (10 s at VideoRate) waiting in the FIFO; older ones are dropped
        private const int MaxGapCount = 1000000;
        private const int NoCommand = 0;
        private const int StartCommand = 1;
        private const int StopCommand = 2;
        private const int ResetCommand = 3;

        private readonly FaxDecoder _decoder = new FaxDecoder();
        private readonly SubcarrierDemodulator _demodulator = new SubcarrierDemodulator();
        private readonly SharpEvent _wake = new SharpEvent();
        private volatile bool _enabled;
        private volatile string _failure;
        private volatile bool _rebuildNeeded = true;
        private volatile bool _gapPending;
        private volatile bool _rateTooLow;
        private volatile bool _faxStopping;
        private volatile bool _saveRequested;
        private volatile bool _autoSlant = true;
        private volatile int _lpm = FaxDecoder.DefaultLPM;
        private volatile int _manualIOC = FaxDecoder.IOC576;
        private volatile string _saveFolder = "";
        private volatile DetectorType _detectorType;
        private volatile int _inputGaps;
        private volatile int _videoGaps;
        private int _command;
        private double _sampleRate;
        private double _videoRate;
        private double _manualSlant;
        private double _shift;
        private long _lastInputTime;
        private FloatFifoStream _video = new FloatFifoStream(BlockMode.None);
        private ComplexCircularBuffer _ring;
        private Thread _demodulatorThread;
        private Thread _faxThread;
        private IQResampler _resampler;
        private UnsafeBuffer _iqBuffer;
        private UnsafeBuffer _videoBuffer;
        private UnsafeBuffer _chunkBuffer;

        public double SampleRate
        {
            get { return _sampleRate; }
            set
            {
                Interlocked.Exchange(ref _sampleRate, value);
                _rebuildNeeded = true;
            }
        }

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (value)
                {
                    if (!_enabled)
                    {
                        Start();
                        _enabled = true;
                    }
                }
                else
                {
                    _enabled = false;
                    if (_demodulatorThread != null)
                    {
                        Stop();
                    }
                }
            }
        }

        // Lines per minute of the next reception: one of LPMValues.
        public int LPM
        {
            get { return _lpm; }
            set
            {
                _lpm = Array.IndexOf(LPMValues, value) >= 0 ? value : FaxDecoder.DefaultLPM;
                Wake();
            }
        }

        // IOC of a manual start (an automatic start takes it from the start tone): one of IOCValues.
        public int ManualIOC
        {
            get { return _manualIOC; }
            set
            {
                _manualIOC = Array.IndexOf(IOCValues, value) >= 0 ? value : FaxDecoder.IOC576;
                Wake();
            }
        }

        // ppm added to the line length (with the measured slant when AutoSlant is on).
        public double ManualSlant
        {
            get { return _manualSlant; }
            set
            {
                Interlocked.Exchange(ref _manualSlant, Math.Min(Math.Max(value, -MaxSlant), MaxSlant));
                Wake();
            }
        }

        // % of a line; positive moves the picture right.
        public double Shift
        {
            get { return _shift; }
            set
            {
                Interlocked.Exchange(ref _shift, Math.Min(Math.Max(value, -MaxShift), MaxShift));
                Wake();
            }
        }

        // true: the slant measured on the phasing lines is applied.
        public bool AutoSlant
        {
            get { return _autoSlant; }
            set
            {
                _autoSlant = value;
                Wake();
            }
        }

        // Folder of the PNG files.
        public string SaveFolder
        {
            get { return _saveFolder; }
            set
            {
                _saveFolder = value != null ? value : "";
                Wake();
            }
        }

        // The host's mode: the decoder expects USB (subcarrier at +1900 Hz).
        public DetectorType DetectorType
        {
            get { return _detectorType; }
            set
            {
                _detectorType = value;
            }
        }

        public FaxImage Image => _decoder.Image;

        public FaxState State => _decoder.State;

        public int IOC => _decoder.IOC;

        public int SessionLPM => _decoder.SessionLPM;

        // ppm, NaN when the phasing lines gave no measurement.
        public double MeasuredSlant => _decoder.MeasuredSlant;

        public string SaveStatus => _decoder.SaveStatus;

        public bool RateTooLow => _rateTooLow;

        // Losses in the stream since the enable: a full circular buffer (input) or FIFO (video).
        public int GapCount => _inputGaps + _videoGaps;

        public string Failure => _failure;

        // Environment.TickCount64 of the last buffer received from the host, ms.
        public long LastInputTime => Interlocked.Read(ref _lastInputTime);

        public void StartReception()
        {
            SendCommand(StartCommand);
        }

        public void StopReception()
        {
            SendCommand(StopCommand);
        }

        public void ResetImage()
        {
            SendCommand(ResetCommand);
        }

        // Writes the image as shown to SaveFolder: on the fax thread while it runs, here when it does not.
        public void SaveImage()
        {
            if (_faxThread != null)
            {
                _saveRequested = true;
                _wake.Set();
            }
            else
            {
                _decoder.SaveFolder = _saveFolder;
                _decoder.Save();
            }
        }

        public void Process(Complex* buffer, int length)
        {
            Interlocked.Exchange(ref _lastInputTime, Environment.TickCount64);
            if (!_ring.Write(buffer, length, false))
            {
                _gapPending = true;
            }
        }

        private void SendCommand(int command)
        {
            if (_faxThread != null)
            {
                Interlocked.Exchange(ref _command, command);
                _wake.Set();
            }
        }

        private void Wake()
        {
            if (_faxThread != null)
            {
                _wake.Set();
            }
        }

        private void Start()
        {
            if (_demodulatorThread != null)
            {
                Stop();
            }
            _failure = null;
            _decoder.AllocateImage();
            _video.Dispose();
            _video = new FloatFifoStream(BlockMode.None);
            if (_chunkBuffer == null)
            {
                _chunkBuffer = UnsafeBuffer.Create(ChunkLength, sizeof(float));
            }
            _rebuildNeeded = true;
            _gapPending = false;
            _rateTooLow = false;
            _saveRequested = false;
            _faxStopping = false;
            _inputGaps = 0;
            _videoGaps = 0;
            _command = NoCommand;
            _ring = new ComplexCircularBuffer(BlockLength, SlotCount);
            _faxThread = new Thread(FaxProc);
            _faxThread.Name = "WEFAX Decoder";
            _faxThread.Start();
            _demodulatorThread = new Thread(DemodulatorProc);
            _demodulatorThread.Name = "WEFAX Demodulator";
            _demodulatorThread.Start();
        }

        private void Stop()
        {
            _ring.Close();
            _demodulatorThread.Join();
            _demodulatorThread = null;
            _ring.Dispose();

            _faxStopping = true;
            _wake.Set();
            _faxThread.Join();
            _faxThread = null;

            if (_resampler != null)
            {
                _resampler.Dispose();
                _resampler = null;
            }
            if (_iqBuffer != null)
            {
                _iqBuffer.Dispose();
                _iqBuffer = null;
            }
            if (_videoBuffer != null)
            {
                _videoBuffer.Dispose();
                _videoBuffer = null;
            }
        }

        private void DemodulatorProc()
        {
            var ring = _ring;
            var video = _video;
            var inputRate = 0.0;
            var videoRate = 0.0;

            while (true)
            {
                var block = ring.Acquire();
                if (block == null)
                {
                    return;
                }

                try
                {
                    if (_rebuildNeeded)
                    {
                        _rebuildNeeded = false;
                        var rate = _sampleRate;
                        if (rate > 0.0 && rate != inputRate)
                        {
                            inputRate = rate;
                            if (_resampler != null)
                            {
                                _resampler.Dispose();
                                _resampler = null;
                            }
                            _rateTooLow = rate < MinSampleRate;
                            if (!_rateTooLow)
                            {
                                _resampler = new IQResampler(rate, VideoRate);
                                videoRate = _resampler.ActualSampleRate;
                                _demodulator.Configure(videoRate);
                                Interlocked.Exchange(ref _videoRate, videoRate);
                            }
                        }
                    }
                    if (_gapPending)
                    {
                        _gapPending = false;
                        _demodulator.Reset();
                        if (_inputGaps < MaxGapCount)
                        {
                            _inputGaps++;
                        }
                    }

                    if (_resampler == null)
                    {
                        ring.Release();
                        continue;
                    }

                    var resampledLength = (int)Math.Ceiling((BlockLength + 1) * videoRate / inputRate) + 1;
                    if (_iqBuffer == null || _iqBuffer.Length < resampledLength)
                    {
                        if (_iqBuffer != null)
                        {
                            _iqBuffer.Dispose();
                        }
                        _iqBuffer = UnsafeBuffer.Create(resampledLength, sizeof(Complex));
                        if (_videoBuffer != null)
                        {
                            _videoBuffer.Dispose();
                        }
                        _videoBuffer = UnsafeBuffer.Create(resampledLength, sizeof(float));
                    }
                    var count = _resampler.Process(block, (Complex*)_iqBuffer, BlockLength);

                    ring.Release();

                    _demodulator.Process(_iqBuffer, _videoBuffer, count);
                    video.Write((float*)_videoBuffer, count);
                    _wake.Set();
                }
                catch (Exception ex)
                {
                    _failure = ex.Message;
                    _enabled = false;
                    return;
                }
            }
        }

        private void FaxProc()
        {
            var video = _video;
            var chunkPtr = (float*)_chunkBuffer;

            while (true)
            {
                _wake.WaitOne();
                if (_faxStopping)
                {
                    return;
                }

                try
                {
                    var videoRate = Interlocked.CompareExchange(ref _videoRate, 0.0, 0.0);
                    if (videoRate > 0.0 && videoRate != _decoder.SampleRate)
                    {
                        _decoder.Configure(videoRate);
                    }
                    _decoder.LPM = _lpm;
                    _decoder.ManualIOC = _manualIOC;
                    _decoder.SaveFolder = _saveFolder;
                    _decoder.SetRenderParameters(Interlocked.CompareExchange(ref _manualSlant, 0.0, 0.0), Interlocked.CompareExchange(ref _shift, 0.0, 0.0), _autoSlant);

                    switch (Interlocked.Exchange(ref _command, NoCommand))
                    {
                        case StartCommand:
                            _decoder.StartManual();
                            break;

                        case StopCommand:
                            _decoder.StopManual();
                            break;

                        case ResetCommand:
                            _decoder.Reset();
                            break;
                    }

                    var backlog = video.Length;
                    if (backlog > MaxBacklog)
                    {
                        video.Advance(backlog - MaxBacklog);
                        backlog = MaxBacklog;
                        if (_videoGaps < MaxGapCount)
                        {
                            _videoGaps++;
                        }
                    }
                    while (backlog > 0)
                    {
                        var count = video.Read(chunkPtr, Math.Min(backlog, ChunkLength));
                        if (count <= 0)
                        {
                            break;
                        }
                        _decoder.Process(_chunkBuffer, count);
                        backlog -= count;
                    }

                    _decoder.Render();

                    if (_saveRequested)
                    {
                        _saveRequested = false;
                        _decoder.Save();
                    }
                }
                catch (Exception ex)
                {
                    _failure = ex.Message;
                    _enabled = false;
                    return;
                }
            }
        }

        public void Dispose()
        {
            Enabled = false;
            _video.Dispose();
            _demodulator.Dispose();
            _decoder.Dispose();
            _wake.Dispose();
            if (_chunkBuffer != null)
            {
                _chunkBuffer.Dispose();
                _chunkBuffer = null;
            }
        }
    }
}
