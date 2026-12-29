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

        public BoxSetting Clone()
        {
            return (BoxSetting)MemberwiseClone();
        }
    }
}
