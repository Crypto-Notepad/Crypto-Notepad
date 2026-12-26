using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A hint with the colors of the theme
    /// </summary>
    class ThemeToolTip : ToolTip
    {
        public ThemeToolTip(IContainer container) : base(container)
        {
            Popup += (sender, e) => OwnerDraw = WindowTheme.IsActive;
            Draw += ThemeToolTip_Draw;
        }

        private static void ThemeToolTip_Draw(object sender, DrawToolTipEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(WindowTheme.BackColor))
            using (Pen pen = new Pen(WindowTheme.BorderColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
                e.Graphics.DrawRectangle(pen, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
            }
            TextRenderer.DrawText(e.Graphics, e.ToolTipText, e.Font, e.Bounds, WindowTheme.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }
}
