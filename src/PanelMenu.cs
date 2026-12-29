using System.Linq;
using System.Windows.Controls;

namespace DesktopPanel
{
    public static class PanelMenu
    {
        public static ContextMenu Build(PanelWindow panel, BoxSetting box)
        {
            var menu = new ContextMenu();
            PanelStyle.Apply(menu, panel.Settings);

            menu.Items.Add(PanelStyle.Item("\uE710", "New box", () => Add(panel, box)));
            if (box != null)
            {
                menu.Items.Add(PanelStyle.Item("\uE8AC", "Rename box", () => Rename(panel, box)));
                // folder stays on disk
                menu.Items.Add(PanelStyle.Item("\uED1A", "Hide box", () => Save(panel, () => panel.Settings.Boxes.Remove(box))));
            }
            menu.Items.Add(new Separator());

            var keep = new MenuItem { Header = "Keep open", IsCheckable = true, IsChecked = panel.KeepOpen, Icon = PanelStyle.Glyph("\uE718", 14) };
            keep.Click += (sender, e) => panel.KeepOpen = keep.IsChecked;
            menu.Items.Add(keep);
            menu.Items.Add(PanelStyle.Item("\uE713", "Settings", panel.OpenSettings));
            menu.Items.Add(PanelStyle.Item("\uE72C", "Reset position", panel.ResetPosition));
            menu.Items.Add(PanelStyle.Item("\uE897", "How to use", () => HelpWindow.Open(panel.Settings)));
            return menu;
        }

        static void Add(PanelWindow panel, BoxSetting below)
        {
            var boxes = panel.Settings.Boxes;
            var column = 1;
            if (below != null) column = below.Column;
            else if (boxes.Count > 0) column = boxes.Max(box => box.Column);

            var added = panel.WhileHeldOpen(() => BoxEditor.Add(panel, panel, column));
            if (added == null) return;

            Save(panel, () =>
            {
                if (below == null) return;

                var next = boxes.Where(box => box.Column == below.Column && box != added).SkipWhile(box => box != below).Skip(1).FirstOrDefault();
                BoxLayout.Place(boxes, added, below.Column, next);
            });
        }

        static void Rename(PanelWindow panel, BoxSetting box)
        {
            if (panel.WhileHeldOpen(() => BoxEditor.Rename(panel, panel, box))) Save(panel, () => { });
        }

        static void Save(PanelWindow panel, System.Action change)
        {
            panel.Change(() =>
            {
                change();
                SettingsStore.Save(panel.Settings);
            });
        }
    }
}
