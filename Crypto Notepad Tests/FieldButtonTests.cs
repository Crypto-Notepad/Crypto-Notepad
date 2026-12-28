using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class FieldButtonTests
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        private const int EM_GETMARGINS = 0xD4;

        [STATestMethod]
        public void ButtonsAreInsideTheField()
        {
            using (Panel panel = new Panel { Size = new Size(400, 100) })
            using (PrivateTextBox box = new PrivateTextBox { Location = new Point(70, 20), Size = new Size(250, 23) })
            using (FieldButton first = new FieldButton())
            using (FieldButton second = new FieldButton())
            {
                panel.Controls.AddRange(new Control[] { box, first, second });
                box.AddButtons(first, second);
                int border = (box.Width - box.ClientSize.Width) / 2;

                Assert.AreEqual(box.Right - border, second.Right, "the last button is the rightmost");
                Assert.AreEqual(second.Left, first.Right);
                Assert.IsTrue(first.Left > box.Left + box.Width / 2);
                Assert.AreEqual(box.Top + border, first.Top);
                Assert.AreEqual(box.ClientSize.Height, first.Height);
                Assert.IsTrue(panel.Controls.GetChildIndex(first) < panel.Controls.GetChildIndex(box), "the buttons are over the field");

                box.Width = 300;
                Assert.AreEqual(box.Right - border, second.Right, "the buttons follow the field");
                box.Top = 40;
                Assert.AreEqual(box.Top + border, second.Top);
            }
        }

        [STATestMethod]
        public void TextDoesNotGoUnderTheButtons()
        {
            using (Panel panel = new Panel { Size = new Size(400, 100) })
            using (PrivateTextBox box = new PrivateTextBox { Location = new Point(70, 20), Size = new Size(250, 23) })
            using (FieldButton button = new FieldButton())
            {
                panel.Controls.AddRange(new Control[] { box, button });
                box.AddButtons(button);
                _ = box.Handle;
                Assert.IsTrue(((int)SendMessage(box.Handle, EM_GETMARGINS, IntPtr.Zero, IntPtr.Zero) >> 16) >= button.Width);

                // The margin is lost when the field is created again, for example by showing the password
                box.UseSystemPasswordChar = true;
                Assert.IsTrue(((int)SendMessage(box.Handle, EM_GETMARGINS, IntPtr.Zero, IntPtr.Zero) >> 16) >= button.Width);
            }
        }

        [STATestMethod]
        public void ButtonsHaveTheColorsOfTheField()
        {
            using (Panel panel = new Panel())
            using (PrivateTextBox box = new PrivateTextBox())
            using (FieldButton button = new FieldButton())
            {
                panel.Controls.AddRange(new Control[] { box, button });
                box.AddButtons(button);
                box.BackColor = Color.FromArgb(30, 30, 30);
                box.ForeColor = Color.White;
                Assert.AreEqual(box.BackColor, button.BackColor);
                Assert.AreEqual(box.ForeColor, button.ForeColor);
                Assert.AreNotEqual(button.BackColor, button.FlatAppearance.MouseOverBackColor);
            }
        }

        [STATestMethod]
        [DataRow(500)]
        [DataRow(800)]
        public void BannerKeepsTheLinkAndTheCloseButton(int width)
        {
            using (WebBanner banner = new WebBanner { Font = new Font("Segoe UI", 9F), Size = new Size(width, 26) })
            {
                Control message = banner.Controls["webBannerMessage"];
                Control link = banner.Controls["webBannerLink"];
                Control close = banner.Controls["webBannerClose"];
                banner.PerformLayout();

                Assert.IsTrue(message.Right <= link.Left, "the text is not under the link");
                Assert.IsTrue(link.Right <= close.Left);
                Assert.IsTrue(close.Right <= banner.ClientSize.Width);
                MethodInfo getStyle = typeof(Control).GetMethod("GetStyle", BindingFlags.NonPublic | BindingFlags.Instance);
                Assert.IsTrue(banner.Controls.Cast<Control>().All(control => !(bool)getStyle.Invoke(control, new object[] { ControlStyles.Selectable })), "it never takes the focus");
            }
        }
    }
}
