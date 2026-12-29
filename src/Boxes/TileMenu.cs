using System.IO;
using System.Linq;
using System.Windows.Controls;

namespace DesktopPanel
{
    public static class TileMenu
    {
        public static ContextMenu Build(string shortcut, PanelSettings settings, PanelWindow panel)
        {
            var move = new MenuItem { Header = "Move to", Icon = PanelStyle.Glyph("\uE8DE", 14) };
            foreach (var box in settings.Boxes)
            {
                var name = box.Name;
                move.Items.Add(PanelStyle.Item("\uE8B7", name, () => panel.Change(() => panel.Folders.Add(name, shortcut))));
            }

            var menu = new ContextMenu();
            PanelStyle.Apply(menu, settings);
            menu.Items.Add(PanelStyle.Item("\uE8A7", "Open", () => panel.Open(shortcut)));
            menu.Items.Add(PanelStyle.Item("\uE8AC", "Rename", () => Rename(shortcut, panel)));
            menu.Items.Add(move);
            menu.Items.Add(PanelStyle.Item("\uE74D", "Remove from panel", () => panel.Change(() => panel.Folders.Remove(shortcut))));
            menu.Items.Add(new Separator());
            menu.Items.Add(PanelStyle.Item("\uE713", "Settings", panel.OpenSettings));
            return menu;
        }

        static void Rename(string shortcut, PanelWindow panel)
        {
            var name = panel.WhileHeldOpen(() => NamePrompt.Ask(panel, panel.Settings, "Rename", Path.GetFileNameWithoutExtension(shortcut)));
            if (name == null) return;

            var renamed = Path.Combine(Path.GetDirectoryName(shortcut), name + Path.GetExtension(shortcut));
            var boxName = Path.GetFileName(Path.GetDirectoryName(shortcut));
            panel.ChangeAndSave(() =>
            {
                panel.Folders.Rename(shortcut, name);
                foreach (var box in panel.Settings.Boxes.Where(box => box.Name == boxName)) BoxSorting.Renamed(box, shortcut, renamed);
            });
        }
    }
}
