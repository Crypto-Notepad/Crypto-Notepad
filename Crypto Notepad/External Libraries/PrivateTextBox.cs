using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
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

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, out RECT lParam);

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr window);

        [DllImport("user32.dll")]
        private static extern bool ShowCaret(IntPtr window);

        private const int EM_GETRECT = 0xB2;
        private const int EM_SETMARGINS = 0xD3;
        private const int EC_RIGHTMARGIN = 2;
        private const int EM_SETCUEBANNER = 0x1501;
        private const int WM_PAINT = 0xF;
        private const int WM_CUT = 0x300;
        private const int WM_COPY = 0x301;
        private const int WM_CLEAR = 0x303;

        private const int ButtonWidth = 24; // at 100% scaling

        private readonly List<FieldButton> buttons = new List<FieldButton>();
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

        // The system color of the hint is not readable on a dark background, and read-only fields don't show it
        private bool DrawsHint => hint.Length > 0 && (ReadOnly || Theme.IsDark(BackColor));

        /// <summary>
        /// Puts the buttons inside the right end of the field, so they have the same edge as the buttons under it. They must be in the same container as the field.
        /// The text doesn't go under them. The last button is the rightmost
        /// </summary>
        public void AddButtons(params FieldButton[] fieldButtons)
        {
            foreach (FieldButton button in fieldButtons)
            {
                buttons.Add(button);
                button.BringToFront();
            }
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            if (Parent == null || buttons.Count == 0)
            {
                return;
            }
            int border = (Width - ClientSize.Width) / 2;
            int width = HighDpi.Scale(ButtonWidth, HighDpi.StandardDpi, DeviceDpi);
            int right = Right - border;
            foreach (FieldButton button in Enumerable.Reverse(buttons))
            {
                button.SetBounds(right - width, Top + border, width, ClientSize.Height);
                button.SetColors(BackColor, ForeColor);
                right -= width;
            }
            if (IsHandleCreated)
            {
                int margin = Right - border - right + HighDpi.Scale(2, HighDpi.StandardDpi, DeviceDpi);
                SendMessage(Handle, EM_SETMARGINS, new IntPtr(EC_RIGHTMARGIN), new IntPtr(margin << 16));
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateHint();
            UpdateButtons(); // the margin is lost when the handle is created again
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            UpdateHint();
            UpdateButtons();
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            UpdateButtons();
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            UpdateButtons();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateButtons();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            UpdateButtons();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (DrawsHint)
            {
                Invalidate();
            }
        }

        private void UpdateHint()
        {
            if (IsHandleCreated && hint.Length > 0)
            {
                SendMessage(Handle, EM_SETCUEBANNER, new IntPtr(1), DrawsHint ? "" : hint);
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
            if (m.Msg == WM_PAINT && TextLength == 0 && DrawsHint)
            {
                DrawHint();
            }
        }

        private void DrawHint()
        {
            SendMessage(Handle, EM_GETRECT, IntPtr.Zero, out RECT text);
            bool isHidden = HideCaret(Handle);
            using (Graphics graphics = CreateGraphics())
            {
                TextRenderer.DrawText(graphics, hint, Font, Rectangle.FromLTRB(text.Left + 1, text.Top, text.Right, text.Bottom),
                    Theme.IsDark(BackColor) ? Color.FromArgb(150, 150, 150) : SystemColors.GrayText, BackColor, TextFormatFlags.NoPadding);
            }
            if (isHidden)
            {
                ShowCaret(Handle);
            }
        }
    }
}
