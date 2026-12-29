using System.Windows.Controls;

namespace DesktopPanel
{
    public static class SortMenu
    {
        public static MenuItem Build(PanelWindow panel, BoxSetting box)
        {
            var sort = new MenuItem { Header = "Sort", Icon = PanelStyle.Glyph("\uE8CB", 14) };
            sort.Items.Add(Choice(panel, box, BoxSort.Alphabetical, "A to Z"));
            sort.Items.Add(Choice(panel, box, BoxSort.Manual, "Manual, drag to reorder"));
            sort.Items.Add(Choice(panel, box, BoxSort.Newest, "Newest first"));
            return sort;
        }

        static MenuItem Choice(PanelWindow panel, BoxSetting box, BoxSort sort, string text)
        {
            var item = new MenuItem { Header = text, IsCheckable = true, IsChecked = box.Sort == sort };
            item.Click += (sender, e) => panel.ChangeAndSave(() =>
            {
                var shown = BoxSorting.Apply(box, panel.Folders.Shortcuts(box.Name));
                BoxSorting.Use(box, sort, shown);
            });
            return item;
        }
    }
}
