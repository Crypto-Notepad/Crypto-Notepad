using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// The standard lines between the labels are too bright on a dark background
    /// </summary>
    sealed class ThemeStatusRenderer : ToolStripProfessionalRenderer
    {
        private readonly Color line;

        public ThemeStatusRenderer(Color background, Color font)
        {
            line = Theme.Blend(background, font, 0.3);
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
        }

        protected override void OnRenderToolStripStatusLabelBackground(ToolStripItemRenderEventArgs e)
        {
            using (Pen pen = new Pen(line))
            {
                e.Graphics.DrawLine(pen, e.Item.Width - 2, 0, e.Item.Width - 2, e.Item.Height);
            }
        }
    }

    /// <summary>
    /// Draws menus with the colors of a theme
    /// </summary>
    sealed class ThemeMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly Color font;
        private readonly Color disabledFont;
        private readonly bool isDark;

        private readonly Dictionary<Image, bool> darkImages = new Dictionary<Image, bool>();

        public ThemeMenuRenderer(Color background, Color font) : base(new ThemeColorTable(background, font))
        {
            this.font = font;
            disabledFont = Theme.Blend(background, font, 0.45);
            isDark = Theme.IsDark(background);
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

        // Dark pictures are not visible on a dark background, so they are inverted
        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            if (!isDark || !e.Item.Enabled || !(e.Image is Bitmap image) || !IsDarkImage(image))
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
            if (!darkImages.TryGetValue(image, out bool isDarkImage))
            {
                IEnumerable<Color> pixels = from x in Enumerable.Range(0, image.Width) from y in Enumerable.Range(0, image.Height) select image.GetPixel(x, y);
                List<Color> visible = pixels.Where(pixel => pixel.A > 60).ToList();
                isDarkImage = visible.Count > 0 && visible.Average(pixel => pixel.GetBrightness()) < 0.25;
                darkImages.Add(image, isDarkImage);
            }
            return isDarkImage;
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

        private sealed class ThemeColorTable : ProfessionalColorTable
        {
            private readonly Color background;
            private readonly Color selected;
            private readonly Color border;
            private readonly Color checkedBorder;

            public ThemeColorTable(Color background, Color font)
            {
                this.background = background;
                selected = Theme.Blend(background, font, 0.17);
                border = Theme.Blend(background, font, 0.3);
                checkedBorder = Theme.Blend(background, font, 0.5);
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
            // The square behind the picture of a checked item
            public override Color CheckBackground => selected;
            public override Color CheckSelectedBackground => border;
            public override Color CheckPressedBackground => border;
            public override Color ButtonSelectedBorder => checkedBorder;
            public override Color SeparatorDark => border;
            public override Color SeparatorLight => background;
        }
    }
}
