using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DesktopPanel
{
    public static class PanelContent
    {
        public static UIElement Build(PanelWindow panel)
        {
            var settings = panel.Settings;
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            panel.Slots.Clear();
            if (panel.IsEditing) row.Children.Add(BuildColumnSlot(panel, 0));
            foreach (var column in settings.Boxes.GroupBy(box => box.Column).OrderBy(group => group.Key))
            {
                row.Children.Add(BuildColumn(panel, column.Key, column));
                if (panel.IsEditing) row.Children.Add(BuildColumnSlot(panel, column.Key));
            }

            var body = new Border
            {
                Child = row,
                ContextMenu = PanelMenu.Build(panel, null),
                // top strip holds pin and lock
                Padding = new Thickness(8, 26, 8, 8),
                CornerRadius = new CornerRadius(12),
                Background = PanelTheme.Fill(settings.Background, settings.Opacity),
                BorderBrush = PanelTheme.Fill(settings.Border),
                BorderThickness = new Thickness(1),
            };
            body.PreviewMouseLeftButtonDown += panel.PressBody;

            var layers = new Grid();
            layers.Children.Add(body);
            layers.Children.Add(new PinButton(settings, panel));
            layers.Children.Add(new LockButton(panel.Mode, settings, panel.SetMode));
            return layers;
        }

        static UIElement BuildColumn(PanelWindow panel, int number, IEnumerable<BoxSetting> boxes)
        {
            var stack = new StackPanel { Margin = new Thickness(6) };
            foreach (var box in boxes)
            {
                var view = new BoxView(box, panel.Settings, panel);
                if (!panel.IsEditing)
                {
                    stack.Children.Add(view);
                    continue;
                }

                stack.Children.Add(BuildRowSlot(panel, number, box));
                stack.Children.Add(SizeHandles.Wrap(view, box, panel));
            }
            if (panel.IsEditing) stack.Children.Add(BuildRowSlot(panel, number, null));
            return stack;
        }

        static UIElement BuildRowSlot(PanelWindow panel, int column, BoxSetting before)
        {
            return panel.Slots.Add(false, panel.Settings, box => panel.ChangeAndSave(() => BoxLayout.Place(panel.Settings.Boxes, box, column, before)));
        }

        static UIElement BuildColumnSlot(PanelWindow panel, int afterColumn)
        {
            var slot = panel.Slots.Add(true, panel.Settings, box => panel.ChangeAndSave(() => BoxLayout.PlaceInNewColumn(panel.Settings.Boxes, box, afterColumn)));
            slot.Margin = new Thickness(2, 36, 2, 8);
            return slot;
        }
    }
}
