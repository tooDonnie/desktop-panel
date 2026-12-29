using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;

namespace DesktopPanel
{
    public class AddWindow : DarkWindow
    {
        public List<string> Picked = new List<string>();

        readonly Dictionary<CheckBox, string> rows = new Dictionary<CheckBox, string>();

        public AddWindow(IEnumerable<string> apps, PanelSettings settings) : base("Add apps or files", settings)
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var search = new TextBox { Margin = new Thickness(0, 0, 0, 8) };
            search.TextChanged += (sender, e) => Filter(search.Text);
            Loaded += (sender, e) => search.Focus();

            var list = new StackPanel();
            foreach (var app in apps) list.Children.Add(BuildRow(app));

            var body = new StackPanel { Width = 340, Margin = new Thickness(14, 0, 14, 12) };
            body.Children.Add(new TextBlock { Text = "Search your apps, or browse for any file.", Margin = new Thickness(0, 0, 0, 6) });
            body.Children.Add(search);
            body.Children.Add(new ScrollViewer { Content = list, Height = 320, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            body.Children.Add(BuildButtons());
            SetBody(body);
        }

        CheckBox BuildRow(string app)
        {
            var icon = new Image { Width = 20, Height = 20, Margin = new Thickness(0, 0, 8, 0) };
            // icons are slow, window shows first
            Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => icon.Source = ShellIcon.Load(app, 20)));

            var content = new StackPanel { Orientation = Orientation.Horizontal };
            content.Children.Add(icon);
            content.Children.Add(new TextBlock { Text = Path.GetFileNameWithoutExtension(app), VerticalAlignment = VerticalAlignment.Center });

            var row = new CheckBox { Content = content, Margin = new Thickness(0, 2, 0, 2), Foreground = Foreground };
            rows[row] = app;
            return row;
        }

        UIElement BuildButtons()
        {
            var browse = new Button { Content = "Browse...", HorizontalAlignment = HorizontalAlignment.Left };
            browse.Click += (sender, e) => Browse();
            var add = new Button { Content = "Add", IsDefault = true, Width = 80, HorizontalAlignment = HorizontalAlignment.Right };
            add.Click += (sender, e) => Accept(Checked());

            var buttons = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            buttons.Children.Add(browse);
            buttons.Children.Add(add);
            return buttons;
        }

        void Filter(string wanted)
        {
            foreach (var row in rows)
            {
                var name = Path.GetFileNameWithoutExtension(row.Value);
                var found = name.IndexOf(wanted, StringComparison.CurrentCultureIgnoreCase) >= 0;
                row.Key.Visibility = found ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        IEnumerable<string> Checked()
        {
            return rows.Where(row => row.Key.IsChecked == true).Select(row => row.Value);
        }

        void Browse()
        {
            // keeps a picked shortcut as is
            var dialog = new OpenFileDialog { Multiselect = true, DereferenceLinks = false, Title = "Add to panel" };
            if (dialog.ShowDialog(this) == true) Accept(Checked().Concat(dialog.FileNames));
        }

        void Accept(IEnumerable<string> files)
        {
            Picked = files.ToList();
            DialogResult = true;
        }
    }
}
