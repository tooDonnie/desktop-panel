using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DesktopPanel
{
    public class PinButton : Button
    {
        public PinButton(PanelSettings settings, PanelWindow panel)
        {
            var pinned = panel.KeepOpen;
            Content = PanelStyle.Glyph(pinned ? "\uE840" : "\uE718", 12);
            ToolTip = pinned ? "Stop keeping open" : "Keep open";
            Background = Brushes.Transparent;
            Foreground = PanelTheme.Fill(pinned ? settings.Accent : settings.Text);
            Opacity = pinned ? 1 : 0.45;
            Padding = new Thickness(5);
            HorizontalAlignment = HorizontalAlignment.Right;
            VerticalAlignment = VerticalAlignment.Top;
            Margin = new Thickness(0, 5, 34, 0);
            Click += (sender, e) => panel.SetKeepOpen(!pinned);
        }
    }
}
