using System;
using System.IO;
using System.Reflection;

namespace DesktopPanel
{
    public static class AutoStart
    {
        static readonly string Link = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Desktop Panel.lnk");

        public static bool Enabled
        {
            get { return File.Exists(Link); }
            set
            {
                if (value) ShortcutWriter.Write(Link, Assembly.GetExecutingAssembly().Location, "--background");
                else File.Delete(Link);
            }
        }
    }
}
