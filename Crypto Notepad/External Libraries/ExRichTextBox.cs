using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public class ExRichTextBox : RichTextBox
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = false)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", EntryPoint = "LoadLibraryW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryW(string s_File);

        private const int EM_REPLACESEL = 0xC2;
        private const int WM_VSCROLL = 0x115;
        private const int WM_CUT = 0x300;
        private const int WM_COPY = 0x301;
        private const int WM_CLEAR = 0x303;
        private const int WM_MOUSEWHEEL = 0x20A;
        private const int EM_GETOLEINTERFACE = 0x43C;
        private const float standardTabStop = 36;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, out IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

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

        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                ChangeLook(() => base.Font = value);
            }
        }

        public override Color ForeColor
        {
            get
            {
                return base.ForeColor;
            }
            set
            {
                ChangeLook(() => base.ForeColor = value);
            }
        }

        // It's not a change of the text, so it can't be undone and the file is not modified
        private void ChangeLook(Action change)
        {
            const int tomSuspend = -9999995, tomResume = -9999994;
            bool modified = IsHandleCreated && Modified;
            bool undoSuspended = IsHandleCreated && TryUseTextDocument(document => document.Undo(tomSuspend));
            change();
            if (undoSuspended)
            {
                TryUseTextDocument(document => document.Undo(tomResume));
            }
            if (IsHandleCreated)
            {
                Modified = modified;
            }
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            RestoreTabStop();
            BeginInvoke(new Action(RestoreTabStop)); // the control may still use the old scaling now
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
            using (Graphics graphics = CreateGraphics())
            {
                // The control draws the font at a whole number of pixels
                float fontSize = (float)Math.Round(Font.SizeInPoints * HighDpi.SystemDpi / 72);
                using (Font font = new Font(Font.FontFamily, fontSize, Font.Style, GraphicsUnit.Pixel, Font.GdiCharSet))
                {
                    int width = TextRenderer.MeasureText(graphics, new string('0', count), font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                    return tabWidth * width / (float)count * 72 / DeviceDpi;
                }
            }
        }

        private void SetTabStop(float points)
        {
            // The standard tab width is kept if the system doesn't support changing it
            if (TryUseTextDocument(document =>
            {
                // The same number of points is ignored even if the scaling of the display was changed
                document.DefaultTabStop = points + 1;
                document.DefaultTabStop = points;
            }))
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

        /// <summary>
        /// Unlike setting SelectedText, it can be undone
        /// </summary>
        private void ReplaceSelectedText(string text)
        {
            SendMessage(Handle, EM_REPLACESEL, new IntPtr(1), text);
        }

        /// <summary>
        /// Selects the next or the previous match, starting from the selected text. Returns false if there are no matches
        /// </summary>
        /// <param name="wrapped">The search was continued from the other end of the text</param>
        public bool FindText(string text, RichTextBoxFinds options, bool backward, out bool wrapped)
        {
            int position = backward ? FindLast(text, SelectionStart, options) : FindFirst(text, SelectionStart + SelectionLength, options);
            wrapped = position == -1;
            if (wrapped)
            {
                position = backward ? FindLast(text, TextLength, options) : FindFirst(text, 0, options);
            }
            if (position == -1)
            {
                return false;
            }
            Select(position, text.Length);
            ScrollToCaret();
            return true;
        }

        private int FindFirst(string text, int start, RichTextBoxFinds options)
        {
            return text.Length == 0 || start + text.Length > TextLength ? -1 : Find(text, start, -1, options | RichTextBoxFinds.NoHighlight);
        }

        private int FindLast(string text, int end, RichTextBoxFinds options)
        {
            return text.Length == 0 || end < text.Length ? -1 : Find(text, 0, end, options | RichTextBoxFinds.NoHighlight | RichTextBoxFinds.Reverse);
        }

        /// <summary>
        /// Does nothing and returns false if the selected text is not a match
        /// </summary>
        public bool ReplaceMatch(string text, string replacement, RichTextBoxFinds options)
        {
            if (ReadOnly || SelectionLength != text.Length || FindFirst(text, SelectionStart, options) != SelectionStart)
            {
                return false;
            }
            ReplaceSelectedText(replacement);
            return true;
        }

        /// <summary>
        /// Returns the number of replaced matches. One Undo restores all of them
        /// </summary>
        public int ReplaceAll(string text, string replacement, RichTextBoxFinds options)
        {
            int first = ReadOnly ? -1 : FindFirst(text, 0, options);
            if (first == -1)
            {
                return 0;
            }
            string oldText = Text;
            StringBuilder newText = new StringBuilder();
            int count = 0;
            int end = first;
            for (int position = first; position != -1; position = FindFirst(text, end, options))
            {
                newText.Append(oldText, end, position - end).Append(replacement);
                end = position + text.Length;
                count++;
            }
            int caret = SelectionStart;
            Select(first, end - first);
            ReplaceSelectedText(newText.ToString());
            Select(Math.Min(caret, TextLength), 0);
            return count;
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

