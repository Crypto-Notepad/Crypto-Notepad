using System;
using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// The picture is enlarged on displays with scaling
    /// </summary>
    public class ScaledButton : Button
    {
        private Image originalImage;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateImage();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            UpdateImage();
        }

        private void UpdateImage()
        {
            originalImage = originalImage ?? Image;
            if (originalImage == null)
            {
                return;
            }
            Size size = HighDpi.Scale(originalImage.Size, HighDpi.StandardDpi, DeviceDpi);
            if (size == Image.Size)
            {
                return;
            }
            Bitmap image = new Bitmap(size.Width, size.Height);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                HighDpi.DrawImage(graphics, originalImage, new Rectangle(Point.Empty, size));
            }
            Image = image;
        }
    }
}
