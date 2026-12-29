namespace DesktopPanel
{
    public static class AppAdder
    {
        public static void Pick(BoxSetting box, PanelWindow panel)
        {
            var picker = new AddWindow(StartMenuApps.Find(), panel.Settings) { Owner = panel };
            var accepted = panel.WhileHeldOpen(() => picker.ShowDialog());
            if (accepted != true) return;

            panel.Change(() => { foreach (var file in picker.Picked) panel.Folders.Add(box.Name, file); });
        }
    }
}
