using Crypto_Notepad.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Selects a color of a theme, the app shows it before the window is closed
    /// </summary>
    public partial class ColorForm : ScaledForm
    {
        // For backgrounds and texts, then the colors of the modern icons
        private static readonly int[] standardColors =
        {
            0xFFFFFF, 0xF0F0F0, 0xC8C8C8, 0x808080, 0x464646, 0x2B2B2B, 0x1E1E1E, 0x000000,
            0x1F6FD0, 0x2C8A43, 0xB8780A, 0xC93434, 0x6CB2FF, 0x6FD08A, 0xF0B84A, 0xFF7B7B
        };

        private readonly Color oldColor;
        private readonly Action<Color> showColor;
        private readonly List<ColorButton> savedButtons = new List<ColorButton>();
        private readonly List<Color> savedColors = SavedColors.Parse(Settings.Default.customColor);
        private Color color;
        private Color shownColor;
        private bool isUpdating;

        private ColorForm(string title, Color oldColor, Action<Color> showColor)
        {
            InitializeComponent();
            Text = title;
            this.oldColor = shownColor = color = Color.FromArgb(255, oldColor);
            this.showColor = showColor;
            isUpdating = true;
            formatComboBox.Items.AddRange(ColorCode.Formats);
            formatComboBox.SelectedItem = ColorCode.Formats.Contains(Settings.Default.colorFormat) ? Settings.Default.colorFormat : ColorCode.Formats[0];
            isUpdating = false;
            currentColorButton.BackColor = this.oldColor;
            foreach (int number in standardColors)
            {
                AddButton(standardGroupBox, Color.FromArgb(255, Color.FromArgb(number)));
            }
            for (int i = 0; i < SavedColors.MaxCount; i++)
            {
                ColorButton button = AddButton(savedGroupBox, Color.White);
                button.Paint += SavedButton_Paint;
                button.MouseUp += SavedButton_MouseUp;
                savedButtons.Add(button);
            }
            ShowSavedColors();
            SelectColor(color, HsvColor.FromColor(color));
        }

        /// <summary>
        /// Returns null if the user has canceled it
        /// </summary>
        /// <param name="showColor">Called while the user is selecting a color</param>
        public static Color? GetColor(Form owner, string title, Color oldColor, Action<Color> showColor)
        {
            using (ColorForm form = new ColorForm(title, oldColor, showColor) { TopMost = owner.TopMost })
            {
                return form.ShowDialog(owner) == DialogResult.OK ? form.color : (Color?)null;
            }
        }

        #region Methods
        // The window is already scaled when these controls are added
        private ColorButton AddButton(Control group, Color buttonColor)
        {
            const int columns = 8, width = 38, height = 22, space = 6, top = 32;
            int index = group.Controls.OfType<ColorButton>().Count();
            Size location = new Size(index % columns * (width + space), top + index / columns * (height + space));
            ColorButton button = new ColorButton
            {
                BackColor = buttonColor,
                AccessibleName = GetName(buttonColor),
                Bounds = new Rectangle(new Point(HighDpi.Scale(location, HighDpi.StandardDpi, DeviceDpi)), HighDpi.Scale(new Size(width, height), HighDpi.StandardDpi, DeviceDpi)),
                TabIndex = index
            };
            button.Click += ColorButton_Click;
            group.Controls.Add(button);
            return button;
        }

        private void ShowSavedColors()
        {
            for (int i = 0; i < savedButtons.Count; i++)
            {
                ColorButton button = savedButtons[i];
                button.Enabled = i < savedColors.Count;
                button.BackColor = button.Enabled ? savedColors[i] : WindowTheme.BackColor;
                button.FlatAppearance.BorderSize = button.Enabled ? 1 : 0;
                button.AccessibleName = button.Enabled ? GetName(savedColors[i]) : "Empty";
                colorToolTip.SetToolTip(button, button.Enabled ? "Right click to delete" : null);
            }
            Settings.Default.customColor = SavedColors.ToString(savedColors);
        }

        // For screen readers
        private static string GetName(Color value)
        {
            return ColorCode.ToString(value, "HEX");
        }

        private void SelectColor(Color newColor, HsvColor hsv, bool updateCode = true)
        {
            color = newColor;
            shadePicker.Color = huePicker.Color = hsv;
            newColorButton.BackColor = newColor;
            if (updateCode)
            {
                isUpdating = true;
                codeTextBox.Text = ColorCode.ToString(newColor, formatComboBox.Text);
                isUpdating = false;
            }
            okButton.Enabled = true;
            showTimer.Enabled = true;
        }

        internal override void ApplyTheme()
        {
            base.ApplyTheme();
            foreach (Label label in new[] { newLabel, currentLabel, hintLabel })
            {
                label.ForeColor = Theme.Blend(WindowTheme.BackColor, WindowTheme.ForeColor, 0.65);
            }
            foreach (ColorButton button in savedButtons.Where(button => !button.Enabled))
            {
                button.BackColor = WindowTheme.BackColor;
            }
        }

        // Next to the settings, so that the changes are visible
        private void MoveFromOwner()
        {
            Rectangle screen = Screen.FromControl(Owner).WorkingArea;
            int space = HighDpi.Scale(8, HighDpi.StandardDpi, DeviceDpi);
            int left = Owner.Right + space + Width <= screen.Right ? Owner.Right + space : Owner.Left - space - Width;
            if (left < screen.Left)
            {
                left = Owner.Left + (Owner.Width - Width) / 2;
            }
            Location = new Point(left, Math.Max(screen.Top, Math.Min(Owner.Top, screen.Bottom - Height)));
        }
        #endregion

        #region Event Handlers
        private void ColorForm_Load(object sender, EventArgs e)
        {
            MoveFromOwner();
            codeTextBox.SelectAll();
        }

        // Not for each movement of the mouse, because changing the color of a long text takes time
        private void ShowTimer_Tick(object sender, EventArgs e)
        {
            showTimer.Enabled = false;
            if (shownColor == color)
            {
                return;
            }
            Stopwatch stopwatch = Stopwatch.StartNew();
            shownColor = color;
            showColor(color);
            showTimer.Interval = (int)Math.Max(40, Math.Min(1000, stopwatch.ElapsedMilliseconds * 2));
        }

        private void Picker_ColorSelected(object sender, EventArgs e)
        {
            HsvColor hsv = ((ColorPicker)sender).Color;
            SelectColor(hsv.ToColor(), hsv);
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            Color newColor = ((ColorButton)sender).BackColor;
            SelectColor(newColor, HsvColor.FromColor(newColor, shadePicker.Color));
        }

        private void CodeTextBox_TextChanged(object sender, EventArgs e)
        {
            if (isUpdating)
            {
                return;
            }
            string format = formatComboBox.Text;
            Color? newColor = ColorCode.Parse(codeTextBox.Text, ref format);
            if (newColor == null)
            {
                okButton.Enabled = false;
                return;
            }
            isUpdating = true;
            formatComboBox.SelectedItem = format;
            isUpdating = false;
            SelectColor(newColor.Value, HsvColor.FromColor(newColor.Value, shadePicker.Color), false);
        }

        private void FormatComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Settings.Default.colorFormat = formatComboBox.Text;
            if (!isUpdating)
            {
                SelectColor(color, shadePicker.Color);
            }
        }

        private void SaveLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SavedColors.Add(savedColors, color);
            ShowSavedColors();
        }

        private void SavedButton_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                savedColors.RemoveAt(savedButtons.IndexOf((ColorButton)sender));
                ShowSavedColors();
            }
        }

        private void SavedButton_Paint(object sender, PaintEventArgs e)
        {
            ColorButton button = (ColorButton)sender;
            if (!button.Enabled)
            {
                using (Pen pen = new Pen(Theme.Blend(WindowTheme.BackColor, WindowTheme.ForeColor, 0.3)) { DashStyle = DashStyle.Dash })
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, button.Width - 1, button.Height - 1);
                }
            }
        }
        #endregion
    }
}
