namespace DesktopPanel
{
    public class ThemePreset
    {
        public string Name;
        string background, border, boxFill, boxBorder, title, text, accent;
        int opacity;

        public static readonly ThemePreset[] All =
        {
            new ThemePreset { Name = "Default", background = "#1C1C1C", border = "#3D3D3D", boxFill = "#252525", boxBorder = "#333333", title = "#F2F2F2", text = "#E4E4E4", accent = "#E79AD0", opacity = 97 },
            new ThemePreset { Name = "Dino", background = "#17121F", border = "#6B3F68", boxFill = "#211A2D", boxBorder = "#342945", title = "#9FEFFF", text = "#F1EAF5", accent = "#E79AD0", opacity = 97 },
            new ThemePreset { Name = "Midnight", background = "#0F1117", border = "#2E3650", boxFill = "#171B26", boxBorder = "#252C3F", title = "#C9D4FF", text = "#DCE0EC", accent = "#7C93FF", opacity = 97 },
            new ThemePreset { Name = "Forest", background = "#121815", border = "#2F4438", boxFill = "#19221D", boxBorder = "#26352C", title = "#CDEBD6", text = "#DFE8E2", accent = "#6FCF97", opacity = 97 },
            new ThemePreset { Name = "Ember", background = "#1A1513", border = "#4A352C", boxFill = "#241D1A", boxBorder = "#382B25", title = "#FFD9C2", text = "#EFE6E1", accent = "#FF8A5C", opacity = 97 },
            new ThemePreset { Name = "Paper", background = "#F3F1EC", border = "#D5CFC3", boxFill = "#FFFFFF", boxBorder = "#E3DED3", title = "#2B2A27", text = "#33322F", accent = "#C2603F", opacity = 98 },
            new ThemePreset { Name = "Glass", background = "#000000", border = "#5A5A5A", boxFill = "#14FFFFFF", boxBorder = "#30FFFFFF", title = "#FFFFFF", text = "#FFFFFF", accent = "#8FD3FF", opacity = 62 },
        };

        public void ApplyTo(PanelSettings settings)
        {
            settings.Background = background;
            settings.Border = border;
            settings.BoxFill = boxFill;
            settings.BoxBorder = boxBorder;
            settings.TitleText = title;
            settings.Text = text;
            settings.Accent = accent;
            settings.Opacity = opacity;
        }
    }
}
