using System;
using System.ComponentModel;
using System.IO;
using System.Windows;

namespace DesktopPanel
{
    public static class LaunchFailure
    {
        const int Cancelled = 1223;

        public static void Show(PanelWindow panel, string shortcut, Exception error)
        {
            if (ShortcutTarget.Missing(shortcut))
            {
                OfferRemove(panel, shortcut);
                return;
            }

            // user said no to an admin prompt
            var win32 = error as Win32Exception;
            if (win32 != null && win32.NativeErrorCode == Cancelled) return;

            MessageBox.Show(error.Message, AppInfo.Name);
        }

        static void OfferRemove(PanelWindow panel, string shortcut)
        {
            var name = Path.GetFileNameWithoutExtension(shortcut);
            var text = name + " isn't there anymore. It was moved or deleted.\n\nRemove it from the panel?";
            var answer = MessageBox.Show(text, AppInfo.Name, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
            if (answer == MessageBoxResult.Yes && File.Exists(shortcut)) panel.Change(() => panel.Folders.Remove(shortcut));
        }
    }
}
