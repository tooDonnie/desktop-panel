using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DesktopPanel
{
    public class HelpWindow : DarkWindow
    {
        static HelpWindow open;

        // title, text, picture or null
        static readonly string[][] Topics =
        {
            new[] { "Find it", "The panel lives by the clock. Can't see its icon? Click the ^ arrow, it is in the hidden icons. Drag it next to the clock to keep it in sight.", "tray.png" },
            new[] { "Open and add", "Click the icon, then + in Unsorted. Search your apps, tick them and press Add. Browse finds any other file. Esc or a click elsewhere closes the panel.", "demo.gif" },
            new[] { "Sort them", "Drag an icon to another box, or right click it and pick Move to. Remove from panel keeps the app or file on your PC.", null },
            new[] { "Arrange boxes", "Click the lock, pick Edit boxes. Drag a box by its title and drop it on a spot. The + on a side makes it bigger, hover it for \u2212. Click the lock when done.", "edit.png" },
            new[] { "Move the panel", "Click the lock, pick Move panel, drag it, click the lock again. Right click, Reset position puts it back.", null },
            new[] { "Boxes and looks", "Right click a box to add, rename or hide one. Right click, Settings changes colors, size and font. Keep open stops the panel closing.", null },
        };

        public static void Open(PanelSettings settings)
        {
            if (open == null)
            {
                open = new HelpWindow(settings);
                open.Closed += (sender, e) => open = null;
                open.Show();
            }
            open.Activate();
        }

        HelpWindow(PanelSettings settings) : base("How to use", settings)
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            var width = Math.Min(900, SystemParameters.WorkArea.Width - 80);
            var body = new StackPanel { Width = width, Margin = new Thickness(14, 0, 14, 6) };
            foreach (var topic in Topics) body.Children.Add(BuildTopic(topic[0], topic[1], topic[2]));

            var room = SystemParameters.WorkArea.Height - 120;
            SetBody(new ScrollViewer { Content = body, MaxHeight = room, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        }

        static UIElement BuildTopic(string title, string text, string picture)
        {
            var heading = new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, FontSize = 19 };
            heading.SetResourceReference(TextBlock.ForegroundProperty, "Accent");

            var topic = new StackPanel { Margin = new Thickness(0, 0, 0, 16) };
            topic.Children.Add(heading);
            topic.Children.Add(new TextBlock { Text = text, FontSize = 15, TextWrapping = TextWrapping.Wrap });
            if (picture != null) topic.Children.Add(BuildPicture(picture));
            return topic;
        }

        static UIElement BuildPicture(string name)
        {
            var image = Load(name);
            image.Stretch = Stretch.Uniform;
            image.StretchDirection = StretchDirection.DownOnly;
            image.MaxHeight = 525;
            image.Margin = new Thickness(0, 8, 0, 0);
            RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
            return image;
        }

        static Image Load(string name)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            {
                if (name.EndsWith(".gif")) return new AnimatedPicture(stream);

                var source = new BitmapImage();
                source.BeginInit();
                source.CacheOption = BitmapCacheOption.OnLoad;
                source.StreamSource = stream;
                source.EndInit();
                return new Image { Source = source };
            }
        }
    }
}
