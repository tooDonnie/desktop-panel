namespace DesktopPanel
{
    public class BoxColors
    {
        public readonly string Fill, Line, Title, Label;

        public BoxColors(BoxSetting box, PanelSettings theme)
        {
            Fill = box.FillColor ?? theme.BoxFill;
            Line = box.LineColor ?? theme.BoxBorder;
            Title = box.TitleColor ?? theme.TitleText;
            Label = box.LabelColor ?? theme.Text;
        }
    }
}
