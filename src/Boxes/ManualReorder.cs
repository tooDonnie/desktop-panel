using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace DesktopPanel
{
    public static class ManualReorder
    {
        // false means its not a reorder
        public static bool TryDrop(BoxSetting box, List<string> shown, string[] files, DragEventArgs e, PanelWindow panel)
        {
            if (box.Sort != BoxSort.Manual || files.Length != 1) return false;

            var moved = shown.FirstOrDefault(path => string.Equals(path, files[0], System.StringComparison.OrdinalIgnoreCase));
            if (moved == null) return false;

            var tile = FindTile(e.OriginalSource as DependencyObject);
            string target = null;
            var after = false;
            if (tile != null)
            {
                target = tile.Shortcut;
                after = e.GetPosition(tile).X > tile.ActualWidth / 2;
            }

            panel.ChangeAndSave(() => BoxSorting.Move(box, shown, moved, target, after));
            return true;
        }

        static ShortcutTile FindTile(DependencyObject element)
        {
            while (element != null && !(element is ShortcutTile)) element = VisualTreeHelper.GetParent(element);
            return (ShortcutTile)element;
        }
    }
}
