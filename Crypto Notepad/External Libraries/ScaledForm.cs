using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A window that looks the same on displays with different scaling
    /// </summary>
    public class ScaledForm : Form
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern int GetDpiForWindow(IntPtr window);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref RECT lParam);

        private const int WM_DPICHANGED = 0x2E0;

        private Icon classicIcon;

        protected override void OnLoad(EventArgs e)
        {
            CreateHandles(this);
            ApplyTheme();
            ScaleNewWindow();
            if (DeviceDpi != HighDpi.StandardDpi)
            {
                UpdateCheckBoxes(this);
            }
            base.OnLoad(e);
        }

        /// <summary>
        /// Null: the window has the icon of the app
        /// </summary>
        internal virtual AppIcon? TitleIcon => null;

        internal virtual void ApplyTheme()
        {
            WindowTheme.Apply(this);
            WindowTheme.SetTitleBar(this, WindowTheme.IsDark);
            UpdateTitleIcon();
        }

        /// <summary>
        /// The classic icon is a part of the window, the modern ones are drawn
        /// </summary>
        internal void UpdateTitleIcon()
        {
            if (TitleIcon == null)
            {
                return;
            }
            Icon old = Icon;
            classicIcon = classicIcon ?? old;
            Icon = Icons.GetTitleIcon(TitleIcon.Value, DeviceDpi) ?? classicIcon;
            if (old != classicIcon)
            {
                old.Dispose();
            }
        }

        // Windows Forms scales a window when it's moved to a display with another scaling, but not when it's opened there
        private void ScaleNewWindow()
        {
            int dpi;
            try
            {
                dpi = GetDpiForWindow(Handle);
            }
            catch (EntryPointNotFoundException)
            {
                return; // before Windows 10 version 1607 all displays have the same scaling for the app
            }
            if (dpi <= 0 || dpi == DeviceDpi)
            {
                return;
            }
            float factor = (float)dpi / DeviceDpi;
            Size size = HighDpi.Scale(Size, DeviceDpi, dpi);
            RECT bounds = new RECT { Left = Left - (size.Width - Width) / 2, Top = Top - (size.Height - Height) / 2 };
            bounds.Right = bounds.Left + size.Width;
            bounds.Bottom = bounds.Top + size.Height;
            List<KeyValuePair<Control, Font>> fonts = new List<KeyValuePair<Control, Font>>();
            AddFonts(this, fonts);
            SendMessage(Handle, WM_DPICHANGED, new IntPtr(dpi << 16 | dpi), ref bounds);
            if (DeviceDpi != dpi)
            {
                return;
            }
            foreach (KeyValuePair<Control, Font> item in fonts)
            {
                // The font is already changed if the control takes it from its parent
                if (ReferenceEquals(item.Key.Font, item.Value))
                {
                    item.Key.Font = HighDpi.ScaleFont(item.Value, factor);
                }
            }
            UpdateCheckBoxes(this);
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            UpdateCheckBoxes(this);
            UpdateTitleIcon();
            OnScaled();
        }

        /// <summary>
        /// For the parts that are not scaled automatically
        /// </summary>
        protected virtual void OnScaled()
        {
        }

        // Hidden controls without a handle would keep their old font after moving the window to another display
        private static void CreateHandles(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                _ = control.Handle;
                CreateHandles(control);
            }
        }

        // The automatic size may be wrong after scaling: the last letters are not visible, or the next check box is covered
        private void UpdateCheckBoxes(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is CheckBox && control.Dock == DockStyle.None)
                {
                    control.AutoSize = false;
                    Size size = control.GetPreferredSize(Size.Empty);
                    size.Width += HighDpi.Scale(4, HighDpi.StandardDpi, DeviceDpi);
                    control.Size = size;
                }
                UpdateCheckBoxes(control);
            }
        }

        private static void AddFonts(Control control, List<KeyValuePair<Control, Font>> fonts)
        {
            fonts.Add(new KeyValuePair<Control, Font>(control, control.Font));
            foreach (Control child in control.Controls)
            {
                AddFonts(child, fonts);
            }
        }
    }
}
