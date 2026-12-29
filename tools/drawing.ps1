# draws the made up taskbar, cursor and labels, your real screen is never captured
function New-Brush($hex) { New-Object Windows.Media.SolidColorBrush ([Windows.Media.ColorConverter]::ConvertFromString($hex)) }
function New-Area($x, $y, $w, $h) { New-Object Windows.Rect($x, $y, $w, $h) }

function New-Picture($width, $height, [scriptblock]$draw) {
    $visual = New-Object Windows.Media.DrawingVisual
    $dc = $visual.RenderOpen()
    & $draw $dc
    $dc.Close()
    $bitmap = New-Object Windows.Media.Imaging.RenderTargetBitmap($width, $height, 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $bitmap
}

function Add-Text($dc, $text, $x, $y, $size = 13, $color = '#F2F2F2', $font = 'Segoe UI') {
    $formatted = New-Object Windows.Media.FormattedText($text, [Globalization.CultureInfo]::InvariantCulture, 'LeftToRight', (New-Object Windows.Media.Typeface $font), $size, (New-Brush $color))
    $dc.DrawText($formatted, (New-Object Windows.Point($x, $y)))
}

function Add-Box($dc, $x, $y, $w, $h, $fill, $line = '#3D3D3D', $round = 8) {
    $pen = New-Object Windows.Media.Pen((New-Brush $line), 1)
    $dc.DrawRoundedRectangle((New-Brush $fill), $pen, (New-Area $x $y $w $h), $round, $round)
}

# right is the screen edge, bottom the screen bottom
function Add-Taskbar($dc, $left, $right, $bottom, $flyout, $lit, $appIcon) {
    Add-Box $dc $left ($bottom - 44) ($right - $left) 44 '#202024' '#2E2E33' 0
    $icons = 'Segoe MDL2 Assets'
    Add-Text $dc ([string][char]0xE70E) ($right - 152) ($bottom - 29) 13 '#F2F2F2' $icons
    Add-Text $dc ([string][char]0xE701) ($right - 122) ($bottom - 30) 15 '#F2F2F2' $icons
    Add-Text $dc ([string][char]0xE767) ($right - 98) ($bottom - 30) 15 '#F2F2F2' $icons
    Add-Text $dc '10:30' ($right - 60) ($bottom - 31) 13
    if (-not $flyout) { return }

    Add-Box $dc ($right - 208) ($bottom - 148) 124 96 '#2A2A2F'
    if ($lit) { Add-Box $dc ($right - 196) ($bottom - 138) 36 36 '#46464E' '#46464E' 6 }
    $dc.DrawImage($appIcon, (New-Area ($right - 190) ($bottom - 132) 24 24))
    foreach ($spot in @(@(-156, -132), @(-120, -132), @(-190, -90), @(-156, -90))) {
        Add-Box $dc ($right + $spot[0] + 2) ($bottom + $spot[1] + 2) 20 20 '#5A5A62' '#5A5A62' 10
    }
}

function Add-Cursor($dc, $x, $y, $clicking) {
    if ($clicking) {
        $pen = New-Object Windows.Media.Pen((New-Brush '#EDDA52'), 3)
        $dc.DrawEllipse($null, $pen, (New-Object Windows.Point($x, $y)), 15, 15)
    }
    $shape = 'M0,0 L0,21 L5,16 L9,24 L13,22 L9,15 L16,15 Z'
    $dc.PushTransform((New-Object Windows.Media.TranslateTransform($x, $y)))
    $dc.DrawGeometry((New-Brush '#FFFFFF'), (New-Object Windows.Media.Pen((New-Brush '#000000'), 1.2)), [Windows.Media.Geometry]::Parse($shape))
    $dc.Pop()
}
