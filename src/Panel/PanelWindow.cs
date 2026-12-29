using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace DesktopPanel
{
    public class PanelWindow : Window
    {
        public const string HandleTag = "box handle";

        public readonly BoxFolders Folders = new BoxFolders(AppInfo.ShortcutsFolder);
        public readonly DropSlots Slots = new DropSlots();
        public PanelSettings Settings = SettingsStore.Load();
        public bool KeepOpen;

        PanelMode mode;
        DateTime hiddenAt;
        int holds;

        public PanelMode Mode
        {
            get { return mode; }
        }

        public bool IsEditing
        {
            get { return mode == PanelMode.EditBoxes; }
        }

        public PanelWindow()
        {
            Title = AppInfo.Name;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            SizeToContent = SizeToContent.WidthAndHeight;
            Topmost = true;
            ShowInTaskbar = false;

            SizeChanged += (sender, e) => PanelPosition.Apply(this);
            Closing += (sender, e) => { e.Cancel = true; HidePanel(); };
            KeyDown += (sender, e) => { if (e.Key == Key.Escape) HidePanel(); };
            AutoHide.Attach(this, () => KeepOpen || mode != PanelMode.Locked, HidePanel);
        }

        public void Refresh()
        {
            FontFamily = new FontFamily(Settings.Font);
            PanelStyle.Apply(this, Settings);
            Content = PanelContent.Build(this);
        }

        public void Toggle()
        {
            if (IsVisible)
            {
                HidePanel();
                return;
            }

            // that click already hid it
            if ((DateTime.UtcNow - hiddenAt).TotalMilliseconds < 300) return;

            ShowPanel();
        }

        void ShowPanel()
        {
            // picks up hand edits
            Settings = SettingsStore.Load();
            Refresh();
            Show();
            UpdateLayout();
            PanelPosition.Apply(this);
            Activate();
        }

        void HidePanel()
        {
            if (!IsVisible || holds > 0) return;

            hiddenAt = DateTime.UtcNow;
            Hide();
            mode = PanelMode.Locked;
        }

        public void Open(string shortcut)
        {
            HidePanel();
            try
            {
                Process.Start(shortcut);
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, AppInfo.Name);
            }
        }

        public void Change(Action change)
        {
            try
            {
                change();
            }
            catch (Exception error)
            {
                WhileHeldOpen(() => MessageBox.Show(error.Message, AppInfo.Name));
            }
            // dragged tile must survive its drop
            Dispatcher.BeginInvoke(new Action(Refresh));
        }

        public void ChangeAndSave(Action change)
        {
            Change(() =>
            {
                change();
                SettingsStore.Save(Settings);
            });
        }

        public T WhileHeldOpen<T>(Func<T> dialog)
        {
            holds++;
            try
            {
                return dialog();
            }
            finally
            {
                holds--;
                Activate();
            }
        }

        public void OpenSettings()
        {
            if (holds > 0) return;

            if (!IsVisible) ShowPanel();
            WhileHeldOpen(() => new SettingsWindow(this).ShowDialog());
        }

        public void SetMode(PanelMode chosen)
        {
            mode = chosen;
            Refresh();
        }

        public void SetKeepOpen(bool keep)
        {
            KeepOpen = keep;
            // click handlers finish first
            Dispatcher.BeginInvoke(new Action(Refresh));
        }

        public void ResetPosition()
        {
            PanelPosition.Reset();
            if (IsVisible) PanelPosition.Apply(this);
        }

        // unlocked clicks move, never launch
        public void PressBody(object sender, MouseButtonEventArgs e)
        {
            if (mode == PanelMode.Locked) return;

            var pressed = e.OriginalSource as FrameworkElement;
            if (pressed != null && HandleTag.Equals(pressed.Tag)) return;

            e.Handled = true;
            if (mode != PanelMode.MovePanel) return;

            DragMove();
            PanelPosition.Save(this);
        }
    }
}
