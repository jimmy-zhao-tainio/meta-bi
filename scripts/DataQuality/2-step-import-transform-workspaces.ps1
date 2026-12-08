param(
    [string]$Root = $PSScriptRoot,
    [string]$RunName = "2-import"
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
$finalStatus = "STEP 2 PASSED: import completed cleanly"
$exitCode = 0

Write-DataQualityLine "Step 2/6: importing TransformScript workspaces."
Write-DataQualityLine "Root: $rootFull"

try {
    Assert-DataQualitySystemNames -SystemNames $settings.SystemNames -Reason "Step 2 import"
    Initialize-DataQualityToolPath -Settings $settings

    Remove-GeneratedPath -RootFull $rootFull -RelativePath "TransformWS"

    $importResult = Invoke-StepImportTransformWorkspaces `
        -RootFull $rootFull `
        -Databases $databases `
        -SystemNames $settings.SystemNames `
        -LogsPath $context.LogsPath `
        -SuccessPath $context.SuccessPath `
        -FailurePath $context.FailurePath `
        -AttemptRecords $context.AttemptRecords `
        -SuccessRecords $context.SuccessRecords `
        -FailureRecords $context.FailureRecords `
        -SkippedRecords $context.SkippedRecords `
        -SkippedPath $context.SkippedPath `
        -ExecutableReports $context.ExecutableReports `
        -LogIndex ([ref]$logIndex)

    foreach ($result in $importResult.WorkspaceResults) {
        $null = $context.WorkspaceResults.Add($result)
    }

    if ($context.WorkspaceResults.Count -gt 0 -and (@($context.WorkspaceResults | Where-Object { $_.Created }).Count -eq 0)) {
        $finalStatus = "STEP 2 FAILED: no workspace could be created"
        $exitCode = 10
    } elseif ($context.FailureRecords.Count -gt 0) {
        $finalStatus = "STEP 2 FAILED: import had failures"
        $exitCode = 4
    }
} catch {
    $finalStatus = "STEP 2 FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Write-Host $finalStatus
} finally {
    Complete-DataQualityStepRun -Context $context -StartTime $startTime -RootFull $rootFull -Databases $databases -FinalStatus $finalStatus
}

exit $exitCode
