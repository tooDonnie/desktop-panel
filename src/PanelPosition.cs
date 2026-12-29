using System;
using System.Globalization;
using System.IO;
using System.Windows;

namespace DesktopPanel
{
    // bottom center, so growth stays anchored
    public static class PanelPosition
    {
        static readonly string FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopPanel", "position.txt");

        public static void Save(Window window)
        {
            var center = window.Left + window.ActualWidth / 2;
            var bottom = window.Top + window.ActualHeight;
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, string.Format(CultureInfo.InvariantCulture, "{0};{1}", center, bottom));
        }

        public static void Reset()
        {
            File.Delete(FilePath);
        }

        public static void Apply(Window window)
        {
            var area = SystemParameters.WorkArea;
            var center = area.Left + area.Width / 2;
            var bottom = area.Bottom - 8;

            double savedCenter, savedBottom;
            if (TryRead(out savedCenter, out savedBottom))
            {
                center = savedCenter;
                bottom = savedBottom;
            }

            // monitor may be gone
            var minLeft = SystemParameters.VirtualScreenLeft;
            var minTop = SystemParameters.VirtualScreenTop;
            var maxLeft = minLeft + SystemParameters.VirtualScreenWidth - window.ActualWidth;
            var maxTop = minTop + SystemParameters.VirtualScreenHeight - window.ActualHeight;
            window.Left = Math.Max(minLeft, Math.Min(maxLeft, center - window.ActualWidth / 2));
            window.Top = Math.Max(minTop, Math.Min(maxTop, bottom - window.ActualHeight));
        }

        static bool TryRead(out double center, out double bottom)
        {
            center = 0;
            bottom = 0;
            if (!File.Exists(FilePath)) return false;

            var parts = File.ReadAllText(FilePath).Split(';');
            return parts.Length == 2
                && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out center)
                && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out bottom);
        }
    }
}
