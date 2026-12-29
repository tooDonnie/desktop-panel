using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace DesktopPanel
{
    // ExtractAssociatedIcon is blurry
    public static class ShellIcon
    {
        static readonly Dictionary<string, BitmapSource> Cache = new Dictionary<string, BitmapSource>();

        public static BitmapSource Load(string path, int size)
        {
            var key = path + size + File.GetLastWriteTimeUtc(path).Ticks;
            BitmapSource icon;
            if (!Cache.TryGetValue(key, out icon))
            {
                icon = Read(path, size);
                Cache[key] = icon;
            }
            return icon;
        }

        static BitmapSource Read(string path, int size)
        {
            var id = typeof(IShellItemImageFactory).GUID;
            IShellItemImageFactory factory;
            SHCreateItemFromParsingName(path, IntPtr.Zero, ref id, out factory);

            IntPtr bitmap;
            var wanted = new NativeSize { Width = size, Height = size };
            if (factory.GetImage(wanted, 0, out bitmap) != 0) return null;

            try
            {
                return Imaging.CreateBitmapSourceFromHBitmap(bitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            }
            finally
            {
                DeleteObject(bitmap);
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        struct NativeSize
        {
            public int Width;
            public int Height;
        }

        [ComImport, Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellItemImageFactory
        {
            [PreserveSig]
            int GetImage(NativeSize size, int flags, out IntPtr bitmap);
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        static extern void SHCreateItemFromParsingName(string path, IntPtr context, ref Guid id, out IShellItemImageFactory factory);

        [DllImport("gdi32.dll")]
        static extern bool DeleteObject(IntPtr handle);
    }
}
