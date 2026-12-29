using System;
using System.Windows;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace DesktopPanel
{
    public static class AutoHide
    {
        public static void Attach(Window window, Func<bool> staysOpen, Action hide)
        {
            window.Deactivated += (sender, e) =>
            {
                if (staysOpen()) return;

                // Explorer drags steal focus first
                if (MouseHeld()) HideAfterDrag(window, hide);
                else hide();
            };
        }

        static void HideAfterDrag(Window window, Action hide)
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            timer.Tick += (sender, e) =>
            {
                if (MouseHeld()) return;

                timer.Stop();
                if (!CursorIsOver(window)) hide();
            };
            timer.Start();
        }

        static bool MouseHeld()
        {
            return Forms.Control.MouseButtons == Forms.MouseButtons.Left;
        }

        static bool CursorIsOver(Window window)
        {
            if (!window.IsVisible) return false;

            var cursor = Forms.Cursor.Position;
            var point = window.PointFromScreen(new Point(cursor.X, cursor.Y));
            return new Rect(0, 0, window.ActualWidth, window.ActualHeight).Contains(point);
        }
    }
}
