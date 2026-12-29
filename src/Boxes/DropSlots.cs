using System;
using System.Collections.Generic;
using System.Windows;

namespace DesktopPanel
{
    public class DropSlots
    {
        readonly List<DropSlot> slots = new List<DropSlot>();

        public void Clear()
        {
            slots.Clear();
        }

        public DropSlot Add(bool vertical, PanelSettings settings, Action<BoxSetting> move)
        {
            var slot = new DropSlot(vertical, settings, move);
            slots.Add(slot);
            return slot;
        }

        // slots only show mid drag
        public void DragBox(DependencyObject source, BoxSetting box)
        {
            Show(Visibility.Visible);
            BoxDrag.Start(source, box);
            Show(Visibility.Hidden);
        }

        void Show(Visibility visibility)
        {
            foreach (var slot in slots) slot.Visibility = visibility;
        }
    }
}
