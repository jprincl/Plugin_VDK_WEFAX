namespace SDRSharp.WEFAX
{
    // The decoded image: 8-bit grey pixels (0 = black, 255 = white), MaxWidth bytes per line whatever Width is.
    // Written by the decoder's thread; the display reads it without a lock (a torn frame is redrawn by the next one).
    public class FaxImage
    {
        public const int MaxWidth = 1810; // pixels: IOC 576 x pi
        public const int MaxLines = 4800; // 40 min at 120 LPM

        private volatile byte[] _pixels;
        private volatile int _width = MaxWidth;
        private volatile int _lineCount;
        private volatile int _version;

        // null until Allocate.
        public byte[] Pixels => _pixels;

        // Pixels per line of the current image.
        public int Width => _width;

        public int LineCount => _lineCount;

        // Changes whenever lines already shown are drawn again (a new image, another slant or shift).
        public int Version => _version;

        // UI thread, before the decoder's thread starts.
        public void Allocate()
        {
            if (_pixels == null)
            {
                _pixels = new byte[MaxWidth * MaxLines];
            }
        }

        public void Clear(int width)
        {
            _lineCount = 0;
            _width = width;
            NextVersion();
        }

        public void SetLineCount(int lineCount)
        {
            _lineCount = lineCount;
        }

        public void NextVersion()
        {
            if (_version < int.MaxValue)
            {
                _version++;
            }
            else
            {
                _version = 0;
            }
        }
    }
}
