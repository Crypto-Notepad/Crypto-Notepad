using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// The picture is drawn in the center and is enlarged on displays with scaling
    /// </summary>
    public class ScaledPictureBox : PictureBox
    {
        /// <summary>
        /// The picture is not enlarged if it was drawn for this scaling
        /// </summary>
        [DefaultValue(HighDpi.StandardDpi)]
        public int ImageDpi { get; set; } = HighDpi.StandardDpi;

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Image == null || DeviceDpi == ImageDpi)
            {
                base.OnPaint(e);
                return;
            }
            Size size = HighDpi.Scale(Image.Size, ImageDpi, DeviceDpi);
            HighDpi.DrawImage(e.Graphics, Image, new Rectangle((ClientSize.Width - size.Width) / 2, (ClientSize.Height - size.Height) / 2, size.Width, size.Height));
        }
    }
}
