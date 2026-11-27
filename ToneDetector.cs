using SDRSharp.Radio;
using System;

namespace SDRSharp.WEFAX
{
    public enum Tone
    {
        None,
        Start576,
        Start288,
        Stop
    }

    // Start and stop signals: the video alternates between black and white at 300 Hz (start, IOC 576), 675 Hz
    // (start, IOC 288) or 450 Hz (stop). Each block of BlockTime is correlated with the three frequencies; a block
    // holds a tone when one frequency carries at least MinRatio of the block's AC power.
    public unsafe class ToneDetector : IDisposable
    {
        public const double BlockTime = 0.2; // s: 5 Hz resolution, the three frequencies fall on whole bins
        public const double Start576Frequency = 300.0; // Hz of black / white alternation
        public const double Start288Frequency = 675.0; // Hz
        public const double StopFrequency = 450.0; // Hz
        private const int FrequencyCount = 3;
        private const double MinRatio = 0.5; // share of the AC power at the tone frequency: a square wave puts 0.81 there
        private const double MinVariance = 0.02; // video units^2: a black / white alternation gives about 0.25

        private static readonly double[] Frequencies = new double[] { Start576Frequency, Start288Frequency, StopFrequency };
        private static readonly Tone[] Tones = new Tone[] { Tone.Start576, Tone.Start288, Tone.Stop };

        private UnsafeBuffer _block;
        private UnsafeBuffer _tables;
        private int _blockLength;
        private int _count;
        private Tone _tone;

        // Samples per block; 0 until Configure.
        public int BlockLength => _blockLength;

        // Samples still needed to complete the current block.
        public int Remaining => _blockLength - _count;

        // The tone of the last completed block.
        public Tone Tone => _tone;

        // sampleRate: S/s of the video.
        public void Configure(double sampleRate)
        {
            _blockLength = (int)Math.Round(BlockTime * sampleRate);
            if (_block != null)
            {
                _block.Dispose();
            }
            _block = UnsafeBuffer.Create(_blockLength, sizeof(float));
            if (_tables != null)
            {
                _tables.Dispose();
            }
            _tables = UnsafeBuffer.Create(_blockLength * FrequencyCount, sizeof(Complex));

            var tablesPtr = (Complex*)_tables;
            for (var k = 0; k < FrequencyCount; k++)
            {
                var step = -2.0 * Math.PI * Frequencies[k] / sampleRate;
                for (var n = 0; n < _blockLength; n++)
                {
                    tablesPtr[k * _blockLength + n] = Complex.FromAngle(step * n);
                }
            }
            Reset();
        }

        public void Reset()
        {
            _count = 0;
            _tone = Tone.None;
        }

        // video: float. Takes up to Remaining samples from video[offset ..]; returns true when they complete a block
        // (Tone is then that block's tone). Contract: length <= Remaining.
        public bool Add(UnsafeBuffer video, int offset, int length)
        {
            if (length > _blockLength - _count)
            {
                throw new ArgumentOutOfRangeException("length");
            }

            var videoPtr = (float*)video + offset;
            var blockPtr = (float*)_block + _count;
            for (var i = 0; i < length; i++)
            {
                var value = videoPtr[i];
                if (value < 0.0f)
                {
                    value = 0.0f;
                }
                else if (value > 1.0f)
                {
                    value = 1.0f;
                }
                blockPtr[i] = value;
            }

            if (_count + length < _blockLength)
            {
                _count += length;
                return false;
            }
            _count = 0;
            Analyze();
            return true;
        }

        private void Analyze()
        {
            var blockPtr = (float*)_block;
            var tablesPtr = (Complex*)_tables;
            var length = _blockLength;

            var sum = 0.0;
            for (var n = 0; n < length; n++)
            {
                sum += blockPtr[n];
            }
            var mean = (float)(sum / length);
            var energy = 0.0;
            for (var n = 0; n < length; n++)
            {
                var value = blockPtr[n] - mean;
                blockPtr[n] = value;
                energy += value * value;
            }

            _tone = Tone.None;
            if (energy < MinVariance * length)
            {
                return;
            }

            var bestRatio = MinRatio;
            for (var k = 0; k < FrequencyCount; k++)
            {
                var table = tablesPtr + k * length;
                var re = 0.0;
                var im = 0.0;
                for (var n = 0; n < length; n++)
                {
                    var p = table[n] * blockPtr[n];
                    re += p.Real;
                    im += p.Imag;
                }
                // a sine of any amplitude gives 1
                var ratio = 2.0 * (re * re + im * im) / (length * energy);
                if (ratio >= bestRatio)
                {
                    bestRatio = ratio;
                    _tone = Tones[k];
                }
            }
        }

        public void Dispose()
        {
            if (_block != null)
            {
                _block.Dispose();
                _block = null;
            }
            if (_tables != null)
            {
                _tables.Dispose();
                _tables = null;
            }
        }
    }
}
