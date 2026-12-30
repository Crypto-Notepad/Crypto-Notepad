using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class ExRichTextBoxTests
    {
        [STATestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void LineCount(bool wordWrap)
        {
            string longLine = string.Concat(Enumerable.Repeat("long line ", 500));
            string[] texts =
            {
                "", "a", "\n", "a\n", "a\nb", "a\n\n\nb\n", "a\r\nb\r\n", "a\rb", "\t\n ", longLine, longLine + "\n" + longLine, "a\vb\u2028c\u2029d\u0085e\ng", "😀\n你好"
            };
            using (Form form = new Form { Width = 300, Height = 200, ShowInTaskbar = false })
            using (ExRichTextBox textBox = new ExRichTextBox { WordWrap = wordWrap, Dock = DockStyle.Fill })
            {
                form.Controls.Add(textBox);
                form.Show();
                foreach (string text in texts)
                {
                    textBox.Text = text;
                    Assert.AreEqual(Math.Max(textBox.Lines.Length, 1), textBox.GetLineCount(), text);
                }

                // Changes in random places
                Random random = new Random(1);
                for (int i = 0; i < 300; i++)
                {
                    textBox.Select(random.Next(textBox.TextLength + 1), random.Next(5));
                    textBox.SelectedText = texts[random.Next(9)];
                    Assert.AreEqual(Math.Max(textBox.Lines.Length, 1), textBox.GetLineCount(), "Step " + i);
                }
            }
        }

        // Lines ignores a page break, but the control shows the text after it on a new line
        [STATestMethod]
        public void LineCountWithPageBreak()
        {
            using (ExRichTextBox textBox = new ExRichTextBox { Text = "a\fb" })
            {
                Assert.AreEqual(2, textBox.GetLineCount());
            }
        }

        [STATestMethod]
        public void DeletedTextCanBeRestored()
        {
            using (ExRichTextBox textBox = new ExRichTextBox { Text = "a\nb" })
            {
                textBox.CreateControl();
                textBox.SelectAll();
                textBox.DeleteSelectedText();
                Assert.AreEqual("", textBox.Text);
                textBox.Undo();
                Assert.AreEqual("a\nb", textBox.Text);
            }
        }

        const RichTextBoxFinds none = RichTextBoxFinds.None, matchCase = RichTextBoxFinds.MatchCase, wholeWord = RichTextBoxFinds.WholeWord;

        private static ExRichTextBox CreateTextBox(string text)
        {
            ExRichTextBox textBox = new ExRichTextBox { Text = text };
            textBox.CreateControl();
            return textBox;
        }

        // Positions of the found matches, "w" if the search was continued from the other end
        private static string Find(ExRichTextBox textBox, string text, RichTextBoxFinds options, bool backward, int count)
        {
            string result = "";
            for (int i = 0; i < count; i++)
            {
                if (!textBox.FindText(text, options, backward, out bool wrapped))
                {
                    return result + "-";
                }
                Assert.AreEqual(text.Length, textBox.SelectionLength);
                result += (wrapped ? "w" : "") + textBox.SelectionStart + " ";
            }
            return result.TrimEnd();
        }

        [STATestMethod]
        [DataRow("abab ab", "ab", none, "0 2 5 w0", "w5 2 0 w5")]
        [DataRow("aaaa", "aa", none, "0 2 w0", "w2 0 w2")]
        [DataRow("Ab aB ab", "ab", none, "0 3 6 w0", "w6 3 0")]
        [DataRow("Ab aB ab", "ab", matchCase, "6 w6", "w6 w6")]
        [DataRow("abc ab xab ab", "ab", wholeWord, "4 11 w4", "w11 4 w11")]
        [DataRow("Привіт привіт", "привіт", none, "0 7 w0", "w7 0")]
        [DataRow("a\nb a\r\nb a", "b", none, "2 6 w2", "w6 2")]
        [DataRow("😀 ab 😀 ab", "ab", none, "3 9 w3", "w9 3")]
        [DataRow("abc", "x", none, "-", "-")]
        [DataRow("ab", "abc", none, "-", "-")]
        [DataRow("", "a", none, "-", "-")]
        [DataRow("abc", "", none, "-", "-")]
        [DataRow("end", "end", none, "0 w0", "w0 w0")]
        public void FindText(string text, string searchText, RichTextBoxFinds options, string next, string previous)
        {
            using (ExRichTextBox textBox = CreateTextBox(text))
            {
                Assert.AreEqual(next, Find(textBox, searchText, options, false, next.Split(' ').Length));
                textBox.Select(0, 0);
                Assert.AreEqual(previous, Find(textBox, searchText, options, true, previous.Split(' ').Length));
            }
        }

        [STATestMethod]
        public void FindTextFromCaret()
        {
            using (ExRichTextBox textBox = CreateTextBox("ab ab ab"))
            {
                textBox.Select(4, 0);
                Assert.AreEqual("6", Find(textBox, "ab", none, false, 1));
                textBox.Select(4, 0);
                Assert.AreEqual("0", Find(textBox, "ab", none, true, 1));
            }
        }

        [STATestMethod]
        [DataRow("abab ab", "ab", "X", none, "XX X", 3)]
        [DataRow("abab ab", "ab", "", none, " ", 3)]
        [DataRow("abab ab", "ab", "abab", none, "abababab abab", 3)]
        [DataRow("Ab ab", "ab", "x", matchCase, "Ab x", 1)]
        [DataRow("abc ab xab", "ab", "x", wholeWord, "abc x xab", 1)]
        [DataRow("a\nb\na\nb\n", "b", "дуже довгий текст", none, "a\nдуже довгий текст\na\nдуже довгий текст\n", 2)]
        [DataRow("😀b😀b", "b", "👍", none, "😀👍😀👍", 2)]
        [DataRow("abc", "x", "y", none, "abc", 0)]
        [DataRow("abc", "", "y", none, "abc", 0)]
        [DataRow("aaa", "a", "a", none, "aaa", 3)]
        public void ReplaceAll(string text, string searchText, string replacement, RichTextBoxFinds options, string expected, int count)
        {
            using (ExRichTextBox textBox = CreateTextBox(text))
            {
                textBox.Modified = false;
                Assert.AreEqual(count, textBox.ReplaceAll(searchText, replacement, options));
                Assert.AreEqual(expected, textBox.Text);
                Assert.AreEqual(count > 0, textBox.Modified);
                if (count > 0)
                {
                    textBox.Undo();
                    Assert.AreEqual(text, textBox.Text, "One Undo must restore everything.");
                    textBox.Redo();
                    Assert.AreEqual(expected, textBox.Text);
                }
            }
        }

        [STATestMethod]
        public void ReplaceMatch()
        {
            using (ExRichTextBox textBox = CreateTextBox("ab xx ab"))
            {
                Assert.IsFalse(textBox.ReplaceMatch("ab", "c", none), "Nothing is selected.");
                textBox.Select(3, 2);
                Assert.IsFalse(textBox.ReplaceMatch("ab", "c", none), "Another text is selected.");
                textBox.Select(0, 2);
                Assert.IsFalse(textBox.ReplaceMatch("AB", "c", matchCase));
                Assert.IsTrue(textBox.ReplaceMatch("AB", "abab", none));
                Assert.AreEqual("abab xx ab", textBox.Text);
                Assert.AreEqual("8", Find(textBox, "ab", none, false, 1), "The inserted text must be skipped.");
                textBox.Undo();
                Assert.AreEqual("ab xx ab", textBox.Text);
            }
        }

        [STATestMethod]
        public void ReadOnlyTextIsNotReplaced()
        {
            using (ExRichTextBox textBox = CreateTextBox("ab"))
            {
                textBox.ReadOnly = true;
                textBox.SelectAll();
                Assert.IsFalse(textBox.ReplaceMatch("ab", "c", none));
                Assert.AreEqual(0, textBox.ReplaceAll("ab", "c", none));
                Assert.AreEqual("ab", textBox.Text);
            }
        }

        [STATestMethod]
        [Timeout(20000)]
        public void ReplaceAllInBigText()
        {
            using (ExRichTextBox textBox = CreateTextBox(string.Concat(Enumerable.Repeat("some text ab\n", 50000))))
            {
                Assert.AreEqual(50000, textBox.ReplaceAll("ab", "c", none));
                Assert.AreEqual(string.Concat(Enumerable.Repeat("some text c\n", 50000)), textBox.Text);
            }
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [STATestMethod]
        public void CtrlMouseWheelZoomsAndPlainWheelScrolls()
        {
            const int WM_VSCROLL = 0x0115;
            const int WM_MOUSEWHEEL = 0x020A;
            const int EM_GETFIRSTVISIBLELINE = 0x00CE;
            const int MK_CONTROL = 0x0008;

            string text = string.Join("\n", Enumerable.Range(1, 100).Select(i => "Line " + i));
            using (Form form = new Form { Width = 300, Height = 200, ShowInTaskbar = false })
            using (ExRichTextBox textBox = new ExRichTextBox { Dock = DockStyle.Fill, Text = text })
            {
                form.Controls.Add(textBox);
                form.Show();

                for (int i = 0; i < 3; i++)
                {
                    SendMessage(textBox.Handle, WM_VSCROLL, (IntPtr)3, IntPtr.Zero); // SB_PAGEDOWN
                }
                int lineBeforeCtrlWheel = (int)SendMessage(textBox.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero);
                float zoomBefore = textBox.ZoomFactor;

                // Ctrl + Wheel Up should zoom, not scroll
                IntPtr ctrlWheelUp = (IntPtr)((120 << 16) | MK_CONTROL);
                SendMessage(textBox.Handle, WM_MOUSEWHEEL, ctrlWheelUp, IntPtr.Zero);
                SendMessage(textBox.Handle, WM_MOUSEWHEEL, ctrlWheelUp, IntPtr.Zero);

                Assert.IsTrue(textBox.ZoomFactor > zoomBefore, "Ctrl+MouseWheel should zoom in.");

                // Plain Wheel Up should scroll without changing zoom
                float zoomed = textBox.ZoomFactor;
                int lineBeforePlainWheel = (int)SendMessage(textBox.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero);
                IntPtr plainWheelUp = (IntPtr)(120 << 16);
                SendMessage(textBox.Handle, WM_MOUSEWHEEL, plainWheelUp, IntPtr.Zero);

                int lineAfterPlainWheel = (int)SendMessage(textBox.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero);
                Assert.AreEqual(zoomed, textBox.ZoomFactor, "Plain MouseWheel should not change zoom.");
                Assert.IsTrue(lineAfterPlainWheel < lineBeforePlainWheel, "Plain MouseWheel should scroll up.");
            }
        }

        [STATestMethod]
        public void CaretPositionAndGoToLine()
        {
            using (ExRichTextBox textBox = CreateTextBox("first\nsecond\nthird"))
            {
                textBox.Select(0, 0);
                Assert.AreEqual((1, 1), textBox.GetCaretPosition());
                Assert.IsTrue(textBox.GoToLine(3));
                Assert.AreEqual((3, 1), textBox.GetCaretPosition());
                textBox.Select(textBox.SelectionStart + 2, 0);
                Assert.AreEqual((3, 3), textBox.GetCaretPosition());
                Assert.IsFalse(textBox.GoToLine(0));
                Assert.IsFalse(textBox.GoToLine(4));
            }
        }

        // The same lines as in the status bar, not the rows on the screen
        [STATestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void LinesDoNotDependOnWordWrap(bool wordWrap)
        {
            string longLine = string.Concat(Enumerable.Repeat("long line ", 500));
            string text = longLine + "\n\n" + longLine + "\nlast\n";
            using (Form form = new Form { Width = 300, Height = 200, ShowInTaskbar = false })
            using (ExRichTextBox textBox = new ExRichTextBox { WordWrap = wordWrap, Dock = DockStyle.Fill })
            {
                form.Controls.Add(textBox);
                form.Show();
                textBox.Text = text;
                Assert.AreEqual(5, textBox.GetLineCount());
                int start = 0;
                for (int line = 1; line <= 5; line++)
                {
                    Assert.IsTrue(textBox.GoToLine(line));
                    Assert.AreEqual(start, textBox.SelectionStart, "Line " + line);
                    Assert.AreEqual((line, 1), textBox.GetCaretPosition());
                    start = text.IndexOf('\n', start) + 1;
                }
                Assert.IsFalse(textBox.GoToLine(6));
                textBox.Select(4000, 0);
                Assert.AreEqual((1, 4001), textBox.GetCaretPosition());
            }
        }

        [STATestMethod]
        public void SearchInBigTextIsNotDelayed()
        {
            using (ExRichTextBox textBox = CreateTextBox(new string('a', 2000000)))
            {
                foreach (bool useRegex in new[] { false, true })
                {
                    System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    textBox.GetMatchStats("a", none, useRegex);
                    Assert.IsTrue(stopwatch.ElapsedMilliseconds < 1500, "Regex: " + useRegex + ", ms: " + stopwatch.ElapsedMilliseconds);
                }
            }
        }

        [STATestMethod]
        public void RegexFindReplaceAndMatchStats()
        {
            using (ExRichTextBox textBox = CreateTextBox("item-12 item-34 ITEM-56"))
            {
                Assert.IsTrue(textBox.FindRegex(@"item-(\d+)", false, false, out bool wrapped));
                Assert.IsFalse(wrapped);
                Assert.AreEqual("item-12", textBox.SelectedText);
                Assert.AreEqual((1, 3), textBox.GetMatchStats(@"item-(\d+)", none, true));

                Assert.IsTrue(textBox.FindRegex(@"item-(\d+)", false, false, out wrapped));
                Assert.AreEqual("item-34", textBox.SelectedText);
                Assert.AreEqual((2, 3), textBox.GetMatchStats(@"item-(\d+)", none, true));

                Assert.IsTrue(textBox.ReplaceRegexMatch(@"item-(\d+)", "#$1", false));
                Assert.AreEqual("item-12 #34 ITEM-56", textBox.Text);

                Assert.AreEqual(2, textBox.ReplaceAllRegex(@"item-(\d+)", "[$1]", false));
                Assert.AreEqual("[12] #34 [56]", textBox.Text);
                textBox.Undo();
                Assert.AreEqual("item-12 #34 ITEM-56", textBox.Text);
            }
        }
    }
}
