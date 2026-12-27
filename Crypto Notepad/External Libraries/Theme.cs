using Crypto_Notepad.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;

namespace Crypto_Notepad
{
    /// <summary>
    /// The order is the same as in the saved themes
    /// </summary>
    enum ThemeColor
    {
        WindowBack,
        WindowFore,
        FieldBack,
        ButtonBack,
        EditorBack,
        EditorFore,
        MenuBack,
        MenuFore,
        SearchBack,
        SearchFore,
        StatusBack,
        StatusFore
    }

    /// <summary>
    /// A set of colors. The colors of the selected theme are saved as separate settings, the themes of the user are saved in one setting
    /// </summary>
    sealed class Theme
    {
        public const int MaxCustomCount = 3;
        public const int MaxNameLength = 30;

        private static readonly string[] settingNames =
        {
            "windowBackColor", "windowForeColor", "fieldBackColor", "buttonBackColor", "editorBackColor", "editorForeColor",
            "toolbarBackColor", "menuForeColor", "searchPanelBackColor", "searchPanelForeColor", "statusPanelBackColor", "statusPanelFontColor"
        };

        public static readonly Theme Light = Parse("Light:FFFFFF,000000,FFFFFF,F0F0F0,FFFFFF,000000,F0F0F0,000000,F0F0F0,000000,F0F0F0,000000");
        public static readonly Theme Dark = Parse("Dark:2B2B2B,DCDCDC,1E1E1E,464646,1E1E1E,DCDCDC,2D2D2D,DCDCDC,2D2D2D,DCDCDC,2D2D2D,DCDCDC");

        private readonly Color[] colors;

        public string Name { get; private set; }

        public bool IsCustom => Name != Light.Name && Name != Dark.Name;

        public Color this[ThemeColor color] => colors[(int)color];

        private Theme(string name, IEnumerable<Color> colors)
        {
            Name = name;
            this.colors = colors.ToArray();
        }

        public static bool IsDark(Color color)
        {
            return color.GetBrightness() < 0.5;
        }

        public static Color Blend(Color color, Color other, double part)
        {
            int Mix(int a, int b) => (int)Math.Round(a + (b - a) * part);
            return Color.FromArgb(Mix(color.R, other.R), Mix(color.G, other.G), Mix(color.B, other.B));
        }

        public bool HasSameColors(Theme other, params ThemeColor[] only)
        {
            return (only.Length > 0 ? only : Enumerable.Range(0, colors.Length).Select(i => (ThemeColor)i)).All(color => this[color].ToArgb() == other[color].ToArgb());
        }

        #region Selected theme
        public static List<Theme> GetAll(Settings settings)
        {
            return new[] { Light, Dark }.Concat(GetCustom(settings)).ToList();
        }

        public static Theme GetCurrent(Settings settings)
        {
            return GetAll(settings).FirstOrDefault(theme => theme.Name == settings.theme) ?? Light;
        }

        public static void Select(Settings settings, string name)
        {
            Theme theme = GetAll(settings).First(item => item.Name == name);
            settings.theme = theme.Name;
            for (int i = 0; i < settingNames.Length; i++)
            {
                // The same color can be saved with its name
                if (((Color)settings[settingNames[i]]).ToArgb() != theme.colors[i].ToArgb())
                {
                    settings[settingNames[i]] = theme.colors[i];
                }
            }
        }

        /// <summary>
        /// There were no themes in the previous versions. If the user has changed the colors, they become a theme
        /// </summary>
        public static void Upgrade(Settings settings)
        {
            if (GetAll(settings).Any(theme => theme.Name == settings.theme))
            {
                return;
            }
            Theme current = new Theme("", settingNames.Select(name => Color.FromArgb(255, (Color)settings[name])));
            Theme known = new[] { Light, Dark }.FirstOrDefault(theme => theme.HasSameColors(current));
            List<Theme> custom = GetCustom(settings);
            if (known != null || custom.Count == MaxCustomCount)
            {
                Select(settings, (known ?? Light).Name);
                return;
            }
            // The colors that could not be changed before
            Copy(current, IsDark(current[ThemeColor.EditorBack]) ? Dark : Light, ThemeColor.WindowBack, ThemeColor.WindowFore, ThemeColor.FieldBack, ThemeColor.ButtonBack);
            Copy(current, IsDark(current[ThemeColor.MenuBack]) ? Dark : Light, ThemeColor.MenuFore);
            Add(settings, current, GetFreeName(settings));
        }

        private static void Copy(Theme theme, Theme source, params ThemeColor[] colors)
        {
            if (theme.HasSameColors(Light, colors))
            {
                foreach (ThemeColor color in colors)
                {
                    theme.colors[(int)color] = source[color];
                }
            }
        }
        #endregion

        #region Themes of the user
        public static bool CanAdd(Settings settings)
        {
            return GetCustom(settings).Count < MaxCustomCount;
        }

        /// <summary>
        /// Adds a copy of the selected theme and selects it
        /// </summary>
        public static void Add(Settings settings, string name)
        {
            Add(settings, GetCurrent(settings), name);
        }

        private static void Add(Settings settings, Theme theme, string name)
        {
            Save(settings, GetCustom(settings).Concat(new[] { new Theme(name, theme.colors) }));
            Select(settings, name);
        }

        public static void Rename(Settings settings, string name)
        {
            List<Theme> custom = GetCustom(settings);
            custom.First(theme => theme.Name == settings.theme).Name = name;
            Save(settings, custom);
            settings.theme = name;
        }

        public static void Delete(Settings settings)
        {
            Theme deleted = GetCurrent(settings);
            Save(settings, GetCustom(settings).Where(theme => theme.Name != deleted.Name));
            Select(settings, IsDark(deleted[ThemeColor.EditorBack]) ? Dark.Name : Light.Name);
        }

        /// <summary>
        /// The standard themes are not changed, the user gets a copy
        /// </summary>
        public static void SetColor(Settings settings, ThemeColor color, Color value)
        {
            if (GetCurrent(settings)[color].ToArgb() == value.ToArgb())
            {
                return;
            }
            if (!GetCurrent(settings).IsCustom)
            {
                Add(settings, GetFreeName(settings));
            }
            List<Theme> custom = GetCustom(settings);
            custom.First(theme => theme.Name == settings.theme).colors[(int)color] = value;
            Save(settings, custom);
            Select(settings, settings.theme);
        }

        /// <summary>
        /// Returns an action that cancels all later changes of the themes
        /// </summary>
        public static Action GetUndo(Settings settings)
        {
            string name = settings.theme, themes = settings.customThemes;
            return () =>
            {
                settings.customThemes = themes;
                Select(settings, name);
            };
        }

        public static string GetFreeName(Settings settings)
        {
            return Enumerable.Range(1, MaxCustomCount + 1).Select(i => i == 1 ? "My theme" : "My theme " + i).First(name => GetNameError(settings, name) == null);
        }

        /// <summary>
        /// Returns null if a theme can have this name
        /// </summary>
        public static string GetNameError(Settings settings, string name, string oldName = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Enter a name";
            }
            bool exists = GetAll(settings).Any(theme => theme.Name != oldName && theme.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase));
            return exists ? "This name is already used" : null;
        }
        #endregion

        #region Saving
        private static List<Theme> GetCustom(Settings settings)
        {
            List<Theme> themes = new List<Theme>();
            foreach (Theme theme in settings.customThemes.Split('/').Select(Parse))
            {
                if (theme != null && theme.IsCustom && themes.All(item => item.Name != theme.Name) && themes.Count < MaxCustomCount)
                {
                    themes.Add(theme);
                }
            }
            return themes;
        }

        private static void Save(Settings settings, IEnumerable<Theme> themes)
        {
            settings.customThemes = string.Join("/", themes);
        }

        public override string ToString()
        {
            return Uri.EscapeDataString(Name) + ":" + string.Join(",", colors.Select(color => (color.ToArgb() & 0xFFFFFF).ToString("X6")));
        }

        // Returns null if the text is damaged
        private static Theme Parse(string text)
        {
            string[] parts = text.Split(':');
            if (parts.Length != 2 || parts[0].Length == 0)
            {
                return null;
            }
            List<Color> colors = new List<Color>();
            foreach (string code in parts[1].Split(','))
            {
                if (code.Length != 6 || !int.TryParse(code, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int number))
                {
                    return null;
                }
                colors.Add(Color.FromArgb(255, Color.FromArgb(number)));
            }
            return colors.Count == settingNames.Length ? new Theme(Uri.UnescapeDataString(parts[0]), colors) : null;
        }
        #endregion
    }
}
