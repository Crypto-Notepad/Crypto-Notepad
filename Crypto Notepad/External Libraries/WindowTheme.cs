using Crypto_Notepad.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Paints windows with the colors of the selected theme. The standard look of Windows is not changed if the theme has its colors
    /// </summary>
    static class WindowTheme
    {
        // Empty: the color is not set, the control takes it from its parent or from Windows
        private sealed class Original
        {
            public Color BackColor;
            public Color ForeColor;
            public FlatStyle FlatStyle;
            public Color BorderColor;
            public Color MouseDownColor;
            public Color MouseOverColor;
            public BorderPainter Border;
        }

        private static readonly ConditionalWeakTable<Control, Original> originals = new ConditionalWeakTable<Control, Original>();
        private static Theme theme = Theme.Light;

        public static bool IsActive { get; private set; }

        public static bool IsDark => IsActive && Theme.IsDark(BackColor);

        public static Color BackColor => theme[ThemeColor.WindowBack];

        public static Color ForeColor => theme[ThemeColor.WindowFore];

        public static Color FieldColor => theme[ThemeColor.FieldBack];

        public static Color BorderColor => Theme.Blend(BackColor, ForeColor, 0.35);

        public static Color DisabledColor => Theme.Blend(BackColor, ForeColor, 0.45);

        // The bottom of the windows with buttons, it's gray in the standard colors
        private static Color ShadeColor => Theme.Blend(BackColor, ForeColor, 0.06);

        public static void Load(Settings settings)
        {
            theme = Theme.GetCurrent(settings);
            IsActive = !SystemInformation.HighContrast
                && !theme.HasSameColors(Theme.Light, ThemeColor.WindowBack, ThemeColor.WindowFore, ThemeColor.FieldBack, ThemeColor.ButtonBack);
        }

        public static void Apply(Control control)
        {
            Original original = originals.GetValue(control, GetOriginal);
            if (control is ColorButton || control is FieldButton)
            {
                return; // a field button takes the colors of its field
            }
            control.BackColor = IsActive ? GetBackColor(control, original.BackColor) : original.BackColor;
            control.ForeColor = IsActive ? GetForeColor(control, original.ForeColor) : original.ForeColor;
            switch (control)
            {
                case Button button:
                    ApplyToButton(button, original);
                    break;
                case RichTextBox _:
                case ListBox _:
                    SetDarkMode(control, IsDark);
                    break;
                case TextBox _:
                case ProgressBar _:
                    SetWindowTheme(control.Handle, IsActive ? "" : null, IsActive ? "" : null);
                    break;
                case LinkLabel linkLabel:
                    linkLabel.LinkColor = IsDark ? Color.LightSkyBlue : SystemColors.HotTrack; // the same as in the editor
                    break;
                case TabControl tabControl:
                    UpdateRegion(tabControl);
                    break;
            }
            if (control is UpDownBase)
            {
                control.Controls[0].Invalidate();
                return;
            }
            foreach (Control child in control.Controls)
            {
                Apply(child);
            }
            original.Border?.Redraw();
            control.Invalidate();
        }

        /// <summary>
        /// For the controls of the search panel, it has separate colors in the themes
        /// </summary>
        /// <param name="isStandard">The controls have the look of Windows</param>
        public static void ApplyOwnColors(Control control, bool isStandard, Color back, Color fore)
        {
            Original original = originals.GetValue(control, GetOriginal);
            Color border = isStandard ? Color.Empty : Theme.Blend(back, fore, 0.35);
            control.ForeColor = fore;
            if (control is TextBox)
            {
                control.BackColor = isStandard ? SystemColors.Window : Theme.IsDark(back) ? Theme.Blend(back, Color.Black, 0.35) : Theme.Blend(back, Color.White, 0.6);
                SetWindowTheme(control.Handle, isStandard ? null : "", isStandard ? null : "");
                original.Border.BorderColor = border;
                original.Border.Redraw();
            }
            if (control is Button button)
            {
                button.FlatStyle = isStandard ? FlatStyle.Standard : FlatStyle.Flat;
                button.FlatAppearance.BorderColor = border;
                button.BackColor = isStandard ? Color.Empty : Theme.Blend(back, fore, 0.12);
                button.UseVisualStyleBackColor = isStandard;
            }
            control.Invalidate();
        }

        /// <summary>
        /// Red, green and other colors of messages are too dark on a dark background
        /// </summary>
        public static Color GetReadable(Color color)
        {
            return IsDark ? Theme.Blend(color, Color.White, 0.45) : color;
        }

        private static Original GetOriginal(Control control)
        {
            Original original = new Original { BackColor = GetOwnColor(control, nameof(Control.BackColor)), ForeColor = GetOwnColor(control, nameof(Control.ForeColor)) };
            if (control is Button button)
            {
                original.FlatStyle = button.FlatStyle;
                original.BorderColor = button.FlatAppearance.BorderColor;
                original.MouseDownColor = button.FlatAppearance.MouseDownBackColor;
                original.MouseOverColor = button.FlatAppearance.MouseOverBackColor;
            }
            if (control is TextBox || control is ListBox)
            {
                original.Border = new BorderPainter(control);
            }
            if (control is ListBox)
            {
                control.HandleCreated += (sender, e) => SetDarkMode(control, IsDark); // the control can lose it when its page is shown
            }
            if (control is TabControl)
            {
                control.SizeChanged += (sender, e) => UpdateRegion(control as TabControl);
            }
            if (control is Button)
            {
                control.Paint += Button_Paint;
            }
            if (control is CheckBox || control is RadioButton)
            {
                control.Paint += CheckMark_Paint;
            }
            if (control is GroupBox)
            {
                control.Paint += GroupBox_Paint;
            }
            if (control is UpDownBase)
            {
                control.Paint += UpDown_Paint;
                control.Controls[0].Paint += UpDownButtons_Paint;
            }
            return original;
        }

        private static Color GetOwnColor(Control control, string property)
        {
            PropertyDescriptor descriptor = TypeDescriptor.GetProperties(control)[property];
            return descriptor.ShouldSerializeValue(control) ? (Color)descriptor.GetValue(control) : Color.Empty;
        }

        private static Color GetBackColor(Control control, Color original)
        {
            if (control is Form && original.IsEmpty)
            {
                return ShadeColor;
            }
            if (control is Button)
            {
                return theme[ThemeColor.ButtonBack];
            }
            if (control is TextBox || control is ListControl || control is UpDownBase || control is ProgressBar)
            {
                return FieldColor;
            }
            if (original.IsEmpty || original == Color.Transparent)
            {
                return original;
            }
            if (original == SystemColors.Info)
            {
                return Theme.Blend(BackColor, Color.Gold, 0.2);
            }
            return original.ToArgb() == Color.White.ToArgb() ? BackColor : ShadeColor;
        }

        private static Color GetForeColor(Control control, Color original)
        {
            if (control is ProgressBar)
            {
                return IsDark ? Color.LightSkyBlue : Color.SteelBlue;
            }
            if (original.IsEmpty)
            {
                bool hasOwnColor = control is Form || control is Button || control is TextBox || control is ListControl || control is UpDownBase;
                return hasOwnColor ? ForeColor : original;
            }
            return original.GetBrightness() < 0.01 ? ForeColor : GetReadable(original);
        }

        private static void ApplyToButton(Button button, Original original)
        {
            button.UseVisualStyleBackColor = !IsActive;
            button.FlatStyle = IsActive ? FlatStyle.Flat : original.FlatStyle;
            button.FlatAppearance.BorderColor = IsActive ? BorderColor : original.BorderColor;
            button.FlatAppearance.MouseDownBackColor = original.MouseDownColor;
            button.FlatAppearance.MouseOverBackColor = original.MouseOverColor;
            // Flat buttons are used as a cross without a border
            if (IsActive && original.FlatStyle == FlatStyle.Flat)
            {
                button.BackColor = button.FlatAppearance.BorderColor = button.FlatAppearance.MouseDownBackColor = button.FlatAppearance.MouseOverBackColor = button.Parent.BackColor;
            }
        }

        // Only the pages are visible, without the border around them
        private static void UpdateRegion(TabControl tabControl)
        {
            Region old = tabControl.Region;
            tabControl.Region = new Region(tabControl.DisplayRectangle);
            old?.Dispose();
        }

        // The standard text of disabled flat buttons is black on a dark background
        private static void Button_Paint(object sender, PaintEventArgs e)
        {
            Button button = (Button)sender;
            if (button.FlatStyle != FlatStyle.Flat || button.Enabled || button.Image != null || button is ColorButton)
            {
                return;
            }
            Rectangle bounds = button.ClientRectangle;
            bounds.Inflate(-2, -2);
            using (SolidBrush brush = new SolidBrush(button.BackColor))
            {
                e.Graphics.FillRectangle(brush, bounds);
            }
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, bounds, Theme.Blend(button.BackColor, button.ForeColor, 0.4), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.HidePrefix);
        }

        private static void UpDown_Paint(object sender, PaintEventArgs e)
        {
            if (IsActive)
            {
                DrawBorder(e.Graphics, (Control)sender, false, BorderColor);
            }
        }

        public static void DrawBorder(Graphics graphics, Control control, bool focused, Color color)
        {
            using (Pen outside = new Pen(focused ? SystemColors.Highlight : color))
            using (Pen inside = new Pen(control.BackColor))
            {
                graphics.DrawRectangle(inside, 1, 1, control.Width - 3, control.Height - 3);
                graphics.DrawRectangle(outside, 0, 0, control.Width - 1, control.Height - 1);
            }
        }

        // Windows has only white check boxes and radio buttons, the selected ones have the accent color and look good on any background
        private static void CheckMark_Paint(object sender, PaintEventArgs e)
        {
            ButtonBase button = (ButtonBase)sender;
            bool isChecked = button is CheckBox checkBox ? checkBox.CheckState != CheckState.Unchecked : ((RadioButton)button).Checked;
            Color back = button.BackColor.A == 0 ? button.Parent.BackColor : button.BackColor;
            if (isChecked || SystemInformation.HighContrast || !Theme.IsDark(back))
            {
                return;
            }
            int size = GetCheckMarkSize(button.DeviceDpi);
            Rectangle bounds = new Rectangle(0, (button.Height - size) / 2, size, size);
            using (SolidBrush brush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(brush, Rectangle.Inflate(bounds, 1, 1));
            }
            DrawMark(e.Graphics, bounds, button is RadioButton ? size - 1 : size * 5 / 13f, Theme.Blend(back, Color.Black, 0.3), Theme.Blend(back, button.ForeColor, button.Enabled ? 0.55 : 0.25));
        }

        /// <summary>
        /// A check box for lists, looks like the ones of Windows
        /// </summary>
        public static void DrawCheckBox(Graphics graphics, Rectangle bounds, bool isChecked, Color back, Color fore)
        {
            Color fill = isChecked ? SystemInformation.HighContrast ? SystemColors.Highlight : Theme.Blend(SystemColors.Highlight, Color.Black, 0.14) : Theme.IsDark(back) ? Theme.Blend(back, Color.Black, 0.3) : back;
            DrawMark(graphics, bounds, bounds.Width * 5 / 13f, fill, isChecked ? fill : Theme.Blend(back, fore, 0.55));
            if (!isChecked)
            {
                return;
            }
            SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float unit = (bounds.Width - 1) / 12f;
            using (Pen pen = new Pen(SystemColors.HighlightText, 1.4f * unit))
            {
                graphics.DrawLines(pen, new[] { new PointF(bounds.X + 3 * unit, bounds.Y + 6.2f * unit), new PointF(bounds.X + 5.2f * unit, bounds.Y + 8.4f * unit), new PointF(bounds.X + 9.2f * unit, bounds.Y + 3.8f * unit) });
            }
            graphics.SmoothingMode = smoothing;
        }

        private static void DrawMark(Graphics graphics, Rectangle bounds, float radius, Color fill, Color border)
        {
            RectangleF corner = new RectangleF(bounds.X, bounds.Y, radius, radius);
            SmoothingMode smoothing = graphics.SmoothingMode;
            using (GraphicsPath path = new GraphicsPath())
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border, bounds.Width / 13f))
            {
                path.AddArc(corner, 180, 90);
                corner.X = bounds.Right - 1 - radius;
                path.AddArc(corner, 270, 90);
                corner.Y = bounds.Bottom - 1 - radius;
                path.AddArc(corner, 0, 90);
                corner.X = bounds.X;
                path.AddArc(corner, 90, 90);
                path.CloseFigure();
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillPath(brush, path);
                graphics.DrawPath(pen, path);
            }
            graphics.SmoothingMode = smoothing;
        }

        // Windows has pictures only for some scalings and takes the nearest smaller one
        private static int GetCheckMarkSize(int dpi)
        {
            return dpi < 120 ? 13 : dpi < 144 ? 16 : dpi < 192 ? 20 : HighDpi.Scale(13, HighDpi.StandardDpi, dpi);
        }

        private static void GroupBox_Paint(object sender, PaintEventArgs e)
        {
            if (!IsActive)
            {
                return;
            }
            GroupBox groupBox = (GroupBox)sender;
            Size text = TextRenderer.MeasureText(e.Graphics, groupBox.Text, groupBox.Font);
            int left = HighDpi.Scale(6, HighDpi.StandardDpi, groupBox.DeviceDpi);
            int top = text.Height / 2;
            e.Graphics.Clear(groupBox.BackColor);
            using (Pen pen = new Pen(Theme.Blend(BackColor, ForeColor, 0.2)))
            {
                e.Graphics.DrawRectangle(pen, 0, top, groupBox.Width - 1, groupBox.Height - top - 1);
            }
            TextRenderer.DrawText(e.Graphics, groupBox.Text, groupBox.Font, new Point(left, 0), groupBox.ForeColor, groupBox.BackColor);
        }

        private static void UpDownButtons_Paint(object sender, PaintEventArgs e)
        {
            if (!IsActive)
            {
                return;
            }
            Control buttons = (Control)sender;
            e.Graphics.Clear(theme[ThemeColor.ButtonBack]);
            int middle = buttons.Height / 2;
            using (Pen pen = new Pen(FieldColor))
            {
                e.Graphics.DrawLine(pen, 0, middle, buttons.Width, middle);
                e.Graphics.DrawLine(pen, 0, 0, 0, buttons.Height);
            }
            Color color = buttons.Enabled ? ForeColor : DisabledColor;
            DrawArrow(e.Graphics, new Point(buttons.Width / 2, middle / 2), buttons.DeviceDpi, color, true);
            DrawArrow(e.Graphics, new Point(buttons.Width / 2, middle + (buttons.Height - middle) / 2), buttons.DeviceDpi, color, false);
        }

        public static void DrawArrow(Graphics graphics, Point center, int dpi, Color color, bool up)
        {
            int size = HighDpi.Scale(3, HighDpi.StandardDpi, dpi);
            int end = up ? -size / 2 : size - size / 2;
            int start = up ? size - size / 2 : -size / 2;
            using (Pen pen = new Pen(color, (float)dpi / HighDpi.StandardDpi))
            {
                graphics.DrawLines(pen, new[] { new Point(center.X - size, center.Y + start), new Point(center.X, center.Y + end), new Point(center.X + size, center.Y + start) });
            }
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

        /// <summary>
        /// Changes the scroll bars and the border
        /// </summary>
        public static void SetDarkMode(Control control, bool isDark)
        {
            SetWindowTheme(control.Handle, isDark ? "DarkMode_Explorer" : null, null);
        }
        #endregion

        /// <summary>
        /// The theme was changed in the settings
        /// </summary>
        /// <param name="onlyChanged">The windows that would look the same are not painted again</param>
        public static void UpdateOpenForms(Settings settings, bool onlyChanged = false)
        {
            Theme previous = theme;
            Load(settings);
            bool isSame = onlyChanged && theme.HasSameColors(previous, ThemeColor.WindowBack, ThemeColor.WindowFore, ThemeColor.FieldBack, ThemeColor.ButtonBack);
            foreach (ScaledForm form in Application.OpenForms.OfType<ScaledForm>().Where(form => !isSame || form is MainForm).ToList())
            {
                form.ApplyTheme();
            }
        }
    }
}
