# the story: find it by the clock, open, search, add
$width = 900
$height = 525
$iconFile = New-Object Windows.Media.Imaging.BitmapImage (New-Object Uri (Join-Path $repo 'panel-color.ico'))

$closed = New-DemoPanel 'Locked'
$before = Get-Snapshot $closed
$plus = Get-Middle (Find-Element $closed { param($e) $e.GetType().Name -eq 'AddTile' }) $closed

$picker = [Activator]::CreateInstance((Get-AppType 'AddWindow'), @($demoApps, $settings))
$window = Get-Screen $picker.psobject.BaseObject
$empty = Get-Snapshot $window
$search = Find-Element $window { param($e) $e -is [Windows.Controls.TextBox] }
$searchAt = Get-Middle $search $window

$typed = foreach ($text in 's', 'st', 'ste') {
    $search.Text = $text
    Get-Snapshot $window
}
$row = Find-Element $window { param($e) $e -is [Windows.Controls.CheckBox] -and $e.Visibility -eq 'Visible' }
$rowAt = Get-Middle $row $window
$row.IsChecked = $true
$ticked = Get-Snapshot $window
$button = Find-Element $window { param($e) $e -is [Windows.Controls.Button] -and $e.Content -eq 'Add' }
$addAt = Get-Middle $button $window

Copy-Item $addedApp.FullName "$demo\Unsorted\$($addedApp.Name)"
$after = Get-Snapshot (New-DemoPanel 'Locked')

# where things sit on the fake screen
$panelX = [int](($width - $before.PixelWidth) / 2)
$panelY = $height - 52 - $before.PixelHeight
$pickerX = [int](($width - $empty.PixelWidth) / 2)
$pickerY = 6
function Move-By($point, $x, $y) { New-Object Windows.Point(($point.X + $x), ($point.Y + $y)) }
$arrow = New-Object Windows.Point(($width - 146), ($height - 22))
$tray = New-Object Windows.Point(($width - 178), ($height - 120))
$plus = Move-By $plus $panelX $panelY
$searchAt = Move-By $searchAt $pickerX $pickerY
$rowAt = New-Object Windows.Point(($pickerX + $rowAt.X - 40), ($pickerY + $rowAt.Y))
$addAt = Move-By $addAt $pickerX $pickerY

function New-Frame($state, $cursor, $clicking, $caption) {
    New-Picture $width $height {
        param($dc)
        $dc.DrawRectangle((New-Brush '#14121C'), $null, (New-Area 0 0 $width $height))
        Add-Taskbar $dc 0 $width $height $state.Flyout $state.Lit $iconFile
        if ($state.Panel) { $dc.DrawImage($state.Panel, (New-Area $panelX $panelY $state.Panel.PixelWidth $state.Panel.PixelHeight)) }
        if ($state.Picker) { $dc.DrawImage($state.Picker, (New-Area $pickerX $pickerY $state.Picker.PixelWidth $state.Picker.PixelHeight)) }
        # hidden while the picker covers that spot
        if (-not $state.Picker) {
            Add-Box $dc 14 14 340 34 '#000000' '#3D3D3D'
            Add-Text $dc $caption 26 21 15
        }
        Add-Cursor $dc $cursor.X $cursor.Y $clicking
    }
}

$script:frames = @()
$script:cursor = New-Object Windows.Point(450, 300)
function Add-Frame($bitmap, $delay) { $script:frames += @{ Bitmap = $bitmap; Delay = $delay } }

function Step-To($target, $state, $caption) {
    $from = $script:cursor
    foreach ($step in 1..6) {
        $part = $step / 6
        $eased = $part * $part * (3 - 2 * $part)
        $at = New-Object Windows.Point(($from.X + ($target.X - $from.X) * $eased), ($from.Y + ($target.Y - $from.Y) * $eased))
        Add-Frame (New-Frame $state $at $false $caption) 6
    }
    $script:cursor = $target
    Add-Frame (New-Frame $state $target $false $caption) 45
    Add-Frame (New-Frame $state $target $true $caption) 30
}

Step-To $arrow @{} '1. Click the arrow by the clock'
Step-To $tray @{ Flyout = $true } '2. Click the panel icon'
Step-To $plus @{ Panel = $before } '3. Click + to add something'
Step-To $searchAt @{ Panel = $before; Picker = $empty } ''
foreach ($shot in $typed) { Add-Frame (New-Frame @{ Panel = $before; Picker = $shot } $searchAt $false '') 40 }
Step-To $rowAt @{ Panel = $before; Picker = $typed[2] } ''
Add-Frame (New-Frame @{ Panel = $before; Picker = $ticked } $rowAt $false '') 60
Step-To $addAt @{ Panel = $before; Picker = $ticked } ''
Add-Frame (New-Frame @{ Panel = $after } $addAt $false '4. Done, drag it where you want') 300

Write-Gif $script:frames "$pictures\demo.gif"

# stills
$closeUp = New-Picture 420 220 {
    param($dc)
    $dc.DrawRectangle((New-Brush '#14121C'), $null, (New-Area 0 0 420 220))
    Add-Taskbar $dc 0 420 220 $true $true $iconFile
    Add-Text $dc '2. The panel icon is in here' 16 82 14
    Add-Text $dc '1. Click this arrow' 50 148 14
    $pen = New-Object Windows.Media.Pen((New-Brush '#EDDA52'), 2)
    $dc.DrawLine($pen, (New-Object Windows.Point(196, 94)), (New-Object Windows.Point(222, 100)))
    $dc.DrawLine($pen, (New-Object Windows.Point(178, 160)), (New-Object Windows.Point(262, 193)))
    $dc.DrawEllipse($null, $pen, (New-Object Windows.Point(274, 198)), 15, 15)
}
Save-Png $closeUp "$pictures\tray.png"
Save-Png (Get-Snapshot (New-DemoPanel 'EditBoxes')) "$pictures\edit.png"
