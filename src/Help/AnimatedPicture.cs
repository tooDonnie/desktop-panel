using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace DesktopPanel
{
    // Image alone shows just the first frame
    public class AnimatedPicture : Image
    {
        readonly BitmapDecoder gif;
        readonly RenderTargetBitmap screen;
        readonly DispatcherTimer timer = new DispatcherTimer();
        int next;

        public AnimatedPicture(Stream stream)
        {
            gif = new GifBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            var first = gif.Frames[0];
            screen = new RenderTargetBitmap(first.PixelWidth, first.PixelHeight, 96, 96, PixelFormats.Pbgra32);
            Source = screen;
            ShowNext();

            timer.Tick += (sender, e) => ShowNext();
            Loaded += (sender, e) => timer.Start();
            Unloaded += (sender, e) => timer.Stop();
        }

        // frames hold only what changed, so draw on top
        void ShowNext()
        {
            var frame = gif.Frames[next];
            var data = (BitmapMetadata)frame.Metadata;
            var left = Convert.ToInt32(data.GetQuery("/imgdesc/Left"));
            var top = Convert.ToInt32(data.GetQuery("/imgdesc/Top"));

            var visual = new DrawingVisual();
            using (var drawing = visual.RenderOpen()) drawing.DrawImage(frame, new Rect(left, top, frame.PixelWidth, frame.PixelHeight));
            screen.Render(visual);

            var hundredths = Convert.ToInt32(data.GetQuery("/grctlext/Delay"));
            timer.Interval = TimeSpan.FromMilliseconds(hundredths * 10);
            next = (next + 1) % gif.Frames.Count;
        }
    }
}
