param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "4-binding"
)

. (Join-Path $PSScriptRoot "0-probe-common.ps1")

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}

$settings = Get-ProbeSettings -RootFull $rootFull
$databases = @(Get-ProbeDatabases)
$context = New-ProbeRunContext -RootFull $rootFull -RunName $RunName
$startTime = [DateTime]::Now
$logIndex = 1
$finalStatus = "STEP 4 PASSED: binding completed cleanly"
$exitCode = 0

Write-ProbeLine "Step 4/6: binding TransformScript workspaces."
Write-ProbeLine "Root: $rootFull"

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
