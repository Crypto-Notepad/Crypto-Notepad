using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A list of pages with icons
    /// </summary>
    class NavigationListBox : ListBox
    {
        private const int itemHeight = 32;

        /// <summary>
        /// The icons in the order of the items
        /// </summary>
        internal AppIcon[] ItemIcons { get; set; } = new AppIcon[0];

        public NavigationListBox()
        {
            BorderStyle = BorderStyle.None;
            DrawMode = DrawMode.OwnerDrawFixed;
            IntegralHeight = false;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ItemHeight = Scaled(itemHeight);
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            ItemHeight = Scaled(itemHeight);
        }

        private int Scaled(int value)
        {
            return HighDpi.Scale(value, HighDpi.StandardDpi, DeviceDpi);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }
            bool selected = (e.State & DrawItemState.Selected) != 0;
            bool highContrast = SystemInformation.HighContrast;
            Color background = !selected ? BackColor : highContrast ? SystemColors.Highlight : Theme.Blend(BackColor, SystemColors.Highlight, Theme.IsDark(BackColor) ? 0.22 : 0.14);
            Color font = selected && highContrast ? SystemColors.HighlightText : ForeColor;
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            Rectangle bounds = Rectangle.Inflate(e.Bounds, 0, -Scaled(1));
            if (selected)
            {
                FillRounded(e.Graphics, bounds, Scaled(4), background);
            }
            if (e.Index < ItemIcons.Length)
            {
                int size = Scaled(Icons.StandardSize);
                using (Image icon = Icons.Get(Properties.Settings.Default.iconSet, ItemIcons[e.Index], size, background, font))
                {
                    HighDpi.DrawImage(e.Graphics, icon, new Rectangle(bounds.X + Scaled(10), bounds.Y + (bounds.Height - size) / 2, size, size));
                }
            }
            Rectangle text = Rectangle.FromLTRB(bounds.X + Scaled(34), bounds.Y, bounds.Right, bounds.Bottom);
            using (Font bold = new Font("Segoe UI Semibold", Font.Size, Font.Unit))
            {
                TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), selected ? bold : Font, text, font, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            if ((e.State & DrawItemState.Focus) != 0 && (e.State & DrawItemState.NoFocusRect) == 0)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, bounds, font, background);
            }
        }

        private static void FillRounded(Graphics graphics, Rectangle bounds, int radius, Color color)
        {
            using (GraphicsPath path = new GraphicsPath())
            using (SolidBrush brush = new SolidBrush(color))
            {
                int size = radius * 2;
                path.AddArc(bounds.X, bounds.Y, size, size, 180, 90);
                path.AddArc(bounds.Right - size - 1, bounds.Y, size, size, 270, 90);
                path.AddArc(bounds.Right - size - 1, bounds.Bottom - size - 1, size, size, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - size - 1, size, size, 90, 90);
                path.CloseFigure();
                SmoothingMode smoothing = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillPath(brush, path);
                graphics.SmoothingMode = smoothing;
            }
        }
    }
}
