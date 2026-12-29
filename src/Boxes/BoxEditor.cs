using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace DesktopPanel
{
    public static class BoxEditor
    {
        // typing a hidden name restores it
        public static BoxSetting Add(PanelWindow panel, Window owner, int column)
        {
            var name = NamePrompt.Ask(owner, panel.Settings, "New box", "New box");
            if (name == null || Taken(panel, name)) return null;

            panel.Folders.Create(name);
            var box = new BoxSetting { Name = name, Column = column, AddTile = UnsortedBox.Matches(name) };
            panel.Settings.Boxes.Add(box);
            return box;
        }

        // folder renames now, so save now
        public static bool Rename(PanelWindow panel, Window owner, BoxSetting box)
        {
            var name = NamePrompt.Ask(owner, panel.Settings, "Rename box", box.Name);
            if (name == null || Taken(panel, name)) return false;

            try
            {
                panel.Folders.RenameBox(box.Name, name);
            }
            catch (IOException error)
            {
                MessageBox.Show(error.Message, AppInfo.Name);
                return false;
            }

            var saved = SettingsStore.Load();
            foreach (var old in saved.Boxes.Where(old => old.Name == box.Name)) old.Name = name;
            SettingsStore.Save(saved);

            box.Name = name;
            return true;
        }

        static bool Taken(PanelWindow panel, string name)
        {
            return panel.Settings.Boxes.Any(box => string.Equals(box.Name, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
