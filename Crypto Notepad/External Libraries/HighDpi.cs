using System;
using System.Collections.Specialized;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    internal static class HighDpi
    {
        public const int StandardDpi = 96; // 100%

        /// <summary>
        /// Windows Forms scales windows after moving them to another display only if this is turned on in the .config file.
        /// The app is a single .exe file without it, so the option is set here. It must be called before creating any window
        /// </summary>
        public static void Enable()
        {
            try
            {
                Type options = typeof(Form).Assembly.GetType("System.Windows.Forms.ConfigurationOptions");
                FieldInfo section = options?.GetField("applicationConfigOptions", BindingFlags.NonPublic | BindingFlags.Static);
                section?.SetValue(null, new NameValueCollection { { "DpiAwareness", "PerMonitorV2" } });
            }
            catch (Exception)
            {
                // The app is still scaled when it starts
            }
        }

        /// <summary>
        /// Scaling of the main display when the app was started. Font sizes in points depend on it
        /// </summary>
        public static int SystemDpi { get; } = GetSystemDpi();

        private static int GetSystemDpi()
        {
            using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
            {
                return (int)Math.Round(graphics.DpiX);
            }
        }

        public static Font ScaleFont(Font font, float factor)
        {
            return new Font(font.FontFamily, font.Size * factor, font.Style, font.Unit, font.GdiCharSet, font.GdiVerticalFont);
        }

        public static int Scale(int value, int fromDpi, int toDpi)
        {
            return (int)Math.Round((double)value * toDpi / fromDpi);
        }

        public static Size Scale(Size size, int fromDpi, int toDpi)
        {
            return new Size(Scale(size.Width, fromDpi, toDpi), Scale(size.Height, fromDpi, toDpi));
        }

        public static void DrawImage(Graphics graphics, Image image, Rectangle destination)
        {
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using (ImageAttributes attributes = new ImageAttributes())
            {
                attributes.SetWrapMode(WrapMode.TileFlipXY); // no transparent edges
                graphics.DrawImage(image, destination, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
        }
    }
}
