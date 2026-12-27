using Crypto_Notepad.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class ColorTests
    {
        [TestMethod]
        public void HsvIsExact()
        {
            for (int r = 0; r < 256; r += 15)
            {
                for (int g = 0; g < 256; g += 5)
                {
                    for (int b = 0; b < 256; b += 3)
                    {
                        Color color = Color.FromArgb(r, g, b);
                        Assert.AreEqual(color, HsvColor.FromColor(color).ToColor());
                    }
                }
            }
        }

        [TestMethod]
        public void HueIsKeptForGrayAndBlack()
        {
            HsvColor blue = new HsvColor(240, 0.5, 0.5);
            Assert.AreEqual(240, HsvColor.FromColor(Color.Gray, blue).Hue);
            Assert.AreEqual(0, HsvColor.FromColor(Color.Gray, blue).Saturation);
            Assert.AreEqual(0.5, HsvColor.FromColor(Color.Black, blue).Saturation);
        }

        [TestMethod]
        [DataRow("HEX", "#203040")]
        [DataRow("RGB", "32, 48, 64")]
        [DataRow("HSL", "210, 33%, 19%")]
        [DataRow("HSV", "210, 50%, 25%")]
        public void ColorAsText(string format, string expected)
        {
            Assert.AreEqual(expected, ColorCode.ToString(Color.FromArgb(32, 48, 64), format));
        }

        [TestMethod]
        [DataRow("HEX", "#1E1E1E", 0x1E1E1E, "HEX")]
        [DataRow("HEX", " ff7b00 ", 0xFF7B00, "HEX")]
        [DataRow("HSL", "#F80", 0xFF8800, "HEX")]
        [DataRow("RGB", "255,0;128", 0xFF0080, "RGB")]
        [DataRow("HEX", "rgb(32, 48, 64)", 0x203040, "RGB")]
        [DataRow("HEX", "32, 48, 64", 0x203040, "RGB")]
        [DataRow("RGB", "HSL(120, 100%, 25%)", 0x008000, "HSL")]
        [DataRow("HSL", "210.5\u00B0 0% 50%", 0x808080, "HSL")]
        [DataRow("HSV", "360, 100, 100", 0xFF0000, "HSV")]
        [DataRow("HEX", "hsb(240, 100%, 100%)", 0x0000FF, "HSV")]
        [DataRow("HSL", "0, 0%, 0%", 0x000000, "HSL")]
        [DataRow("HEX", "FFF", null, "HEX")]
        [DataRow("HEX", "#12345G", null, "HEX")]
        [DataRow("RGB", "123456", null, "RGB")]
        [DataRow("RGB", "256, 0, 0", null, "RGB")]
        [DataRow("RGB", "1, 2", null, "RGB")]
        [DataRow("HSL", "361, 0%, 0%", null, "HSL")]
        [DataRow("HSV", "0, 101%, 0%", null, "HSV")]
        [DataRow("HEX", "", null, "HEX")]
        public void ColorFromText(string format, string text, int? expected, string expectedFormat)
        {
            Assert.AreEqual(expected, ColorCode.Parse(text, ref format)?.ToArgb() & 0xFFFFFF);
            Assert.AreEqual(expectedFormat, format);
        }

        [TestMethod]
        public void TextOfColorIsAlmostExact()
        {
            foreach (string format in ColorCode.Formats)
            {
                for (int i = 0; i < 0xFFFFFF; i += 4999)
                {
                    Color color = Color.FromArgb(255, Color.FromArgb(i));
                    string found = format;
                    Color parsed = ColorCode.Parse(ColorCode.ToString(color, format), ref found).Value;
                    Assert.AreEqual(format, found);
                    int difference = Math.Max(Math.Abs(color.R - parsed.R), Math.Max(Math.Abs(color.G - parsed.G), Math.Abs(color.B - parsed.B)));
                    Assert.IsTrue(difference <= (format == "HEX" || format == "RGB" ? 0 : 5), $"{format} {color} {parsed}");
                }
            }
        }

        [TestMethod]
        public void SavedColorsHaveOldFormat()
        {
            string empty = string.Join(";", Enumerable.Repeat("16777215", 16));
            Assert.AreEqual(empty, new Settings().Properties[nameof(Settings.customColor)].DefaultValue);
            Assert.AreEqual(0, SavedColors.Parse(empty).Count);
            Assert.AreEqual(empty, SavedColors.ToString(new Color[0]));
            Assert.AreEqual(0, SavedColors.Parse("").Count);

            // Red is the lowest byte
            List<Color> colors = SavedColors.Parse("255;16777215;damaged;16711680");
            CollectionAssert.AreEqual(new[] { Color.Red.ToArgb(), Color.Blue.ToArgb() }, colors.Select(color => color.ToArgb()).ToArray());
            StringAssert.StartsWith(SavedColors.ToString(colors), "255;16711680;16777215;");
            Assert.AreEqual(16, SavedColors.ToString(colors).Split(';').Length);
        }

        [TestMethod]
        public void OldestSavedColorIsReplaced()
        {
            List<Color> colors = new List<Color>();
            for (int i = 0; i < 17; i++)
            {
                SavedColors.Add(colors, Color.FromArgb(i, 0, 0));
                SavedColors.Add(colors, Color.FromArgb(i, 0, 0));
            }
            SavedColors.Add(colors, Color.White);
            CollectionAssert.AreEqual(Enumerable.Range(1, 16).ToArray(), colors.Select(color => (int)color.R).ToArray());
        }

        [TestMethod]
        public void SelectedColorCanBeCanceled()
        {
            Settings settings = new Settings();
            Theme.Upgrade(settings);
            Theme.Select(settings, "Dark");
            Color color = settings.editorBackColor;
            Action undo = Theme.GetUndo(settings);
            Theme.SetColor(settings, ThemeColor.EditorBack, Color.Navy);
            Assert.AreEqual("My theme", settings.theme);
            undo();
            Assert.AreEqual("Dark", settings.theme);
            Assert.AreEqual("", settings.customThemes);
            Assert.AreEqual(color.ToArgb(), settings.editorBackColor.ToArgb());
        }

        [TestMethod]
        public void ColorOfTextDoesNotFillUndo()
        {
            using (Form form = new Form())
            using (ExRichTextBox textBox = new ExRichTextBox())
            {
                form.Controls.Add(textBox);
                _ = form.Handle;
                _ = textBox.Handle;
                textBox.Text = "a";
                textBox.Select(1, 0);
                textBox.SelectedText = "b";
                for (int i = 0; i < 5; i++)
                {
                    textBox.ForeColor = Color.FromArgb(i * 10, 0, 100);
                }
                Assert.AreEqual("ab", textBox.Text);
                textBox.Undo();
                Assert.AreEqual("a", textBox.Text);
            }
        }
    }
}
