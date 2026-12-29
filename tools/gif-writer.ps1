# WPF writes one frame fine but no delays or looping, so the frames get stitched here
# only the changed part of a frame is stored, else the file gets huge
Add-Type -ReferencedAssemblies PresentationCore, WindowsBase, System.Xaml -TypeDefinition @"
using System;
using System.Windows;
using System.Windows.Media.Imaging;
public static class FrameDiff {
    public static Int32Rect Changed(BitmapSource before, BitmapSource after) {
        int width = after.PixelWidth, height = after.PixelHeight;
        var old = new int[width * height];
        var now = new int[width * height];
        before.CopyPixels(old, width * 4, 0);
        after.CopyPixels(now, width * 4, 0);
        int left = width, top = height, right = 0, bottom = 0;
        for (var i = 0; i < now.Length; i++) {
            if (old[i] == now[i]) continue;
            left = Math.Min(left, i % width);
            right = Math.Max(right, i % width);
            top = Math.Min(top, i / width);
            bottom = Math.Max(bottom, i / width);
        }
        if (left > right) return new Int32Rect(0, 0, 1, 1);
        return new Int32Rect(left, top, right - left + 1, bottom - top + 1);
    }
}
"@

function ConvertTo-GifParts($bitmap) {
    $palette = New-Object Windows.Media.Imaging.BitmapPalette($bitmap, 256)
    $indexed = New-Object Windows.Media.Imaging.FormatConvertedBitmap($bitmap, [Windows.Media.PixelFormats]::Indexed8, $palette, 0)
    $encoder = New-Object Windows.Media.Imaging.GifBitmapEncoder
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($indexed))
    $stream = New-Object IO.MemoryStream
    $encoder.Save($stream)
    $bytes = $stream.ToArray()

    $at = 13
    $colors = $null
    $bits = 0
    if ($bytes[10] -band 0x80) {
        $bits = $bytes[10] -band 7
        $length = 3 * (2 -shl $bits)
        $colors = [byte[]]$bytes[$at..($at + $length - 1)]
        $at += $length
    }
    # skips extension blocks
    while ($bytes[$at] -eq 0x21) {
        $at += 2
        while ($bytes[$at] -ne 0) { $at += $bytes[$at] + 1 }
        $at++
    }
    $packed = $bytes[$at + 9]
    $at += 10
    if ($packed -band 0x80) {
        $bits = $packed -band 7
        $length = 3 * (2 -shl $bits)
        $colors = [byte[]]$bytes[$at..($at + $length - 1)]
        $at += $length
    }
    $start = $at
    $at++
    while ($bytes[$at] -ne 0) { $at += $bytes[$at] + 1 }
    @{ Bits = $bits; Colors = $colors; Data = [byte[]]$bytes[$start..$at] }
}

# frames are @{ Bitmap; Delay } with delay in 1/100 s
function Write-Gif($frames, $path) {
    $width = [uint16]$frames[0].Bitmap.PixelWidth
    $height = [uint16]$frames[0].Bitmap.PixelHeight
    $writer = New-Object IO.BinaryWriter ([IO.File]::Create($path))
    $writer.Write([Text.Encoding]::ASCII.GetBytes('GIF89a'))
    $writer.Write($width); $writer.Write($height); $writer.Write([byte[]](0, 0, 0))
    # loop forever
    $writer.Write([byte[]](0x21, 0xFF, 0x0B))
    $writer.Write([Text.Encoding]::ASCII.GetBytes('NETSCAPE2.0'))
    $writer.Write([byte[]](3, 1, 0, 0, 0))

    $previous = $null
    foreach ($frame in $frames) {
        $area = New-Object Windows.Int32Rect(0, 0, $width, $height)
        if ($previous) { $area = [FrameDiff]::Changed($previous, $frame.Bitmap) }
        $previous = $frame.Bitmap
        $parts = ConvertTo-GifParts (New-Object Windows.Media.Imaging.CroppedBitmap($frame.Bitmap, $area))
        $writer.Write([byte[]](0x21, 0xF9, 0x04, 0x04))
        $writer.Write([uint16]$frame.Delay)
        $writer.Write([byte[]](0, 0, 0x2C))
        $writer.Write([uint16]$area.X); $writer.Write([uint16]$area.Y); $writer.Write([uint16]$area.Width); $writer.Write([uint16]$area.Height)
        $writer.Write([byte](0x80 -bor $parts.Bits))
        $writer.Write([byte[]]$parts.Colors)
        $writer.Write([byte[]]$parts.Data)
    }
    $writer.Write([byte]0x3B)
    $writer.Close()
}
