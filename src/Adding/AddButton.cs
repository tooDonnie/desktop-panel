using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DesktopPanel
{
    public class AddButton : Button
    {
        public AddButton(BoxSetting box, PanelSettings settings, PanelWindow panel)
        {
            Content = PanelStyle.Glyph("\uE710", 11);
            ToolTip = "Add apps to " + box.Name;
            Background = Brushes.Transparent;
            Foreground = PanelTheme.Fill(settings.Text);
            Padding = new Thickness(4);
            BorderThickness = new Thickness(0);
            Opacity = 0.6;
            HorizontalAlignment = HorizontalAlignment.Right;
            VerticalAlignment = VerticalAlignment.Top;
            Click += (sender, e) => AppAdder.Pick(box, panel);
        }
    }
}
