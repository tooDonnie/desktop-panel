# remakes the How to use pictures from a fixed app list, not from your boxes
# run after build.cmd, then build again to embed them
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
. "$PSScriptRoot\drawing.ps1"
. "$PSScriptRoot\gif-writer.ps1"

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
    'Games'    = 'Vortex', 'Beyond-All-Reason', 'Warhammer 40000 - Dawn of War IV'
    'Dev'      = 'Visual Studio Code', 'Unity Hub', 'Fork', 'Notepad++'
}
# the one the demo adds
$added = 'Steam'

$places = [Environment]::GetFolderPath('Programs'), [Environment]::GetFolderPath('CommonPrograms'), "$env:USERPROFILE\Shortcuts"
$installed = Get-ChildItem $places -Recurse -Include *.lnk, *.url -ErrorAction SilentlyContinue
function Find-App($name) { $installed | Where-Object BaseName -eq $name | Select-Object -First 1 }

$demoApps = @()
foreach ($box in $boxes.Keys) {
    New-Item -ItemType Directory -Force "$demo\$box" | Out-Null
    foreach ($app in $boxes[$box]) {
        $found = Find-App $app
        if (-not $found) {
            Write-Warning "$app is not installed, skipped"
            continue
        }
        $link = "$demo\$box\$($found.Name)"
        Copy-Item $found.FullName $link
        $demoApps += $link
    }
}
$addedApp = Find-App $added
if (-not $addedApp) { throw "$added is needed for the demo" }
New-Item -ItemType Directory -Force "$demo\picker" | Out-Null
Copy-Item $addedApp.FullName "$demo\picker\$($addedApp.Name)"
$demoApps += "$demo\picker\$($addedApp.Name)"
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

# takes the content off its window so it renders without showing
function Get-Screen($window) {
    $content = $window.Content
    $window.Content = $null
    $content.Resources = $window.Resources
    [Windows.Documents.TextElement]::SetForeground($content, $window.Foreground)
    [Windows.Documents.TextElement]::SetFontFamily($content, $window.FontFamily)
    $content
}

function Get-Snapshot($content) {
    # lets icons and filtering catch up
    $content.Dispatcher.Invoke([Action] {}, [Windows.Threading.DispatcherPriority]::ContextIdle)
    $content.Measure((New-Object Windows.Size([double]::PositiveInfinity, [double]::PositiveInfinity)))
    $content.Arrange((New-Object Windows.Rect($content.DesiredSize)))
    $content.UpdateLayout()
    $bitmap = New-Object Windows.Media.Imaging.RenderTargetBitmap([int][Math]::Ceiling($content.ActualWidth), [int][Math]::Ceiling($content.ActualHeight), 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($content)
    $bitmap
}

function Save-Png($bitmap, $path) {
    $encoder = New-Object Windows.Media.Imaging.PngBitmapEncoder
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $file = [IO.File]::Create($path)
    $encoder.Save($file)
    $file.Close()
}

function Find-Element($root, [scriptblock]$wanted) {
    if (& $wanted $root) { return $root }
    for ($i = 0; $i -lt [Windows.Media.VisualTreeHelper]::GetChildrenCount($root); $i++) {
        $found = Find-Element ([Windows.Media.VisualTreeHelper]::GetChild($root, $i)) $wanted
        if ($found) { return $found }
    }
}

function Get-Middle($element, $root) {
    $middle = New-Object Windows.Point(($element.ActualWidth / 2), ($element.ActualHeight / 2))
    $element.TransformToAncestor($root).Transform($middle)
}

function New-DemoPanel($mode) {
    $type = Get-AppType 'PanelWindow'
    $panel = [Activator]::CreateInstance($type)
    $folders = [Activator]::CreateInstance((Get-AppType 'BoxFolders'), @([string]$demo))
    $type.GetField('Folders', $flags).SetValue($panel, $folders)
    $panel.Settings = $settings
    $type.GetField('mode', $flags).SetValue($panel, [Enum]::Parse((Get-AppType 'PanelMode'), $mode))
    $panel.Refresh()
    Get-Screen $panel.psobject.BaseObject
}

. "$PSScriptRoot\demo.ps1"

Remove-Item -Recurse -Force $demo
Get-ChildItem $pictures | Select-Object Name, Length
