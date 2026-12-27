using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A label with a border of the same color as the borders of the fields, the standard one is always dark
    /// </summary>
    public class BorderLabel : Label
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(WindowTheme.IsActive ? WindowTheme.BorderColor : Theme.Blend(BackColor, ForeColor, 0.2)))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}
