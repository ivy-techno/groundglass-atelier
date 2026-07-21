[CmdletBinding()]
param(
    [string]$OutputZip = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputZip)) {
    $OutputZip = Join-Path $root 'outputs\GroundglassAtelier-submission-2026-07-22.zip'
}

$stage = Join-Path $root 'artifacts\submission-package'
New-Item -ItemType Directory -Force -Path $stage, (Join-Path $stage 'documents'), (Join-Path $stage 'media\title-cards'), (Join-Path $stage 'media\concept-frames'), (Join-Path $stage 'media\simulated'), (Join-Path $stage 'media\development') | Out-Null

$candidate = Get-ChildItem (Join-Path $root 'outputs') -Filter 'GroundglassAtelier-Quest-*.apk' -File |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
if ($null -eq $candidate) { throw 'No Quest APK found under outputs.' }
Copy-Item -LiteralPath $candidate.FullName -Destination (Join-Path $stage $candidate.Name) -Force

$documents = @(
    'JUDGING_COMMITTEE_GUIDE.md','RELEASE_READINESS.md','FINAL_THREE_HOURS.md','README.md',
    'GROUNDGLASS_MVP_TEST_PLAN.md','GROUNDGLASS_MVP_AUDIT.md',
    'GROUNDGLASS_DESIGN_SYSTEM.md','SUBMISSION_PACKET.md',
    'docs\DEMO.md','docs\CONTROLS.md','docs\INSTRUMENT_NOTES.md',
    'docs\TESTING.md','docs\ARCHITECTURE.md','docs\PRIVACY.md',
    'docs\reference\tool-cards\README.md','docs\reference\film\script-stills\README.md'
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

$hash = Get-FileHash -LiteralPath (Join-Path $stage $candidate.Name) -Algorithm SHA256
"APK=$($candidate.Name)`nBYTES=$((Get-Item (Join-Path $stage $candidate.Name)).Length)`nSHA256=$($hash.Hash)`nSOURCE_VERSION=0.1.16 / CODE 17`nDEVICE_SMOKED_FALLBACK=0.1.15 / CODE 16`nVIDEO=Upload separately; keep generated frames labelled." | Set-Content -LiteralPath (Join-Path $stage 'CHECKSUMS.txt') -Encoding UTF8

Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $OutputZip -Force
Get-FileHash -LiteralPath $OutputZip -Algorithm SHA256
