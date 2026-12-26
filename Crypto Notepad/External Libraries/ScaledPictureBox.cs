using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// The picture is drawn in the center and is enlarged on displays with scaling
    /// </summary>
    public class ScaledPictureBox : PictureBox
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Image == null || DeviceDpi == HighDpi.StandardDpi)
            {
                base.OnPaint(e);
                return;
            }
            Size size = HighDpi.Scale(Image.Size, HighDpi.StandardDpi, DeviceDpi);
            HighDpi.DrawImage(e.Graphics, Image, new Rectangle((ClientSize.Width - size.Width) / 2, (ClientSize.Height - size.Height) / 2, size.Width, size.Height));
        }
    }
}
