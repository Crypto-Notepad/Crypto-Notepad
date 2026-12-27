using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A group of controls with a bold heading instead of a frame
    /// </summary>
    class HeadingGroupBox : GroupBox
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            using (Font font = new Font("Segoe UI Semibold", Font.Size * 1.1f, Font.Unit))
            {
                Point location = new Point(HighDpi.Scale(1, HighDpi.StandardDpi, DeviceDpi), HighDpi.Scale(8, HighDpi.StandardDpi, DeviceDpi));
                TextRenderer.DrawText(e.Graphics, Text, font, location, ForeColor, TextFormatFlags.NoPadding);
            }
        }
    }
}
