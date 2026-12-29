using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace DesktopPanel
{
    public static class PanelStyle
    {
        static ResourceDictionary theme;

        public static void Apply(FrameworkElement element, PanelSettings settings)
        {
            if (theme == null)
            {
                using (var xaml = Assembly.GetExecutingAssembly().GetManifestResourceStream("Theme.xaml"))
                {
                    theme = (ResourceDictionary)XamlReader.Load(xaml);
                }
            }
            element.Resources.MergedDictionaries.Clear();
            element.Resources.MergedDictionaries.Add(theme);
            element.Resources["Accent"] = PanelTheme.Fill(settings.Accent);
        }

        public static TextBlock Glyph(string code, double size)
        {
            return new TextBlock { Text = code, FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = size };
        }

        public static MenuItem Item(string glyph, string header, System.Action action)
        {
            var item = new MenuItem { Header = header, Icon = Glyph(glyph, 14) };
            item.Click += (sender, e) => action();
            return item;
        }
    }
}
