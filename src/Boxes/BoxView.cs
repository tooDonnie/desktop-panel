using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPanel
{
    public class BoxView : Border
    {
        readonly BoxSetting box;
        readonly PanelSettings settings;
        readonly PanelWindow panel;
        readonly List<string> shortcuts;
        readonly BoxColors colors;

        public readonly int ShownRows;

        public BoxView(BoxSetting box, PanelSettings settings, PanelWindow panel)
        {
            this.box = box;
            this.settings = settings;
            this.panel = panel;

            colors = new BoxColors(box, settings);
            shortcuts = BoxSorting.Apply(box, panel.Folders.Shortcuts(box.Name));
            var tileCount = shortcuts.Count;
            if (box.AddTile) tileCount++;
            ShownRows = BoxSize.ShownRows(box, tileCount, Math.Max(1, settings.MaxRows));

            var across = Math.Max(1, box.IconsAcross);
            var tiles = new UniformGrid { Columns = across, Width = across * ShortcutTile.WidthFor(settings), MinHeight = 40, VerticalAlignment = VerticalAlignment.Top };
            if (box.AddTile) tiles.Children.Add(new AddTile(box, settings, colors.Label, panel));
            foreach (var shortcut in shortcuts) tiles.Children.Add(new ShortcutTile(shortcut, settings, colors.Label, panel));

            var scroll = new ScrollViewer
            {
                Content = tiles,
                MaxHeight = ShownRows * ShortcutTile.HeightFor(settings),
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            };
            // hand sized boxes keep their height
            if (box.Rows > 0) scroll.MinHeight = scroll.MaxHeight;

            var content = new StackPanel();
            content.Children.Add(BuildHeader());
            content.Children.Add(scroll);

            Child = content;
            Padding = new Thickness(4);
            Margin = new Thickness(0, 0, 0, 8);
            CornerRadius = new CornerRadius(10);
            BorderBrush = PanelTheme.Fill(colors.Line);
            BorderThickness = new Thickness(1);
            // empty space takes drops too
            Background = PanelTheme.Fill(colors.Fill);

            ContextMenu = PanelMenu.Build(panel, box);
            AcceptFiles();
        }

        UIElement BuildHeader()
        {
            var title = new TextBlock
            {
                Text = box.Name,
                Foreground = PanelTheme.Fill(colors.Title),
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 6),
            };
            var header = new Border { Child = title, Background = Brushes.Transparent, CornerRadius = new CornerRadius(6) };
            if (panel.Mode == PanelMode.Locked)
            {
                // keeps a long title off the button
                title.Margin = new Thickness(22, 2, 22, 6);
                title.TextTrimming = TextTrimming.CharacterEllipsis;
                var row = new Grid();
                header.Child = null;
                row.Children.Add(title);
                row.Children.Add(new AddButton(box, colors.Label, panel));
                header.Child = row;
            }
            if (!panel.IsEditing) return header;

            header.Background = PanelTheme.Fill("#22888888");
            header.Margin = new Thickness(0, 0, 0, 4);
            header.Cursor = Cursors.Hand;
            header.Tag = PanelWindow.HandleTag;
            title.Tag = PanelWindow.HandleTag;
            header.MouseMove += (sender, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed) panel.Slots.DragBox(header, box);
            };
            return header;
        }

        void AcceptFiles()
        {
            AllowDrop = true;
            DragOver += (sender, e) =>
            {
                e.Effects = DragDropEffects.None;
                if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effects = DragDropEffects.Copy;
                e.Handled = true;
            };
            Drop += (sender, e) =>
            {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files == null) return;
                if (ManualReorder.TryDrop(box, shortcuts, files, e, panel)) return;

                panel.Change(() => { foreach (var file in files) panel.Folders.Add(box.Name, file); });
            };
        }
    }
}
