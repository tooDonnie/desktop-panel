using System.Windows;
using System.Windows.Controls;

namespace DesktopPanel
{
    public class HelpWindow : DarkWindow
    {
        static HelpWindow open;

        static readonly string[][] Topics =
        {
            new[] { "Open the panel", "Click it on the taskbar or by the clock. Esc or a click elsewhere closes it." },
            new[] { "Add an icon", "Drag an app, file or shortcut onto a box." },
            new[] { "Add from the Start menu", "Right click the app there, Open file location, then drag it from that window." },
            new[] { "Move an icon", "Drag it to another box, or right click it and pick Move to." },
            new[] { "Remove an icon", "Right click it, Remove from panel. The app or file stays on your PC." },
            new[] { "Arrange without it closing", "Right click an empty spot and turn on Keep open." },
            new[] { "Move the panel", "Click the lock in its corner, pick Move panel, drag it, click the lock again. Right click, Reset position puts it back." },
            new[] { "Arrange boxes", "Click the lock, pick Edit boxes, then drag a box by its title. Drop spots appear and show its name. Drop anywhere else to cancel." },
            new[] { "Resize a box", "Click the lock, pick Edit boxes, then use the + on a box side. Hover it for \u2212." },
            new[] { "Add, rename or hide a box", "Right click a box." },
            new[] { "Change the look and boxes", "Right click, Settings." },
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

            var body = new StackPanel { Width = 380, Margin = new Thickness(14, 0, 14, 6) };
            foreach (var topic in Topics)
            {
                var text = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
                var title = new TextBlock { Text = topic[0], FontWeight = FontWeights.SemiBold };
                title.SetResourceReference(TextBlock.ForegroundProperty, "Accent");
                text.Children.Add(title);
                text.Children.Add(new TextBlock { Text = topic[1], TextWrapping = TextWrapping.Wrap });
                body.Children.Add(text);
            }
            SetBody(body);
        }
    }
}
