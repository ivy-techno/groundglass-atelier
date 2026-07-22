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
    @{ Source='JUDGING_COMMITTEE_GUIDE.md'; Destination='JUDGING_COMMITTEE_GUIDE.md' },
    @{ Source='RELEASE_READINESS.md'; Destination='RELEASE_READINESS.md' },
    @{ Source='FINAL_THREE_HOURS.md'; Destination='FINAL_THREE_HOURS.md' },
    @{ Source='README.md'; Destination='README.md' },
    @{ Source='GROUNDGLASS_MVP_TEST_PLAN.md'; Destination='GROUNDGLASS_MVP_TEST_PLAN.md' },
    @{ Source='GROUNDGLASS_MVP_AUDIT.md'; Destination='GROUNDGLASS_MVP_AUDIT.md' },
    @{ Source='GROUNDGLASS_DESIGN_SYSTEM.md'; Destination='GROUNDGLASS_DESIGN_SYSTEM.md' },
    @{ Source='SUBMISSION_PACKET.md'; Destination='SUBMISSION_PACKET.md' },
    @{ Source='docs\DEMO.md'; Destination='DEMO.md' },
    @{ Source='docs\CONTROLS.md'; Destination='CONTROLS.md' },
    @{ Source='docs\INSTRUMENT_NOTES.md'; Destination='INSTRUMENT_NOTES.md' },
    @{ Source='docs\TESTING.md'; Destination='TESTING.md' },
    @{ Source='docs\ARCHITECTURE.md'; Destination='ARCHITECTURE.md' },
    @{ Source='docs\PRIVACY.md'; Destination='PRIVACY.md' },
    @{ Source='docs\reference\tool-cards\README.md'; Destination='TOOL_CARDS_README.md' },
    @{ Source='docs\reference\film\script-stills\README.md'; Destination='FILM_STILLS_README.md' },
    @{ Source='docs\reference\film\PROJECT_MEDIA_UPLOAD_LIST.md'; Destination='PROJECT_MEDIA_UPLOAD_LIST.md' },
    @{ Source='docs\reference\museum\README.md'; Destination='MUSEUM_REFERENCE_README.md' },
    @{ Source='docs\reference\museum\SOURCE_REGISTER.md'; Destination='MUSEUM_SOURCE_REGISTER.md' },
    @{ Source='docs\reference\museum\IMAGE_INTAKE_CHECKLIST.md'; Destination='MUSEUM_IMAGE_INTAKE_CHECKLIST.md' }
)
foreach ($document in $documents) {
    $source = Join-Path $root $document.Source
    if (Test-Path -LiteralPath $source -PathType Leaf) {
        Copy-Item -LiteralPath $source -Destination (Join-Path $stage "documents\$($document.Destination)") -Force
    }
}

$projectReadme = Join-Path $stage 'documents\README.md'
if (-not (Test-Path -LiteralPath $projectReadme) -or ((Get-Content -LiteralPath $projectReadme -TotalCount 1) -ne '# Groundglass Atelier')) {
    throw 'Submission package README validation failed.'
}

Copy-Item -Path (Join-Path $root 'docs\reference\film\script-stills\title-cards\*') -Destination (Join-Path $stage 'media\title-cards') -Force
Copy-Item -Path (Join-Path $root 'docs\reference\film\concept-frames\*') -Destination (Join-Path $stage 'media\concept-frames') -Force
Copy-Item -Path (Join-Path $root 'docs\reference\film\script-stills\simulated\*') -Destination (Join-Path $stage 'media\simulated') -Force
Copy-Item -Path (Join-Path $root 'docs\reference\film\script-stills\development\*') -Destination (Join-Path $stage 'media\development') -Force

$hash = Get-FileHash -LiteralPath (Join-Path $stage $candidate.Name) -Algorithm SHA256
"APK=$($candidate.Name)`nBYTES=$((Get-Item (Join-Path $stage $candidate.Name)).Length)`nSHA256=$($hash.Hash)`nSOURCE_VERSION=0.1.16 / CODE 17`nDEVICE_SMOKED_FALLBACK=0.1.15 / CODE 16`nVIDEO=Upload separately; keep generated frames labelled." | Set-Content -LiteralPath (Join-Path $stage 'CHECKSUMS.txt') -Encoding UTF8

Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $OutputZip -Force
Get-FileHash -LiteralPath $OutputZip -Algorithm SHA256
