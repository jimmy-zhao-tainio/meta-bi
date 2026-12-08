param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "5-dq"
)

. (Join-Path $PSScriptRoot "0-data-quality-common.ps1")

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}

$settings = Get-DataQualitySettings -RootFull $rootFull
$databases = @(Get-DataQualityTransformDatabases)
$context = New-DataQualityRunContext -RootFull $rootFull -RunName $RunName
$startTime = [DateTime]::Now
$logIndex = 1
$finalStatus = "STEP 5 PASSED: DataQuality generation completed cleanly"
$exitCode = 0
 
Write-DataQualityLine "Step 5/6: generating DataQuality workspace and SQL."
Write-DataQualityLine "Root: $rootFull"

try {
    if (@(Get-DataQualityDatabases).Count -eq 0) { Write-DataQualityLine "No systems configured for DataQuality."; exit 0 }
    $requiredCorpusFailures = @(Get-LatestRequiredCorpusFailures -RootFull $rootFull)
    Initialize-DataQualityToolPath -Settings $settings

    Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityWS"
    Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityViews.sql"
    foreach ($database in (Get-DataQualityDatabases)) {
        Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityViews-$database.sql"
    }

    Invoke-StepRunDataQuality `
        -SqlConnections $settings.SqlConnections `
        -RunDqEffective $true `
        -AllowDqWithImportFailuresEffective $false `
        -RequiredCorpusFailures $requiredCorpusFailures `
        -RootFull $rootFull `
        -LogsPath $context.LogsPath `
        -FailurePath $context.FailurePath `
        -ExecutableReports $context.ExecutableReports `
        -PhaseFailureRecords $context.PhaseFailureRecords `
        -LogIndex ([ref]$logIndex) `
        -FinalStatus ([ref]$finalStatus) `
        -ExitCode ([ref]$exitCode)

    if ($context.PhaseFailureRecords.Count -gt 0) {
        $finalStatus = "STEP 5 FAILED: DataQuality generation had failures"
        $exitCode = 30
    }
} catch {
    $finalStatus = "STEP 5 FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Write-Host $finalStatus
} finally {
    Complete-DataQualityStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
