using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace DesktopPanel
{
    // text to paste into an AI chat
    public static class ThemePrompt
    {
        const string Intro = @"Make a color theme for Desktop Panel, a launcher with boxes of app icons.
Match the look I describe or show in a picture.

Background   the panel behind the boxes
Border       the line around the panel
BoxFill      inside of each box
BoxBorder    the line around each box
TitleText    box titles
Text         names under the icons
Accent       pin, sliders, hover and the Save button. Dark text sits on it, so keep it light or bright
Opacity      how solid the panel is, 20 to 100

Colors are #RRGGBB, or #AARRGGBB for see through ones. Keep text easy to read on BoxFill.
Reply with only the file, in this exact format. I save it as <theme name>.theme and import it.
The values below are my current theme.
";

        public static string Build(ThemePreset current)
        {
            var text = new StringWriter();
            // a declaration would claim the wrong encoding
            var options = new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true };
            var noNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            using (var xml = XmlWriter.Create(text, options)) new XmlSerializer(typeof(ThemePreset)).Serialize(xml, current, noNamespaces);
            return Intro + "\r\n" + text;
        }
    }
}
