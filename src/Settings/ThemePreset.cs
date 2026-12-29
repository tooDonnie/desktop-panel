namespace DesktopPanel
{
    public class ThemePreset
    {
        public string Name;
        public string Background, Border, BoxFill, BoxBorder, TitleText, Text, Accent;
        public int Opacity;

        public static readonly ThemePreset[] All =
        {
            new ThemePreset { Name = "Default", Background = "#1C1C1C", Border = "#3D3D3D", BoxFill = "#252525", BoxBorder = "#333333", TitleText = "#F2F2F2", Text = "#E4E4E4", Accent = "#E79AD0", Opacity = 97 },
            new ThemePreset { Name = "Dino", Background = "#17121F", Border = "#6B3F68", BoxFill = "#211A2D", BoxBorder = "#342945", TitleText = "#9FEFFF", Text = "#F1EAF5", Accent = "#E79AD0", Opacity = 97 },
            new ThemePreset { Name = "Midnight", Background = "#0F1117", Border = "#2E3650", BoxFill = "#171B26", BoxBorder = "#252C3F", TitleText = "#C9D4FF", Text = "#DCE0EC", Accent = "#7C93FF", Opacity = 97 },
            new ThemePreset { Name = "Forest", Background = "#121815", Border = "#2F4438", BoxFill = "#19221D", BoxBorder = "#26352C", TitleText = "#CDEBD6", Text = "#DFE8E2", Accent = "#6FCF97", Opacity = 97 },
            new ThemePreset { Name = "Ember", Background = "#1A1513", Border = "#4A352C", BoxFill = "#241D1A", BoxBorder = "#382B25", TitleText = "#FFD9C2", Text = "#EFE6E1", Accent = "#FF8A5C", Opacity = 97 },
            new ThemePreset { Name = "Paper", Background = "#F3F1EC", Border = "#D5CFC3", BoxFill = "#FFFFFF", BoxBorder = "#E3DED3", TitleText = "#2B2A27", Text = "#33322F", Accent = "#C2603F", Opacity = 98 },
            new ThemePreset { Name = "Glass", Background = "#000000", Border = "#5A5A5A", BoxFill = "#14FFFFFF", BoxBorder = "#30FFFFFF", TitleText = "#FFFFFF", Text = "#FFFFFF", Accent = "#8FD3FF", Opacity = 62 },
        };

        public static ThemePreset From(string name, PanelSettings settings)
        {
            return new ThemePreset
            {
                Name = name,
                Background = settings.Background,
                Border = settings.Border,
                BoxFill = settings.BoxFill,
                BoxBorder = settings.BoxBorder,
                TitleText = settings.TitleText,
                Text = settings.Text,
                Accent = settings.Accent,
                Opacity = settings.Opacity,
            };
        }

        public void ApplyTo(PanelSettings settings)
        {
            settings.Background = Background;
            settings.Border = Border;
            settings.BoxFill = BoxFill;
            settings.BoxBorder = BoxBorder;
            settings.TitleText = TitleText;
            settings.Text = Text;
            settings.Accent = Accent;
            settings.Opacity = Opacity;
        }
    }
}
