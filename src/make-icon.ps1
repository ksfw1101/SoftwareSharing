Add-Type -AssemblyName System.Drawing

$size = 256
$bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([System.Drawing.Color]::Transparent)

function New-RoundPath($rect, $radius) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $radius * 2
    $p.AddArc($rect.X, $rect.Y, $d, $d, 180, 90)
    $p.AddArc($rect.Right - $d, $rect.Y, $d, $d, 270, 90)
    $p.AddArc($rect.Right - $d, $rect.Bottom - $d, $d, $d, 0, 90)
    $p.AddArc($rect.X, $rect.Bottom - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}

# 背景圆角方块（蓝色渐变）
$bgRect = New-Object System.Drawing.RectangleF(8, 8, 240, 240)
$bgPath = New-RoundPath $bgRect 54
$brush = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
    (New-Object System.Drawing.PointF(0, 0)),
    (New-Object System.Drawing.PointF(256, 256)),
    [System.Drawing.Color]::FromArgb(255, 59, 130, 246),
    [System.Drawing.Color]::FromArgb(255, 29, 78, 216))
$g.FillPath($brush, $bgPath)

# 文件夹主体（白色）
$folderBody = New-Object System.Drawing.RectangleF(52, 104, 152, 96)
$bodyPath = New-RoundPath $folderBody 14
$white = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
$g.FillPath($white, $bodyPath)

$tabRect = New-Object System.Drawing.RectangleF(52, 86, 66, 34)
$tabPath = New-RoundPath $tabRect 12
$g.FillPath($white, $tabPath)

# 右侧箭头（蓝色，指向外）
$arrow = New-Object System.Drawing.Drawing2D.GraphicsPath
$pts = [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(150, 128),
    [System.Drawing.PointF]::new(150, 132),
    [System.Drawing.PointF]::new(176, 132),
    [System.Drawing.PointF]::new(176, 120),
    [System.Drawing.PointF]::new(206, 140),
    [System.Drawing.PointF]::new(176, 160),
    [System.Drawing.PointF]::new(176, 148),
    [System.Drawing.PointF]::new(150, 148)
)
$arrow.AddPolygon($pts)
$arrow.CloseFigure()
$blue = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 37, 99, 235))
$g.FillPath($blue, $arrow)

$g.Dispose()

$ms = New-Object System.IO.MemoryStream
$bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
$png = $ms.ToArray()
$ms.Dispose()
$bmp.Dispose()

# 组装 ICO（PNG 压缩条目）
$icoPath = $args[0]
$fs = [System.IO.File]::Create($icoPath)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([UInt16]0)      # reserved
$bw.Write([UInt16]1)      # type icon
$bw.Write([UInt16]1)      # count
$bw.Write([Byte]0)        # 256 width
$bw.Write([Byte]0)        # 256 height
$bw.Write([Byte]0)        # palette
$bw.Write([Byte]0)        # reserved
$bw.Write([UInt16]1)      # planes
$bw.Write([UInt16]32)     # bpp
$bw.Write([UInt32]$png.Length)
$bw.Write([UInt32]22)     # offset
$bw.Write($png)
$bw.Flush()
$bw.Close()
$fs.Close()
Write-Output ("ICO OK: {0} ({1} bytes)" -f $icoPath, (Get-Item $icoPath).Length)
