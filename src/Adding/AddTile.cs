using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPanel
{
    public class AddTile : Border
    {
        bool pressed;

        public AddTile(BoxSetting box, PanelSettings settings, string labelColor, PanelWindow panel)
        {
            var plus = new Border
            {
                Child = PanelStyle.Glyph("\uE710", settings.IconSize / 2),
                Width = settings.IconSize,
                Height = settings.IconSize,
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                BorderBrush = PanelTheme.Fill(labelColor, 35),
            };
            var glyph = (TextBlock)plus.Child;
            glyph.Foreground = PanelTheme.Fill(labelColor);
            glyph.HorizontalAlignment = HorizontalAlignment.Center;
            glyph.VerticalAlignment = VerticalAlignment.Center;

            var content = new StackPanel();
            content.Children.Add(plus);
            content.Children.Add(new TextBlock { Text = "Add", Foreground = PanelTheme.Fill(labelColor), FontSize = 11, TextAlignment = TextAlignment.Center, Height = 30 });

            Child = content;
            Padding = new Thickness(3);
            CornerRadius = new CornerRadius(6);
            Background = Brushes.Transparent;
            Cursor = panel.IsEditing ? Cursors.Arrow : Cursors.Hand;
            ToolTip = "Add apps or files";

            MouseEnter += (sender, e) => Background = PanelTheme.Fill(settings.Accent, 22);
            MouseLeave += (sender, e) => Background = Brushes.Transparent;
            MouseLeftButtonDown += (sender, e) => pressed = true;
            MouseLeftButtonUp += (sender, e) =>
            {
                if (pressed) AppAdder.Pick(box, panel);
                pressed = false;
            };
        }
    }
}
