param(
    [switch]$SyncSqlObjects,
    [switch]$SkipSplit,
    [switch]$NoClean,
    [switch]$RunSchemaExtract,
    [switch]$RunBinding,
    [switch]$RunDQ,
    [switch]$RunDQDeploy,
    [switch]$AllowDqWithImportFailures,
    [string]$MetaBinPath,
    [int]$DqDeployTimeoutSeconds = -1,
    [string]$Root = $PSScriptRoot,
    [string]$RunName
)

. (Join-Path $PSScriptRoot "0-data-quality-common.ps1")

$skipSplitEffective = [bool]$SkipSplit
$noCleanEffective = [bool]$NoClean
$runSchemaExtractEffective = [bool]$RunSchemaExtract
$runBindingEffective = [bool]$RunBinding
$runDqEffective = [bool]$RunDQ
$runDqDeployEffective = [bool]$RunDQDeploy
$allowDqWithImportFailuresEffective = [bool]$AllowDqWithImportFailures

$envRunSplit = Get-EnvFlag -Name "RUN_SPLIT"
if ($null -ne $envRunSplit) { $skipSplitEffective = -not $envRunSplit }
$envClean = Get-EnvFlag -Name "CLEAN"
if ($null -ne $envClean) { $noCleanEffective = -not $envClean }
$envSchema = Get-EnvFlag -Name "RUN_SCHEMA_EXTRACT"
if ($null -ne $envSchema) { $runSchemaExtractEffective = $envSchema }
$envBinding = Get-EnvFlag -Name "RUN_BINDING"
if ($null -ne $envBinding) { $runBindingEffective = $envBinding }
$envDq = Get-EnvFlag -Name "RUN_DQ"
if ($null -ne $envDq) { $runDqEffective = $envDq }
$envDqDeploy = Get-EnvFlag -Name "RUN_DQ_DEPLOY"
if ($null -ne $envDqDeploy) { $runDqDeployEffective = $envDqDeploy }
$envAllowDq = Get-EnvFlag -Name "ALLOW_DQ_WITH_IMPORT_FAILURES"
if ($null -ne $envAllowDq) { $allowDqWithImportFailuresEffective = $envAllowDq }

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}
$settings = Get-DataQualitySettings -RootFull $rootFull
if ($MetaBinPath) { $settings.MetaBinPath = $MetaBinPath }
Initialize-DataQualityToolPath -Settings $settings
if ($DqDeployTimeoutSeconds -lt 0) { $DqDeployTimeoutSeconds = $settings.DqDeployTimeoutSeconds }

$databases = @(Get-DataQualityTransformDatabases)
$rawInputs = Get-DataQualityRawInputs
$systemNames = $settings.SystemNames
$defaultSchemaNames = $settings.DefaultSchemaNames
$sqlConnections = $settings.SqlConnections

try {
    if ($noCleanEffective) { throw "NoClean is no longer supported for output workspace creation. Use the numbered steps to reuse completed workspaces." }
    if ($SyncSqlObjects -and $skipSplitEffective) { throw "SyncSqlObjects cannot be combined with SkipSplit." }
    Assert-DataQualitySystemNames -SystemNames $systemNames -Reason "The application"
    if ($runSchemaExtractEffective) {
        Assert-DataQualitySqlConnections -SqlConnections $sqlConnections
    }
    if ($runDqDeployEffective) {
        Assert-DataQualityDeploymentConnections -SqlConnections $sqlConnections
    }
} catch {
    Write-Host $_.Exception.Message
    exit 1
}

$timestamp = [DateTime]::Now.ToString("yyyyMMdd-HHmmss")
$runFolderName = $timestamp
if (-not [string]::IsNullOrWhiteSpace($RunName)) {
    $runFolderName += "_" + (ConvertTo-SafeName -Value $RunName)
}

$testRunsPath = Join-Path $rootFull "TestRuns"
$runPath = Join-Path $testRunsPath $runFolderName
$logsPath = Join-Path $runPath "logs"
New-Item -ItemType Directory -Path $logsPath -Force | Out-Null

$successPath = Join-Path $runPath "import-successes.tsv"
$failurePath = Join-Path $runPath "import-failures.tsv"
$skippedPath = Join-Path $runPath "import-skipped.tsv"
$summaryPath = Join-Path $runPath "import-summary.txt"
$splitSummaryPath = Join-Path $runPath "split-summary.txt"

"Timestamp`tPhase`tDatabase`tObjectKind`tPath`tTarget`tWorkspace`tLogFile" | Set-Content -LiteralPath $successPath -Encoding UTF8
"Timestamp`tPhase`tDatabase`tObjectKind`tPath`tTarget`tWorkspace`tExitCode`tFailureKind`tErrorSummary`tLine`tColumn`tLogFile" | Set-Content -LiteralPath $failurePath -Encoding UTF8
"Timestamp`tPhase`tDatabase`tObjectKind`tPath`tReason" | Set-Content -LiteralPath $skippedPath -Encoding UTF8

$startTime = [DateTime]::Now
$logIndex = 1
$attemptRecords = New-Object System.Collections.ArrayList
$successRecords = New-Object System.Collections.ArrayList
$failureRecords = New-Object System.Collections.ArrayList
$skippedRecords = New-Object System.Collections.ArrayList
$workspaceResults = New-Object System.Collections.ArrayList
$requiredCorpusFailures = @()
$phaseFailureRecords = New-Object System.Collections.ArrayList
$executableReports = New-Object System.Collections.ArrayList
$finalStatus = "DATA QUALITY PASSED CLEAN"
$exitCode = 0

Write-DataQualityLine "Data quality application starting."
Write-DataQualityLine "Root: $rootFull"
Write-DataQualityLine "Run folder: $runPath"
Write-DataQualityLine ("Options: SkipSplit={0}; NoClean={1}; RunSchemaExtract={2}; RunBinding={3}; RunDQ={4}; RunDQDeploy={5}; AllowDqWithImportFailures={6}; DqDeployTimeoutSeconds={7}" -f $skipSplitEffective, $noCleanEffective, $runSchemaExtractEffective, $runBindingEffective, $runDqEffective, $runDqDeployEffective, $allowDqWithImportFailuresEffective, $DqDeployTimeoutSeconds)

try {
    if ($SyncSqlObjects) {
        & (Join-Path $PSScriptRoot "0-step-sync-sql-objects.ps1") -Root $rootFull -SqlConnections $sqlConnections
    }
    Invoke-StepSplitSqlObjects `
        -SkipSplitEffective $skipSplitEffective `
        -RootFull $rootFull `
        -Databases $databases `
        -RawInputs $rawInputs `
        -LogsPath $logsPath `
        -SplitSummaryPath $splitSummaryPath `
        -LogIndex ([ref]$logIndex)

    if (-not $noCleanEffective) {
        Write-DataQualityLine "Cleaning generated workspaces for enabled phases."
        Remove-GeneratedPath -RootFull $rootFull -RelativePath "TransformWS"
        if ($runSchemaExtractEffective) { Remove-GeneratedPath -RootFull $rootFull -RelativePath "SchemaWS" }
        if ($runBindingEffective) { Remove-GeneratedPath -RootFull $rootFull -RelativePath "BindingWS" }
        if ($runDqEffective) {
            Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityWS"
            Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityViews.sql"
            foreach ($database in (Get-DataQualityDatabases)) {
                Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityViews-$database.sql"
            }
        }
    } else {
        Write-DataQualityLine "Clean skipped."
    }

    $importResult = Invoke-StepImportTransformWorkspaces `
        -RootFull $rootFull `
        -Databases $databases `
        -SystemNames $systemNames `
        -LogsPath $logsPath `
        -SuccessPath $successPath `
        -FailurePath $failurePath `
        -AttemptRecords $attemptRecords `
        -SuccessRecords $successRecords `
        -FailureRecords $failureRecords `
        -SkippedRecords $skippedRecords `
        -SkippedPath $skippedPath `
        -ExecutableReports $executableReports `
        -LogIndex ([ref]$logIndex)

    foreach ($result in $importResult.WorkspaceResults) {
        $null = $workspaceResults.Add($result)
    }
    $requiredCorpusFailures = @($importResult.RequiredCorpusFailures)

    Invoke-StepExtractSchemas `
        -RunSchemaExtractEffective $runSchemaExtractEffective `
        -RootFull $rootFull `
        -SystemNames $systemNames `
        -SqlConnections $sqlConnections `
        -LogsPath $logsPath `
        -ExecutableReports $executableReports `
        -PhaseFailureRecords $phaseFailureRecords `
        -LogIndex ([ref]$logIndex)

    Invoke-StepBindTransforms `
        -RunBindingEffective $runBindingEffective `
        -RootFull $rootFull `
        -SystemNames $systemNames `
        -DefaultSchemaNames $defaultSchemaNames `
        -RunPath $runPath `
        -LogsPath $logsPath `
        -ExecutableReports $executableReports `
        -PhaseFailureRecords $phaseFailureRecords `
        -LogIndex ([ref]$logIndex)

    Invoke-StepRunDataQuality `
        -SqlConnections $settings.SqlConnections `
        -RunDqEffective $runDqEffective `
        -AllowDqWithImportFailuresEffective $allowDqWithImportFailuresEffective `
        -RequiredCorpusFailures $requiredCorpusFailures `
        -RootFull $rootFull `
        -LogsPath $logsPath `
        -FailurePath $failurePath `
        -ExecutableReports $executableReports `
        -PhaseFailureRecords $phaseFailureRecords `
        -LogIndex ([ref]$logIndex) `
        -FinalStatus ([ref]$finalStatus) `
        -ExitCode ([ref]$exitCode)

    if ($runDqDeployEffective -and ($phaseFailureRecords.Count -gt 0 -or $failureRecords.Count -gt 0 -or $exitCode -ne 0)) {
        throw "Deployment blocked because an earlier application phase failed."
    }
    Invoke-StepDeployDataQuality `
        -RunDqDeployEffective $runDqDeployEffective `
        -RootFull $rootFull `
        -SqlConnections $sqlConnections `
        -DqDeployTimeoutSeconds $DqDeployTimeoutSeconds `
        -LogsPath $logsPath `
        -ExecutableReports $executableReports `
        -PhaseFailureRecords $phaseFailureRecords `
        -LogIndex ([ref]$logIndex)

    if ($workspaceResults.Count -gt 0 -and (@($workspaceResults | Where-Object { $_.Created }).Count -eq 0)) {
        $finalStatus = "DATA QUALITY FAILED: no workspace could be created"
        $exitCode = 10
    } elseif ($finalStatus -eq "DATA QUALITY PASSED CLEAN") {
        if ($failureRecords.Count -gt 0) {
            $finalStatus = "DATA QUALITY PASSED WITH FAILURES"
        }

        if ($phaseFailureRecords.Count -gt 0) {
            $finalStatus = "DATA QUALITY PASSED WITH FAILURES"
            $exitCode = 30
        }
    }
} catch {
    $finalStatus = "DATA QUALITY FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Add-Content -LiteralPath $summaryPath -Value $finalStatus -Encoding UTF8
    Write-Error $_
} finally {
    $endTime = [DateTime]::Now
    Write-DataQualitySummary `
        -StartTime $startTime `
        -EndTime $endTime `
        -RootFull $rootFull `
        -SummaryPath $summaryPath `
        -Databases $databases `
        -ExecutableReports $executableReports `
        -AttemptRecords $attemptRecords `
        -SuccessRecords $successRecords `
        -FailureRecords $failureRecords `
        -SkippedRecords $skippedRecords `
        -PhaseFailureRecords $phaseFailureRecords `
        -FinalStatus $finalStatus

    Write-Host ""
    Write-Host "Application reports written to $runPath"
    Write-Host "Final status: $finalStatus"
}

exit $exitCode
