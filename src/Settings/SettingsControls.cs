using System;
using System.Windows;
using System.Windows.Controls;

namespace DesktopPanel
{
    public static class SettingsControls
    {
        public static UIElement Card(string title, UIElement content)
        {
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 10) });
            stack.Children.Add(content);
            return new Border { Child = stack, Background = PanelTheme.Fill("#252525"), BorderBrush = PanelTheme.Fill("#333333"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12), Margin = new Thickness(0, 0, 0, 10) };
        }

        public static UIElement Row(string label, FrameworkElement control)
        {
            var row = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
            row.Children.Add(new TextBlock { Text = label, Width = 90, VerticalAlignment = VerticalAlignment.Center });
            control.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(control);
            return row;
        }

        public static Slider Slide(int value, int min, int max, Action<int> apply)
        {
            var slider = new Slider { Minimum = min, Maximum = max, Value = value, IsSnapToTickEnabled = true, TickFrequency = 1, IsMoveToPointEnabled = true };
            slider.ValueChanged += (sender, e) => apply((int)slider.Value);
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
