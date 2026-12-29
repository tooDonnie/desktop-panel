using System;
using System.Linq;
using System.Windows;

namespace DesktopPanel
{
    public static class BoxDrag
    {
        const string Format = "DesktopPanel.Box";

        public static void Start(DependencyObject source, BoxSetting box)
        {
            DragDrop.DoDragDrop(source, new DataObject(Format, box.Name), DragDropEffects.Move);
        }

        public static void Accept(UIElement target, PanelSettings settings, Action<BoxSetting> over, Action leave, Action<BoxSetting> drop)
        {
            target.AllowDrop = true;
            target.DragOver += (sender, e) =>
            {
                var moving = Dragged(e, settings);
                if (moving == null) return;

                e.Effects = DragDropEffects.Move;
                e.Handled = true;
                over(moving);
            };
            target.DragLeave += (sender, e) => leave();
            target.Drop += (sender, e) =>
            {
                var moving = Dragged(e, settings);
                if (moving == null) return;

                e.Handled = true;
                drop(moving);
            };
        }

        static BoxSetting Dragged(DragEventArgs e, PanelSettings settings)
        {
            if (!e.Data.GetDataPresent(Format)) return null;

            var name = (string)e.Data.GetData(Format);
            return settings.Boxes.FirstOrDefault(box => box.Name == name);
        }
    }
}
