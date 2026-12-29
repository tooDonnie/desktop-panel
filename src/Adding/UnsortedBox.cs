using System;
using System.Linq;

namespace DesktopPanel
{
    public static class UnsortedBox
    {
        const string Name = "Unsorted";

        public static bool Matches(string name)
        {
            return string.Equals(name, Name, StringComparison.OrdinalIgnoreCase);
        }

        public static bool Shown(PanelSettings settings)
        {
            return settings.Boxes.Any(box => Matches(box.Name));
        }

        public static void Restore(PanelSettings settings)
        {
            settings.Boxes.Insert(0, new BoxSetting { Name = Name, Column = 1, AddTile = true });
        }

        // once only, so hiding it sticks
        public static bool AddOnce(PanelSettings settings)
        {
            if (settings.UnsortedAdded) return false;

            settings.UnsortedAdded = true;
            var existing = settings.Boxes.FirstOrDefault(box => Matches(box.Name));
            if (existing != null)
            {
                existing.AddTile = true;
                return true;
            }

            foreach (var box in settings.Boxes) box.Column++;
            settings.Boxes.Insert(0, new BoxSetting { Name = Name, Column = 1, AddTile = true });
            return true;
        }
    }
}
