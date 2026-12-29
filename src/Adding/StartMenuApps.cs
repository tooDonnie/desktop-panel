using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DesktopPanel
{
    public static class StartMenuApps
    {
        public static List<string> Find()
        {
            var mine = Read(Environment.SpecialFolder.Programs);
            var shared = Read(Environment.SpecialFolder.CommonPrograms);

            return mine.Concat(shared)
                .GroupBy(path => Path.GetFileNameWithoutExtension(path), StringComparer.CurrentCultureIgnoreCase)
                .Where(group => group.Key.IndexOf("uninstall", StringComparison.OrdinalIgnoreCase) < 0)
                .OrderBy(group => group.Key, StringComparer.CurrentCultureIgnoreCase)
                .Select(group => group.First())
                .ToList();
        }

        static IEnumerable<string> Read(Environment.SpecialFolder folder)
        {
            var root = Environment.GetFolderPath(folder);
            if (!Directory.Exists(root)) return new string[0];

            try
            {
                return Directory.GetFiles(root, "*.*", SearchOption.AllDirectories)
                    .Where(path => path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".url", StringComparison.OrdinalIgnoreCase));
            }
            catch (UnauthorizedAccessException)
            {
                return new string[0];
            }
        }
    }
}
