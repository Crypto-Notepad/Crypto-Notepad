using Crypto_Notepad.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;
using System.Linq;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class ThemeTests
    {
        private static string[] GetNames(Settings settings)
        {
            return Theme.GetAll(settings).Select(theme => theme.Name).ToArray();
        }

        private static Settings GetSettings()
        {
            Settings settings = new Settings();
            Theme.Upgrade(settings);
            return settings;
        }

        [TestMethod]
        public void DefaultThemeIsLight()
        {
            Settings settings = GetSettings();
            Assert.AreEqual("Light", settings.theme);
            CollectionAssert.AreEqual(new[] { "Light", "Dark" }, GetNames(settings));
        }

        [TestMethod]
        public void SelectedThemeSetsColors()
        {
            Settings settings = GetSettings();
            Theme.Select(settings, "Dark");
            Assert.AreEqual("Dark", Theme.GetCurrent(settings).Name);
            Assert.IsTrue(Theme.IsDark(settings.editorBackColor) && Theme.IsDark(settings.toolbarBackColor) && Theme.IsDark(settings.windowBackColor));
            Assert.IsFalse(Theme.IsDark(settings.editorForeColor) || Theme.IsDark(settings.menuForeColor) || Theme.IsDark(settings.windowForeColor));
            Theme.Select(settings, "Light");
            Assert.AreEqual(Color.White.ToArgb(), settings.editorBackColor.ToArgb());
            Assert.AreEqual("", settings.customThemes);
        }

        [TestMethod]
        [DataRow("LightYellow", false)]
        [DataRow("Navy", true)]
        public void ColorsOfPreviousVersionBecomeTheme(string editorColor, bool darkWindows)
        {
            Settings settings = new Settings { editorBackColor = Color.FromName(editorColor), toolbarBackColor = Color.FromArgb(1, 2, 3) };
            Theme.Upgrade(settings);
            Assert.AreEqual("My theme", settings.theme);
            Assert.AreEqual(Color.FromName(editorColor).ToArgb(), settings.editorBackColor.ToArgb());
            Assert.AreEqual(Color.FromArgb(1, 2, 3), settings.toolbarBackColor);
            Assert.IsFalse(Theme.IsDark(settings.menuForeColor));
            Assert.AreEqual(darkWindows, Theme.IsDark(settings.windowBackColor));
            string themes = settings.customThemes;
            Theme.Upgrade(settings);
            Assert.AreEqual(themes, settings.customThemes);
        }

        [TestMethod]
        public void StandardThemesAreNotChanged()
        {
            Settings settings = GetSettings();
            Theme.Select(settings, "Dark");
            Theme.SetColor(settings, ThemeColor.EditorBack, settings.editorBackColor);
            Assert.AreEqual("Dark", settings.theme);
            Theme.SetColor(settings, ThemeColor.EditorBack, Color.Navy);
            Assert.AreEqual("My theme", settings.theme);
            Assert.AreEqual(Color.Navy.ToArgb(), settings.editorBackColor.ToArgb());
            Assert.AreEqual(Theme.Dark[ThemeColor.WindowBack], settings.windowBackColor);
            Theme.SetColor(settings, ThemeColor.EditorFore, Color.White);
            CollectionAssert.AreEqual(new[] { "Light", "Dark", "My theme" }, GetNames(settings));
            Theme.Select(settings, "Dark");
            Assert.AreEqual(Theme.Dark[ThemeColor.EditorBack], settings.editorBackColor);
            Theme.Select(settings, "My theme");
            Assert.AreEqual(Color.Navy.ToArgb(), settings.editorBackColor.ToArgb());
            Assert.AreEqual(Color.White.ToArgb(), settings.editorForeColor.ToArgb());
        }

        [TestMethod]
        public void ThreeThemesOfUser()
        {
            Settings settings = GetSettings();
            Theme.Add(settings, Theme.GetFreeName(settings));
            Theme.Add(settings, "Ніч / day: 100%, x");
            Assert.IsTrue(Theme.CanAdd(settings));
            Theme.Add(settings, Theme.GetFreeName(settings));
            Assert.IsFalse(Theme.CanAdd(settings));
            CollectionAssert.AreEqual(new[] { "Light", "Dark", "My theme", "Ніч / day: 100%, x", "My theme 2" }, GetNames(settings));
            Theme.Select(settings, "Ніч / day: 100%, x");
            Theme.Rename(settings, "Night");
            Assert.AreEqual("Night", Theme.GetCurrent(settings).Name);
            Theme.SetColor(settings, ThemeColor.EditorBack, Color.Black);
            Theme.Delete(settings);
            Assert.AreEqual("Dark", settings.theme);
            CollectionAssert.AreEqual(new[] { "Light", "Dark", "My theme", "My theme 2" }, GetNames(settings));
        }

        [TestMethod]
        public void NamesAreUnique()
        {
            Settings settings = GetSettings();
            Theme.Add(settings, "Night");
            Assert.IsNotNull(Theme.GetNameError(settings, " "));
            Assert.IsNotNull(Theme.GetNameError(settings, "dark"));
            Assert.IsNotNull(Theme.GetNameError(settings, "night"));
            Assert.IsNull(Theme.GetNameError(settings, "night", "Night"));
            Assert.IsNull(Theme.GetNameError(settings, "Day"));
        }

        [TestMethod]
        [DataRow("abc")]
        [DataRow("x:FFFFFF")]
        [DataRow(":FFFFFF,000000,FFFFFF,F0F0F0,FFFFFF,000000,F0F0F0,000000,F0F0F0,000000,F0F0F0,000000")]
        [DataRow("x:FFFFFF,000000,FFFFFF,F0F0F0,FFFFFF,000000,F0F0F0,000000,F0F0F0,000000,F0F0F0,00000Z")]
        [DataRow("Dark:FFFFFF,000000,FFFFFF,F0F0F0,FFFFFF,000000,F0F0F0,000000,F0F0F0,000000,F0F0F0,000000")]
        public void DamagedThemesAreIgnored(string themes)
        {
            Settings settings = new Settings { customThemes = themes, theme = "x" };
            Theme.Upgrade(settings);
            CollectionAssert.AreEqual(new[] { "Light", "Dark" }, GetNames(settings));
            Assert.AreEqual("Light", settings.theme);
        }
    }
}
