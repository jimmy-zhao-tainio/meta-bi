param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "3-schema"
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
$finalStatus = "STEP 3 PASSED: schema extraction completed cleanly"
$exitCode = 0

Write-ProbeLine "Step 3/6: extracting SQL Server schemas."
Write-ProbeLine "Root: $rootFull"

try {
    Assert-ProbeSystemNames -SystemNames $settings.SystemNames -Reason "Step 3 schema extraction"
    Assert-ProbeSqlConnections -SqlConnections $settings.SqlConnections
    Initialize-ProbeToolPath -Settings $settings

    Remove-GeneratedPath -RootFull $rootFull -RelativePath "SchemaWS"

    Invoke-StepExtractSchemas `
        -RunSchemaExtractEffective $true `
        -RootFull $rootFull `
        -SystemNames $settings.SystemNames `
        -SqlConnections $settings.SqlConnections `
        -LogsPath $context.LogsPath `
        -ExecutableReports $context.ExecutableReports `
        -PhaseFailureRecords $context.PhaseFailureRecords `
        -LogIndex ([ref]$logIndex)

    if ($context.PhaseFailureRecords.Count -gt 0) {
        $finalStatus = "STEP 3 FAILED: schema extraction had failures"
        $exitCode = 30
    }
} catch {
    $finalStatus = "STEP 3 FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Write-Host $finalStatus
} finally {
    Complete-ProbeStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
