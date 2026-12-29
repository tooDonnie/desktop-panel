using System;
using System.Windows;

namespace DesktopPanel
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            if (args.Length == 2 && args[0] == "--render")
            {
                var preview = new PanelWindow();
                preview.Refresh();
                PanelRender.SaveToPng(preview, args[1]);
                return;
            }

            var startHidden = args.Length == 1 && args[0] == "--background";

            using (var instance = new SingleInstance())
            {
                if (!instance.IsFirst)
                {
                    if (!startHidden) instance.SignalFirst();
                    return;
                }

                Run(instance, startHidden);
            }
        }

        static void Run(SingleInstance instance, bool startHidden)
        {
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            var window = new PanelWindow();
            window.Refresh();

            Action showMenu = () => TrayMenu.ShowAtCursor(TrayMenu.Build(window.Settings, window.Toggle, window.OpenSettings, app.Shutdown));

            using (new PanelTrayIcon(window.Toggle, showMenu))
            {
                instance.Signaled += () => app.Dispatcher.BeginInvoke(new Action(window.Toggle));
                if (!startHidden) window.Toggle();
                app.Run();
            }
        }
    }
}
