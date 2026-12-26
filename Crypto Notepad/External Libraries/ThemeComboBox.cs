using System;
using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A list that can be painted with the colors of a theme, Windows always draws its button with the standard ones
    /// </summary>
    class ThemeComboBox : ComboBox
    {
        private const int WM_PAINT = 0xF;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && WindowTheme.IsActive)
            {
                using (Graphics graphics = CreateGraphics())
                {
                    Draw(graphics);
                }
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        private void Draw(Graphics graphics)
        {
            int buttonWidth = HighDpi.Scale(20, HighDpi.StandardDpi, DeviceDpi);
            Color font = Enabled ? ForeColor : WindowTheme.DisabledColor;
            using (Bitmap bitmap = new Bitmap(Width, Height))
            using (Graphics buffer = Graphics.FromImage(bitmap))
            using (Pen pen = new Pen(Focused ? SystemColors.Highlight : WindowTheme.BorderColor))
            {
                buffer.Clear(BackColor);
                buffer.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                TextRenderer.DrawText(buffer, Text, Font, new Rectangle(2, 0, Width - buttonWidth - 2, Height), font, BackColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                WindowTheme.DrawArrow(buffer, new Point(Width - buttonWidth / 2, Height / 2), DeviceDpi, font, false);
                graphics.DrawImageUnscaled(bitmap, 0, 0);
            }
        }
    }
}
