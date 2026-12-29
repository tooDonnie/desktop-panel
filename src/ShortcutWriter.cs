using System;
using System.IO;
using System.Reflection;

namespace DesktopPanel
{
    public static class ShortcutWriter
    {
        public static void Write(string path, string target, string arguments)
        {
            var type = Type.GetTypeFromProgID("WScript.Shell");
            var shell = Activator.CreateInstance(type);
            var link = type.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { path });
            Set(link, "TargetPath", target);
            Set(link, "Arguments", arguments);
            Set(link, "WorkingDirectory", Path.GetDirectoryName(target));
            link.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
        }

        static void Set(object link, string property, string value)
        {
            link.GetType().InvokeMember(property, BindingFlags.SetProperty, null, link, new object[] { value });
        }
    }
}
