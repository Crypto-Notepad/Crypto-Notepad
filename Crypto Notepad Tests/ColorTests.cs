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
        [DataRow("#1E1E1E", 0x1E1E1E)]
        [DataRow(" ff7b00 ", 0xFF7B00)]
        [DataRow("#FFF", null)]
        [DataRow("#12345G", null)]
        [DataRow("-12345", null)]
        [DataRow("", null)]
        public void ParseHex(string text, int? expected)
        {
            Assert.AreEqual(expected, ColorForm.ParseHex(text)?.ToArgb() & 0xFFFFFF);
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
