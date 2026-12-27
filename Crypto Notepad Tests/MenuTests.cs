using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class MenuTests
    {
        [STATestMethod]
        public void AccessKeysAreUnique()
        {
            using (MainForm form = new MainForm())
            {
                form.debugMainMenu.DropDownItems.Clear();
                CheckAccessKeys(form.mainMenu.Items.Cast<ToolStripItem>().Where(item => item != form.debugMainMenu), "main menu");
                foreach (ToolStripMenuItem menu in form.mainMenu.Items)
                {
                    CheckAccessKeys(menu.DropDownItems.Cast<ToolStripItem>(), menu.Name);
                }
                CheckAccessKeys(form.contextMenu.Items.Cast<ToolStripItem>(), "context menu");
            }
        }

        private static void CheckAccessKeys(IEnumerable<ToolStripItem> items, string menu)
        {
            HashSet<char> keys = new HashSet<char>();
            foreach (ToolStripItem item in items.Where(item => !(item is ToolStripSeparator)))
            {
                string text = item.Text.Replace("&&", "");
                int index = text.IndexOf('&');
                Assert.IsTrue(index >= 0, $"No access key: {menu}, {item.Text}");
                Assert.IsTrue(keys.Add(char.ToUpperInvariant(text[index + 1])), $"The access key is used twice: {menu}, {item.Text}");
                Assert.IsTrue(text.All(c => c < 128), $"Not English letters: {menu}, {item.Text}");
            }
        }
    }
}
