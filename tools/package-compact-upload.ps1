[CmdletBinding()]
param(
    [string]$OutputZip = ''
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputZip)) {
    $OutputZip = Join-Path $root 'outputs\GroundglassAtelier-compact-upload-2026-07-22.zip'
}

$stage = Join-Path $root 'artifacts\compact-upload'
$resolvedRoot = [IO.Path]::GetFullPath($root)
$resolvedStage = [IO.Path]::GetFullPath($stage)
if (-not $resolvedStage.StartsWith($resolvedRoot, [StringComparison]::OrdinalIgnoreCase)) { throw 'Refusing to stage outside the repository.' }
if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $stage, (Join-Path $stage 'documents'), (Join-Path $stage 'gallery') | Out-Null

$documents = @(
    'README.md','JUDGING_COMMITTEE_GUIDE.md','RELEASE_READINESS.md','SUBMISSION_PACKET.md',
    'GROUNDGLASS_MVP_AUDIT.md','GROUNDGLASS_DESIGN_SYSTEM.md','GROUNDGLASS_MVP_TEST_PLAN.md',
    'docs\DEMO.md','docs\CONTROLS.md','docs\INSTRUMENT_NOTES.md',
    'docs\reference\film\script-stills\README.md','docs\reference\film\PROJECT_MEDIA_UPLOAD_LIST.md'
)
foreach ($relative in $documents) {
    $source = Join-Path $root $relative
    if (Test-Path -LiteralPath $source -PathType Leaf) { Copy-Item -LiteralPath $source -Destination (Join-Path $stage 'documents') -Force }
}

$images = @(
    @{ Name='01-study-cabinet'; Path='docs\reference\film\script-stills\simulated\15-study-cabinet.png' },
    @{ Name='02-place-study'; Path='docs\reference\film\script-stills\simulated\16-place-study.png' },
    @{ Name='03-veil'; Path='docs\reference\film\script-stills\simulated\17-veil.png' },
    @{ Name='04-show-study'; Path='docs\reference\film\script-stills\simulated\18-show-study.png' },
    @{ Name='05-clear-view'; Path='docs\reference\film\script-stills\simulated\19-clear-view.png' },
    @{ Name='06-working-view'; Path='docs\reference\film\concept-frames\03-working-view-concept.png' },
    @{ Name='07-passthrough'; Path='docs\reference\film\concept-frames\04-garden-passthrough-tools-menu.png' },
    @{ Name='08-development-evidence'; Path='docs\reference\film\script-stills\development\21-what-ai-did-code-capture.png' },
    @{ Name='09-lineage'; Path='docs\reference\film\script-stills\simulated\22-return-through-the-lineage.png' },
    @{ Name='10-final-card'; Path='docs\reference\film\script-stills\title-cards\23-groundglass-atelier-final.png' }
)

$encoder = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
$quality = New-Object System.Drawing.Imaging.EncoderParameters 1
$quality.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter([System.Drawing.Imaging.Encoder]::Quality, [long]78)

foreach ($entry in $images) {
    $source = Join-Path $root $entry.Path
    if (-not (Test-Path -LiteralPath $source -PathType Leaf)) { continue }
    $input = [System.Drawing.Image]::FromFile($source)
    $canvas = New-Object System.Drawing.Bitmap 1200,800
    $graphics = [System.Drawing.Graphics]::FromImage($canvas)
    $graphics.Clear([System.Drawing.Color]::FromArgb(241,232,216))
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $scale = [Math]::Min(1200.0 / $input.Width, 800.0 / $input.Height)
    $width = [int]($input.Width * $scale)
    $height = [int]($input.Height * $scale)
    $x = [int]((1200 - $width) / 2)
    $y = [int]((800 - $height) / 2)
    $graphics.DrawImage($input, $x, $y, $width, $height)
    $destination = Join-Path $stage ('gallery\' + $entry.Name + '.jpg')
    $canvas.Save($destination, $encoder, $quality)
    $graphics.Dispose(); $canvas.Dispose(); $input.Dispose()
}
$quality.Dispose()

@'
Groundglass Atelier - compact upload bundle

This single ZIP is intended for portals that allow only one upload and reject
the full package because the Quest APK is approximately 103 MB. It contains
the judge-facing documents and compressed project stills. The APK is shared
separately through the public Try it out link or release URL.
'@ | Set-Content -LiteralPath (Join-Path $stage 'README.txt') -Encoding UTF8

Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $OutputZip -Force
$item = Get-Item -LiteralPath $OutputZip
Write-Output "PATH=$($item.FullName)"
Write-Output "BYTES=$($item.Length)"
Write-Output "MB=$([math]::Round($item.Length/1MB,2))"
Write-Output "SHA256=$((Get-FileHash -LiteralPath $OutputZip -Algorithm SHA256).Hash)"
