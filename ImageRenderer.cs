using SDRSharp.Radio;
using System;

namespace SDRSharp.WEFAX
{
    // Draws image lines from the video store. Line n covers the store samples [start + n x L, start + (n + 1) x L),
    // L = nominal line length x (1 + slant x 1e-6), slant = manual + measured (when the automatic slant is on);
    // start = the image start moved back by shift % of L. Each pixel is the mean of the video over its share of the
    // line (box filter, partial samples weighted by their overlap). A change of slant or shift draws every line again.
    public unsafe class ImageRenderer : IDisposable
    {
        private const float Missing = 1.0f; // video outside the recording: white

        private readonly VideoStore _store;
        private readonly FaxImage _image;
        private UnsafeBuffer _lineBuffer;
        private bool _active;
        private double _start;
        private double _lineLength;
        private double _measuredSlant = double.NaN;
        private double _manualSlant;
        private double _shift;
        private bool _autoSlant = true;
        private int _width = FaxImage.MaxWidth;
        private int _end = int.MaxValue;
        private int _lines;

        public ImageRenderer(VideoStore store, FaxImage image)
        {
            _store = store;
            _image = image;
        }

        // Ends the current image and empties the picture; width: pixels per line of the next image.
        public void Clear(int width)
        {
            _active = false;
            _lines = 0;
            _width = width;
            _image.Clear(width);
        }

        // start: store index of the first line's start, samples. lineLength: nominal samples per line.
        // measuredSlant: ppm from the phasing lines, NaN when none.
        public void Begin(double start, double lineLength, double measuredSlant)
        {
            _start = start;
            _lineLength = lineLength;
            _measuredSlant = measuredSlant;
            _end = int.MaxValue;
            _lines = 0;
            _active = true;
            _image.Clear(_width);
        }

        // endIndex: store index where the image ends; lines that reach past it are dropped.
        public void End(int endIndex)
        {
            _end = endIndex;
        }

        // manualSlant: ppm; shift: % of a line, positive moves the picture right.
        public void SetParameters(double manualSlant, double shift, bool autoSlant)
        {
            if (manualSlant != _manualSlant || shift != _shift || autoSlant != _autoSlant)
            {
                _manualSlant = manualSlant;
                _shift = shift;
                _autoSlant = autoSlant;
                if (_active)
                {
                    _lines = 0;
                    _image.NextVersion();
                }
            }
        }

        // Draws the lines the store now holds and publishes the line count.
        public void Render()
        {
            if (!_active)
            {
                return;
            }

            var slant = _manualSlant;
            if (_autoSlant && !double.IsNaN(_measuredSlant))
            {
                slant += _measuredSlant;
            }
            var lineLength = _lineLength * (1.0 + slant * 1e-6);
            var start = _start - _shift * 0.01 * lineLength;
            var limit = Math.Min(_store.Count, _end);
            var target = (int)Math.Floor((limit - start) / lineLength);
            if (target < 0)
            {
                target = 0;
            }
            else if (target > FaxImage.MaxLines)
            {
                target = FaxImage.MaxLines;
            }

            var lines = _lines;
            if (lines > target)
            {
                lines = target;
            }
            while (lines < target)
            {
                RenderLine(lines, start + lines * lineLength, lineLength);
                lines++;
            }
            _lines = lines;
            _image.SetLineCount(lines);
        }

        private void RenderLine(int line, double lineStart, double lineLength)
        {
            var first = (int)Math.Floor(lineStart);
            var count = (int)Math.Ceiling(lineStart + lineLength) - first + 1;
            if (_lineBuffer == null || _lineBuffer.Length < count)
            {
                if (_lineBuffer != null)
                {
                    _lineBuffer.Dispose();
                }
                _lineBuffer = UnsafeBuffer.Create(count, sizeof(float));
            }
            _store.Read(first, count, _lineBuffer, Missing);

            var linePtr = (float*)_lineBuffer;
            var pixels = _image.Pixels;
            var width = _width;
            var row = line * FaxImage.MaxWidth;
            var last = count - 1;
            var step = lineLength / width;
            var scale = 255.0 / step;
            var origin = lineStart - first;
            var t = origin;
            var j = 0;
            for (var x = 0; x < width; x++)
            {
                var end = origin + (x + 1) * step;
                var sum = 0.0;
                while (t < end)
                {
                    var boundary = j + 1.0;
                    if (boundary < end && j < last)
                    {
                        sum += (boundary - t) * linePtr[j];
                        t = boundary;
                        j++;
                    }
                    else
                    {
                        sum += (end - t) * linePtr[j];
                        t = end;
                    }
                }
                var value = sum * scale;
                if (value < 0.0)
                {
                    value = 0.0;
                }
                else if (value > 255.0)
                {
                    value = 255.0;
                }
                pixels[row + x] = (byte)(value + 0.5);
            }
        }

        public void Dispose()
        {
            if (_lineBuffer != null)
            {
                _lineBuffer.Dispose();
                _lineBuffer = null;
            }
        }
    }
}
