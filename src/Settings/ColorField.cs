using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Forms = System.Windows.Forms;

namespace DesktopPanel
{
    public class ColorField : StackPanel
    {
        public ColorField(string value, Action<string> apply)
        {
            Orientation = Orientation.Horizontal;

            var text = new TextBox { Text = value, Width = 140 };
            var swatch = new Border { Width = 28, Height = 28, Margin = new Thickness(8, 0, 0, 0), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1), BorderBrush = PanelTheme.Fill("#777777"), Background = PanelTheme.Fill(value), Cursor = Cursors.Hand, ToolTip = "Pick a color" };
            text.TextChanged += (sender, e) =>
            {
                swatch.Background = PanelTheme.Fill(text.Text);
                apply(text.Text);
            };
            swatch.MouseLeftButtonUp += (sender, e) => Pick(text);

            Children.Add(text);
            Children.Add(swatch);
        }

        static void Pick(TextBox text)
        {
            var current = PanelTheme.Parse(text.Text);
            using (var dialog = new Forms.ColorDialog { FullOpen = true, Color = System.Drawing.Color.FromArgb(current.R, current.G, current.B) })
            {
                if (dialog.ShowDialog() != Forms.DialogResult.OK) return;
                text.Text = string.Format("#{0:X2}{1:X2}{2:X2}", dialog.Color.R, dialog.Color.G, dialog.Color.B);
            }
        }
    }
}
