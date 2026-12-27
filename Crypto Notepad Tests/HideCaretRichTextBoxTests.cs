using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class HideCaretRichTextBoxTests
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        [STATestMethod]
        public void AddressesAndNamesAreLinks()
        {
            using (Form form = new Form { Width = 500, Height = 200, ShowInTaskbar = false })
            using (HideCaretRichTextBox textBox = new HideCaretRichTextBox { ReadOnly = true, Dock = DockStyle.Fill })
            {
                form.Controls.Add(textBox);
                form.Show();
                textBox.Text = "Site: https://example.com/\nArticle: Some name (archive)";
                textBox.SetLinks(new[] { "Some name", "Not in the text" });
                List<string> clicked = new List<string>();
                textBox.LinkClicked += (sender, e) => clicked.Add(e.LinkText);
                foreach (string text in new[] { "example", "name", "Article", "archive" })
                {
                    Point point = textBox.GetPositionFromCharIndex(textBox.Text.IndexOf(text) + 2);
                    IntPtr position = new IntPtr((point.Y + 4) << 16 | point.X + 2);
                    SendMessage(textBox.Handle, 0x201, new IntPtr(1), position); // WM_LBUTTONDOWN
                    SendMessage(textBox.Handle, 0x202, IntPtr.Zero, position); // WM_LBUTTONUP
                }
                Assert.AreEqual("https://example.com/, Some name", string.Join(", ", clicked));
            }
        }
    }
}
