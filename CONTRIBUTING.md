# Working on the code

`build.cmd` picks up every `.cs` file under `src`. The compiler is the one in .NET Framework, so the code is C# 5 (no `$""`, `?.` or `nameof`).

| Folder in `src` | What is in it |
|---|---|
| `App` | Startup, tray icon, single instance, start with Windows |
| `Panel` | The panel window, its content, position and menus |
| `Boxes` | Boxes, shortcut tiles, sorting, drag and drop, resizing |
| `Settings` | Settings file, settings window, themes |
| `Look` | Styles and colors |
| `Adding` | The + buttons, app picker and Unsorted box |
| `Dialogs` | Name prompt |
| `Help` | How to use window and its pictures |
| `Shell` | Windows icon and shortcut calls |

- **New theme:** add a line to `ThemePreset.All`.
- **New menu entry:** `PanelMenu` (boxes), `TileMenu` (icons) or `TrayMenu`.
- **New setting:** add a field to `PanelSettings`, then a row in `SettingsWindow`.
- **Check the layout:** `DesktopPanel.exe --render out.png`.
- **New How to use pictures:** `tools\screenshots.ps1`, then build again.

Shortcuts live in `%USERPROFILE%\Shortcuts`, one folder per box. Settings are in `%APPDATA%\DesktopPanel\settings.xml`.
