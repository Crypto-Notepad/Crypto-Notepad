using Crypto_Notepad.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace Crypto_Notepad
{
    enum AppIcon
    {
        New,
        Open,
        Save,
        SaveAs,
        SaveAndClose,
        FileLocation,
        DeleteFile,
        Decrypt,
        Exit,
        Undo,
        Redo,
        Cut,
        Copy,
        Paste,
        Delete,
        Find,
        SelectAll,
        ClearClipboard,
        WordWrap,
        ReadOnly,
        DateTime,
        ClearText,
        Key,
        PasswordGenerator,
        Lock,
        Settings,
        PasteBoard,
        Documentation,
        Update,
        About,
        AlwaysOnTop,
        ResetLocation,
        ShowWindow,
        HideWindow,
        Eye,
        EyeOff,
        LargeKey,
        LargeKeys,
        General,
        Themes,
        Editor,
        Security
    }

    /// <summary>
    /// Icons of the toolbar, the menus and the windows with passwords. The modern sets are stored as outlines, so they are sharp with any scaling and have the colors of the theme
    /// </summary>
    static class Icons
    {
        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr icon);

        public const int StandardSize = 16;
        public const int LargeSize = 32;
        public const string Classic = "Classic";
        public const string Old = "Old";
        private const string line = "Fluent Line";
        private const string tabler = "Tabler";

        /// <summary>
        /// The order is the same as in the settings window
        /// </summary>
        public static readonly string[] Sets = { Classic, Old, "Fluent Color", line, tabler };

        private static readonly Lazy<Dictionary<string, string>> outlines = new Lazy<Dictionary<string, string>>(LoadOutlines);

        // The first color is for light backgrounds, the second one is for dark
        private static readonly Color[] blue = { Color.FromArgb(0x1F, 0x6F, 0xD0), Color.FromArgb(0x6C, 0xB2, 0xFF) };
        private static readonly Color[] amber = { Color.FromArgb(0xB8, 0x78, 0x0A), Color.FromArgb(0xF0, 0xB8, 0x4A) };
        private static readonly Color[] red = { Color.FromArgb(0xC9, 0x34, 0x34), Color.FromArgb(0xFF, 0x7B, 0x7B) };
        private static readonly Color[] green = { Color.FromArgb(0x2C, 0x8A, 0x43), Color.FromArgb(0x6F, 0xD0, 0x8A) };
        private static readonly Color[] gray = { Color.FromArgb(0x5B, 0x64, 0x70), Color.FromArgb(0xB9, 0xC0, 0xCA) };

        /// <summary>
        /// There was only a check box for the old icons in the previous versions
        /// </summary>
        public static void Upgrade(Settings settings)
        {
            if (!Sets.Contains(settings.iconSet))
            {
                settings.iconSet = settings.oldToolbarIcons ? Old : Classic;
            }
        }

        /// <summary>
        /// Classic and old icons are pictures of one size
        /// </summary>
        public static bool IsModern(string set)
        {
            return set != Classic && set != Old;
        }

        /// <summary>
        /// Shows an icon of the selected set. It must be called again when the theme or the scaling is changed
        /// </summary>
        public static void Show(ScaledPictureBox pictureBox, AppIcon icon, Color background, Color font, int size = StandardSize)
        {
            string set = Settings.Default.iconSet;
            pictureBox.ImageDpi = IsModern(set) ? pictureBox.DeviceDpi : HighDpi.StandardDpi;
            pictureBox.Image = Get(set, icon, HighDpi.Scale(size, HighDpi.StandardDpi, pictureBox.DeviceDpi), background, font);
        }

        public static void Show(ScaledButton button, AppIcon icon)
        {
            string set = Settings.Default.iconSet;
            Image image = Get(set, icon, HighDpi.Scale(StandardSize, HighDpi.StandardDpi, button.DeviceDpi), button.BackColor, WindowTheme.ForeColor);
            button.SetImage(image, IsModern(set) ? button.DeviceDpi : HighDpi.StandardDpi);
        }

        /// <param name="background">The colors of the place where the icon is shown</param>
        public static Image Get(string set, AppIcon icon, int size, Color background, Color font)
        {
            if (!IsModern(set))
            {
                return (set == Old ? GetOld(icon) : null) ?? GetClassic(icon);
            }
            string[] outline = outlines.Value[set.Replace(" ", "") + " " + icon].Split(new[] { ' ' }, 2);
            Bitmap image = new Bitmap(size, size);
            using (Graphics graphics = Graphics.FromImage(image))
            using (GraphicsPath path = GetPath(outline[1]))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float scale = size / float.Parse(outline[0], CultureInfo.InvariantCulture);
                graphics.ScaleTransform(scale, scale);
                Color color = set == line ? font : GetColors(icon)[Theme.IsDark(background) ? 1 : 0];
                if (set == tabler)
                {
                    using (Pen pen = new Pen(color, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(color))
                    {
                        graphics.FillPath(brush, path);
                    }
                }
            }
            return image;
        }

        /// <summary>
        /// Returns null for the sets without own icons for windows
        /// </summary>
        public static Icon GetTitleIcon(AppIcon icon, int dpi)
        {
            string set = Settings.Default.iconSet;
            if (!IsModern(set))
            {
                return null;
            }
            // The title bar is only light or dark, it doesn't have the colors of the theme
            Color background = WindowTheme.IsDark ? Color.Black : Color.White;
            using (Bitmap image = (Bitmap)Get(set, icon, HighDpi.Scale(StandardSize, HighDpi.StandardDpi, dpi), background, WindowTheme.IsDark ? Color.White : Color.Black))
            {
                IntPtr handle = image.GetHicon();
                try
                {
                    using (Icon shared = Icon.FromHandle(handle))
                    {
                        return (Icon)shared.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }

        private static Dictionary<string, string> LoadOutlines()
        {
            using (StreamReader reader = new StreamReader(typeof(Icons).Assembly.GetManifestResourceStream("icons.txt")))
            {
                return reader.ReadToEnd().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Where(text => text[0] != '#')
                    .Select(text => text.Split(new[] { ' ' }, 3)).ToDictionary(parts => parts[0] + " " + parts[1], parts => parts[2]);
            }
        }

        // The outline has only absolute coordinates: M is a start of a figure, L is a line, C is a curve, Z closes the figure
        private static GraphicsPath GetPath(string outline)
        {
            GraphicsPath path = new GraphicsPath(FillMode.Winding);
            PointF position = PointF.Empty;
            string[] parts = outline.Split(' ');
            for (int i = 0; i < parts.Length;)
            {
                char command = parts[i][0];
                int count = command == 'C' ? 3 : command == 'Z' ? 0 : 1;
                float[] numbers = parts.Skip(i).Take(Math.Max(count * 2, 1)).Select((part, index) => index == 0 ? part.Substring(1) : part)
                    .Where(part => part.Length > 0).Select(part => float.Parse(part, CultureInfo.InvariantCulture)).ToArray();
                PointF[] points = Enumerable.Range(0, count).Select(index => new PointF(numbers[index * 2], numbers[index * 2 + 1])).ToArray();
                switch (command)
                {
                    case 'M':
                        path.StartFigure();
                        break;
                    case 'L':
                        path.AddLine(position, points[0]);
                        break;
                    case 'C':
                        path.AddBezier(position, points[0], points[1], points[2]);
                        break;
                    case 'Z':
                        path.CloseFigure();
                        break;
                    default:
                        throw new FormatException(parts[i]);
                }
                position = points.Length > 0 ? points[points.Length - 1] : position;
                i += Math.Max(count * 2, 1);
            }
            return path;
        }

        private static Color[] GetColors(AppIcon icon)
        {
            switch (icon)
            {
                case AppIcon.New:
                case AppIcon.Decrypt:
                case AppIcon.DateTime:
                case AppIcon.Update:
                case AppIcon.Editor:
                    return green;
                case AppIcon.Open:
                case AppIcon.FileLocation:
                case AppIcon.Key:
                case AppIcon.PasswordGenerator:
                case AppIcon.Lock:
                case AppIcon.LargeKey:
                case AppIcon.LargeKeys:
                case AppIcon.Themes:
                    return amber;
                case AppIcon.DeleteFile:
                case AppIcon.Exit:
                case AppIcon.Cut:
                case AppIcon.Delete:
                case AppIcon.ClearClipboard:
                case AppIcon.ClearText:
                case AppIcon.Security:
                    return red;
                case AppIcon.ReadOnly:
                case AppIcon.Settings:
                case AppIcon.ResetLocation:
                case AppIcon.HideWindow:
                case AppIcon.Eye:
                case AppIcon.EyeOff:
                case AppIcon.General:
                    return gray;
                default:
                    return blue;
            }
        }

        private static Image GetClassic(AppIcon icon)
        {
            switch (icon)
            {
                case AppIcon.New: return Resources.document_plus;
                case AppIcon.Open: return Resources.folder_open_document;
                case AppIcon.Save: return Resources.disk_return_black;
                case AppIcon.SaveAs: return Resources.disks_black;
                case AppIcon.SaveAndClose: return Resources.disk_minus;
                case AppIcon.FileLocation: return Resources.folder_horizontal;
                case AppIcon.DeleteFile: return Resources.document_minus;
                case AppIcon.Decrypt: return Resources.lock_pencil;
                case AppIcon.Exit: return Resources.cross_button;
                case AppIcon.Undo: return Resources.arrow_left;
                case AppIcon.Redo: return Resources.arrow_right;
                case AppIcon.Cut: return Resources.scissors;
                case AppIcon.Copy: return Resources.document_copy;
                case AppIcon.Paste: return Resources.clipboard;
                case AppIcon.Delete: return Resources.minus;
                case AppIcon.Find: return Resources.magnifier;
                case AppIcon.SelectAll: return Resources.selection_input;
                case AppIcon.ClearClipboard: return Resources.clipboard_minus;
                case AppIcon.WordWrap: return Resources.wrap_option;
                case AppIcon.ReadOnly: return Resources.document_pencil;
                case AppIcon.DateTime: return Resources.clock_plus;
                case AppIcon.ClearText: return Resources.document;
                case AppIcon.Key: return Resources.key;
                case AppIcon.PasswordGenerator: return Resources.key_plus;
                case AppIcon.Lock: return Resources.lock_warning;
                case AppIcon.Settings: return Resources.gear;
                case AppIcon.PasteBoard: return Resources.clipboard_text;
                case AppIcon.Documentation: return Resources.document_text;
                case AppIcon.Update: return Resources.upload_cloud;
                case AppIcon.About: return Resources.information;
                case AppIcon.AlwaysOnTop: return Resources.applications_blue;
                case AppIcon.ResetLocation: return Resources.application_dock_180;
                case AppIcon.ShowWindow: return Resources.application_blue;
                case AppIcon.HideWindow: return Resources.application;
                case AppIcon.Eye: return Resources.eye;
                case AppIcon.EyeOff: return Resources.eye_half;
                case AppIcon.LargeKey: return Resources.key_solid;
                case AppIcon.LargeKeys: return Resources.gnupg_keys;
                case AppIcon.General: return Resources.gear;
                case AppIcon.Themes: return Resources.palette;
                case AppIcon.Editor: return Resources.document_pencil;
                case AppIcon.Security: return Resources.shield;
                default: throw new ArgumentOutOfRangeException(nameof(icon));
            }
        }

        // Only the toolbar had icons at that time
        private static Image GetOld(AppIcon icon)
        {
            switch (icon)
            {
                case AppIcon.New: return Resources.old_page_white_add;
                case AppIcon.Open: return Resources.old_folder_vertical_document;
                case AppIcon.Save: return Resources.old_diskette;
                case AppIcon.FileLocation: return Resources.old_folder_stand;
                case AppIcon.DeleteFile: return Resources.old_page_white_delete;
                case AppIcon.Decrypt: return Resources.old_lock_edit;
                case AppIcon.Cut: return Resources.old_cut_red;
                case AppIcon.Copy: return Resources.old_page_white_copy;
                case AppIcon.Paste: return Resources.old_paste_plain;
                case AppIcon.Key: return Resources.old_page_white_key;
                case AppIcon.Lock: return Resources.old_lock;
                case AppIcon.Settings: return Resources.old_setting_tools;
                case AppIcon.AlwaysOnTop: return Resources.old_application_double;
                default: return null;
            }
        }
    }
}
