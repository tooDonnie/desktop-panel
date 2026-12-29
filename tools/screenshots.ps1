# remakes the How to use pictures from demo data, never from your own boxes
# run after build.cmd, then build again to embed them
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase

$repo = Split-Path $PSScriptRoot
$pictures = Join-Path $repo 'src\Help\Pictures'
$demo = Join-Path $env:TEMP 'DesktopPanelDemo'
New-Item -ItemType Directory -Force $pictures | Out-Null
if (Test-Path $demo) { Remove-Item -Recurse -Force $demo }

$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $repo 'DesktopPanel.exe')))
function Get-AppType($name) { $asm.GetType("DesktopPanel.$name") }

$write = (Get-AppType 'ShortcutWriter').GetMethod('Write')
$boxes = [ordered]@{
    'Unsorted' = @{ 'Calculator' = 'calc.exe'; 'Notepad' = 'notepad.exe' }
    'Apps'     = @{ 'Command Prompt' = 'cmd.exe'; 'Control Panel' = 'control.exe'; 'Task Manager' = 'taskmgr.exe'; 'Character Map' = 'charmap.exe'; 'System Info' = 'msinfo32.exe'; 'Magnifier' = 'magnify.exe' }
    'Tools'    = @{ 'Resource Monitor' = 'resmon.exe'; 'DirectX' = 'dxdiag.exe'; 'Notepad' = 'notepad.exe' }
}
$demoApps = @()
foreach ($box in $boxes.Keys) {
    New-Item -ItemType Directory -Force "$demo\$box" | Out-Null
    foreach ($app in $boxes[$box].Keys) {
        $link = "$demo\$box\$app.lnk"
        $write.Invoke($null, @($link, "$env:windir\System32\$($boxes[$box][$app])", ''))
        $demoApps += $link
    }
}
$demoApps = [string[]]($demoApps | Sort-Object { Split-Path $_ -Leaf } -Unique)

$settings = [Activator]::CreateInstance((Get-AppType 'PanelSettings'))
$column = 1
foreach ($name in $boxes.Keys) {
    $box = [Activator]::CreateInstance((Get-AppType 'BoxSetting'))
    $box.Name = $name
    $box.Column = $column
    $box.AddTile = $name -eq 'Unsorted'
    $settings.Boxes.Add($box)
    $column++
}

$flags = [Reflection.BindingFlags]'Instance,NonPublic,Public'
$panelType = Get-AppType 'PanelWindow'
$save = (Get-AppType 'PanelRender').GetMethod('SaveToPng')

function New-DemoPanel($mode) {
    $panel = [Activator]::CreateInstance($panelType)
    $folders = [Activator]::CreateInstance((Get-AppType 'BoxFolders'), @([string]$demo))
    $panelType.GetField('Folders', $flags).SetValue($panel, $folders)
    $panel.Settings = $settings
    $panelType.GetField('mode', $flags).SetValue($panel, [Enum]::Parse((Get-AppType 'PanelMode'), $mode))
    $panel.Refresh()
    $panel
}

$shots = @{ 'panel' = 'Locked'; 'edit' = 'EditBoxes' }
foreach ($shot in $shots.Keys) {
    $panel = New-DemoPanel $shots[$shot]
    $save.Invoke($null, @($panel.psobject.BaseObject, "$pictures\$shot.png"))
}

$picker = [Activator]::CreateInstance((Get-AppType 'AddWindow'), @($demoApps, $settings))
# lets the icons load
$picker.Dispatcher.Invoke([Action] {}, [Windows.Threading.DispatcherPriority]::ContextIdle)
$save.Invoke($null, @($picker.psobject.BaseObject, "$pictures\add.png"))

Remove-Item -Recurse -Force $demo
Get-ChildItem $pictures | Select-Object Name, Length
