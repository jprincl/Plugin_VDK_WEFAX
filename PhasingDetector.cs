using SDRSharp.Radio;
using System;

namespace SDRSharp.WEFAX
{
    // Phasing lines: a uniform line with one short pulse of the opposite level (white on black or black on white, both
    // accepted) at the same place in every line. Each line, cut at the nominal line length from an arbitrary origin,
    // gives the pulse centre; a straight line fitted through the centres gives the pulse position (the line start) and
    // its drift per line (the slant).
    public unsafe class PhasingDetector
    {
        public const int MinLines = 8; // pulses needed for a fit
        public const int MaxLines = 150;
        private const int BinCount = 200; // per line: 0.5 % of a line each
        private const float PulseContrast = 0.35f; // video units from the line mean (black to white = 1)
        private const float QuietContrast = 0.25f; // video units: a bin farther from the mean, outside the pulse, is noisy
        private const int MinPulseBins = 2; // 1 % of a line
        private const int MaxPulseBins = 24; // 12 % of a line
        private const int MaxNoisyBins = 10; // 5 % of a line
        private const double MaxResidual = 0.01; // x line length: a pulse farther from the first fit is left out

        private readonly float[] _bins = new float[BinCount];
        private readonly int[] _lineIndexes = new int[MaxLines];
        private readonly double[] _positions = new double[MaxLines];
        private readonly double[] _widths = new double[MaxLines];
        private readonly bool[] _inliers = new bool[MaxLines];
        private int _count;

        // Phasing lines recorded since Reset.
        public int Count => _count;

        public void Reset()
        {
            _count = 0;
        }

        // line: float, length samples of one nominal line (length >= BinCount). startError: samples from the nominal
        // line start to line[0], in (-1, 0]. lineIndex: the line's index from the origin. Returns true, and records
        // the pulse, when the line is a phasing line.
        public bool Analyze(UnsafeBuffer line, int length, double startError, int lineIndex)
        {
            var linePtr = (float*)line;

            var total = 0.0;
            for (var b = 0; b < BinCount; b++)
            {
                var from = b * length / BinCount;
                var to = (b + 1) * length / BinCount;
                var sum = 0.0;
                for (var j = from; j < to; j++)
                {
                    sum += linePtr[j];
                }
                _bins[b] = (float)(sum / (to - from));
                total += sum;
            }
            var mean = (float)(total / length);

            var quiet = -1;
            for (var b = 0; b < BinCount; b++)
            {
                if (Math.Abs(_bins[b] - mean) <= PulseContrast)
                {
                    quiet = b;
                    break;
                }
            }
            if (quiet < 0)
            {
                return false;
            }

            // Longest run of bins beyond PulseContrast on one side, scanned once round the line from a quiet bin, so
            // no run is cut by the start of the scan.
            var bestStart = 0;
            var bestLength = 0;
            var bestSign = 0;
            var runStart = 0;
            var runLength = 0;
            var runSign = 0;
            var bin = quiet;
            for (var i = 0; i < BinCount; i++)
            {
                var contrast = _bins[bin] - mean;
                var sign = 0;
                if (contrast > PulseContrast)
                {
                    sign = 1;
                }
                else if (contrast < -PulseContrast)
                {
                    sign = -1;
                }

                if (sign != 0 && sign == runSign && runLength < BinCount)
                {
                    runLength++;
                }
                else
                {
                    runSign = sign;
                    runStart = bin;
                    runLength = sign != 0 ? 1 : 0;
                }
                if (runLength > bestLength)
                {
                    bestStart = runStart;
                    bestLength = runLength;
                    bestSign = runSign;
                }

                if (bin < BinCount - 1)
                {
                    bin++;
                }
                else
                {
                    bin = 0;
                }
            }
            if (bestLength < MinPulseBins || bestLength > MaxPulseBins)
            {
                return false;
            }

            var noisy = 0;
            var amplitude = 0.0;
            for (var b = 0; b < BinCount; b++)
            {
                var distance = b - bestStart;
                if (distance < 0)
                {
                    distance += BinCount;
                }
                var contrast = _bins[b] - mean;
                if (distance < bestLength)
                {
                    amplitude += bestSign * contrast;
                }
                else if (distance > bestLength && distance < BinCount - 1 && Math.Abs(contrast) > QuietContrast)
                {
                    noisy++;
                }
            }
            if (noisy > MaxNoisyBins)
            {
                return false;
            }
            amplitude /= bestLength;

            // Centroid of the pulse at sample resolution, over the run and one bin on each side, in unwrapped
            // sample positions (the region may cross the cut of the line).
            var regionFrom = (int)Math.Floor((double)(bestStart - 1) * length / BinCount);
            var regionTo = (int)Math.Ceiling((double)(bestStart + bestLength + 1) * length / BinCount);
            var weightSum = 0.0;
            var positionSum = 0.0;
            for (var j = regionFrom; j < regionTo; j++)
            {
                var k = j;
                if (k < 0)
                {
                    k += length;
                }
                else if (k >= length)
                {
                    k -= length;
                }
                var weight = bestSign * (linePtr[k] - mean);
                if (weight > 0.0f)
                {
                    weightSum += weight;
                    positionSum += weight * (double)j;
                }
            }
            if (weightSum <= 0.0 || amplitude <= 0.0)
            {
                return false;
            }

            var position = positionSum / weightSum + startError;
            if (position < 0.0)
            {
                position += length;
            }
            else if (position >= length)
            {
                position -= length;
            }

            if (_count < MaxLines)
            {
                _lineIndexes[_count] = lineIndex;
                _positions[_count] = position;
                _widths[_count] = weightSum / amplitude;
                _count++;
            }
            return true;
        }

        // Least-squares line through the recorded pulse centres, in samples from the origin: centre of line k =
        // k x lineLength + intercept + slope x k. width: mean pulse width, samples. lastLine: the last line used.
        // Returns false with fewer than MinLines pulses on the line.
        public bool Fit(double lineLength, out double intercept, out double slope, out double width, out int lastLine)
        {
            intercept = 0.0;
            slope = 0.0;
            width = 0.0;
            lastLine = 0;
            if (_count < MinLines)
            {
                return false;
            }

            var reference = _positions[0];
            var half = lineLength * 0.5;
            for (var i = 0; i < _count; i++)
            {
                var difference = _positions[i] - reference;
                if (difference > half)
                {
                    difference -= lineLength;
                }
                else if (difference < -half)
                {
                    difference += lineLength;
                }
                _positions[i] = reference + difference;
                _inliers[i] = true;
            }

            var maxResidual = MaxResidual * lineLength;
            for (var pass = 0; pass < 2; pass++)
            {
                var n = 0;
                var sx = 0.0;
                var sy = 0.0;
                var sxx = 0.0;
                var sxy = 0.0;
                for (var i = 0; i < _count; i++)
                {
                    if (_inliers[i])
                    {
                        var x = (double)_lineIndexes[i];
                        var y = _positions[i];
                        n++;
                        sx += x;
                        sy += y;
                        sxx += x * x;
                        sxy += x * y;
                    }
                }
                var denominator = n * sxx - sx * sx;
                if (n < MinLines || denominator <= 0.0)
                {
                    return false;
                }
                slope = (n * sxy - sx * sy) / denominator;
                intercept = (sy - slope * sx) / n;

                if (pass == 0)
                {
                    for (var i = 0; i < _count; i++)
                    {
                        var residual = _positions[i] - (intercept + slope * _lineIndexes[i]);
                        _inliers[i] = Math.Abs(residual) <= maxResidual;
                    }
                }
            }

            var used = 0;
            var widthSum = 0.0;
            for (var i = 0; i < _count; i++)
            {
                if (_inliers[i])
                {
                    used++;
                    widthSum += _widths[i];
                    if (_lineIndexes[i] > lastLine)
                    {
                        lastLine = _lineIndexes[i];
                    }
                }
            }
            width = widthSum / used;
            return true;
        }
    }
}
