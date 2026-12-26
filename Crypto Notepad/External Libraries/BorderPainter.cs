using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Draws the border of a text field or a list with the colors of the theme, Windows has only light ones
    /// </summary>
    sealed class BorderPainter : NativeWindow
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowDC(IntPtr window);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr window, IntPtr context);

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr window, IntPtr rectangle, IntPtr region, int flags);

        private const int WM_SETFOCUS = 0x7;
        private const int WM_KILLFOCUS = 0x8;
        private const int WM_NCPAINT = 0x85;
        private const int RDW_INVALIDATE = 0x1;
        private const int RDW_FRAME = 0x400;

        private readonly Control control;

        public BorderPainter(Control control)
        {
            this.control = control;
            AssignHandle(control.Handle);
            control.HandleCreated += (sender, e) => AssignHandle(control.Handle);
        }

        public void Redraw()
        {
            RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_FRAME);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if ((m.Msg == WM_NCPAINT || m.Msg == WM_SETFOCUS || m.Msg == WM_KILLFOCUS) && WindowTheme.IsActive && control.Size != control.ClientSize)
            {
                Draw(m.Msg == WM_SETFOCUS || m.Msg != WM_KILLFOCUS && control.Focused);
            }
        }

        private void Draw(bool focused)
        {
            IntPtr context = GetWindowDC(Handle);
            if (context == IntPtr.Zero)
            {
                return;
            }
            try
            {
                using (Graphics graphics = Graphics.FromHdc(context))
                {
                    WindowTheme.DrawBorder(graphics, control.Size, focused && control is TextBox);
                }
            }
            finally
            {
                ReleaseDC(Handle, context);
            }
        }
    }
}
