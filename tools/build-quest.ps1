[CmdletBinding()]
param(
    [string]$UnityPath = "C:\Program Files\Unity\Hub\Editor\6000.3.17f1\Editor\Unity.exe",
    [string]$ApkPath,
    [switch]$SkipTests,
    [switch]$DevelopmentBuild
)

$ErrorActionPreference = "Stop"
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $repositoryRoot "unity"
$artifactRoot = Join-Path $repositoryRoot "artifacts"
$logRoot = Join-Path $artifactRoot "logs"
$testRoot = Join-Path $artifactRoot "tests"

if (-not (Test-Path -LiteralPath $UnityPath -PathType Leaf)) {
    throw "Unity 6000.3.17f1 was not found at '$UnityPath'. Pass -UnityPath with the exact Unity.exe location."
}

$editorRoot = Split-Path -Parent $UnityPath
$projectVersionFile = Join-Path $projectPath "ProjectSettings\ProjectVersion.txt"
$projectVersionLine = Get-Content -LiteralPath $projectVersionFile | Where-Object {
    $_ -match '^m_EditorVersion:\s+'
} | Select-Object -First 1
$expectedEditorVersion = ($projectVersionLine -replace '^m_EditorVersion:\s+', '').Trim()
$installedEditorVersion = Split-Path -Leaf (Split-Path -Parent $editorRoot)
if ([string]::IsNullOrWhiteSpace($expectedEditorVersion) -or
    $installedEditorVersion -ne $expectedEditorVersion) {
    throw "Unity editor version mismatch. Project requires '$expectedEditorVersion'; selected editor is '$installedEditorVersion'."
}

$requiredAndroidPaths = @(
    (Join-Path $editorRoot "Data\PlaybackEngines\AndroidPlayer"),
    (Join-Path $editorRoot "Data\PlaybackEngines\AndroidPlayer\SDK"),
    (Join-Path $editorRoot "Data\PlaybackEngines\AndroidPlayer\NDK"),
    (Join-Path $editorRoot "Data\PlaybackEngines\AndroidPlayer\OpenJDK")
)
$missingAndroidPaths = @($requiredAndroidPaths | Where-Object {
    -not (Test-Path -LiteralPath $_ -PathType Container)
})
if ($missingAndroidPaths.Count -gt 0) {
    throw "Unity Android Build Support is incomplete. Add Android Build Support, SDK/NDK Tools, OpenJDK, and IL2CPP in Unity Hub. Missing: $($missingAndroidPaths -join ', ')"
}

New-Item -ItemType Directory -Force -Path $logRoot, $testRoot | Out-Null

function Invoke-UnityProcess {
    param([Parameter(Mandatory)][string[]]$Arguments)

    $quotedArguments = $Arguments | ForEach-Object {
        if ($_ -match '[\s"]') {
            '"' + ($_ -replace '"', '\"') + '"'
        }
        else {
            $_
        }
    }
    $process = Start-Process -FilePath $UnityPath `
        -ArgumentList ($quotedArguments -join ' ') `
        -PassThru -Wait -WindowStyle Hidden
    return $process.ExitCode
}

if (-not $SkipTests) {
    $testResults = Join-Path $testRoot "editmode-results.xml"
    $testLog = Join-Path $logRoot "unity-editmode.log"
    Remove-Item -LiteralPath $testResults -Force -ErrorAction SilentlyContinue
    $testExitCode = Invoke-UnityProcess @(
        '-batchmode',
        '-accept-apiupdate',
        '-projectPath', $projectPath,
        '-buildTarget', 'Android',
        '-runTests',
        '-testPlatform', 'EditMode',
        '-testResults', $testResults,
        '-logFile', $testLog
    )
    if (-not (Test-Path -LiteralPath $testResults -PathType Leaf)) {
        throw "Unity produced no EditMode test results (exit code $testExitCode). See '$testLog'."
    }

    [xml]$testDocument = Get-Content -Raw -LiteralPath $testResults
    $testRun = $testDocument.'test-run'
    if ($null -eq $testRun -or
        [int]$testRun.total -le 0 -or
        [int]$testRun.failed -ne 0 -or
        $testRun.result -ne "Passed") {
        throw "Unity EditMode tests did not pass. See '$testResults' and '$testLog'."
    }
    if ($testExitCode -ne 0) {
        throw "Unity returned exit code $testExitCode after writing passing test results. See '$testLog'."
    }
}

if ([string]::IsNullOrWhiteSpace($ApkPath)) {
    $ApkPath = Join-Path $artifactRoot "GroundglassAtelier.apk"
}
$ApkPath = [System.IO.Path]::GetFullPath($ApkPath)
Remove-Item -LiteralPath $ApkPath -Force -ErrorAction SilentlyContinue

$env:GROUNDGLASS_APK_PATH = $ApkPath
$env:GROUNDGLASS_DEVELOPMENT_BUILD = if ($DevelopmentBuild) { "1" } else { "0" }
try {
    $buildLog = Join-Path $logRoot "unity-quest-build.log"
    $buildExitCode = Invoke-UnityProcess @(
        '-batchmode',
        '-quit',
        '-accept-apiupdate',
        '-projectPath', $projectPath,
        '-buildTarget', 'Android',
        '-executeMethod', 'GroundglassAtelier.Adapters.Quest.Editor.QuestBatchBuilder.Build',
        '-logFile', $buildLog
    )
    if ($buildExitCode -ne 0) {
        throw "Quest build failed with exit code $buildExitCode. See '$buildLog'."
    }
}
finally {
    Remove-Item Env:GROUNDGLASS_APK_PATH -ErrorAction SilentlyContinue
    Remove-Item Env:GROUNDGLASS_DEVELOPMENT_BUILD -ErrorAction SilentlyContinue
}

if (-not (Test-Path -LiteralPath $ApkPath -PathType Leaf)) {
    throw "Unity reported success but no APK exists at '$ApkPath'."
}

$hash = Get-FileHash -LiteralPath $ApkPath -Algorithm SHA256
[pscustomobject]@{
    Apk = $ApkPath
    Bytes = (Get-Item -LiteralPath $ApkPath).Length
    SHA256 = $hash.Hash
}
