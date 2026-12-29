using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPanel
{
    public class ShortcutTile : Border
    {
        readonly string shortcut;
        readonly PanelWindow panel;
        Point? pressed;

        public string Shortcut
        {
            get { return shortcut; }
        }

        public static int WidthFor(PanelSettings settings)
        {
            return settings.IconSize + 46;
        }

        public static int HeightFor(PanelSettings settings)
        {
            return settings.IconSize + 36;
        }

        public ShortcutTile(string shortcut, PanelSettings settings, string labelColor, PanelWindow panel)
        {
            this.shortcut = shortcut;
            this.panel = panel;

            var name = Path.GetFileNameWithoutExtension(shortcut);
            var icon = new Image { Source = ShellIcon.Load(shortcut, settings.IconSize), Width = settings.IconSize, Height = settings.IconSize };
            var label = new TextBlock
            {
                Text = name,
                Foreground = PanelTheme.Fill(labelColor),
                FontSize = 11,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Height = 30,
            };

            var content = new StackPanel();
            content.Children.Add(icon);
            content.Children.Add(label);

            Child = content;
            Padding = new Thickness(3);
            CornerRadius = new CornerRadius(6);
            Background = Brushes.Transparent;
            Cursor = panel.IsEditing ? Cursors.Arrow : Cursors.Hand;
            ToolTip = name;
            ContextMenu = TileMenu.Build(shortcut, settings, panel);

            MouseEnter += (sender, e) => Background = PanelTheme.Fill(settings.Accent, 22);
            MouseLeave += (sender, e) => Background = Brushes.Transparent;
            MouseLeftButtonDown += (sender, e) => pressed = e.GetPosition(this);
            MouseLeftButtonUp += (sender, e) => Release();
            MouseMove += (sender, e) => DragOut(e);
        }

        void Release()
        {
            if (pressed != null) panel.Open(shortcut);
            pressed = null;
        }

        void DragOut(MouseEventArgs e)
        {
            if (pressed == null || e.LeftButton != MouseButtonState.Pressed) return;

            var moved = e.GetPosition(this) - pressed.Value;
            var still = Math.Abs(moved.X) < SystemParameters.MinimumHorizontalDragDistance && Math.Abs(moved.Y) < SystemParameters.MinimumVerticalDragDistance;
            if (still) return;

            pressed = null;
            // so Explorer cant move it
            DragDrop.DoDragDrop(this, new DataObject(DataFormats.FileDrop, new[] { shortcut }), DragDropEffects.Copy);
        }
    }
}
