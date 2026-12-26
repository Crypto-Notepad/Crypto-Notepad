using Crypto_Notepad.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A set of colors of the main window. The colors are saved as separate settings, because each of them can be changed
    /// </summary>
    sealed class Theme
    {
        public const string CustomName = "Custom";
        private static readonly Color lightPanel = Color.FromArgb(240, 240, 240);
        private static readonly Color darkPanel = Color.FromArgb(45, 45, 45);
        private static readonly Color darkFont = Color.FromArgb(220, 220, 220);

        // Editor: background and font, search panel: background and font, status panel: background and font, toolbar: background
        private static readonly Theme light = new Theme("Light", Color.White, Color.Black, lightPanel, Color.Black, lightPanel, Color.Black, lightPanel);
        private static readonly Theme dark = new Theme("Dark", Color.FromArgb(30, 30, 30), darkFont, darkPanel, darkFont, darkPanel, darkFont, darkPanel);

        private readonly Color[] colors;

        public string Name { get; }

        private Theme(string name, params Color[] colors)
        {
            Name = name;
            this.colors = colors;
        }

        public static Theme GetCurrent(Settings settings)
        {
            Theme current = new Theme(CustomName, settings.editorBackColor, settings.editorForeColor, settings.searchPanelBackColor, settings.searchPanelForeColor,
                settings.statusPanelBackColor, settings.statusPanelFontColor, settings.toolbarBackColor);
            return new[] { light, dark }.FirstOrDefault(theme => theme.GetCodes().SequenceEqual(current.GetCodes())) ?? current;
        }

        /// <summary>
        /// The colors selected by the user are in the list too, if there are any
        /// </summary>
        public static List<Theme> GetAll(Settings settings)
        {
            List<Theme> themes = new List<Theme> { light, dark };
            Theme current = GetCurrent(settings);
            Theme custom = current.Name == CustomName ? current : Parse(settings.customThemeColors);
            if (custom != null)
            {
                themes.Add(custom);
            }
            return themes;
        }

        public void Select(Settings settings)
        {
            Theme current = GetCurrent(settings);
            if (current.Name == CustomName)
            {
                settings.customThemeColors = string.Join(";", current.GetCodes());
            }
            settings.editorBackColor = colors[0];
            settings.editorForeColor = colors[1];
            settings.searchPanelBackColor = colors[2];
            settings.searchPanelForeColor = colors[3];
            settings.statusPanelBackColor = colors[4];
            settings.statusPanelFontColor = colors[5];
            settings.toolbarBackColor = colors[6];
        }

        public static bool IsDark(Color color)
        {
            return color.GetBrightness() < 0.5;
        }

        private static Theme Parse(string codes)
        {
            int[] numbers = codes.Split(';').Select(code => int.TryParse(code, out int number) ? number : 0).ToArray();
            return numbers.Length == light.colors.Length && !numbers.Contains(0) ? new Theme(CustomName, numbers.Select(Color.FromArgb).ToArray()) : null;
        }

        private IEnumerable<int> GetCodes()
        {
            return colors.Select(color => color.ToArgb());
        }

        #region System colors
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string application, string classes);

        /// <summary>
        /// Needs Windows 10 version 1809, does nothing in older versions
        /// </summary>
        public static void SetTitleBar(Form form, bool isDark)
        {
            const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
            const int oldNumber = 19; // before Windows 10 version 2004
            int value = isDark ? 1 : 0;
            try
            {
                if (DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref value, sizeof(int)) != 0)
                {
                    DwmSetWindowAttribute(form.Handle, oldNumber, ref value, sizeof(int));
                }
            }
            catch (DllNotFoundException)
            {
            }
        }

        public static void SetScrollBars(Control control, bool isDark)
        {
            SetWindowTheme(control.Handle, isDark ? "DarkMode_Explorer" : null, null);
        }
        #endregion
    }

    /// <summary>
    /// The standard lines between the labels are too bright on a dark background
    /// </summary>
    sealed class DarkStatusRenderer : ToolStripProfessionalRenderer
    {
        public DarkStatusRenderer()
        {
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
        }

        protected override void OnRenderToolStripStatusLabelBackground(ToolStripItemRenderEventArgs e)
        {
            using (Pen pen = new Pen(Color.FromArgb(95, 95, 95)))
            {
                e.Graphics.DrawLine(pen, e.Item.Width - 2, 0, e.Item.Width - 2, e.Item.Height);
            }
        }
    }

    /// <summary>
    /// Draws menus with light text on a dark background
    /// </summary>
    sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color font = Color.FromArgb(220, 220, 220);
        private static readonly Color disabledFont = Color.FromArgb(125, 125, 125);

        private readonly Dictionary<Image, bool> darkImages = new Dictionary<Image, bool>();

        public DarkMenuRenderer(Color background) : base(new DarkColorTable(background))
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? font : disabledFont;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item.Enabled ? font : disabledFont;
            base.OnRenderArrow(e);
        }

        // Dark pictures are not visible, so they are inverted
        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            if (!e.Item.Enabled || !(e.Image is Bitmap image) || !IsDarkImage(image))
            {
                base.OnRenderItemImage(e);
                return;
            }
            ColorMatrix matrix = new ColorMatrix(new[]
            {
                new float[] { -1, 0, 0, 0, 0 },
                new float[] { 0, -1, 0, 0, 0 },
                new float[] { 0, 0, -1, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { 1, 1, 1, 0, 1 }
            });
            using (ImageAttributes attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(matrix);
                e.Graphics.DrawImage(image, e.ImageRectangle, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
        }

        private bool IsDarkImage(Bitmap image)
        {
            if (!darkImages.TryGetValue(image, out bool isDark))
            {
                IEnumerable<Color> pixels = from x in Enumerable.Range(0, image.Width) from y in Enumerable.Range(0, image.Height) select image.GetPixel(x, y);
                List<Color> visible = pixels.Where(pixel => pixel.A > 60).ToList();
                isDark = visible.Count > 0 && visible.Average(pixel => pixel.GetBrightness()) < 0.25;
                darkImages.Add(image, isDark);
            }
            return isDark;
        }

        // The standard check mark is black
        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            Rectangle bounds = e.ImageRectangle;
            if (e.Item.Image != null)
            {
                bounds.Inflate(2, 2);
                using (Pen pen = new Pen(font))
                {
                    e.Graphics.DrawRectangle(pen, bounds);
                }
                return;
            }
            TextRenderer.DrawText(e.Graphics, "\u2713", e.Item.Font, bounds, font, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private sealed class DarkColorTable : ProfessionalColorTable
        {
            private static readonly Color selected = Color.FromArgb(75, 75, 75);
            private static readonly Color border = Color.FromArgb(95, 95, 95);
            private readonly Color background;

            public DarkColorTable(Color background)
            {
                this.background = background;
                UseSystemColors = false;
            }

            public override Color ToolStripDropDownBackground => background;
            public override Color ImageMarginGradientBegin => background;
            public override Color ImageMarginGradientMiddle => background;
            public override Color ImageMarginGradientEnd => background;
            public override Color MenuBorder => border;
            public override Color MenuItemBorder => selected;
            public override Color MenuItemSelected => selected;
            public override Color MenuItemSelectedGradientBegin => selected;
            public override Color MenuItemSelectedGradientEnd => selected;
            public override Color MenuItemPressedGradientBegin => selected;
            public override Color MenuItemPressedGradientMiddle => selected;
            public override Color MenuItemPressedGradientEnd => selected;
            public override Color SeparatorDark => border;
            public override Color SeparatorLight => background;
        }
    }
}
