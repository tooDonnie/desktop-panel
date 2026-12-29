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

## AI disclaimer

Used Claude to help write and debug this.
