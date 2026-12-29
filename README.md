# Desktop Panel

A Windows panel for your shortcuts. It sits above the taskbar and opens from its icon by the clock. Can't see it? Click the ^ arrow there.

![Opening the panel and adding an app](src/Help/Pictures/demo.gif)

## Download

Get `DesktopPanel.zip` from the [latest release](https://github.com/tooDonnie/desktop-panel/releases/latest), unzip it somewhere it can stay, and run `DesktopPanel.exe`.

The exe isn't signed, so Windows may warn you the first time. Click **More info**, then **Run anyway**.

## Update

1. Right click the icon by the clock and pick **Exit**.
2. Download the zip from the [latest release](https://github.com/tooDonnie/desktop-panel/releases/latest).
3. Unzip it over the old `DesktopPanel.exe`, in the same folder.
4. Run it.

Your boxes, shortcuts and settings stay.

## Features

- Boxes of shortcuts, filled by drag and drop
- An Unsorted box with a + tile: pick installed apps or browse for files, sort later
- Add apps to any box with the + on its title
- Sort each box A to Z, newest first or by hand
- Pin the panel to keep it open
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
| `Adding` | The + tile, app picker and Unsorted box |
| `Dialogs` | Name prompt |
| `Help` | How to use window and its pictures |
| `Shell` | Windows icon and shortcut calls |

`build.cmd` picks up every `.cs` file under `src`. The compiler is the one in .NET Framework, so the code is C# 5 (no `$""`, `?.` or `nameof`).

Common changes:

- **New theme:** add a line to `ThemePreset.All`.
- **New menu entry:** `PanelMenu` (boxes), `TileMenu` (icons) or `TrayMenu`.
- **New setting:** add a field to `PanelSettings`, then a row in `SettingsWindow`.
- **Check the layout:** `DesktopPanel.exe --render out.png`.
- **New How to use pictures:** `tools\screenshots.ps1`, which draws demo boxes, then build again.

## AI disclaimer

Used Claude to help write and debug this.
