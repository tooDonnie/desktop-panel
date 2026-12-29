using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Xml.Serialization;
using Microsoft.VisualBasic.FileIO;

namespace DesktopPanel
{
    // one file per saved theme
    public class ThemeStore
    {
        public const string Extension = ".theme";

        readonly string folder;

        public ThemeStore(string folder)
        {
            this.folder = folder;
        }

        public List<ThemePreset> Load()
        {
            if (!Directory.Exists(folder)) return new List<ThemePreset>();

            return Directory.GetFiles(folder, "*" + Extension)
                .Select(path => Read(path))
                .Where(theme => theme != null)
                .OrderBy(theme => theme.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public bool Has(string name)
        {
            return File.Exists(PathFor(name));
        }

        public void Save(ThemePreset theme)
        {
            Directory.CreateDirectory(folder);
            Write(theme, PathFor(theme.Name));
        }

        public void Delete(string name)
        {
            FileSystem.DeleteFile(PathFor(name), UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
        }

        // never overwrites or shadows a built in
        public string FreeName(string wanted)
        {
            var name = wanted;
            for (var number = 2; Has(name) || IsBuiltIn(name); number++) name = wanted + " (" + number + ")";
            return name;
        }

        public static bool IsBuiltIn(string name)
        {
            return ThemePreset.All.Any(theme => string.Equals(theme.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public static void Write(ThemePreset theme, string path)
        {
            using (var file = File.Create(path)) new XmlSerializer(typeof(ThemePreset)).Serialize(file, theme);
        }

        // null when its not a theme, named after the file
        public static ThemePreset Read(string path)
        {
            try
            {
                using (var file = File.OpenRead(path))
                {
                    var theme = (ThemePreset)new XmlSerializer(typeof(ThemePreset)).Deserialize(file);
                    var colors = new[] { theme.Background, theme.Border, theme.BoxFill, theme.BoxBorder, theme.TitleText, theme.Text, theme.Accent };
                    if (!colors.All(IsColor)) return null;

                    theme.Name = Path.GetFileNameWithoutExtension(path);
                    theme.Opacity = Math.Max(20, Math.Min(100, theme.Opacity));
                    return theme;
                }
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        static bool IsColor(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return false;

            try
            {
                ColorConverter.ConvertFromString(hex);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        string PathFor(string name)
        {
            return Path.Combine(folder, name + Extension);
        }
    }
}
