using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace DesktopPanel
{
    public class ThemeBar : StackPanel
    {
        const string Filter = "Desktop Panel theme|*" + ThemeStore.Extension;

        // button only shows when this exists
        static readonly string PromptFile = Path.Combine(AppInfo.DataFolder, "theme-template.theme");

        readonly ThemeStore store = new ThemeStore(Path.Combine(AppInfo.DataFolder, "Themes"));
        readonly PanelWindow panel;
        readonly Window owner;
        readonly Action changed;

        public ThemeBar(PanelWindow panel, Window owner, Action changed)
        {
            this.panel = panel;
            this.owner = owner;
            this.changed = changed;

            var themes = new WrapPanel();
            foreach (var theme in ThemePreset.All) themes.Children.Add(Pick(theme));
            foreach (var theme in store.Load()) themes.Children.Add(Own(theme));

            var actions = new WrapPanel { Margin = new Thickness(0, 4, 0, 4) };
            actions.Children.Add(SettingsControls.SmallButton("Save as...", () => Guard(SaveAs)));
            actions.Children.Add(SettingsControls.SmallButton("Import...", () => Guard(Import)));
            actions.Children.Add(SettingsControls.SmallButton("Export...", () => Guard(Export)));


            if (File.Exists(PromptFile)) actions.Children.Add(SettingsControls.SmallButton("Copy AI prompt", () => Guard(CopyPrompt)));

            Children.Add(themes);
            Children.Add(actions);
        }

        Button Pick(ThemePreset theme)
        {
            return SettingsControls.SmallButton(theme.Name, () => { theme.ApplyTo(panel.Settings); changed(); });
        }

        UIElement Own(ThemePreset theme)
        {
            var pick = Pick(theme);
            pick.Margin = new Thickness(0, 0, 1, 4);
            var delete = SettingsControls.SmallButton("\u00D7", () => Guard(() => { store.Delete(theme.Name); changed(); }));
            delete.ToolTip = "Delete " + theme.Name;

            var pair = new StackPanel { Orientation = Orientation.Horizontal };
            pair.Children.Add(pick);
            pair.Children.Add(delete);
            return pair;
        }

        void Guard(Action action)
        {
            try
            {
                action();
            }
            catch (Exception error)
            {
                MessageBox.Show(owner, error.Message, AppInfo.Name);
            }
        }

        void SaveAs()
        {
            var name = NamePrompt.Ask(owner, panel.Settings, "Save theme as", "My theme");
            if (name == null) return;

            if (ThemeStore.IsBuiltIn(name)) name = store.FreeName(name);
            if (store.Has(name) && MessageBox.Show(owner, "Replace your theme " + name + "?", AppInfo.Name, MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            store.Save(ThemePreset.From(name, panel.Settings));
            changed();
        }

        void Import()
        {
            // hand written ones get saved as text
            var dialog = new OpenFileDialog { Filter = Filter + "|Text or XML|*.txt;*.xml" };
            if (dialog.ShowDialog(owner) != true) return;

            var theme = ThemeStore.Read(dialog.FileName);
            if (theme == null)
            {
                MessageBox.Show(owner, "That file isn't a theme.", AppInfo.Name);
                return;
            }

            theme.Name = store.FreeName(theme.Name);
            store.Save(theme);
            theme.ApplyTo(panel.Settings);
            changed();
        }

        void CopyPrompt()
        {
            Clipboard.SetText(File.ReadAllText(PromptFile));
            MessageBox.Show(owner, "Copied. Paste it into an AI chat with a picture or a description of the look.", AppInfo.Name);
        }

        void Export()
        {
            var dialog = new SaveFileDialog { Filter = Filter, FileName = "My theme" };
            if (dialog.ShowDialog(owner) != true) return;

            ThemeStore.Write(ThemePreset.From(Path.GetFileNameWithoutExtension(dialog.FileName), panel.Settings), dialog.FileName);
        }
    }
}
