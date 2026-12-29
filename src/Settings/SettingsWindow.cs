using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DesktopPanel
{
    public class SettingsWindow : DarkWindow
    {
        readonly PanelWindow panel;
        readonly PanelSettings before;
        bool saved;

        public SettingsWindow(PanelWindow panel) : base(AppInfo.Name + " settings", panel.Settings)
        {
            this.panel = panel;
            before = panel.Settings;
            panel.Settings = before.Clone();

            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Build();

            Closed += (sender, e) =>
            {
                if (!saved) panel.Settings = before;
                panel.Refresh();
            };
        }

        void Build()
        {
            var left = new StackPanel { Width = 300 };
            left.Children.Add(SettingsControls.Card("Colors", BuildColors()));
            left.Children.Add(SettingsControls.Card("Size and font", BuildSizes()));

            var right = new StackPanel { Margin = new Thickness(10, 0, 0, 0) };
            right.Children.Add(SettingsControls.Card("Boxes", new BoxList(panel, this)));

            var columns = new StackPanel { Orientation = Orientation.Horizontal };
            columns.Children.Add(left);
            columns.Children.Add(right);

            var body = new StackPanel { Margin = new Thickness(14, 0, 14, 10) };
            body.Children.Add(columns);
            body.Children.Add(BuildButtons());
            SetBody(body);
        }

        UIElement BuildColors()
        {
            var themes = new WrapPanel();
            foreach (var theme in ThemePreset.All)
            {
                var preset = theme;
                themes.Children.Add(SettingsControls.SmallButton(preset.Name, () => { preset.ApplyTo(panel.Settings); Redraw(); }));
            }

            var settings = panel.Settings;
            var colors = new StackPanel();
            colors.Children.Add(themes);
            colors.Children.Add(ColorRow("Background", settings.Background, value => panel.Settings.Background = value));
            colors.Children.Add(ColorRow("Border", settings.Border, value => panel.Settings.Border = value));
            colors.Children.Add(ColorRow("Box fill", settings.BoxFill, value => panel.Settings.BoxFill = value));
            colors.Children.Add(ColorRow("Box lines", settings.BoxBorder, value => panel.Settings.BoxBorder = value));
            colors.Children.Add(ColorRow("Titles", settings.TitleText, value => panel.Settings.TitleText = value));
            colors.Children.Add(ColorRow("Labels", settings.Text, value => panel.Settings.Text = value));
            colors.Children.Add(ColorRow("Accent", settings.Accent, value =>
            {
                panel.Settings.Accent = value;
                PanelStyle.Apply(this, panel.Settings);
            }));
            return colors;
        }

        UIElement ColorRow(string label, string value, Action<string> set)
        {
            var field = new ColorField(value, chosen => { set(chosen); panel.Refresh(); });
            return SettingsControls.Row(label, field);
        }

        UIElement BuildSizes()
        {
            var settings = panel.Settings;
            var fonts = new ComboBox { ItemsSource = Fonts.SystemFontFamilies.Select(family => family.Source).OrderBy(name => name), SelectedItem = settings.Font };
            fonts.SelectionChanged += (sender, e) => { panel.Settings.Font = (string)fonts.SelectedItem; panel.Refresh(); };

            var sizes = new StackPanel();
            sizes.Children.Add(SlideRow("Opacity", settings.Opacity, 20, 100, value => panel.Settings.Opacity = value));
            sizes.Children.Add(SlideRow("Icon size", settings.IconSize, 24, 72, value => panel.Settings.IconSize = value));
            sizes.Children.Add(SlideRow("Max rows", settings.MaxRows, 1, 10, value => panel.Settings.MaxRows = value));
            sizes.Children.Add(SettingsControls.Row("Font", fonts));
            sizes.Children.Add(SettingsControls.Row("Position", SettingsControls.SmallButton("Reset to default", panel.ResetPosition)));
            return sizes;
        }

        UIElement SlideRow(string label, int value, int min, int max, Action<int> set)
        {
            var slider = SettingsControls.Slide(value, min, max, chosen => { set(chosen); panel.Refresh(); });
            return SettingsControls.Row(label, slider);
        }

        UIElement BuildButtons()
        {
            var save = SettingsControls.SmallButton("Save", Save);
            save.SetResourceReference(BackgroundProperty, "Accent");
            save.Foreground = PanelTheme.Fill("#111111");

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(SettingsControls.SmallButton("Cancel", Close));
            buttons.Children.Add(save);
            return buttons;
        }

        void Save()
        {
            SettingsStore.Save(panel.Settings);
            saved = true;
            Close();
        }

        void Redraw()
        {
            panel.Refresh();
            PanelStyle.Apply(this, panel.Settings);
            Build();
        }
    }
}
