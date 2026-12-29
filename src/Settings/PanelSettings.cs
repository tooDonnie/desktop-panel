using System.Collections.Generic;
using System.Linq;

namespace DesktopPanel
{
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
            copy.Boxes = Boxes.Select(box => box.Clone()).ToList();
            return copy;
        }
    }
}
