using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace DesktopPanel
{
    public static class NamePrompt
    {
        // null when cancelled or invalid
        public static string Ask(Window owner, PanelSettings settings, string title, string current)
        {
            var dialog = new PromptWindow(title, settings, current) { Owner = owner };
            if (dialog.ShowDialog() != true) return null;

            var name = dialog.Value.Trim().TrimEnd('.');
            if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
            return name;
        }

        class PromptWindow : DarkWindow
        {
            readonly TextBox input;

            public PromptWindow(string title, PanelSettings settings, string current) : base(title, settings)
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
                input = new TextBox { Text = current, Width = 260, Margin = new Thickness(0, 0, 0, 10) };
                var accept = new Button { Content = "OK", IsDefault = true, Width = 80, HorizontalAlignment = HorizontalAlignment.Right };
                accept.Click += (sender, e) => DialogResult = true;

                var body = new StackPanel { Margin = new Thickness(14, 0, 14, 14) };
                body.Children.Add(input);
                body.Children.Add(accept);
                SetBody(body);

                Loaded += (sender, e) => { input.Focus(); input.SelectAll(); };
            }

            public string Value
            {
                get { return input.Text; }
            }
        }
    }
}
