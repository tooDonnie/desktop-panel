using System.Collections.Generic;
using System.Linq;

namespace DesktopPanel
{
    public static class BoxLayout
    {
        public static void PlaceBelow(List<BoxSetting> boxes, BoxSetting moving, BoxSetting above)
        {
            var next = boxes.Where(box => box.Column == above.Column && box != moving).SkipWhile(box => box != above).Skip(1).FirstOrDefault();
            Place(boxes, moving, above.Column, next);
        }

        // null before means column end
        public static void Place(List<BoxSetting> boxes, BoxSetting moving, int column, BoxSetting before)
        {
            if (moving == before) return;

            boxes.Remove(moving);
            moving.Column = column;
            var index = boxes.Count;
            if (before != null) index = boxes.IndexOf(before);
            boxes.Insert(index, moving);
            CloseGaps(boxes);
        }

        // zero means far left
        public static void PlaceInNewColumn(List<BoxSetting> boxes, BoxSetting moving, int afterColumn)
        {
            foreach (var box in boxes.Where(box => box != moving && box.Column > afterColumn)) box.Column++;
            moving.Column = afterColumn + 1;
            CloseGaps(boxes);
        }

        static void CloseGaps(List<BoxSetting> boxes)
        {
            var used = boxes.Select(box => box.Column).Distinct().OrderBy(column => column).ToList();
            foreach (var box in boxes) box.Column = used.IndexOf(box.Column) + 1;
        }
    }
}
