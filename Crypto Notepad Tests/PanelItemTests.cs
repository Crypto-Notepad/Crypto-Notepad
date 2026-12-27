using Crypto_Notepad.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class PanelItemTests
    {
        [TestMethod]
        [DataRow("B,-A,C", "B,-A,C")]
        [DataRow("", "-A,-B,-C")]
        [DataRow("C,Unknown, -B ,C", "C,-B,-A")]
        public void Parse(string saved, string expected)
        {
            Assert.AreEqual(expected, PanelItem.ToString(PanelItem.Parse(saved, "A,B,-C")));
        }

        [TestMethod]
        public void StandardItemsAreValid()
        {
            Settings settings = new Settings();
            Assert.IsTrue(PanelItem.Parse(settings.toolbarItems, settings.toolbarItems).All(item => Enum.IsDefined(typeof(AppIcon), item.Name)));
            Assert.AreEqual("New,Open,Save,FileLocation,DeleteFile,Cut,Copy,Paste,Decrypt,Key,Lock,AlwaysOnTop,Settings",
                string.Join(",", PanelItem.Parse(settings.toolbarItems, settings.toolbarItems).Where(item => item.IsVisible).Select(item => item.Name)), "the same as in the previous versions");
            CollectionAssert.AreEquivalent(MainForm.StatusPanelParts.Keys, PanelItem.Parse(settings.statusPanelItems, settings.statusPanelItems).Select(item => item.Name).ToArray());
            foreach ((string text, string setting) in MainForm.StatusPanelParts.Values)
            {
                Assert.IsInstanceOfType(settings[setting], typeof(bool), text);
            }
        }

        [TestMethod]
        public void ToolbarAddsRows()
        {
            using (Form form = new Form { ClientSize = new Size(400, 300) })
            using (ToolbarPanel panel = new ToolbarPanel { Dock = DockStyle.Top })
            {
                panel.CloseButton = new Label();
                panel.Controls.Add(panel.CloseButton);
                form.Controls.Add(panel);
                _ = form.Handle;
                panel.SetButtons(Enumerable.Range(0, 10).Select(i => new ScaledPictureBox()));
                int row = panel.Height;
                panel.SetButtons(Enumerable.Range(0, 20).Select(i => new ScaledPictureBox()));
                Assert.AreEqual(2 * row, panel.Height);
                Assert.IsTrue(panel.Buttons.All(button => button.Right <= panel.CloseButton.Left && button.Bottom <= panel.Height));
                Assert.AreEqual(20, panel.Buttons.Select(button => button.Location).Distinct().Count());
                form.ClientSize = new Size(800, 300);
                Assert.AreEqual(row, panel.Height);
                panel.SetButtons(new ScaledPictureBox[0]);
                Assert.AreEqual(row, panel.Height);
            }
        }
    }
}
