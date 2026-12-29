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

        public SettingsWindow(PanelWindow panel) : base("Desktop Panel settings", panel.Settings)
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
            var settings = panel.Settings;

            var themes = new WrapPanel();
            foreach (var theme in ThemePreset.All)
            {
                var preset = theme;
                themes.Children.Add(SmallButton(preset.Name, () => { preset.ApplyTo(panel.Settings); Redraw(); }));
            }

            var colors = new StackPanel();
            colors.Children.Add(themes);
            colors.Children.Add(Row("Background", new ColorField(settings.Background, value => { panel.Settings.Background = value; panel.Refresh(); })));
            colors.Children.Add(Row("Border", new ColorField(settings.Border, value => { panel.Settings.Border = value; panel.Refresh(); })));
            colors.Children.Add(Row("Box fill", new ColorField(settings.BoxFill, value => { panel.Settings.BoxFill = value; panel.Refresh(); })));
            colors.Children.Add(Row("Box lines", new ColorField(settings.BoxBorder, value => { panel.Settings.BoxBorder = value; panel.Refresh(); })));
            colors.Children.Add(Row("Titles", new ColorField(settings.TitleText, value => { panel.Settings.TitleText = value; panel.Refresh(); })));
            colors.Children.Add(Row("Labels", new ColorField(settings.Text, value => { panel.Settings.Text = value; panel.Refresh(); })));

            colors.Children.Add(Row("Accent", new ColorField(settings.Accent, value => { panel.Settings.Accent = value; PanelStyle.Apply(this, panel.Settings); panel.Refresh(); })));

            var fonts = new ComboBox { ItemsSource = Fonts.SystemFontFamilies.Select(family => family.Source).OrderBy(name => name), SelectedItem = settings.Font };
            fonts.SelectionChanged += (sender, e) => { panel.Settings.Font = (string)fonts.SelectedItem; panel.Refresh(); };

            var sizes = new StackPanel();
            sizes.Children.Add(Row("Opacity", Slide(settings.Opacity, 20, 100, value => panel.Settings.Opacity = value)));
            sizes.Children.Add(Row("Icon size", Slide(settings.IconSize, 24, 72, value => panel.Settings.IconSize = value)));
            sizes.Children.Add(Row("Max rows", Slide(settings.MaxRows, 1, 10, value => panel.Settings.MaxRows = value)));
            sizes.Children.Add(Row("Font", fonts));
            sizes.Children.Add(Row("Position", SmallButton("Reset to default", panel.ResetPosition)));

            var left = new StackPanel { Width = 300 };
            left.Children.Add(Card("Colors", colors));
            left.Children.Add(Card("Size and font", sizes));

            var right = new StackPanel { Margin = new Thickness(10, 0, 0, 0) };
            right.Children.Add(Card("Boxes", new BoxList(panel, this)));

            var columns = new StackPanel { Orientation = Orientation.Horizontal };
            columns.Children.Add(left);
            columns.Children.Add(right);

            var save = SmallButton("Save", () => { SettingsStore.Save(panel.Settings); saved = true; Close(); });
            save.SetResourceReference(BackgroundProperty, "Accent");
            save.Foreground = PanelTheme.Fill("#111111");
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(SmallButton("Cancel", Close));
            buttons.Children.Add(save);

            var body = new StackPanel { Margin = new Thickness(14, 0, 14, 10) };
            body.Children.Add(columns);
            body.Children.Add(buttons);
            SetBody(body);
        }

        void Redraw()
        {
            panel.Refresh();
            PanelStyle.Apply(this, panel.Settings);
            Build();
        }

        static UIElement Card(string title, UIElement content)
        {
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 10) });
            stack.Children.Add(content);
            return new Border { Child = stack, Background = PanelTheme.Fill("#252525"), BorderBrush = PanelTheme.Fill("#333333"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Margin = new Thickness(0, 0, 0, 10) };
        }

        static UIElement Row(string label, FrameworkElement control)
        {
            var row = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
            row.Children.Add(new TextBlock { Text = label, Width = 90, VerticalAlignment = VerticalAlignment.Center });
            control.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(control);
            return row;
        }

        Slider Slide(int value, int min, int max, Action<int> apply)
        {
            var slider = new Slider { Minimum = min, Maximum = max, Value = value, IsSnapToTickEnabled = true, TickFrequency = 1, IsMoveToPointEnabled = true };
            slider.ValueChanged += (sender, e) => { apply((int)slider.Value); panel.Refresh(); };
            return slider;
        }

        public static Button SmallButton(string text, Action click)
        {
            var button = new Button { Content = text, Margin = new Thickness(0, 0, 6, 4) };
            button.Click += (sender, e) => click();
            return button;
        }
    }
}
