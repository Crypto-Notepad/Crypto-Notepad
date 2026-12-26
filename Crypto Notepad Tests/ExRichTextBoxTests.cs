using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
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
    }
}
