using System.Collections.Generic;

namespace DesktopPanel
{
    public class BoxSetting
    {
        public string Name;
        public int Column;
        public int IconsAcross = 3;
        // zero means fit the icons
        public int Rows;
        public bool AddTile;
        public BoxSort Sort;
        // null follows the theme
        public string FillColor, LineColor, TitleColor, LabelColor;
        // file names, only for manual
        public List<string> Order = new List<string>();

        public BoxSetting Clone()
        {
            return (BoxSetting)MemberwiseClone();
        }
    }
}
