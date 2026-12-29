using System;
using System.Windows.Media;

namespace DesktopPanel
{
    public static class PanelTheme
    {
        // half typed colors show magenta
        public static Color Parse(string hex)
        {
            try
            {
                return (Color)ColorConverter.ConvertFromString(hex);
            }
            catch (FormatException)
            {
                return Colors.Magenta;
            }
        }

        public static Brush Fill(string hex)
        {
            return new SolidColorBrush(Parse(hex));
        }

        public static Brush Fill(string hex, int opacityPercent)
        {
            var color = Parse(hex);
            color.A = (byte)(opacityPercent * 255 / 100);
            return new SolidColorBrush(color);
        }
    }
}
