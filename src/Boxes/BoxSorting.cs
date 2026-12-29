using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DesktopPanel
{
    public static class BoxSorting
    {
        // takes an alphabetical list
        public static List<string> Apply(BoxSetting box, List<string> shortcuts)
        {
            if (box.Sort == BoxSort.Newest) return shortcuts.OrderByDescending(path => File.GetCreationTimeUtc(path)).ToList();
            if (box.Sort != BoxSort.Manual) return shortcuts;

            // unlisted ones go last
            return shortcuts.OrderBy(path => Position(box, path)).ToList();
        }

        public static void Use(BoxSetting box, BoxSort sort, List<string> shown)
        {
            // manual starts from what you see
            if (sort == BoxSort.Manual && box.Sort != BoxSort.Manual) box.Order = shown.Select(path => Path.GetFileName(path)).ToList();
            box.Sort = sort;
        }

        // null target means the end
        public static void Move(BoxSetting box, List<string> shown, string moved, string target, bool after)
        {
            if (moved == target) return;

            var names = shown.Select(path => Path.GetFileName(path)).ToList();
            var name = Path.GetFileName(moved);
            names.Remove(name);

            var index = names.Count;
            if (target != null)
            {
                index = names.IndexOf(Path.GetFileName(target));
                if (after) index++;
            }

            names.Insert(index, name);
            box.Order = names;
        }

        public static void Renamed(BoxSetting box, string oldPath, string newPath)
        {
            var index = box.Order.IndexOf(Path.GetFileName(oldPath));
            if (index >= 0) box.Order[index] = Path.GetFileName(newPath);
        }

        static int Position(BoxSetting box, string path)
        {
            var index = box.Order.IndexOf(Path.GetFileName(path));
            if (index < 0) return int.MaxValue;
            return index;
        }
    }
}
