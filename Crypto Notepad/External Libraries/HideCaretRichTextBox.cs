using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public class HideCaretRichTextBox : ExRichTextBox
    {
        [DllImport("user32.dll", EntryPoint = "HideCaret")]
        private static extern long HideCaret(IntPtr hwnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref CHARFORMAT2 lParam);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
        private struct CHARFORMAT2
        {
            public int Size;
            public int Mask;
            public int Effects;
            public int Height;
            public int Offset;
            public int TextColor;
            public byte FontCharSet;
            public byte PitchAndFamily;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string FaceName;
            public short Weight;
            public short Spacing;
            public int BackColor;
            public int Lcid;
            public int Reserved;
            public short Style;
            public short Kerning;
            public byte UnderlineType;
            public byte Animation;
            public byte RevAuthor;
            public byte UnderlineColor;
        }

        private const int EM_SETCHARFORMAT = 0x444;
        private const int SCF_SELECTION = 1;
        private const int CFM_LINK = 0x20;

        /// <summary>
        /// Makes links of all addresses and of the given names, LinkClicked gets the text of the link
        /// </summary>
        public void SetLinks(IEnumerable<string> names)
        {
            DetectUrls = false; // it removes the links that are not addresses
            string pattern = @"https?://\S+|" + string.Join("|", names.Select(Regex.Escape));
            CHARFORMAT2 format = new CHARFORMAT2 { Size = Marshal.SizeOf(typeof(CHARFORMAT2)), Mask = CFM_LINK, Effects = CFM_LINK };
            foreach (Match match in Regex.Matches(Text, pattern))
            {
                Select(match.Index, match.Length);
                SendMessage(Handle, EM_SETCHARFORMAT, new IntPtr(SCF_SELECTION), ref format);
            }
            Select(0, 0);
        }

        protected override void WndProc(ref Message m)
        {
            HideCaret(this.Handle);
            base.WndProc(ref m);
        }
    }
}
