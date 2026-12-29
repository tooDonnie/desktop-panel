using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace DesktopPanel
{
    public class LockButton : Button
    {
        public LockButton(PanelMode mode, PanelSettings settings, Action<PanelMode> choose)
        {
            var unlocked = mode != PanelMode.Locked;
            Content = PanelStyle.Glyph(unlocked ? "\uE785" : "\uE72E", 12);
            ToolTip = unlocked ? "Lock" : "Unlock";
            Background = Brushes.Transparent;
            Foreground = PanelTheme.Fill(settings.Text);
            Opacity = unlocked ? 1 : 0.45;
            Padding = new Thickness(5);
            HorizontalAlignment = HorizontalAlignment.Right;
            VerticalAlignment = VerticalAlignment.Top;
            Margin = new Thickness(0, 17, 18, 0);

            var menu = new ContextMenu { PlacementTarget = this, Placement = PlacementMode.Bottom };
            PanelStyle.Apply(menu, settings);
            menu.Items.Add(PanelStyle.Item("\uE740", "Edit boxes", () => choose(PanelMode.EditBoxes)));
            menu.Items.Add(PanelStyle.Item("\uE7C2", "Move panel", () => choose(PanelMode.MovePanel)));

            Click += (sender, e) =>
            {
                if (unlocked) choose(PanelMode.Locked);
                else menu.IsOpen = true;
            };
        }
    }
}
