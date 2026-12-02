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
    [string]$ExtractSystem,
    [string]$ExtractPersistentSystem,
    [string]$MgmtSystem,
    [string]$StagingSystem,
    [string]$DataWarehouseSystem,
    [string]$ExtractDefaultSchema,
    [string]$ExtractPersistentDefaultSchema,
    [string]$StagingDefaultSchema,
    [string]$DataWarehouseDefaultSchema,
    [string]$ExtractSql,
    [string]$ExtractPersistentSql,
    [string]$MgmtSql,
    [string]$StagingSql,
    [string]$DataWarehouseSql,
    [string[]]$PlatformTargetColumnsToIgnoreIfPresent,
    [int]$DqDeployTimeoutSeconds = -1,
    [string]$Root = $PSScriptRoot,
    [string]$RunName
)

. (Join-Path $PSScriptRoot "0-probe-common.ps1")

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

if ([string]::IsNullOrWhiteSpace($MetaBinPath)) { $MetaBinPath = [Environment]::GetEnvironmentVariable("META_BIN_PATH") }
if ([string]::IsNullOrWhiteSpace($ExtractSystem)) { $ExtractSystem = [Environment]::GetEnvironmentVariable("EXTRACT_SYSTEM") }
if ([string]::IsNullOrWhiteSpace($ExtractPersistentSystem)) { $ExtractPersistentSystem = [Environment]::GetEnvironmentVariable("EXTRACT_PERSISTENT_SYSTEM") }
if ([string]::IsNullOrWhiteSpace($MgmtSystem)) { $MgmtSystem = [Environment]::GetEnvironmentVariable("MGMT_SYSTEM") }
if ([string]::IsNullOrWhiteSpace($MgmtSystem)) { $MgmtSystem = "MgmtDb" }
if ([string]::IsNullOrWhiteSpace($StagingSystem)) { $StagingSystem = [Environment]::GetEnvironmentVariable("STAGING_SYSTEM") }
if ([string]::IsNullOrWhiteSpace($DataWarehouseSystem)) { $DataWarehouseSystem = [Environment]::GetEnvironmentVariable("DATA_WAREHOUSE_SYSTEM") }
if ([string]::IsNullOrWhiteSpace($ExtractDefaultSchema)) { $ExtractDefaultSchema = [Environment]::GetEnvironmentVariable("EXTRACT_DEFAULT_SCHEMA") }
if ([string]::IsNullOrWhiteSpace($ExtractPersistentDefaultSchema)) { $ExtractPersistentDefaultSchema = [Environment]::GetEnvironmentVariable("EXTRACT_PERSISTENT_DEFAULT_SCHEMA") }
if ([string]::IsNullOrWhiteSpace($StagingDefaultSchema)) { $StagingDefaultSchema = [Environment]::GetEnvironmentVariable("STAGING_DEFAULT_SCHEMA") }
if ([string]::IsNullOrWhiteSpace($DataWarehouseDefaultSchema)) { $DataWarehouseDefaultSchema = [Environment]::GetEnvironmentVariable("DATA_WAREHOUSE_DEFAULT_SCHEMA") }
if ([string]::IsNullOrWhiteSpace($ExtractSql)) { $ExtractSql = [Environment]::GetEnvironmentVariable("EXTRACT_SQL") }
if ([string]::IsNullOrWhiteSpace($ExtractPersistentSql)) { $ExtractPersistentSql = [Environment]::GetEnvironmentVariable("EXTRACT_PERSISTENT_SQL") }
if ([string]::IsNullOrWhiteSpace($MgmtSql)) { $MgmtSql = [Environment]::GetEnvironmentVariable("MGMT_SQL") }
if ([string]::IsNullOrWhiteSpace($StagingSql)) { $StagingSql = [Environment]::GetEnvironmentVariable("STAGING_SQL") }
if ([string]::IsNullOrWhiteSpace($DataWarehouseSql)) { $DataWarehouseSql = [Environment]::GetEnvironmentVariable("DATA_WAREHOUSE_SQL") }
if ($null -eq $PlatformTargetColumnsToIgnoreIfPresent -or $PlatformTargetColumnsToIgnoreIfPresent.Count -eq 0) {
    $platformColumnsText = [Environment]::GetEnvironmentVariable("PLATFORM_TARGET_COLUMNS_TO_IGNORE_IF_PRESENT")
    if ([string]::IsNullOrWhiteSpace($platformColumnsText)) {
        $PlatformTargetColumnsToIgnoreIfPresent = @("UpdateAudit_ID")
    } else {
        $PlatformTargetColumnsToIgnoreIfPresent = @($platformColumnsText -split ',' | ForEach-Object { $_.Trim() } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    }
}
if ($DqDeployTimeoutSeconds -lt 0) {
    $dqDeployTimeoutText = [Environment]::GetEnvironmentVariable("DQ_DEPLOY_TIMEOUT_SECONDS")
    if ([string]::IsNullOrWhiteSpace($dqDeployTimeoutText)) {
        $DqDeployTimeoutSeconds = 120
    } elseif (-not [int]::TryParse($dqDeployTimeoutText, [ref]$DqDeployTimeoutSeconds) -or $DqDeployTimeoutSeconds -lt 0) {
        throw ("DQ_DEPLOY_TIMEOUT_SECONDS must be a non-negative integer. Value: {0}" -f $dqDeployTimeoutText)
    }
}

$rootFull = [System.IO.Path]::GetFullPath($Root)
if (-not (Test-Path -LiteralPath $rootFull -PathType Container)) {
    throw "Root folder not found: $rootFull"
}

if (-not [string]::IsNullOrWhiteSpace($MetaBinPath)) {
    $metaBinFull = [System.IO.Path]::GetFullPath($MetaBinPath)
    if (-not (Test-Path -LiteralPath $metaBinFull -PathType Container)) {
        throw "MetaBinPath folder not found: $metaBinFull"
    }

    $env:PATH = $metaBinFull + [System.IO.Path]::PathSeparator + $env:PATH
}

$databases = Get-ProbeDatabases
$rawInputs = Get-ProbeRawInputs
$systemNames = @{
    Extract = $ExtractSystem
    ExtractPersistent = $ExtractPersistentSystem
    Mgmt = $MgmtSystem
    Staging = $StagingSystem
    DataWarehouse = $DataWarehouseSystem
}
$defaultSchemaNames = @{
    Extract = $ExtractDefaultSchema
    ExtractPersistent = $ExtractPersistentDefaultSchema
    Staging = $StagingDefaultSchema
    DataWarehouse = $DataWarehouseDefaultSchema
}
$sqlConnections = @{
    Extract = $ExtractSql
    ExtractPersistent = $ExtractPersistentSql
    Mgmt = $MgmtSql
    Staging = $StagingSql
    DataWarehouse = $DataWarehouseSql
}

try {
    if ($noCleanEffective) { throw "NoClean is no longer supported for output workspace creation. Use the numbered steps to reuse completed workspaces." }
    if ($SyncSqlObjects -and $skipSplitEffective) { throw "SyncSqlObjects cannot be combined with SkipSplit." }
    Assert-ProbeSystemNames -SystemNames $systemNames -Reason "The probe"
    if ($runSchemaExtractEffective) {
        Assert-ProbeSqlConnections -SqlConnections $sqlConnections
    }
    if ($runDqDeployEffective) {
        Assert-ProbeDqDeploySqlConnections -SqlConnections $sqlConnections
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
$finalStatus = "PROBE PASSED CLEAN"
$exitCode = 0

Write-ProbeLine "Offline corpus probe starting."
Write-ProbeLine "Root: $rootFull"
Write-ProbeLine "Run folder: $runPath"
Write-ProbeLine ("Options: SkipSplit={0}; NoClean={1}; RunSchemaExtract={2}; RunBinding={3}; RunDQ={4}; RunDQDeploy={5}; AllowDqWithImportFailures={6}; DqDeployTimeoutSeconds={7}" -f $skipSplitEffective, $noCleanEffective, $runSchemaExtractEffective, $runBindingEffective, $runDqEffective, $runDqDeployEffective, $allowDqWithImportFailuresEffective, $DqDeployTimeoutSeconds)
Write-ProbeLine ("Systems/target prefixes: Extract={0}; ExtractPersistent={1}; Mgmt={2}; Staging={3}; DataWarehouse={4}" -f (Get-ProbeSystemNameForTarget -SystemNames $systemNames -Database "Extract"), (Get-ProbeSystemNameForTarget -SystemNames $systemNames -Database "ExtractPersistent"), (Get-ProbeSystemNameForTarget -SystemNames $systemNames -Database "Mgmt"), (Get-ProbeSystemNameForTarget -SystemNames $systemNames -Database "Staging"), (Get-ProbeSystemNameForTarget -SystemNames $systemNames -Database "DataWarehouse"))
Write-ProbeLine ("Default schemas for one-part source identifiers: Extract={0}; ExtractPersistent={1}; Staging={2}; DataWarehouse={3}" -f (Format-ProbeOptionalValue $defaultSchemaNames["Extract"]), (Format-ProbeOptionalValue $defaultSchemaNames["ExtractPersistent"]), (Format-ProbeOptionalValue $defaultSchemaNames["Staging"]), (Format-ProbeOptionalValue $defaultSchemaNames["DataWarehouse"]))
Write-ProbeLine ("Sparse platform target-column ignores: {0}" -f ($PlatformTargetColumnsToIgnoreIfPresent -join ", "))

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
        Write-ProbeLine "Cleaning generated workspaces for enabled phases."
        Remove-GeneratedPath -RootFull $rootFull -RelativePath "TransformWS"
        if ($runSchemaExtractEffective) { Remove-GeneratedPath -RootFull $rootFull -RelativePath "SchemaWS" }
        if ($runBindingEffective) { Remove-GeneratedPath -RootFull $rootFull -RelativePath "BindingWS" }
        if ($runDqEffective) {
            Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityWS"
            Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityViews.sql"
            Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityViews-Staging.sql"
            Remove-GeneratedPath -RootFull $rootFull -RelativePath "DataQualityViews-DataWarehouse.sql"
        }
    } else {
        Write-ProbeLine "Clean skipped."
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
        -PlatformTargetColumnsToIgnoreIfPresent $PlatformTargetColumnsToIgnoreIfPresent `
        -LogsPath $logsPath `
        -ExecutableReports $executableReports `
        -PhaseFailureRecords $phaseFailureRecords `
        -LogIndex ([ref]$logIndex)

    Invoke-StepRunDataQuality `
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
        throw "Deployment blocked because an earlier probe phase failed."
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
        $finalStatus = "PROBE FAILED: no workspace could be created"
        $exitCode = 10
    } elseif ($finalStatus -eq "PROBE PASSED CLEAN") {
        if ($failureRecords.Count -gt 0) {
            $finalStatus = "PROBE PASSED WITH FAILURES"
        }

        if ($phaseFailureRecords.Count -gt 0) {
            $finalStatus = "PROBE PASSED WITH FAILURES"
            $exitCode = 30
        }
    }
} catch {
    $finalStatus = "PROBE FAILED: $($_.Exception.Message)"
    $exitCode = 1
    Add-Content -LiteralPath $summaryPath -Value $finalStatus -Encoding UTF8
    Write-Error $_
} finally {
    $endTime = [DateTime]::Now
    Write-ProbeSummary `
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
    Write-Host "Probe reports written to $runPath"
    Write-Host "Final status: $finalStatus"
}

exit $exitCode
