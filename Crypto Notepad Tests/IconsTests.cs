using Crypto_Notepad.Properties;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad.Tests
{
    [TestClass]
    public class IconsTests
    {
        private static List<Color> GetVisible(Image image, int minAlpha = 200)
        {
            Bitmap bitmap = (Bitmap)image;
            return (from x in Enumerable.Range(0, bitmap.Width) from y in Enumerable.Range(0, bitmap.Height) select bitmap.GetPixel(x, y)).Where(pixel => pixel.A > minAlpha).ToList();
        }

        [TestMethod]
        [DataRow(16)]
        [DataRow(28)]
        [DataRow(40)]
        public void EverySetHasEveryIcon(int size)
        {
            foreach (string set in Icons.Sets)
            {
                foreach (AppIcon icon in Enum.GetValues(typeof(AppIcon)))
                {
                    using (Image image = Icons.Get(set, icon, size, Color.White, Color.Black))
                    {
                        bool large = icon == AppIcon.LargeKey || icon == AppIcon.LargeKeys;
                        Assert.AreEqual(Icons.IsModern(set) ? size : large ? Icons.LargeSize : Icons.StandardSize, image.Width, set + " " + icon);
                        int visible = GetVisible(image, 60).Count;
                        Assert.IsTrue(visible > image.Width / 4 && visible < image.Width * image.Height, $"{set} {icon}: {visible} pixels");
                    }
                }
            }
        }

        [TestMethod]
        public void ModernIconsFollowTheTheme()
        {
            foreach (string set in Icons.Sets.Where(Icons.IsModern))
            {
                foreach (AppIcon icon in Enum.GetValues(typeof(AppIcon)))
                {
                    using (Image light = Icons.Get(set, icon, 48, Color.White, Color.Black))
                    using (Image dark = Icons.Get(set, icon, 48, Color.Black, Color.White))
                    {
                        Assert.IsTrue(GetVisible(light).Average(pixel => pixel.GetBrightness()) + 0.1 < GetVisible(dark).Average(pixel => pixel.GetBrightness()), set + " " + icon);
                    }
                }
            }
            using (Image image = Icons.Get("Fluent Line", AppIcon.Save, 48, Color.Navy, Color.Gold))
            {
                Assert.IsTrue(GetVisible(image).All(pixel => Math.Abs(pixel.GetHue() - Color.Gold.GetHue()) < 2));
            }
        }

        [TestMethod]
        [DataRow(Icons.Classic)]
        [DataRow(Icons.Old)]
        public void PasswordWindowsKeepOldPictures(string set)
        {
            Dictionary<AppIcon, Bitmap> pictures = new Dictionary<AppIcon, Bitmap>
            {
                [AppIcon.Eye] = Resources.eye,
                [AppIcon.EyeOff] = Resources.eye_half,
                [AppIcon.LargeKey] = Resources.key_solid,
                [AppIcon.LargeKeys] = Resources.gnupg_keys,
                [AppIcon.PasswordGenerator] = Resources.key_plus
            };
            foreach (KeyValuePair<AppIcon, Bitmap> picture in pictures)
            {
                CollectionAssert.AreEqual(GetVisible(picture.Value, -1), GetVisible(Icons.Get(set, picture.Key, 16, Color.Black, Color.White), -1), picture.Key.ToString());
            }
        }

        [TestMethod]
        [DataRow("", false, "Classic")]
        [DataRow("", true, "Old")]
        [DataRow("Tabler", true, "Tabler")]
        [DataRow("Unknown", false, "Classic")]
        public void OldIconsStaySelected(string iconSet, bool oldIcons, string expected)
        {
            Settings settings = new Settings { iconSet = iconSet, oldToolbarIcons = oldIcons };
            Icons.Upgrade(settings);
            Assert.AreEqual(expected, settings.iconSet);
        }

        [STATestMethod]
        public void LinksOfAboutWindowHaveAddresses()
        {
            using (AboutFrom form = new AboutFrom())
            {
                List<LinkLabel> labels = GetLinkLabels(form).ToList();
                Assert.AreEqual(6, labels.Count);
                Assert.IsTrue(labels.Any(label => label.Links.Cast<LinkLabel.Link>().Any(link => (string)link.LinkData == PublicVar.webAddress)), "a link to the web version");
                foreach (LinkLabel label in labels)
                {
                    Assert.IsTrue(label.Links.Count > 0, label.Name);
                    foreach (LinkLabel.Link link in label.Links)
                    {
                        string name = label.Text.Substring(link.Start, link.Length);
                        Assert.AreEqual(name.Trim(' ', ','), name);
                        Assert.IsTrue(Uri.TryCreate((string)link.LinkData, UriKind.Absolute, out Uri address) && address.Scheme == Uri.UriSchemeHttps, name);
                    }
                }
            }
        }

        [TestMethod]
        public void AppIconMatchesWebVersion()
        {
            ComponentResourceManager mainResources = new ComponentResourceManager(typeof(MainForm));
            ComponentResourceManager passwordResources = new ComponentResourceManager(typeof(EnterPasswordForm));
            Icon[] icons =
            {
                (Icon)mainResources.GetObject("$this.Icon"),
                (Icon)mainResources.GetObject("trayIcon.Icon"),
                (Icon)passwordResources.GetObject("$this.Icon")
            };
            foreach (Icon source in icons)
            {
                Assert.IsNotNull(source);
                using (source)
                {
                    foreach (int size in new[] { 16, 32, 48, 128 })
                    {
                        using (Icon sized = new Icon(source, size, size))
                        {
                            Assert.AreEqual(size, sized.Width);
                            Assert.AreEqual(size, sized.Height);
                        }
                    }
                    using (Icon large = new Icon(source, 256, 256))
                    using (Bitmap bitmap = large.ToBitmap())
                    {
                        int width = bitmap.Width;
                        Assert.IsTrue(width >= 128 && bitmap.Height == width, $"unexpected size {width}x{bitmap.Height}");
                        // Rounded corners are transparent, center of lock body is white, top-right inside sheet is blue (no folded corner)
                        Assert.AreEqual(0, bitmap.GetPixel(0, 0).A);
                        Color topRight = bitmap.GetPixel(width * 200 / 256, width * 48 / 256);
                        Color topLeft = bitmap.GetPixel(width * 55 / 256, width * 48 / 256);
                        Assert.IsTrue(topRight.A > 200 && topRight.B > topRight.R + 100, "top-right should be blue");
                        Assert.IsTrue(Math.Abs(topRight.R - topLeft.R) < 10 && Math.Abs(topRight.G - topLeft.G) < 10 && Math.Abs(topRight.B - topLeft.B) < 10, "top corners should match with no fold");
                        Color lockBody = bitmap.GetPixel(width * 100 / 256, width * 160 / 256);
                        Assert.IsTrue(lockBody.R > 245 && lockBody.G > 245 && lockBody.B > 245, "lock body should be white");
                    }
                }
            }
            using (Bitmap resource = Resources.notepad_lock)
            {
                Assert.AreEqual(512, resource.Width);
                Assert.AreEqual(512, resource.Height);
            }
        }

        private static IEnumerable<LinkLabel> GetLinkLabels(Control parent)
        {
            return parent.Controls.Cast<Control>().SelectMany(control => control is LinkLabel label ? new[] { label } : GetLinkLabels(control));
        }
    }
}
