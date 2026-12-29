using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace DesktopPanel
{
    public class PanelTrayIcon : IDisposable
    {
        readonly NotifyIcon icon;

        public PanelTrayIcon(Action toggle, Action showMenu)
        {
            icon = new NotifyIcon
            {
                Text = "Desktop Panel",
                Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location),
                Visible = true,
            };
            icon.MouseUp += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left) toggle();
                if (e.Button == MouseButtons.Right) showMenu();
            };
        }

        public void Dispose()
        {
            icon.Visible = false;
            icon.Dispose();
        }
    }
}
