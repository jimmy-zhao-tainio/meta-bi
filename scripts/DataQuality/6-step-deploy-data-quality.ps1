param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "6-dq-deploy"
)

. (Join-Path $PSScriptRoot "0-data-quality-common.ps1")

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}

$settings = Get-DataQualitySettings -RootFull $rootFull
$databases = @(Get-DataQualitySchemaDatabases)
$context = New-DataQualityRunContext -RootFull $rootFull -RunName $RunName
$startTime = [DateTime]::Now
$logIndex = 1
$finalStatus = "STEP 6 PASSED: DataQuality SQL deployed cleanly"
$exitCode = 0

Write-DataQualityLine "Step 6/6: deploying DataQuality SQL and MetaDQ operational database."
Write-DataQualityLine "Root: $rootFull"
Write-DataQualityLine ("DQ deploy timeout seconds: {0}" -f $settings.DqDeployTimeoutSeconds)

try {
    Assert-DataQualityDeploymentConnections -SqlConnections $settings.SqlConnections
    Initialize-DataQualityToolPath -Settings $settings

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
    Complete-DataQualityStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
