using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;

namespace DesktopPanel
{
    public static class TrayMenu
    {
        public static ContextMenu Build(PanelSettings settings, Action toggle, Action openSettings, Action exit)
        {
            var header = new TextBlock
            {
                Text = "Desktop Panel",
                FontStyle = FontStyles.Italic,
                Foreground = Brushes.Gray,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 6, 0, 4),
            };

            var startup = new MenuItem { Header = "Start with Windows", IsCheckable = true, IsChecked = AutoStart.Enabled, Icon = PanelStyle.Glyph("\uE7E8", 14) };
            startup.Click += (sender, e) => AutoStart.Enabled = startup.IsChecked;

            var menu = new ContextMenu();
            PanelStyle.Apply(menu, settings);
            menu.Items.Add(header);
            menu.Items.Add(new Separator());
            menu.Items.Add(PanelStyle.Item("\uE8A7", "Open", toggle));
            menu.Items.Add(startup);
            menu.Items.Add(PanelStyle.Item("\uE897", "How to use", () => HelpWindow.Open(settings)));
            menu.Items.Add(new Separator());
            menu.Items.Add(PanelStyle.Item("\uE713", "Settings", openSettings));
            menu.Items.Add(PanelStyle.Item("\uE711", "Exit", exit));
            return menu;
        }

        public static void ShowAtCursor(ContextMenu menu)
        {
            // else outside clicks dont close it
            menu.Opened += (sender, e) =>
            {
                var source = (HwndSource)PresentationSource.FromVisual(menu);
                if (source != null) SetForegroundWindow(source.Handle);
            };
            menu.Placement = PlacementMode.MousePoint;
            menu.IsOpen = true;
        }

        [DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr window);
    }
}
