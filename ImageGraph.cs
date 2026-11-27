using SDRSharp.PanView;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;

namespace SDRSharp.WEFAX
{
    // The fax image fitted to the control (aspect kept, each screen pixel the mean of the image pixels it covers),
    // drawn off the UI thread (docs\05-ui.md 5.8). It reads the decoder's FaxImage directly, without a lock: a frame
    // drawn while lines are written is redrawn by the next one.
    public unsafe class ImageGraph : Control
    {
        private const int FramePeriod = 40; // ms: at most 25 frames per second

        private readonly object _framelock = new object();
        private readonly int[] _columnSums = new int[FaxImage.MaxWidth];
        private System.Timers.Timer _timer;
        private NativeBitmap _frame;
        private Bitmap _picture;
        private FaxImage _image;
        private Color _backColor;
        private volatile bool _performIsNeeded;

        public ImageGraph()
        {
            SetStyle(ControlStyles.Opaque, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.DoubleBuffer, false);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, false);
            SetStyle(ControlStyles.ResizeRedraw, false);
            UpdateStyles();
            _timer = new System.Timers.Timer();
            _timer.Interval = FramePeriod;
            _timer.Elapsed += timer_Elapsed;
        }

        // UI thread, once.
        public void SetImage(FaxImage image)
        {
            lock (_framelock)
            {
                _image = image;
            }
            _performIsNeeded = true;
        }

        // The image has new lines or was drawn again: flag only, nothing drawn here.
        public void UpdateImage()
        {
            _performIsNeeded = true;
        }

        // UI thread, at creation and on "ThemeIsDark".
        public void SetColors(Color backColor)
        {
            lock (_framelock)
            {
                _backColor = backColor;
            }
            _performIsNeeded = true;
        }

        private void timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!_performIsNeeded)
            {
                return;
            }
            if (!Monitor.TryEnter(_framelock))
            {
                return;
            }
            try
            {
                if (_frame == null)
                {
                    return;
                }
                _performIsNeeded = false;
                DrawFrame();
                _frame.Graphics.Flush();
                _frame.Render(0, 0);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("WEFAX image frame skipped: " + ex.Message);
            }
            finally
            {
                Monitor.Exit(_framelock);
            }
        }

        // Under _framelock.
        private void DrawFrame()
        {
            var graphics = _frame.Graphics;
            using (var backBrush = new SolidBrush(_backColor))
            {
                graphics.FillRectangle(backBrush, 0, 0, _frame.Width, _frame.Height);
            }

            var image = _image;
            if (image == null)
            {
                return;
            }
            var pixels = image.Pixels;
            var width = image.Width;
            var lines = image.LineCount;
            if (pixels == null || width <= 0 || lines <= 0)
            {
                return;
            }

            var scale = Math.Min((double)_frame.Width / width, (double)_frame.Height / lines);
            var pictureWidth = Math.Max((int)(width * scale), 1);
            var pictureHeight = Math.Max((int)(lines * scale), 1);
            if (_picture == null || _picture.Width != pictureWidth || _picture.Height != pictureHeight)
            {
                if (_picture != null)
                {
                    _picture.Dispose();
                }
                _picture = new Bitmap(pictureWidth, pictureHeight, PixelFormat.Format32bppRgb);
            }

            var data = _picture.LockBits(new Rectangle(0, 0, pictureWidth, pictureHeight), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
            try
            {
                var inverse = 1.0 / scale;
                for (var y = 0; y < pictureHeight; y++)
                {
                    var rowFrom = Math.Min((int)(y * inverse), lines - 1);
                    var rowTo = Math.Min(Math.Max((int)((y + 1) * inverse), rowFrom + 1), lines);
                    Array.Clear(_columnSums, 0, width);
                    for (var row = rowFrom; row < rowTo; row++)
                    {
                        var offset = row * FaxImage.MaxWidth;
                        for (var x = 0; x < width; x++)
                        {
                            _columnSums[x] += pixels[offset + x];
                        }
                    }

                    var rowCount = rowTo - rowFrom;
                    var target = (int*)(data.Scan0 + y * data.Stride);
                    for (var x = 0; x < pictureWidth; x++)
                    {
                        var columnFrom = Math.Min((int)(x * inverse), width - 1);
                        var columnTo = Math.Min(Math.Max((int)((x + 1) * inverse), columnFrom + 1), width);
                        var sum = 0;
                        for (var column = columnFrom; column < columnTo; column++)
                        {
                            sum += _columnSums[column];
                        }
                        var grey = sum / (rowCount * (columnTo - columnFrom));
                        target[x] = grey | (grey << 8) | (grey << 16);
                    }
                }
            }
            finally
            {
                _picture.UnlockBits(data);
            }
            var destination = new Rectangle((_frame.Width - pictureWidth) / 2, 0, pictureWidth, pictureHeight);
            graphics.DrawImage(_picture, destination, 0, 0, pictureWidth, pictureHeight, GraphicsUnit.Pixel);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            CreateBitmaps();
            _timer.Enabled = true;
        }

        protected override void OnResize(EventArgs e)
        {
            CreateBitmaps();
            base.OnResize(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            lock (_framelock)
            {
                DisposeBitmaps();
            }
            base.OnHandleDestroyed(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            _performIsNeeded = true;
        }

        private void CreateBitmaps()
        {
            lock (_framelock)
            {
                DisposeBitmaps();
                if (IsHandleCreated && ClientSize.Width > 0 && ClientSize.Height > 0)
                {
                    _frame = new NativeBitmap(this);
                    _performIsNeeded = true;
                }
            }
        }

        // Under _framelock.
        private void DisposeBitmaps()
        {
            if (_frame != null)
            {
                _frame.Dispose();
                _frame = null;
            }
            if (_picture != null)
            {
                _picture.Dispose();
                _picture = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _timer != null)
            {
                _timer.Elapsed -= timer_Elapsed;
                _timer.Dispose();
                _timer = null;
            }
            lock (_framelock)
            {
                DisposeBitmaps();
            }
            base.Dispose(disposing);
        }
    }
}
