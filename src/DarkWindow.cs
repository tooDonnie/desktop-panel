using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPanel
{
    public class DarkWindow : Window
    {
        public DarkWindow(string title, PanelSettings settings)
        {
            Title = title;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            Topmost = true;
            Foreground = PanelTheme.Fill("#F2F2F2");
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 13;
            PanelStyle.Apply(this, settings);
        }

        protected void SetBody(UIElement body)
        {
            var close = new Button { Content = PanelStyle.Glyph("\uE8BB", 10), Background = Brushes.Transparent };
            close.Click += (sender, e) => Close();
            DockPanel.SetDock(close, Dock.Right);

            var bar = new DockPanel { Background = Brushes.Transparent, Margin = new Thickness(14, 8, 8, 8) };
            bar.Children.Add(close);
            bar.Children.Add(new TextBlock { Text = Title, VerticalAlignment = VerticalAlignment.Center, FontWeight = FontWeights.SemiBold });
            bar.MouseLeftButtonDown += (sender, e) => DragMove();

            var content = new StackPanel();
            content.Children.Add(bar);
            content.Children.Add(body);

            Content = new Border
            {
                Child = content,
                Background = PanelTheme.Fill("#1C1C1C"),
                BorderBrush = PanelTheme.Fill("#3D3D3D"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
            };
        }
    }
}
