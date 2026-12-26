using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// The copied text is not added to the clipboard history of Windows
    /// </summary>
    public class PrivateTextBox : TextBox
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;
        private const int WM_PAINT = 0xF;
        private const int WM_CUT = 0x300;
        private const int WM_COPY = 0x301;
        private const int WM_CLEAR = 0x303;

        private string hint = "";

        /// <summary>
        /// Gray text shown while the control is empty
        /// </summary>
        [DefaultValue("")]
        public string Hint
        {
            get
            {
                return hint;
            }
            set
            {
                hint = value;
                UpdateHint();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateHint();
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            UpdateHint();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (hint.Length > 0 && Theme.IsDark(BackColor))
            {
                Invalidate();
            }
        }

        private void UpdateHint()
        {
            if (IsHandleCreated && hint.Length > 0)
            {
                // The system color of the hint is not readable on a dark background
                SendMessage(Handle, EM_SETCUEBANNER, new IntPtr(1), Theme.IsDark(BackColor) ? "" : hint);
                Invalidate();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if ((m.Msg == WM_COPY || m.Msg == WM_CUT && !ReadOnly) && SelectionLength > 0)
            {
                // The system doesn't allow copying a hidden password. PasswordChar sends a message, so it can't be checked for each message
                bool isHidden = UseSystemPasswordChar || PasswordChar != '\0';
                if (!isHidden)
                {
                    if (ClipboardHelper.TrySetText(SelectedText) && m.Msg == WM_CUT)
                    {
                        SendMessage(Handle, WM_CLEAR, IntPtr.Zero, IntPtr.Zero);
                    }
                    return;
                }
            }
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && hint.Length > 0 && TextLength == 0 && Theme.IsDark(BackColor))
            {
                using (Graphics graphics = CreateGraphics())
                {
                    TextRenderer.DrawText(graphics, hint, Font, ClientRectangle, Color.FromArgb(150, 150, 150), BackColor, TextFormatFlags.NoPadding);
                }
            }
        }
    }
}
