using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPanel
{
    public static class SizeHandles
    {
        const double Depth = 18;
        const double BoxGap = 8;

        public static UIElement Wrap(BoxView view, BoxSetting box, PanelWindow panel)
        {
            var right = Handle(true,
                () => panel.ChangeAndSave(() => BoxSize.AddColumns(box, 1)), "Wider",
                () => panel.ChangeAndSave(() => BoxSize.AddColumns(box, -1)), "Narrower");
            right.Margin = new Thickness(0, 0, 0, BoxGap);
            Grid.SetColumn(right, 1);

            var bottom = Handle(false,
                () => panel.ChangeAndSave(() => BoxSize.AddRows(box, view.ShownRows, 1)), "Taller",
                () => panel.ChangeAndSave(() => BoxSize.AddRows(box, view.ShownRows, -1)), "Shorter");
            bottom.Margin = new Thickness(0, -BoxGap + 2, 0, 4);
            Grid.SetRow(bottom, 1);

            var layers = new Grid();
            layers.ColumnDefinitions.Add(new ColumnDefinition());
            layers.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            layers.RowDefinitions.Add(new RowDefinition());
            layers.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            layers.Children.Add(view);
            layers.Children.Add(right);
            layers.Children.Add(bottom);
            return layers;
        }

        static Grid Handle(bool vertical, Action grow, string growTip, Action shrink, string shrinkTip)
        {
            var bracket = new Border { BorderBrush = PanelTheme.Fill("#888888"), IsHitTestVisible = false };
            if (vertical)
            {
                bracket.Width = Depth / 2;
                bracket.HorizontalAlignment = HorizontalAlignment.Left;
                bracket.BorderThickness = new Thickness(0, 1, 1, 1);
                bracket.CornerRadius = new CornerRadius(0, 6, 6, 0);
                bracket.Margin = new Thickness(0, 4, 0, 4);
            }
            else
            {
                bracket.Height = Depth / 2;
                bracket.VerticalAlignment = VerticalAlignment.Top;
                bracket.BorderThickness = new Thickness(1, 0, 1, 1);
                bracket.CornerRadius = new CornerRadius(0, 0, 6, 6);
                bracket.Margin = new Thickness(4, 0, 4, 0);
            }

            var plus = Dot("+", growTip, grow);
            var minus = Dot("\u2212", shrinkTip, shrink);
            minus.Visibility = Visibility.Hidden;
            if (vertical) minus.Margin = new Thickness(0, 36, 0, 0);
            else minus.Margin = new Thickness(36, 0, 0, 0);

            var handle = new Grid { Background = Brushes.Transparent };
            if (vertical) handle.Width = Depth;
            else handle.Height = Depth;
            handle.Children.Add(bracket);
            handle.Children.Add(plus);
            handle.Children.Add(minus);
            handle.MouseEnter += (sender, e) => minus.Visibility = Visibility.Visible;
            handle.MouseLeave += (sender, e) => minus.Visibility = Visibility.Hidden;
            return handle;
        }

        static Border Dot(string sign, string tip, Action click)
        {
            var text = new TextBlock { Text = sign, FontSize = 12, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, -2, 0, 0), IsHitTestVisible = false };
            var dot = new Border { Child = text, Width = 16, Height = 16, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, CornerRadius = new CornerRadius(8), Background = PanelTheme.Fill("#4A4A4A"), BorderBrush = PanelTheme.Fill("#888888"), BorderThickness = new Thickness(1), Cursor = Cursors.Hand, ToolTip = tip, Tag = PanelWindow.HandleTag };
            dot.MouseEnter += (sender, e) => dot.Background = PanelTheme.Fill("#6A6A6A");
            dot.MouseLeave += (sender, e) => dot.Background = PanelTheme.Fill("#4A4A4A");
            dot.MouseLeftButtonUp += (sender, e) => click();
            return dot;
        }
    }
}
