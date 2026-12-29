using System;
using System.Windows;
using System.Windows.Controls;

namespace DesktopPanel
{
    public class BoxColorsWindow : DarkWindow
    {
        readonly PanelWindow panel;
        readonly BoxSetting box;
        readonly BoxSetting before;
        bool keep;

        public BoxColorsWindow(PanelWindow panel, BoxSetting box) : base(box.Name + " colors", panel.Settings)
        {
            this.panel = panel;
            this.box = box;
            before = box.Clone();
            Owner = panel;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var shown = new BoxColors(box, panel.Settings);
            var body = new StackPanel { Margin = new Thickness(14, 0, 14, 10) };
            body.Children.Add(Row("Box fill", shown.Fill, value => box.FillColor = value));
            body.Children.Add(Row("Box lines", shown.Line, value => box.LineColor = value));
            body.Children.Add(Row("Title", shown.Title, value => box.TitleColor = value));
            body.Children.Add(Row("Labels", shown.Label, value => box.LabelColor = value));
            body.Children.Add(Buttons());
            SetBody(body);

            Closed += (sender, e) =>
            {
                if (!keep) Restore();
                panel.Refresh();
            };
        }

        UIElement Row(string label, string value, Action<string> set)
        {
            var field = new ColorField(value, chosen => { set(chosen); panel.Refresh(); });
            return SettingsControls.Row(label, field);
        }

        UIElement Buttons()
        {
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
            buttons.Children.Add(SettingsControls.SmallButton("Use theme colors", UseTheme));
            buttons.Children.Add(SettingsControls.SmallButton("Cancel", Close));
            buttons.Children.Add(SettingsControls.SmallButton("Save", Save));
            return buttons;
        }

        void UseTheme()
        {
            box.FillColor = box.LineColor = box.TitleColor = box.LabelColor = null;
            Save();
        }

        void Save()
        {
            keep = true;
            panel.ChangeAndSave(() => { });
            Close();
        }

        void Restore()
        {
            box.FillColor = before.FillColor;
            box.LineColor = before.LineColor;
            box.TitleColor = before.TitleColor;
            box.LabelColor = before.LabelColor;
        }
    }
}
