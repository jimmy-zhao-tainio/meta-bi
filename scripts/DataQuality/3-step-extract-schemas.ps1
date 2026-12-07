param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "3-schema"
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
$finalStatus = "STEP 3 PASSED: schema extraction completed cleanly"
$exitCode = 0

Write-DataQualityLine "Step 3/6: extracting SQL Server schemas."
Write-DataQualityLine "Root: $rootFull"

try {
    Assert-DataQualitySystemNames -SystemNames $settings.SystemNames -Reason "Step 3 schema extraction"
    Assert-DataQualitySqlConnections -SqlConnections $settings.SqlConnections
    Initialize-DataQualityToolPath -Settings $settings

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
    Complete-DataQualityStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
