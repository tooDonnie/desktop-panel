# Desktop Panel

A Windows panel for your shortcuts. It sits above the taskbar and opens from a taskbar pin or the tray icon.

## Features

- Boxes of shortcuts, filled by drag and drop
- Edit mode to move and resize boxes
- Move the panel anywhere and lock it there
- Themes, colors, icon size and font
- Starts with Windows if you want it to

## Build

Needs only the .NET Framework that ships with Windows.

```
build.cmd
```

Then run `DesktopPanel.exe`.

## Where things live

| What | Where |
|---|---|
| Shortcuts, one folder per box | `%USERPROFILE%\Shortcuts` |
| Settings | `%APPDATA%\DesktopPanel\settings.xml` |

## Code layout

| Folder in `src` | What is in it |
|---|---|
| `App` | Startup, tray icon, single instance, start with Windows |
| `Panel` | The panel window, its content, position and menus |
| `Boxes` | Boxes, shortcut tiles, drag and drop, resizing |
| `Settings` | Settings file, settings window, themes |
| `Look` | Styles and colors |
| `Dialogs` | Name prompt and help |
| `Shell` | Windows icon and shortcut calls |

`build.cmd` picks up every `.cs` file under `src`. The compiler is the one in .NET Framework, so the code is C# 5 (no `$""`, `?.` or `nameof`).

Common changes:

- **New theme:** add a line to `ThemePreset.All`.
- **New menu entry:** `PanelMenu` (boxes), `TileMenu` (icons) or `TrayMenu`.
- **New setting:** add a field to `PanelSettings`, then a row in `SettingsWindow`.
- **Check the layout:** `DesktopPanel.exe --render out.png`.

## AI disclaimer

Used Claude to help write and debug this.
