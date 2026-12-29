using System;
using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DesktopPanel
{
    public static class PanelRender
    {
        public static void SaveToPng(Window window, string path)
        {
            var content = (FrameworkElement)window.Content;
            window.Content = null;
            content.Resources = window.Resources;
            // detached content loses these
            TextElement.SetForeground(content, window.Foreground);
            TextElement.SetFontFamily(content, window.FontFamily);
            content.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            content.Arrange(new Rect(content.DesiredSize));
            content.UpdateLayout();

            var bitmap = new RenderTargetBitmap((int)Math.Ceiling(content.ActualWidth), (int)Math.Ceiling(content.ActualHeight), 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(content);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var file = File.Create(path)) encoder.Save(file);
        }
    }
}
