using System;

namespace DesktopPanel
{
    public static class BoxSize
    {
        public static int ShownRows(BoxSetting box, int iconCount, int maxRows)
        {
            if (box.Rows > 0) return box.Rows;

            var needed = (int)Math.Ceiling(iconCount / (double)Math.Max(1, box.IconsAcross));
            return Math.Max(1, Math.Min(needed, maxRows));
        }

        public static void AddRows(BoxSetting box, int shown, int step)
        {
            box.Rows = Math.Max(1, Math.Min(12, shown + step));
        }

        public static void AddColumns(BoxSetting box, int step)
        {
            box.IconsAcross = Math.Max(1, Math.Min(10, box.IconsAcross + step));
        }
    }
}
