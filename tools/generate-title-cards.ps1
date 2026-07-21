[CmdletBinding()]
param(
    [string]$OutputDirectory
)

$ErrorActionPreference = "Stop"
$repositoryRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $repositoryRoot 'docs\reference\film\script-stills\title-cards'
}
Add-Type -AssemblyName System.Drawing

New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$fontPath = Join-Path $repositoryRoot 'unity\Assets\Resources\GroundglassAtelier\Fonts\EBGaramond-Regular.ttf'
$mediumFontPath = Join-Path $repositoryRoot 'unity\Assets\Resources\GroundglassAtelier\Fonts\EBGaramond-Medium.ttf'

$fonts = New-Object System.Drawing.Text.PrivateFontCollection
$fonts.AddFontFile($fontPath)
$fonts.AddFontFile($mediumFontPath)
$regularFamily = $fonts.Families[0]
$mediumFamily = $fonts.Families[1]

$width = 1920
$height = 1080
$ivory = [System.Drawing.Color]::FromArgb(255, 241, 232, 216)
$charcoal = [System.Drawing.Color]::FromArgb(255, 40, 37, 32)
$umber = [System.Drawing.Color]::FromArgb(190, 115, 92, 69)
$grain = [System.Drawing.Color]::FromArgb(20, 75, 62, 47)
$random = New-Object System.Random(17)

function New-Card([string]$fileName, [string]$title, [string]$subtitle, [bool]$blank, [bool]$ornateRule) {
    $bitmap = New-Object System.Drawing.Bitmap($width, $height, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $graphics.Clear($ivory)

    for ($point = 0; $point -lt 9000; $point++) {
        $x = $random.Next(0, $width)
        $y = $random.Next(0, $height)
        $radius = $random.Next(1, 3)
        $graphics.FillEllipse((New-Object System.Drawing.SolidBrush($grain)), $x, $y, $radius, $radius)
    }

    if (-not $blank) {
        $titleFontSize = if ($title.Length -gt 24) { 86 } else { 104 }
        $titleFont = New-Object System.Drawing.Font($mediumFamily, $titleFontSize, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
        $titleBrush = New-Object System.Drawing.SolidBrush($charcoal)
        $titleRect = New-Object System.Drawing.RectangleF(180, 390, 1560, 150)
        $format = New-Object System.Drawing.StringFormat
        $format.Alignment = [System.Drawing.StringAlignment]::Center
        $format.LineAlignment = [System.Drawing.StringAlignment]::Center
        $graphics.DrawString($title, $titleFont, $titleBrush, $titleRect, $format)
        $titleFont.Dispose(); $titleBrush.Dispose(); $format.Dispose()

        if ($subtitle) {
            $subtitleSize = if ($fileName -eq '23-groundglass-atelier-final.png') { 40 } else { 48 }
            $subtitleFont = New-Object System.Drawing.Font($regularFamily, $subtitleSize, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
            $subtitleBrush = New-Object System.Drawing.SolidBrush($charcoal)
            $subtitleHeight = if ($fileName -eq '23-groundglass-atelier-final.png') { 260 } else { 100 }
            $subtitleRect = New-Object System.Drawing.RectangleF(220, 545, 1480, $subtitleHeight)
            $subtitleFormat = New-Object System.Drawing.StringFormat
            $subtitleFormat.Alignment = [System.Drawing.StringAlignment]::Center
            $subtitleFormat.LineAlignment = [System.Drawing.StringAlignment]::Center
            $graphics.DrawString($subtitle, $subtitleFont, $subtitleBrush, $subtitleRect, $subtitleFormat)
            $subtitleFont.Dispose(); $subtitleBrush.Dispose(); $subtitleFormat.Dispose()
        }

        $ruleY = if ($fileName -eq '23-groundglass-atelier-final.png') { 850 } elseif ($subtitle) { 690 } else { 585 }
        $pen = New-Object System.Drawing.Pen($umber, 2)
        $graphics.DrawLine($pen, 610, $ruleY, 1310, $ruleY)
        for ($tick = 610; $tick -le 1310; $tick += 50) {
            $tickHeight = if ($ornateRule -and (($tick - 610) % 100 -eq 0)) { 20 } else { 11 }
            $graphics.DrawLine($pen, $tick, $ruleY - $tickHeight, $tick, $ruleY + $tickHeight)
        }
        if ($ornateRule) {
            $graphics.DrawEllipse($pen, 944, $ruleY - 9, 18, 18)
            $graphics.DrawEllipse($pen, 958, $ruleY - 5, 10, 10)
            $graphics.DrawEllipse($pen, 962, $ruleY - 2, 4, 4)
        }
        $pen.Dispose()
    }

    $path = Join-Path $OutputDirectory $fileName
    $bitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $graphics.Dispose(); $bitmap.Dispose()
    Write-Output $path
}

New-Card '01-groundglass-atelier.png' 'Groundglass Atelier' '' $false $true
New-Card '02-blank-transition.png' '' '' $true $false
New-Card '03-renaissance-draughtsman.png' 'The Renaissance draughtsman' '' $false $false
New-Card '04-camera-lucida-title.png' 'The camera lucida' '' $false $false
New-Card '06-claude-glass-title.png' 'The Claude glass' '' $false $false
New-Card '08-mural-painter-title.png' 'The mural painter' '' $false $false
New-Card '10-ground-glass-screen-title.png' 'The ground-glass screen' '' $false $false
New-Card '12-instrument-changes-title.png' 'The instrument changes' '' $false $false
New-Card '13-groundglass-atelier-end-card.png' 'Groundglass Atelier' 'An augmented optical instrument for artists' $false $true
New-Card '14-enter-the-atelier-title.png' 'Enter the Atelier' '' $false $false
New-Card '15-choose-a-study-title.png' 'Choose a Study' '' $false $false
New-Card '16-place-study-title.png' 'Place Study' '' $false $false
New-Card '17-veil-title.png' 'Veil' '' $false $false
New-Card '18-show-study-title.png' 'Show Study' '' $false $false
New-Card '19-clear-view-title.png' 'Clear View' '' $false $false
New-Card '20-working-view-title.png' 'Working View' '' $false $false
New-Card '21-what-ai-did-title.png' 'What AI did' '' $false $false
New-Card '22-return-through-the-lineage-title.png' 'Return through the lineage' '' $false $false
New-Card '23-groundglass-atelier-final.png' 'Groundglass Atelier' "Before one learns to draw, one first learns to look.`nBuilt with Codex and GPT-5.6`nOpenAI Build Week 2026" $false $true
