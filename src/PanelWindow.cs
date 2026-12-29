using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace DesktopPanel
{
    public class PanelWindow : Window
    {
        public readonly BoxFolders Folders = new BoxFolders(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Shortcuts"));
        public PanelSettings Settings = SettingsStore.Load();

        public const string HandleTag = "box handle";

        public bool KeepOpen;
        DateTime hiddenAt;
        int holds;
        PanelMode mode;
        readonly List<DropSlot> slots = new List<DropSlot>();

        public bool IsEditing
        {
            get { return mode == PanelMode.EditBoxes; }
        }

        public PanelWindow()
        {
            Title = "Desktop Panel";
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            SizeToContent = SizeToContent.WidthAndHeight;
            Topmost = true;
            ShowInTaskbar = false;

            SizeChanged += (sender, e) => PanelPosition.Apply(this);
            Deactivated += (sender, e) => HideUnlessDragging();
            Closing += (sender, e) => { e.Cancel = true; HidePanel(); };
            KeyDown += (sender, e) => { if (e.Key == Key.Escape) HidePanel(); };
        }

        public void Refresh()
        {
            FontFamily = new FontFamily(Settings.Font);
            PanelStyle.Apply(this, Settings);
            Content = BuildContent();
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

        public void Open(string shortcut)
        {
            HidePanel();
            try
            {
                Process.Start(shortcut);
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Desktop Panel");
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
                WhileHeldOpen(() => MessageBox.Show(error.Message, "Desktop Panel"));
            }
            // dragged tile must survive its drop
            Dispatcher.BeginInvoke(new Action(Refresh));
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

        void HidePanel()
        {
            if (!IsVisible || holds > 0) return;

            hiddenAt = DateTime.UtcNow;
            Hide();
            mode = PanelMode.Locked;
        }

        // Explorer drags steal focus first
        void HideUnlessDragging()
        {
            if (KeepOpen || mode != PanelMode.Locked) return;

            if (Forms.Control.MouseButtons != Forms.MouseButtons.Left)
            {
                HidePanel();
                return;
            }

            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            timer.Tick += (sender, e) =>
            {
                if (Forms.Control.MouseButtons == Forms.MouseButtons.Left) return;

                timer.Stop();
                if (!CursorIsOver()) HidePanel();
            };
            timer.Start();
        }

        bool CursorIsOver()
        {
            if (!IsVisible) return false;

            var cursor = Forms.Cursor.Position;
            var point = PointFromScreen(new Point(cursor.X, cursor.Y));
            return new Rect(0, 0, ActualWidth, ActualHeight).Contains(point);
        }

        public void ResetPosition()
        {
            PanelPosition.Reset();
            if (IsVisible) PanelPosition.Apply(this);
        }

        void SetMode(PanelMode chosen)
        {
            mode = chosen;
            Refresh();
        }

        void Drag(object sender, MouseButtonEventArgs e)
        {
            if (mode == PanelMode.Locked) return;

            var pressed = e.OriginalSource as FrameworkElement;
            if (pressed != null && HandleTag.Equals(pressed.Tag)) return;

            e.Handled = true;
            if (mode != PanelMode.MovePanel) return;

            DragMove();
            PanelPosition.Save(this);
        }

        UIElement BuildColumn(int number, IEnumerable<BoxSetting> boxes)
        {
            var stack = new StackPanel { Margin = new Thickness(6) };
            foreach (var box in boxes)
            {
                if (IsEditing) stack.Children.Add(BuildRowSlot(number, box));
                var view = new BoxView(box, Settings, this);
                if (IsEditing) stack.Children.Add(SizeHandles.Wrap(view, box, this));
                else stack.Children.Add(view);
            }
            if (IsEditing) stack.Children.Add(BuildRowSlot(number, null));
            return stack;
        }

        UIElement BuildRowSlot(int column, BoxSetting before)
        {
            return AddSlot(false, box => Rearrange(() => BoxLayout.Place(Settings.Boxes, box, column, before)));
        }

        UIElement BuildColumnSlot(int afterColumn)
        {
            var slot = AddSlot(true, box => Rearrange(() => BoxLayout.PlaceInNewColumn(Settings.Boxes, box, afterColumn)));
            slot.Margin = new Thickness(2, 36, 2, 8);
            return slot;
        }

        DropSlot AddSlot(bool vertical, Action<BoxSetting> move)
        {
            var slot = new DropSlot(vertical, Settings, move);
            slots.Add(slot);
            return slot;
        }

        public void DragBox(DependencyObject source, BoxSetting box)
        {
            foreach (var slot in slots) slot.Visibility = Visibility.Visible;
            BoxDrag.Start(source, box);
            foreach (var slot in slots) slot.Visibility = Visibility.Hidden;
        }

        public void Rearrange(Action change)
        {
            Change(() =>
            {
                change();
                SettingsStore.Save(Settings);
            });
        }

        UIElement BuildContent()
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            slots.Clear();
            if (IsEditing) row.Children.Add(BuildColumnSlot(0));
            foreach (var column in Settings.Boxes.GroupBy(box => box.Column).OrderBy(group => group.Key))
            {
                row.Children.Add(BuildColumn(column.Key, column));
                if (IsEditing) row.Children.Add(BuildColumnSlot(column.Key));
            }

            var body = new Border
            {
                Child = row,
                ContextMenu = PanelMenu.Build(this, null),
                Padding = new Thickness(8),
                CornerRadius = new CornerRadius(12),
                Background = PanelTheme.Fill(Settings.Background, Settings.Opacity),
                BorderBrush = PanelTheme.Fill(Settings.Border),
                BorderThickness = new Thickness(1),
            };
            body.PreviewMouseLeftButtonDown += Drag;

            var layers = new Grid();
            layers.Children.Add(body);
            layers.Children.Add(new LockButton(mode, Settings, SetMode));
            return layers;
        }
    }
}
