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
        private int originalDpi = HighDpi.StandardDpi;

        /// <param name="dpi">The scaling the picture was drawn for</param>
        public void SetImage(Image image, int dpi)
        {
            originalImage = Image = image;
            originalDpi = dpi;
            UpdateImage();
        }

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
            Size size = HighDpi.Scale(originalImage.Size, originalDpi, DeviceDpi);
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
