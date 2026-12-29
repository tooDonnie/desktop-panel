using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;

namespace DesktopPanel
{
    public static class TrayMenu
    {
        public static ContextMenu Build(PanelSettings settings, Action toggle, Action openSettings, Action exit)
        {
            // a separator skips the icon column, so it centers
            var header = new Separator { Tag = AppInfo.Name + " " + AppInfo.Version };
            header.SetResourceReference(FrameworkElement.StyleProperty, "MenuTitle");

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
            menu.Items.Add(PanelStyle.Item("\uE774", "Updates on GitHub", ProjectPage.Open));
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
