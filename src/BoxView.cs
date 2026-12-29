using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPanel
{
    public class BoxView : Border
    {
        readonly PanelSettings settings;
        readonly PanelWindow panel;

        public readonly int ShownRows;

        public BoxView(BoxSetting box, PanelSettings settings, PanelWindow panel)
        {
            this.settings = settings;
            this.panel = panel;

            var title = new TextBlock
            {
                Text = box.Name,
                Foreground = PanelTheme.Fill(settings.TitleText),
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 6),
            };

            var across = Math.Max(1, box.IconsAcross);
            var tileWidth = settings.IconSize + 46;
            var tiles = new UniformGrid { Columns = across, Width = across * tileWidth, MinHeight = 40, VerticalAlignment = VerticalAlignment.Top };
            var shortcuts = panel.Folders.Shortcuts(box.Name);
            foreach (var shortcut in shortcuts) tiles.Children.Add(BuildTile(shortcut));
            ShownRows = BoxSize.ShownRows(box, shortcuts.Count, Math.Max(1, settings.MaxRows));

            var content = new StackPanel();
            content.Children.Add(BuildHeader(box, title));
            var rowHeight = settings.IconSize + 36;
            var scroll = new ScrollViewer
            {
                Content = tiles,
                MaxHeight = ShownRows * rowHeight,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            };
            // hand sized boxes keep their height
            if (box.Rows > 0) scroll.MinHeight = scroll.MaxHeight;
            content.Children.Add(scroll);

            Child = content;
            Padding = new Thickness(4);
            Margin = new Thickness(0, 0, 0, 8);
            CornerRadius = new CornerRadius(10);
            BorderBrush = PanelTheme.Fill(settings.BoxBorder);
            BorderThickness = new Thickness(1);
            // empty space takes drops too
            Background = PanelTheme.Fill(settings.BoxFill);

            ContextMenu = PanelMenu.Build(panel, box);
            AllowDrop = true;
            DragOver += (sender, e) =>
            {
                e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
                e.Handled = true;
            };
            Drop += (sender, e) =>
            {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files == null) return;
                panel.Change(() => { foreach (var file in files) panel.Folders.Add(box.Name, file); });
            };
        }

        UIElement BuildHeader(BoxSetting box, TextBlock title)
        {
            var header = new Border { Child = title, Background = Brushes.Transparent, CornerRadius = new CornerRadius(6) };
            if (!panel.IsEditing) return header;

            header.Background = PanelTheme.Fill("#22888888");
            header.Margin = new Thickness(0, 0, 0, 4);
            header.Cursor = Cursors.Hand;
            header.Tag = PanelWindow.HandleTag;
            title.Tag = PanelWindow.HandleTag;
            header.MouseMove += (sender, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed) panel.DragBox(header, box);
            };
            return header;
        }

        UIElement BuildTile(string shortcut)
        {
            var name = Path.GetFileNameWithoutExtension(shortcut);
            var icon = new Image { Source = ShellIcon.Load(shortcut, settings.IconSize), Width = settings.IconSize, Height = settings.IconSize };
            var label = new TextBlock
            {
                Text = name,
                Foreground = PanelTheme.Fill(settings.Text),
                FontSize = 11,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Height = 30,
            };

            var content = new StackPanel();
            content.Children.Add(icon);
            content.Children.Add(label);

            var tile = new Border { Child = content, Padding = new Thickness(3), CornerRadius = new CornerRadius(6), Background = Brushes.Transparent, Cursor = panel.IsEditing ? Cursors.Arrow : Cursors.Hand, ToolTip = name };
            tile.ContextMenu = TileMenu.Build(shortcut, settings, panel);
            tile.MouseEnter += (sender, e) => tile.Background = PanelTheme.Fill(settings.Accent, 22);
            tile.MouseLeave += (sender, e) => tile.Background = Brushes.Transparent;
            AddClickAndDrag(tile, shortcut);
            return tile;
        }

        void AddClickAndDrag(UIElement tile, string shortcut)
        {
            Point? pressed = null;
            tile.MouseLeftButtonDown += (sender, e) => pressed = e.GetPosition(tile);
            tile.MouseLeftButtonUp += (sender, e) =>
            {
                if (pressed != null) panel.Open(shortcut);
                pressed = null;
            };
            tile.MouseMove += (sender, e) =>
            {
                if (pressed == null || e.LeftButton != MouseButtonState.Pressed) return;

                var moved = e.GetPosition(tile) - pressed.Value;
                if (Math.Abs(moved.X) < SystemParameters.MinimumHorizontalDragDistance && Math.Abs(moved.Y) < SystemParameters.MinimumVerticalDragDistance) return;

                pressed = null;
                // so Explorer cant move it
                DragDrop.DoDragDrop(tile, new DataObject(DataFormats.FileDrop, new[] { shortcut }), DragDropEffects.Copy);
            };
        }
    }
}
