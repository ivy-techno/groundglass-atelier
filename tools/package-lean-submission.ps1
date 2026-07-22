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
    @{ Source='README.md'; Destination='README.md' },
    @{ Source='JUDGING_COMMITTEE_GUIDE.md'; Destination='JUDGING_COMMITTEE_GUIDE.md' },
    @{ Source='RELEASE_READINESS.md'; Destination='RELEASE_READINESS.md' },
    @{ Source='FINAL_THREE_HOURS.md'; Destination='FINAL_THREE_HOURS.md' },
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
    throw 'Lean judging package README validation failed.'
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
