[CmdletBinding()]
param(
    [string]$NodePath = "node"
)

$ErrorActionPreference = "Stop"
$repositoryRoot = Split-Path -Parent $PSScriptRoot

$validationRoots = @(
    "schemas",
    "samples",
    "services",
    "unity\Assets",
    "unity\Packages"
)
$jsonFiles = @(
    foreach ($relativeRoot in $validationRoots) {
        $absoluteRoot = Join-Path $repositoryRoot $relativeRoot
        Get-ChildItem -LiteralPath $absoluteRoot -Recurse -File |
            Where-Object { $_.Extension -eq ".json" -or $_.Extension -eq ".asmdef" }
    }
)
foreach ($file in $jsonFiles) {
    Get-Content -Raw -LiteralPath $file.FullName | ConvertFrom-Json | Out-Null
}

$requiredDocuments = @(
    "README.md",
    "docs\PRODUCT.md",
    "docs\ARCHITECTURE.md",
    "docs\INSTRUMENTS.md",
    "docs\CAPABILITIES.md",
    "docs\DECISIONS.md",
    "docs\DEMO.md",
    "docs\VIDEO_SCRIPT.md",
    "docs\TESTING.md",
    "docs\PRIVACY.md",
    "docs\ROADMAP.md"
)
foreach ($relativePath in $requiredDocuments) {
    $absolutePath = Join-Path $repositoryRoot $relativePath
    if (-not (Test-Path -LiteralPath $absolutePath -PathType Leaf)) {
        throw "Required document is missing: $relativePath"
    }
}

$servicePath = Join-Path $repositoryRoot "services\atelier-guide"
& $NodePath --test (Join-Path $servicePath "test\policy.test.mjs")
if ($LASTEXITCODE -ne 0) {
    throw "Atelier Guide policy tests failed with exit code $LASTEXITCODE."
}

[pscustomobject]@{
    JsonAndAsmdefFiles = $jsonFiles.Count
    RequiredDocuments = $requiredDocuments.Count
    GuidePolicyTests = "passed"
}
