using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A part of the window for selecting a color, works with the mouse and with the arrow keys
    /// </summary>
    abstract class ColorPicker : Control
    {
        private HsvColor color;

        /// <summary>
        /// The user has selected another color
        /// </summary>
        public event EventHandler ColorSelected;

        protected ColorPicker()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        }

        public HsvColor Color
        {
            get => color;
            set
            {
                color = value;
                Invalidate();
            }
        }

        /// <summary>
        /// The space for the picture, without the parts of the mark
        /// </summary>
        protected abstract Rectangle Area { get; }

        /// <param name="x">From 0 to 1</param>
        /// <param name="y">From 0 to 1</param>
        protected abstract HsvColor GetColor(double x, double y);

        protected abstract HsvColor Move(int x, int y);

        protected int Scaled(int size)
        {
            return HighDpi.Scale(size, HighDpi.StandardDpi, DeviceDpi);
        }

        protected static double Limit(double value, double max = 1)
        {
            return Math.Max(0, Math.Min(max, value));
        }

        private void Select(HsvColor newColor)
        {
            Color = newColor;
            ColorSelected?.Invoke(this, EventArgs.Empty);
        }

        private void SelectAt(Point point)
        {
            Rectangle area = Area;
            Select(GetColor(Limit((double)(point.X - area.X) / (area.Width - 1)), Limit((double)(point.Y - area.Y) / (area.Height - 1))));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
                SelectAt(e.Location);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left)
            {
                SelectAt(e.Location);
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            return key == Keys.Left || key == Keys.Right || key == Keys.Up || key == Keys.Down || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int step = e.Shift ? 10 : 1;
            int x = e.KeyCode == Keys.Left ? -step : e.KeyCode == Keys.Right ? step : 0;
            int y = e.KeyCode == Keys.Up ? -step : e.KeyCode == Keys.Down ? step : 0;
            if (x != 0 || y != 0)
            {
                Select(Move(x, y));
                e.Handled = true;
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        // The whole mark is always visible
        protected float GetMarkPosition(double position, int length, int size)
        {
            int border = Scaled(2);
            return (float)Limit(position * (length - 1) - size / 2.0 - border, length - 1 - size - 2 * border) + border;
        }

        // White with a black outline is visible on any color
        protected void DrawMark(Graphics graphics, RectangleF bounds, bool isRound)
        {
            float line = (float)DeviceDpi / HighDpi.StandardDpi;
            using (Pen black = new Pen(System.Drawing.Color.Black, 4 * line))
            using (Pen white = new Pen(System.Drawing.Color.White, (Focused ? 2.5f : 2) * line))
            {
                foreach (Pen pen in new[] { black, white })
                {
                    if (isRound)
                    {
                        graphics.DrawEllipse(pen, bounds);
                    }
                    else
                    {
                        graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width, bounds.Height);
                    }
                }
            }
        }
    }

    /// <summary>
    /// All shades of one hue
    /// </summary>
    sealed class ShadePicker : ColorPicker
    {
        protected override Rectangle Area => ClientRectangle;

        protected override HsvColor GetColor(double x, double y)
        {
            return new HsvColor(Color.Hue, x, 1 - y);
        }

        protected override HsvColor Move(int x, int y)
        {
            return new HsvColor(Color.Hue, Limit(Color.Saturation + x / 100.0), Limit(Color.Value - y / 100.0));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle area = Area;
            Rectangle gradient = Rectangle.Inflate(area, 1, 1); // otherwise the first line can have the color of the last one
            using (LinearGradientBrush saturation = new LinearGradientBrush(gradient, System.Drawing.Color.White, new HsvColor(Color.Hue, 1, 1).ToColor(), LinearGradientMode.Horizontal))
            using (LinearGradientBrush value = new LinearGradientBrush(gradient, System.Drawing.Color.Transparent, System.Drawing.Color.Black, LinearGradientMode.Vertical))
            {
                value.LinearColors = new[] { System.Drawing.Color.FromArgb(0, 0, 0, 0), System.Drawing.Color.Black };
                e.Graphics.FillRectangle(saturation, area);
                e.Graphics.FillRectangle(value, area);
            }
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int size = Scaled(10);
            DrawMark(e.Graphics, new RectangleF(GetMarkPosition(Color.Saturation, area.Width, size), GetMarkPosition(1 - Color.Value, area.Height, size), size, size), true);
        }
    }

    sealed class HuePicker : ColorPicker
    {
        protected override Rectangle Area => Rectangle.Inflate(ClientRectangle, -Scaled(3), -Scaled(3));

        protected override HsvColor GetColor(double x, double y)
        {
            return new HsvColor(y * 359, Color.Saturation, Color.Value);
        }

        protected override HsvColor Move(int x, int y)
        {
            return new HsvColor(Limit(Color.Hue + x + y, 359), Color.Saturation, Color.Value);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle area = Area;
            using (LinearGradientBrush brush = new LinearGradientBrush(Rectangle.Inflate(area, 1, 1), System.Drawing.Color.Red, System.Drawing.Color.Red, LinearGradientMode.Vertical))
            {
                brush.InterpolationColors = new ColorBlend
                {
                    Positions = Enumerable.Range(0, 7).Select(i => i / 6f).ToArray(),
                    Colors = Enumerable.Range(0, 7).Select(i => new HsvColor(i * 60, 1, 1).ToColor()).ToArray()
                };
                e.Graphics.FillRectangle(brush, area);
            }
            int height = Scaled(5);
            float line = (float)DeviceDpi / HighDpi.StandardDpi;
            DrawMark(e.Graphics, new RectangleF(2 * line, GetMarkPosition(Color.Hue / 359, Height, height), Width - 1 - 4 * line, height), false);
        }
    }
}
