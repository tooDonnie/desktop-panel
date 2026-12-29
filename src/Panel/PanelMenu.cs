using System.Linq;
using System.Windows.Controls;

namespace DesktopPanel
{
    public static class PanelMenu
    {
        // null box means empty panel space
        public static ContextMenu Build(PanelWindow panel, BoxSetting box)
        {
            var menu = new ContextMenu();
            PanelStyle.Apply(menu, panel.Settings);

            if (box != null) menu.Items.Add(PanelStyle.Item("\uECC8", "Add apps...", () => AppAdder.Pick(box, panel)));
            menu.Items.Add(PanelStyle.Item("\uE710", "New box", () => Add(panel, box)));
            if (box != null)
            {
                menu.Items.Add(PanelStyle.Item("\uE8AC", "Rename box", () => Rename(panel, box)));
                menu.Items.Add(SortMenu.Build(panel, box));
                menu.Items.Add(PanelStyle.Item("\uE790", "Box colors...", () => panel.WhileHeldOpen(() => new BoxColorsWindow(panel, box).ShowDialog())));
                // folder stays on disk
                menu.Items.Add(PanelStyle.Item("\uED1A", "Hide box", () => panel.ChangeAndSave(() => panel.Settings.Boxes.Remove(box))));
            }
            if (!UnsortedBox.Shown(panel.Settings))
            {
                menu.Items.Add(PanelStyle.Item("\uE7A7", "Bring back Unsorted", () => BringBackUnsorted(panel)));
            }
            menu.Items.Add(new Separator());

            var keep = new MenuItem { Header = "Keep open", IsCheckable = true, IsChecked = panel.KeepOpen, Icon = PanelStyle.Glyph("\uE718", 14) };
            keep.Click += (sender, e) => panel.SetKeepOpen(keep.IsChecked);
            menu.Items.Add(keep);
            menu.Items.Add(PanelStyle.Item("\uE713", "Settings", panel.OpenSettings));
            menu.Items.Add(PanelStyle.Item("\uE72C", "Reset position", panel.ResetPosition));
            menu.Items.Add(PanelStyle.Item("\uE897", "How to use", () => HelpWindow.Open(panel.Settings)));
            menu.Items.Add(PanelStyle.Item("\uE774", "Updates on GitHub", ProjectPage.Open));
            return menu;
        }

        static void Add(PanelWindow panel, BoxSetting above)
        {
            var boxes = panel.Settings.Boxes;
            var column = 1;
            if (above != null) column = above.Column;
            else if (boxes.Count > 0) column = boxes.Max(box => box.Column);

            var added = panel.WhileHeldOpen(() => BoxEditor.Add(panel, panel, column));
            if (added == null) return;

            panel.ChangeAndSave(() =>
            {
                if (above != null) BoxLayout.PlaceBelow(boxes, added, above);
            });
        }

        static void BringBackUnsorted(PanelWindow panel)
        {
            panel.ChangeAndSave(() =>
            {
                UnsortedBox.Restore(panel.Settings);
                panel.Folders.Create(panel.Settings.Boxes[0].Name);
            });
        }

        static void Rename(PanelWindow panel, BoxSetting box)
        {
            var renamed = panel.WhileHeldOpen(() => BoxEditor.Rename(panel, panel, box));
            if (renamed) panel.ChangeAndSave(() => { });
        }
    }
}
