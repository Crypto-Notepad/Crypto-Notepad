using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Crypto_Notepad
{
    /// <summary>
    /// A color as text
    /// </summary>
    static class ColorCode
    {
        private const string hex = "HEX";
        private const string rgb = "RGB";
        private const string hsl = "HSL";
        private const string hsv = "HSV";

        /// <summary>
        /// The order is the same as in the window
        /// </summary>
        public static readonly string[] Formats = { hex, rgb, hsl, hsv };

        private static readonly Regex numbers = new Regex(@"^((?<format>rgb|hsl|hsv|hsb)\s*\()?\s*(?<number>\d{1,3}(\.\d+)?)\u00B0?([\s,;]+(?<number>\d{1,3}(\.\d+)?)%?){2}\s*\)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static string ToString(Color color, string format)
        {
            HsvColor value = HsvColor.FromColor(color);
            switch (format)
            {
                case rgb:
                    return $"{color.R}, {color.G}, {color.B}";
                case hsl:
                    double lightness = value.Value * (1 - value.Saturation / 2);
                    double range = Math.Min(lightness, 1 - lightness);
                    return GetText(value.Hue, range == 0 ? 0 : (value.Value - lightness) / range, lightness);
                case hsv:
                    return GetText(value.Hue, value.Saturation, value.Value);
                default:
                    return "#" + (color.ToArgb() & 0xFFFFFF).ToString("X6");
            }
        }

        private static string GetText(double hue, double second, double third)
        {
            return $"{Math.Round(hue) % 360}, {Math.Round(second * 100)}%, {Math.Round(third * 100)}%";
        }

        /// <summary>
        /// Returns null if the text is not a color
        /// </summary>
        /// <param name="format">Is changed if the text has another format</param>
        public static Color? Parse(string text, ref string format)
        {
            text = text.Trim();
            Color? color = ParseHex(text, format == hex);
            if (color != null)
            {
                format = hex;
                return color;
            }
            Match match = numbers.Match(text);
            if (!match.Success)
            {
                return null;
            }
            string name = match.Groups["format"].Success ? match.Groups["format"].Value.ToUpperInvariant() : format == hex ? rgb : format;
            double[] values = match.Groups["number"].Captures.Cast<Capture>().Select(capture => double.Parse(capture.Value, CultureInfo.InvariantCulture)).ToArray();
            color = name == rgb ? GetRgb(values) : GetHsv(values, name == hsl);
            if (color != null)
            {
                format = name == "HSB" ? hsv : name;
            }
            return color;
        }

        private static Color? ParseHex(string text, bool withoutSign)
        {
            bool hasSign = text.StartsWith("#");
            string digits = hasSign ? text.Substring(1) : text;
            if (digits.Length == 3 && hasSign)
            {
                digits = string.Concat(digits.Select(digit => new string(digit, 2)));
            }
            return (hasSign || withoutSign) && digits.Length == 6 && int.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int number) ? Color.FromArgb(255, Color.FromArgb(number)) : (Color?)null;
        }

        private static Color? GetRgb(double[] values)
        {
            return values.All(value => value <= 255) ? Color.FromArgb((int)Math.Round(values[0]), (int)Math.Round(values[1]), (int)Math.Round(values[2])) : (Color?)null;
        }

        private static Color? GetHsv(double[] values, bool isHsl)
        {
            if (values[0] > 360 || values[1] > 100 || values[2] > 100)
            {
                return null;
            }
            double saturation = values[1] / 100, value = values[2] / 100;
            if (isHsl)
            {
                double lightness = value;
                value = lightness + saturation * Math.Min(lightness, 1 - lightness);
                saturation = value == 0 ? 0 : 2 * (1 - lightness / value);
            }
            return new HsvColor(values[0], saturation, value).ToColor();
        }
    }
}
