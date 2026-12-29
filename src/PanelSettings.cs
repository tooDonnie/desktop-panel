using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace DesktopPanel
{
    public class BoxSetting
    {
        public string Name;
        public int Column;
        public int IconsAcross = 3;
        // zero means fit the icons
        public int Rows;
    }

    public class PanelSettings
    {
        public string Background = "#1C1C1C";
        public string Border = "#3D3D3D";
        public string BoxFill = "#252525";
        public string BoxBorder = "#333333";
        public string TitleText = "#F2F2F2";
        public string Text = "#E4E4E4";
        public string Accent = "#E79AD0";
        public int Opacity = 97;
        public int MaxRows = 5;
        public int IconSize = 40;
        public string Font = "Segoe UI";
        public List<BoxSetting> Boxes = new List<BoxSetting>();

        public static List<BoxSetting> DefaultBoxes()
        {
            return new List<BoxSetting>
            {
                new BoxSetting { Name = "Games", Column = 1 },
                new BoxSetting { Name = "Apps", Column = 2, IconsAcross = 6 },
                new BoxSetting { Name = "Dev", Column = 3 },
                new BoxSetting { Name = "Plans", Column = 4 },
                new BoxSetting { Name = "Tickets", Column = 4 },
                new BoxSetting { Name = "My Tools", Column = 4 },
            };
        }

        public PanelSettings Clone()
        {
            var copy = (PanelSettings)MemberwiseClone();
            copy.Boxes = Boxes.Select(box => new BoxSetting { Name = box.Name, Column = box.Column, IconsAcross = box.IconsAcross, Rows = box.Rows }).ToList();
            return copy;
        }
    }

    public static class SettingsStore
    {
        static readonly string FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DesktopPanel", "settings.xml");

        public static PanelSettings Load()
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
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            using (var file = File.Create(FilePath)) new XmlSerializer(typeof(PanelSettings)).Serialize(file, settings);
        }
    }
}
