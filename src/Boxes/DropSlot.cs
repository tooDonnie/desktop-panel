using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DesktopPanel
{
    public class DropSlot : Border
    {
        readonly TextBlock text = new TextBlock { FontSize = 13, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };

        public DropSlot(bool vertical, PanelSettings settings, Action<BoxSetting> move)
        {
            if (vertical)
            {
                Width = 24;
                text.LayoutTransform = new RotateTransform(-90);
            }
            else
            {
                Height = 22;
            }

            Child = text;
            Margin = new Thickness(2);
            CornerRadius = new CornerRadius(6);
            BorderThickness = new Thickness(1);
            // hidden not collapsed, so nothing jumps
            Visibility = Visibility.Hidden;
            Rest();
            BoxDrag.Accept(this, settings, Preview, Rest, move);
        }

        void Rest()
        {
            text.Text = "";
            Background = PanelTheme.Fill("#22888888");
            BorderBrush = PanelTheme.Fill("#55888888");
        }

        void Preview(BoxSetting moving)
        {
            text.Text = moving.Name;
            Background = PanelTheme.Fill("#5A5A5A");
            BorderBrush = PanelTheme.Fill("#DDDDDD");
        }
    }
}
