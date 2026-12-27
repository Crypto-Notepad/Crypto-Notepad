using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;

namespace Crypto_Notepad
{
    /// <summary>
    /// The colors that the user keeps for later. The format is from the standard window for colors: always 16 numbers, the white ones are empty places
    /// </summary>
    static class SavedColors
    {
        public const int MaxCount = 16;

        public static List<Color> Parse(string text)
        {
            return text.Split(';').Take(MaxCount).Select(part => int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? Color.FromArgb(255, ColorTranslator.FromWin32(number)) : Color.White)
                .Where(color => !IsEmpty(color)).ToList();
        }

        public static string ToString(IEnumerable<Color> colors)
        {
            return string.Join(";", colors.Concat(Enumerable.Repeat(Color.White, MaxCount)).Take(MaxCount).Select(color => ColorTranslator.ToWin32(color).ToString(CultureInfo.InvariantCulture)));
        }

        /// <summary>
        /// The oldest color is removed if there is no more space. White is always in the list of standard colors, so it's not added
        /// </summary>
        public static void Add(List<Color> colors, Color color)
        {
            if (IsEmpty(color) || colors.Any(item => item.ToArgb() == color.ToArgb()))
            {
                return;
            }
            if (colors.Count == MaxCount)
            {
                colors.RemoveAt(0);
            }
            colors.Add(color);
        }

        private static bool IsEmpty(Color color)
        {
            return color.ToArgb() == Color.White.ToArgb();
        }
    }
}
