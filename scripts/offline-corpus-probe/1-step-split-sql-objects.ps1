param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "1-split"
)

. (Join-Path $PSScriptRoot "0-probe-common.ps1")

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}

$settings = Get-ProbeSettings -RootFull $rootFull
$databases = @(Get-ProbeDatabases)
$rawInputs = Get-ProbeRawInputs
$context = New-ProbeRunContext -RootFull $rootFull -RunName $RunName
$startTime = [DateTime]::Now
$logIndex = 1
$finalStatus = "STEP 1 PASSED: split completed"
$exitCode = 0

Write-ProbeLine "Step 1/6: splitting raw SQL exports."
Write-ProbeLine "Root: $rootFull"

try {
    Invoke-StepSplitSqlObjects `
        -SkipSplitEffective $false `
        -RootFull $rootFull `
        -Databases $databases `
        -RawInputs $rawInputs `
        -LogsPath $context.LogsPath `
        -SplitSummaryPath $context.SplitSummaryPath `
        -LogIndex ([ref]$logIndex)
} catch {
    $finalStatus = "STEP 1 FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Write-Host $finalStatus
} finally {
    Complete-ProbeStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
