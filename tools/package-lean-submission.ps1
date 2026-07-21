[CmdletBinding()]
param(
    [string]$OutputZip = ''
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputZip)) {
    $OutputZip = Join-Path $root 'outputs\GroundglassAtelier-judging-media-2026-07-22.zip'
}

$stage = Join-Path $root 'artifacts\judging-media-package'
$resolvedRoot = [IO.Path]::GetFullPath($root)
$resolvedStage = [IO.Path]::GetFullPath($stage)
if (-not $resolvedStage.StartsWith($resolvedRoot, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Refusing to stage outside the repository.'
}
if (Test-Path -LiteralPath $stage) {
    Remove-Item -LiteralPath $stage -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $stage, (Join-Path $stage 'documents'), (Join-Path $stage 'media\title-cards'), (Join-Path $stage 'media\concept-frames'), (Join-Path $stage 'media\simulated'), (Join-Path $stage 'media\development') | Out-Null

$documents = @(
    'README.md','JUDGING_COMMITTEE_GUIDE.md','RELEASE_READINESS.md','FINAL_THREE_HOURS.md',
    'GROUNDGLASS_MVP_TEST_PLAN.md','GROUNDGLASS_MVP_AUDIT.md','GROUNDGLASS_DESIGN_SYSTEM.md',
    'SUBMISSION_PACKET.md','docs\DEMO.md','docs\CONTROLS.md','docs\INSTRUMENT_NOTES.md',
    'docs\TESTING.md','docs\ARCHITECTURE.md','docs\PRIVACY.md',
    'docs\reference\film\script-stills\README.md','docs\reference\film\PROJECT_MEDIA_UPLOAD_LIST.md'
)
foreach ($relative in $documents) {
    $source = Join-Path $root $relative
    if (Test-Path -LiteralPath $source -PathType Leaf) {
        Copy-Item -LiteralPath $source -Destination (Join-Path $stage 'documents') -Force
    }
}

Copy-Item -Path (Join-Path $root 'docs\reference\film\script-stills\title-cards\*') -Destination (Join-Path $stage 'media\title-cards') -Force
Copy-Item -Path (Join-Path $root 'docs\reference\film\concept-frames\*') -Destination (Join-Path $stage 'media\concept-frames') -Force
Copy-Item -Path (Join-Path $root 'docs\reference\film\script-stills\simulated\*') -Destination (Join-Path $stage 'media\simulated') -Force
Copy-Item -Path (Join-Path $root 'docs\reference\film\script-stills\development\*') -Destination (Join-Path $stage 'media\development') -Force

@'
Groundglass Atelier - lean judging media package

This archive contains the judging documents and film stills without the Quest APK.
The APK is approximately 103 MB and should be shared separately through a public
download or release URL if the submission form permits a link.

Known-good APK filename:
GroundglassAtelier-Quest-0.1.15-dev-2026-07-22.apk
'@ | Set-Content -LiteralPath (Join-Path $stage 'README.txt') -Encoding UTF8

Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $OutputZip -Force
Get-Item -LiteralPath $OutputZip | Select-Object FullName,Length,@{Name='MB';Expression={[math]::Round($_.Length/1MB,2)}}
