using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DesktopPanel
{
    public class BoxList : StackPanel
    {
        readonly PanelWindow panel;
        readonly Window owner;

        public BoxList(PanelWindow panel, Window owner)
        {
            this.panel = panel;
            this.owner = owner;
            Build();
        }

        void Build()
        {
            Children.Clear();
            Children.Add(new TextBlock { Text = "Name, column, icons across", Foreground = PanelTheme.Fill("#8A8A8A"), Margin = new Thickness(0, 0, 0, 8) });

            foreach (var box in panel.Settings.Boxes) Children.Add(BuildRow(box));

            Children.Add(SettingsControls.SmallButton("Add box", Add));
        }

        UIElement BuildRow(BoxSetting box)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(new TextBlock { Text = box.Name, Width = 100, VerticalAlignment = VerticalAlignment.Center });
            row.Children.Add(Number(box.Column, Math.Max(6, box.Column), value => box.Column = value));
            row.Children.Add(Number(box.IconsAcross, 10, value => box.IconsAcross = value));
            row.Children.Add(IconButton("\uE70E", "Move up", () => Move(box, -1)));
            row.Children.Add(IconButton("\uE70D", "Move down", () => Move(box, 1)));
            row.Children.Add(IconButton("\uE8AC", "Rename", () => Rename(box)));
            // folder stays on disk
            row.Children.Add(IconButton("\uED1A", "Hide", () => { panel.Settings.Boxes.Remove(box); Redraw(); }));
            return row;
        }

        static Button IconButton(string glyph, string tip, Action click)
        {
            var button = new Button { Content = PanelStyle.Glyph(glyph, 12), ToolTip = tip, Margin = new Thickness(0, 0, 4, 4), Padding = new Thickness(8, 6, 8, 6) };
            button.Click += (sender, e) => click();
            return button;
        }

        UIElement Number(int current, int max, Action<int> apply)
        {
            var choice = new ComboBox { ItemsSource = Enumerable.Range(1, max), SelectedItem = current, Width = 52, Margin = new Thickness(0, 0, 6, 4) };
            choice.SelectionChanged += (sender, e) => { apply((int)choice.SelectedItem); panel.Refresh(); };
            return choice;
        }

        void Move(BoxSetting box, int step)
        {
            var boxes = panel.Settings.Boxes;
            var index = boxes.IndexOf(box) + step;
            if (index < 0 || index >= boxes.Count) return;

            boxes.Remove(box);
            boxes.Insert(index, box);
            Redraw();
        }

        void Add()
        {
            if (BoxEditor.Add(panel, owner, 1) != null) Redraw();
        }

        void Rename(BoxSetting box)
        {
            if (BoxEditor.Rename(panel, owner, box)) Redraw();
        }

        void Redraw()
        {
            Build();
            panel.Refresh();
        }
    }
}
