using Crypto_Notepad.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class DefaultSettingsTests
    {
        [TestMethod]
        public void RestoreKeepsDataOfUser()
        {
            Settings settings = new Settings { theme = "", editorBackColor = Color.Navy };
            Theme.Upgrade(settings);
            string themes = settings.customThemes;
            Assert.AreNotEqual("", themes);
            settings.recentFiles = "C:\\a.cnp";
            settings.windowSize = new Size(700, 500);
            settings.toolbarVisible = !settings.toolbarVisible;
            settings.lockTimeout = "7";
            settings.PasswordIterations = "5";
            settings.editorTabWidth = "2";
            settings.editorFont = new Font("Arial", 20);
            settings.iconSet = "Tabler";
            settings.oldToolbarIcons = true;

            DefaultSettings.Restore(settings);

            Settings standard = new Settings();
            Assert.AreEqual("True", standard.Properties[nameof(Settings.toolbarVisible)].DefaultValue);
            Assert.IsTrue(settings.toolbarVisible);
            Assert.AreEqual(standard.Properties[nameof(Settings.lockTimeout)].DefaultValue, settings.lockTimeout);
            Assert.AreEqual(standard.Properties[nameof(Settings.PasswordIterations)].DefaultValue, settings.PasswordIterations);
            Assert.AreEqual(standard.Properties[nameof(Settings.editorTabWidth)].DefaultValue, settings.editorTabWidth);
            Assert.AreNotEqual("Arial", settings.editorFont.Name);
            Assert.AreEqual(Icons.Classic, settings.iconSet);
            Assert.AreEqual("Light", settings.theme);
            Assert.AreEqual(Color.White.ToArgb(), settings.editorBackColor.ToArgb());

            Assert.AreEqual(themes, settings.customThemes);
            Assert.AreEqual("C:\\a.cnp", settings.recentFiles);
            Assert.AreEqual(new Size(700, 500), settings.windowSize);
        }

        [TestMethod]
        public void RestoreKeepsClosedWebBanner()
        {
            Settings settings = new Settings();
            Assert.AreEqual("False", settings.Properties[nameof(Settings.webBannerClosed)].DefaultValue);
            settings.webBannerClosed = true;

            DefaultSettings.Restore(settings);

            Assert.IsTrue(settings.webBannerClosed);
        }
    }
}
