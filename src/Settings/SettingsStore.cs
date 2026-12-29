using System;
using System.IO;
using System.Xml.Serialization;

namespace DesktopPanel
{
    public static class SettingsStore
    {
        static readonly string FilePath = Path.Combine(AppInfo.DataFolder, "settings.xml");

        public static PanelSettings Load()
        {
            var settings = Read();
            if (UnsortedBox.AddOnce(settings)) Save(settings);
            return settings;
        }

        static PanelSettings Read()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    using (var file = File.OpenRead(FilePath)) return (PanelSettings)new XmlSerializer(typeof(PanelSettings)).Deserialize(file);
                }
                catch (InvalidOperationException)
                {
                    File.Copy(FilePath, FilePath + ".bad", true);
                }
            }
            var defaults = new PanelSettings { Boxes = PanelSettings.DefaultBoxes() };
            if (!File.Exists(FilePath)) Save(defaults);
            return defaults;
        }

        public static void Save(PanelSettings settings)
        {
            Directory.CreateDirectory(AppInfo.DataFolder);
            using (var file = File.Create(FilePath)) new XmlSerializer(typeof(PanelSettings)).Serialize(file, settings);
        }
    }
}
