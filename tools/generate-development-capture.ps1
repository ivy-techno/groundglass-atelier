param(
    [string]$OutputPath = (Join-Path $PSScriptRoot '..\docs\reference\film\script-stills\development\21-what-ai-did-code-capture.png')
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$outputDirectory = Split-Path -Parent $OutputPath
New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null

$root = Split-Path -Parent $PSScriptRoot
$codePath = Join-Path $root 'unity\Assets\GroundglassAtelier\Presentation\Runtime\MinimalStatusView.cs'
$auditPath = Join-Path $root 'GROUNDGLASS_MVP_AUDIT.md'
$designPath = Join-Path $root 'GROUNDGLASS_DESIGN_SYSTEM.md'

$bitmap = New-Object System.Drawing.Bitmap 1920,1080
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit

$ivory = [System.Drawing.Color]::FromArgb(255,241,232,216)
$charcoal = [System.Drawing.Color]::FromArgb(255,40,37,32)
$umber = [System.Drawing.Color]::FromArgb(255,115,92,69)
$smoke = [System.Drawing.Color]::FromArgb(238,36,35,33)
$chalk = [System.Drawing.Color]::FromArgb(255,244,239,228)
$muted = [System.Drawing.Color]::FromArgb(255,214,202,184)
$graphics.Clear($ivory)

$titleFont = New-Object System.Drawing.Font('Georgia',46,[System.Drawing.FontStyle]::Regular)
$labelFont = New-Object System.Drawing.Font('Georgia',24,[System.Drawing.FontStyle]::Regular)
$smallFont = New-Object System.Drawing.Font('Georgia',20,[System.Drawing.FontStyle]::Regular)
$codeFont = New-Object System.Drawing.Font('Consolas',21,[System.Drawing.FontStyle]::Regular)
$footerFont = New-Object System.Drawing.Font('Georgia',22,[System.Drawing.FontStyle]::Italic)
$brushCharcoal = New-Object System.Drawing.SolidBrush($charcoal)
$brushUmber = New-Object System.Drawing.SolidBrush($umber)
$brushMuted = New-Object System.Drawing.SolidBrush($muted)
$brushSmoke = New-Object System.Drawing.SolidBrush($smoke)
$brushChalk = New-Object System.Drawing.SolidBrush($chalk)
$penUmber = New-Object System.Drawing.Pen($umber,2)
$penMuted = New-Object System.Drawing.Pen($muted,1)

$graphics.DrawString('What AI did', $titleFont, $brushCharcoal, 120, 74)
$graphics.DrawString('Directed collaboration across the instrument', $labelFont, $brushUmber, 124, 138)
$graphics.DrawLine($penUmber, 120, 184, 1800, 184)

$left = New-Object System.Drawing.Rectangle 120,230,1040,650
$right = New-Object System.Drawing.Rectangle 1210,230,590,650
$graphics.FillRectangle($brushSmoke, $left)
$graphics.FillRectangle($brushSmoke, $right)
$graphics.DrawRectangle($penUmber, $left)
$graphics.DrawRectangle($penUmber, $right)

$graphics.DrawString('Implementation evidence', $labelFont, $brushChalk, 154, 260)
$graphics.DrawString('MinimalStatusView.cs', $smallFont, $brushMuted, 154, 304)
$codeLines = @(
    ' // The Tools shortcut stays close to the visual centre.'
    ' private static readonly Vector3 ToolsPanelPosition ='
    '     new Vector3(0.08f, -0.16f, 0.95f);'
    ''
    ' titleText = CreateText('
    '     "Title", ..., 204f, mediumFontAsset);'
    ' bodyText = CreateText('
    '     "Body", ..., 156f, regularFontAsset);'
    ''
    ' // EB Garamond SDF assets keep the Quest panel legible.'
    ' // Clear View withdraws the instrument when attention matters.'
)
$y = 356
foreach($line in $codeLines){
    $graphics.DrawString($line, $codeFont, $brushChalk, 154, $y)
    $y += 40
}

$graphics.DrawString('Project record', $labelFont, $brushChalk, 1244, 260)
$graphics.DrawString('Groundglass MVP audit', $smallFont, $brushMuted, 1244, 304)
$recordLines = @(
    'Architecture'
    'Interaction design'
    'Implementation'
    'Design system'
    'Testing and critique'
    ''
    'Unity 6.3 LTS'
    'Meta Quest 3 target'
    'Source validation passed'
)
$y = 362
foreach($line in $recordLines){
    $graphics.DrawString($line, $smallFont, $brushChalk, 1244, $y)
    $y += 42
}

$graphics.DrawLine($penUmber, 120, 932, 1800, 932)
$graphics.DrawString('Directed collaboration - human decisions remain with the artist.', $footerFont, $brushCharcoal, 120, 958)
$graphics.DrawString('Repo evidence - not live headset capture', $smallFont, $brushUmber, 1210, 964)

# A very light, deterministic paper grain keeps the frame visually consistent with the title cards.
$random = New-Object System.Random 223
$grainBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(12,80,63,44))
for($i=0; $i -lt 3500; $i++){
    $x = $random.Next(0,1920)
    $y = $random.Next(0,1080)
    $graphics.FillRectangle($grainBrush,$x,$y,1,1)
}
$grainBrush.Dispose()

$bitmap.Save($OutputPath, [System.Drawing.Imaging.ImageFormat]::Png)
$graphics.Dispose()
$bitmap.Dispose()
$titleFont.Dispose(); $labelFont.Dispose(); $smallFont.Dispose(); $codeFont.Dispose(); $footerFont.Dispose()
$brushCharcoal.Dispose(); $brushUmber.Dispose(); $brushMuted.Dispose(); $brushSmoke.Dispose(); $brushChalk.Dispose()
$penUmber.Dispose(); $penMuted.Dispose()
Write-Output $OutputPath
