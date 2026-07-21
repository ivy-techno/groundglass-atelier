[CmdletBinding()]
param()

$ErrorActionPreference = "Stop"
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$logRoot = Join-Path $repositoryRoot "artifacts\logs"
$launcherLog = Join-Path $logRoot "external-build-launcher.log"
$buildScript = Join-Path $PSScriptRoot "build-quest.ps1"
$apkPath = Join-Path $repositoryRoot "outputs\GroundglassAtelier-Quest-0.1.10-dev-2026-07-21.apk"
$unityPath = "C:\Program Files\Unity\Hub\Editor\6000.3.17f1\Editor\Unity.exe"

New-Item -ItemType Directory -Force -Path $logRoot | Out-Null
Start-Transcript -LiteralPath $launcherLog -Force | Out-Null
$exitCode = 1

try {
    Write-Host "External build started at $(Get-Date -Format o)"

    $hardwareIdentifiers = @()
    $hardwareIdentifiers += @(Get-CimInstance -ClassName Win32_PhysicalMedia -ErrorAction Stop |
        ForEach-Object { $_.SerialNumber })
    $hardwareIdentifiers += @(Get-CimInstance -ClassName Win32_DiskDrive -ErrorAction Stop |
        ForEach-Object { $_.SerialNumber })
    $hasHardwareIdentifier = @($hardwareIdentifiers | Where-Object {
        -not [string]::IsNullOrWhiteSpace([string]$_)
    }).Count -gt 0

    if (-not $hasHardwareIdentifier) {
        throw "Windows returned no hardware identifier for Unity licensing."
    }

    Write-Host "Unity licensing hardware query: available"
    & $buildScript `
        -UnityPath $unityPath `
        -ApkPath $apkPath `
        -DevelopmentBuild
    $exitCode = 0
}
catch {
    Write-Host ""
    Write-Host "EXTERNAL BUILD ERROR: $($_.Exception.Message)" -ForegroundColor Red
    if (-not [string]::IsNullOrWhiteSpace($_.InvocationInfo.PositionMessage)) {
        Write-Host $_.InvocationInfo.PositionMessage
    }
}
finally {
    Write-Host "External build finished at $(Get-Date -Format o) with exit code $exitCode"
    Stop-Transcript | Out-Null
}

exit $exitCode
