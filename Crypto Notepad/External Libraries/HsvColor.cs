using System;
using System.Drawing;

namespace Crypto_Notepad
{
    /// <summary>
    /// A color the way people select it
    /// </summary>
    struct HsvColor
    {
        /// <summary>
        /// From 0 to 360
        /// </summary>
        public double Hue;
        /// <summary>
        /// From 0 (gray) to 1
        /// </summary>
        public double Saturation;
        /// <summary>
        /// From 0 (black) to 1
        /// </summary>
        public double Value;

        public HsvColor(double hue, double saturation, double value)
        {
            Hue = hue;
            Saturation = saturation;
            Value = value;
        }

        /// <param name="previous">Gray colors have no hue and black has no saturation, they are taken from the previous color</param>
        public static HsvColor FromColor(Color color, HsvColor previous = default)
        {
            double max = Math.Max(color.R, Math.Max(color.G, color.B));
            double min = Math.Min(color.R, Math.Min(color.G, color.B));
            return new HsvColor(max == min ? previous.Hue : color.GetHue(), max == 0 ? previous.Saturation : 1 - min / max, max / 255);
        }

        public Color ToColor()
        {
            double sector = Hue % 360 / 60;
            double other = 1 - Math.Abs(sector % 2 - 1);
            double[] rgb = sector < 1 ? new[] { 1, other, 0 } : sector < 2 ? new[] { other, 1, 0 } : sector < 3 ? new[] { 0, 1, other }
                : sector < 4 ? new[] { 0, other, 1 } : sector < 5 ? new[] { other, 0, 1 } : new[] { 1, 0, other };
            double saturation = Saturation, value = Value;
            int Get(double part) => (int)Math.Round((1 - saturation * (1 - part)) * value * 255);
            return Color.FromArgb(Get(rgb[0]), Get(rgb[1]), Get(rgb[2]));
        }
    }
}
