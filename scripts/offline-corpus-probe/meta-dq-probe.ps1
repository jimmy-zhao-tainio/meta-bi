#requires -Version 5.1
param(
    [Parameter(Mandatory)]
    [ValidateSet('setup','sync','split','import-transforms','extract-schemas','bind','generate','inspect','verify-targets','deploy','run','status')]
    [string] $Operation
)

$ErrorActionPreference = 'Stop'
$root = (Get-Location).ProviderPath
$toolkit = $PSScriptRoot
if (Test-Path -LiteralPath (Join-Path $PSScriptRoot 'release.xml') -PathType Leaf) {
    $env:META_PROBE_INSTALLED_BIN = $PSScriptRoot
    $toolkit = Join-Path $PSScriptRoot 'offline-corpus-probe'
}

$phases = @{
    sync = '0-step-sync-sql-objects.ps1'
    split = '1-step-split-sql-objects.ps1'
    'import-transforms' = '2-step-import-transform-workspaces.ps1'
    'extract-schemas' = '3-step-extract-schemas.ps1'
    bind = '4-step-bind-transforms.ps1'
    generate = '5-step-run-data-quality.ps1'
    deploy = '6-step-deploy-data-quality.ps1'
}
$reviews = @{ inspect = 'Inspect'; 'verify-targets' = 'VerifyTargets'; run = 'Measure'; status = 'Status' }

$global:LASTEXITCODE = 0
if ($phases.ContainsKey($Operation)) {
    & (Join-Path $toolkit $phases[$Operation]) -Root $root
} elseif ($reviews.ContainsKey($Operation)) {
    & (Join-Path $toolkit 'Probe.MetaMesh\review.ps1') -Action $reviews[$Operation] -Root $root
} else {
    & (Join-Path $toolkit 'Probe.MetaMesh\setup.ps1')
}
exit $LASTEXITCODE
