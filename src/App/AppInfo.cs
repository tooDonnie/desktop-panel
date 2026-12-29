using System;
using System.IO;

namespace DesktopPanel
{
    public static class AppInfo
    {
        public const string Name = "Desktop Panel";

        public static readonly string DataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopPanel");

        // one subfolder per box
        public static readonly string ShortcutsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Shortcuts");
    }
}
