# remakes the How to use pictures from a fixed app list, not from your boxes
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

# only these names are looked up, anything not installed is skipped
$boxes = [ordered]@{
    'Unsorted' = 'Firefox', 'WizTree'
    'Games'    = 'Steam', 'Vortex', 'Beyond-All-Reason', 'Warhammer 40000 - Dawn of War IV'
    'Dev'      = 'Visual Studio Code', 'Unity Hub', 'Fork', 'Notepad++'
}
$places = [Environment]::GetFolderPath('Programs'), [Environment]::GetFolderPath('CommonPrograms'), "$env:USERPROFILE\Shortcuts"
$installed = Get-ChildItem $places -Recurse -Include *.lnk, *.url -ErrorAction SilentlyContinue

$demoApps = @()
foreach ($box in $boxes.Keys) {
    New-Item -ItemType Directory -Force "$demo\$box" | Out-Null
    foreach ($app in $boxes[$box]) {
        $found = $installed | Where-Object BaseName -eq $app | Select-Object -First 1
        if (-not $found) {
            Write-Warning "$app is not installed, skipped"
            continue
        }
        $link = "$demo\$box\$($found.Name)"
        Copy-Item $found.FullName $link
        $demoApps += $link
    }
}
$demoApps = [string[]]($demoApps | Sort-Object { Split-Path $_ -Leaf })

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
