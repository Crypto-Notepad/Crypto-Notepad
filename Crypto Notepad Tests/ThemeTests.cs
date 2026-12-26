using Crypto_Notepad.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Drawing;
using System.Linq;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class ThemeTests
    {
        private static void Select(Settings settings, string name)
        {
            Theme.GetAll(settings).Single(theme => theme.Name == name).Select(settings);
        }

        private static string[] GetNames(Settings settings)
        {
            return Theme.GetAll(settings).Select(theme => theme.Name).ToArray();
        }

        [TestMethod]
        public void DefaultColorsAreLightTheme()
        {
            Settings settings = new Settings();
            Assert.AreEqual("Light", Theme.GetCurrent(settings).Name);
            CollectionAssert.AreEqual(new[] { "Light", "Dark" }, GetNames(settings));
        }

        [TestMethod]
        public void SelectedThemeIsCurrent()
        {
            Settings settings = new Settings();
            Select(settings, "Dark");
            Assert.AreEqual("Dark", Theme.GetCurrent(settings).Name);
            Assert.IsTrue(Theme.IsDark(settings.editorBackColor) && Theme.IsDark(settings.toolbarBackColor));
            Assert.IsFalse(Theme.IsDark(settings.editorForeColor));
            Select(settings, "Light");
            Assert.AreEqual("Light", Theme.GetCurrent(settings).Name);
            Assert.AreEqual("", settings.customThemeColors);
        }

        [TestMethod]
        public void ColorsOfUserAreNotLost()
        {
            Settings settings = new Settings { editorBackColor = Color.LightYellow, statusPanelFontColor = Color.FromArgb(1, 2, 3) };
            Assert.AreEqual("Custom", Theme.GetCurrent(settings).Name);
            Select(settings, "Dark");
            Select(settings, "Light");
            CollectionAssert.AreEqual(new[] { "Light", "Dark", "Custom" }, GetNames(settings));
            Select(settings, "Custom");
            Assert.AreEqual(Color.LightYellow.ToArgb(), settings.editorBackColor.ToArgb());
            Assert.AreEqual(Color.FromArgb(1, 2, 3), settings.statusPanelFontColor);
            Assert.AreEqual(Color.Black.ToArgb(), settings.editorForeColor.ToArgb());
        }

        [TestMethod]
        [DataRow("abc")]
        [DataRow("-1;-1;-1")]
        [DataRow("-1;-1;-1;-1;-1;-1;x")]
        public void DamagedCustomColorsAreIgnored(string colors)
        {
            Settings settings = new Settings { customThemeColors = colors };
            CollectionAssert.AreEqual(new[] { "Light", "Dark" }, GetNames(settings));
        }
    }
}
