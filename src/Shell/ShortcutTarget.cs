using System;
using System.IO;
using System.Reflection;

namespace DesktopPanel
{
    public static class ShortcutTarget
    {
        // store apps have no path, so never missing
        public static bool Missing(string shortcut)
        {
            if (!File.Exists(shortcut)) return true;
            if (!string.Equals(Path.GetExtension(shortcut), ".lnk", StringComparison.OrdinalIgnoreCase)) return false;

            var target = Read(shortcut);
            return target.Length > 0 && !File.Exists(target) && !Directory.Exists(target);
        }

        static string Read(string shortcut)
        {
            var type = Type.GetTypeFromProgID("WScript.Shell");
            var shell = Activator.CreateInstance(type);
            var link = type.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcut });
            return (string)link.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, link, null);
        }
    }
}
