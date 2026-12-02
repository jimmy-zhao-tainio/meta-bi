param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "6-dq-deploy"
)

. (Join-Path $PSScriptRoot "0-probe-common.ps1")

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}

$settings = Get-ProbeSettings -RootFull $rootFull
$databases = @(Get-ProbeSchemaDatabases)
$context = New-ProbeRunContext -RootFull $rootFull -RunName $RunName
$startTime = [DateTime]::Now
$logIndex = 1
$finalStatus = "STEP 6 PASSED: DataQuality SQL deployed cleanly"
$exitCode = 0

Write-ProbeLine "Step 6/6: deploying DataQuality SQL and MetaDQ operational database."
Write-ProbeLine "Root: $rootFull"
Write-ProbeLine ("DQ deploy timeout seconds: {0}" -f $settings.DqDeployTimeoutSeconds)

try {
    Assert-ProbeDqDeploySqlConnections -SqlConnections $settings.SqlConnections
    Initialize-ProbeToolPath -Settings $settings

    Invoke-StepDeployDataQuality `
        -RunDqDeployEffective $true `
        -RootFull $rootFull `
        -SqlConnections $settings.SqlConnections `
        -DqDeployTimeoutSeconds $settings.DqDeployTimeoutSeconds `
        -LogsPath $context.LogsPath `
        -ExecutableReports $context.ExecutableReports `
        -PhaseFailureRecords $context.PhaseFailureRecords `
        -LogIndex ([ref]$logIndex)

    if ($context.PhaseFailureRecords.Count -gt 0) {
        $finalStatus = "STEP 6 FAILED: DataQuality SQL deployment had failures"
        $exitCode = 30
    }
} catch {
    $finalStatus = "STEP 6 FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Write-Host $finalStatus
} finally {
    Complete-ProbeStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
