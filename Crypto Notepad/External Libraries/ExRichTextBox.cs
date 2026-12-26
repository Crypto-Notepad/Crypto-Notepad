using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public class ExRichTextBox : RichTextBox
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = false)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", EntryPoint = "LoadLibraryW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryW(string s_File);

        private const int WM_VSCROLL = 0x115;
        private const int WM_CUT = 0x300;
        private const int WM_COPY = 0x301;
        private const int WM_CLEAR = 0x303;
        private const int WM_MOUSEWHEEL = 0x20A;
        private const int EM_GETOLEINTERFACE = 0x43C;
        private const float standardTabStop = 36;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, out IntPtr lParam);

        private int tabWidth;

        /// <summary>
        /// Tab width in characters, 0 for the standard one.
        /// </summary>
        [DefaultValue(0)]
        public int TabWidth
        {
            get
            {
                return tabWidth;
            }
            set
            {
                if (tabWidth != value)
                {
                    tabWidth = value;
                    UpdateTabStop();
                }
            }
        }

        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
                RestoreTabStop();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            RestoreTabStop();
        }

        // The control resets the tab stop when its text is cleared or its handle is recreated
        private void RestoreTabStop()
        {
            if (tabWidth > 0)
            {
                UpdateTabStop();
            }
        }

        private void UpdateTabStop()
        {
            if (IsHandleCreated)
            {
                SetTabStop(tabWidth > 0 ? GetTabStop() : standardTabStop);
            }
        }

        private float GetTabStop()
        {
            const int count = 100;
            // The control draws the font at a whole number of pixels
            float fontSize = (float)Math.Round(Font.SizeInPoints * DeviceDpi / 72);
            using (Font font = new Font(Font.FontFamily, fontSize, Font.Style, GraphicsUnit.Pixel, Font.GdiCharSet))
            using (Graphics graphics = CreateGraphics())
            {
                int width = TextRenderer.MeasureText(graphics, new string('0', count), font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                return tabWidth * width / (float)count * 72 / DeviceDpi;
            }
        }

        private void SetTabStop(float points)
        {
            // The standard tab width is kept if the system doesn't support changing it
            if (TryUseTextDocument(document => document.DefaultTabStop = points))
            {
                Invalidate();
            }
        }

        /// <summary>
        /// The same as the number of Lines, but without copying the whole text. Doesn't depend on the word wrap
        /// </summary>
        public int GetLineCount()
        {
            int count = 0;
            bool success = TryUseTextDocument(document =>
            {
                const int tomParagraph = 4;
                dynamic end = document.Range(int.MaxValue - 1, int.MaxValue - 1);
                count = end.GetIndex(tomParagraph);
                Marshal.ReleaseComObject(end);
            });
            return success && count > 0 ? count : Math.Max(Lines.Length, 1);
        }

        // The interface ITextDocument of the control
        private bool TryUseTextDocument(Action<dynamic> action)
        {
            SendMessage(Handle, EM_GETOLEINTERFACE, IntPtr.Zero, out IntPtr pointer);
            if (pointer == IntPtr.Zero)
            {
                return false;
            }
            object document = Marshal.GetObjectForIUnknown(pointer);
            Marshal.Release(pointer);
            try
            {
                action(document);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                Marshal.ReleaseComObject(document);
            }
        }

        /// <summary>
        /// Unlike an empty SelectedText or Clear(), the deleted text can be restored with Undo
        /// </summary>
        public void DeleteSelectedText()
        {
            SendMessage(Handle, WM_CLEAR, IntPtr.Zero, IntPtr.Zero);
        }

        // The control handles these keys without sending WM_COPY and WM_CUT
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            bool copy = e.KeyData == (Keys.Control | Keys.C) || e.KeyData == (Keys.Control | Keys.Insert);
            bool cut = e.KeyData == (Keys.Control | Keys.X) || e.KeyData == (Keys.Shift | Keys.Delete);
            if (!e.Handled && (copy || cut))
            {
                if (copy)
                {
                    Copy();
                }
                else
                {
                    Cut();
                }
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_COPY || m.Msg == WM_CUT)
            {
                // The control itself would add the text to the clipboard history of Windows
                if (SelectionLength > 0 && !(m.Msg == WM_CUT && ReadOnly)
                    && ClipboardHelper.TrySetText(SelectedText.Replace("\r\n", "\n").Replace("\n", "\r\n"), SelectedRtf) && m.Msg == WM_CUT)
                {
                    DeleteSelectedText();
                }
                return;
            }
            if (m.Msg == WM_MOUSEWHEEL)
            {
                int scrollLines = SystemInformation.MouseWheelScrollLines;
                for (int i = 0; i < scrollLines; i++)
                {
                    try
                    {
                        if ((int)m.WParam >= 0)
                            SendMessage(Handle, WM_VSCROLL, (IntPtr)0, IntPtr.Zero);
                        else
                            SendMessage(Handle, WM_VSCROLL, (IntPtr)1, IntPtr.Zero);
                    }
                    catch (OverflowException)
                    {
                        SendMessage(Handle, WM_VSCROLL, (IntPtr)1, IntPtr.Zero);
                    }
                }
                return;
            }
            base.WndProc(ref m);
        }
      
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                LoadLibraryW("MsftEdit.dll");
                cp.ClassName = "RichEdit50W";
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!AutoWordSelection)
            {
                AutoWordSelection = true;
                AutoWordSelection = false;
            }
            RestoreTabStop();
        }
    }

    public static class RichTextBoxPadding
    {
        public static void SetInnerMargins(this TextBoxBase textBox, int left, int top, int right, int bottom)
        {
            var rect = textBox.GetFormattingRect();

            var newRect = new Rectangle(left, top, rect.Width - left - right, rect.Height - top - bottom);
            textBox.SetFormattingRect(newRect);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public readonly int Left;
            public readonly int Top;
            public readonly int Right;
            public readonly int Bottom;

            private RECT(int left, int top, int right, int bottom)
            {
                Left = left;
                Top = top;
                Right = right;
                Bottom = bottom;
            }

            public RECT(Rectangle r) : this(r.Left, r.Top, r.Right, r.Bottom)
            {
            }
        }

        [DllImport(@"User32.dll", EntryPoint = @"SendMessage", CharSet = CharSet.Auto)]
        private static extern int SendMessageRefRect(IntPtr hWnd, uint msg, int wParam, ref RECT rect);

        [DllImport(@"user32.dll", EntryPoint = @"SendMessage", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, ref Rectangle lParam);

        private const int EmGetrect = 0xB2;
        private const int EmSetrect = 0xB3;

        private static void SetFormattingRect(this TextBoxBase textbox, Rectangle rect)
        {
            var rc = new RECT(rect);
            SendMessageRefRect(textbox.Handle, EmSetrect, 0, ref rc);
        }

        private static Rectangle GetFormattingRect(this TextBoxBase textbox)
        {
            var rect = new Rectangle();
            SendMessage(textbox.Handle, EmGetrect, (IntPtr)0, ref rect);
            return rect;
        }
    }

    public static class RichTextBoxExtensions
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);
        private const int WM_SETREDRAW = 0x0b;

        public static void SuspendDrawing(this RichTextBox richTextBox)
        {
            SendMessage(richTextBox.Handle, WM_SETREDRAW, (IntPtr)0, IntPtr.Zero);
        }

        public static void ResumeDrawing(this RichTextBox richTextBox)
        {
            SendMessage(richTextBox.Handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
            richTextBox.Invalidate();
        }
    }
}

