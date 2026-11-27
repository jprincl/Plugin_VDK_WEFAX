using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace SDRSharp.WEFAX
{
    public static class ImageWriter
    {
        // Writes lines 0 .. lineCount - 1 of pixels (FaxImage layout) as an 8-bit grey PNG. Throws on I/O errors.
        // Contract: width > 0, lineCount > 0.
        public static void Save(byte[] pixels, int width, int lineCount, string path)
        {
            using (var bitmap = new Bitmap(width, lineCount, PixelFormat.Format8bppIndexed))
            {
                var palette = bitmap.Palette;
                for (var i = 0; i < 256; i++)
                {
                    palette.Entries[i] = Color.FromArgb(i, i, i);
                }
                bitmap.Palette = palette;

                var data = bitmap.LockBits(new Rectangle(0, 0, width, lineCount), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
                try
                {
                    for (var y = 0; y < lineCount; y++)
                    {
                        Marshal.Copy(pixels, y * FaxImage.MaxWidth, data.Scan0 + y * data.Stride, width);
                    }
                }
                finally
                {
                    bitmap.UnlockBits(data);
                }
                bitmap.Save(path, ImageFormat.Png);
            }
        }
    }
}
