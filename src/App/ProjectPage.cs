using System;
using System.Diagnostics;
using System.Windows;

namespace DesktopPanel
{
    public static class ProjectPage
    {
        const string Address = "https://github.com/tooDonnie/desktop-panel";

        public static void Open()
        {
            try
            {
                Process.Start(Address);
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, AppInfo.Name);
            }
        }
    }
}
