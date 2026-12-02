param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "4-binding"
)

. (Join-Path $PSScriptRoot "0-probe-common.ps1")

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}

$databases = Get-ProbeDatabases
$settings = Get-ProbeSettings -RootFull $rootFull
$context = New-ProbeRunContext -RootFull $rootFull -RunName $RunName
$startTime = [DateTime]::Now
$logIndex = 1
$finalStatus = "STEP 4 PASSED: binding completed cleanly"
$exitCode = 0

Write-ProbeLine "Step 4/6: binding TransformScript workspaces."
Write-ProbeLine "Root: $rootFull"
Write-ProbeLine ("Default schemas for one-part source identifiers: Extract={0}; ExtractPersistent={1}; Staging={2}; DataWarehouse={3}" -f (Format-ProbeOptionalValue $settings.DefaultSchemaNames["Extract"]), (Format-ProbeOptionalValue $settings.DefaultSchemaNames["ExtractPersistent"]), (Format-ProbeOptionalValue $settings.DefaultSchemaNames["Staging"]), (Format-ProbeOptionalValue $settings.DefaultSchemaNames["DataWarehouse"]))
Write-ProbeLine ("Sparse platform target-column ignores: {0}" -f ($settings.PlatformTargetColumnsToIgnoreIfPresent -join ", "))

try {
    Assert-ProbeSystemNames -SystemNames $settings.SystemNames -Reason "Step 4 binding"
    Initialize-ProbeToolPath -Settings $settings

    Remove-GeneratedPath -RootFull $rootFull -RelativePath "BindingWS"

    Invoke-StepBindTransforms `
        -RunBindingEffective $true `
        -RootFull $rootFull `
        -SystemNames $settings.SystemNames `
        -DefaultSchemaNames $settings.DefaultSchemaNames `
        -RunPath $context.RunPath `
        -PlatformTargetColumnsToIgnoreIfPresent $settings.PlatformTargetColumnsToIgnoreIfPresent `
        -LogsPath $context.LogsPath `
        -ExecutableReports $context.ExecutableReports `
        -PhaseFailureRecords $context.PhaseFailureRecords `
        -LogIndex ([ref]$logIndex)

    if ($context.PhaseFailureRecords.Count -gt 0) {
        $finalStatus = "STEP 4 FAILED: binding had failures"
        $exitCode = 30
    }
} catch {
    $finalStatus = "STEP 4 FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Write-Host $finalStatus
} finally {
    Complete-ProbeStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
