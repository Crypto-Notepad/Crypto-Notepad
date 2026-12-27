using Crypto_Notepad.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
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
            public Color LinkColor;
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
            if (control is ColorButton)
            {
                return;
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
                    linkLabel.LinkColor = IsDark ? Color.LightSkyBlue : original.LinkColor;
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
            if (control is LinkLabel linkLabel)
            {
                original.LinkColor = linkLabel.LinkColor;
            }
            if (control is TextBox || control is ListBox)
            {
                original.Border = new BorderPainter(control);
            }
            if (control is TabControl)
            {
                control.SizeChanged += (sender, e) => UpdateRegion(control as TabControl);
            }
            if (control is Button)
            {
                control.Paint += Button_Paint;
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
            if (!IsActive || button.Enabled || button.Image != null || button is ColorButton)
            {
                return;
            }
            Rectangle bounds = button.ClientRectangle;
            bounds.Inflate(-2, -2);
            using (SolidBrush brush = new SolidBrush(button.BackColor))
            {
                e.Graphics.FillRectangle(brush, bounds);
            }
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, bounds, DisabledColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.HidePrefix);
        }

        private static void UpDown_Paint(object sender, PaintEventArgs e)
        {
            if (IsActive)
            {
                DrawBorder(e.Graphics, ((Control)sender).Size, false);
            }
        }

        public static void DrawBorder(Graphics graphics, Size size, bool focused)
        {
            using (Pen outside = new Pen(focused ? SystemColors.Highlight : BorderColor))
            using (Pen inside = new Pen(FieldColor))
            {
                graphics.DrawRectangle(inside, 1, 1, size.Width - 3, size.Height - 3);
                graphics.DrawRectangle(outside, 0, 0, size.Width - 1, size.Height - 1);
            }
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
        public static void UpdateOpenForms(Settings settings)
        {
            Load(settings);
            foreach (ScaledForm form in Application.OpenForms.OfType<ScaledForm>().ToList())
            {
                form.ApplyTheme();
            }
        }
    }
}
