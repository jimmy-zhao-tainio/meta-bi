param(
    [Parameter(Mandatory)][ValidateSet('Status','Inspect','VerifyTargets','Measure')][string]$Action,
    [string] $Root = (Split-Path -Parent $PSScriptRoot)
)
. (Join-Path (Split-Path -Parent $PSScriptRoot) '0-data-quality-common.ps1')
$settings = Get-DataQualitySettings -RootFull $root
$targets = @(Get-DataQualityDatabases)

if ($Action -eq 'Status') {
    Write-Host "Application: $root"
    foreach ($key in Get-DataQualitySchemaDatabases) {
        $db = Get-DataQualitySystemConfig $key
        $role = if ($db.GenerateDataQuality) { 'check' } elseif ($db.ImportTransforms) { 'import' } else { 'reference' }
        Write-Host ("{0} ({1})  {2}  sources: {3}" -f $key, $db.SystemName, $role, ($db.SourceSystems -join ', '))
        foreach ($kind in @('TransformWS', 'SchemaWS', 'BindingWS', 'DataQualityWS')) {
            $workspace = Join-Path $root "$kind\$key"
            if (Test-Path -LiteralPath "$workspace\workspace.meta") { Write-Host "  $workspace" }
        }
        $sqlFile = Join-Path $root "DataQualityViews-$key.sql"
        if (Test-Path -LiteralPath $sqlFile) { Write-Host "  $sqlFile" }
    }
    $reports = Join-Path $root 'TestRuns'
    $latest = if (Test-Path -LiteralPath $reports) {
        Get-ChildItem -LiteralPath $reports -Directory | Sort-Object Name -Descending | Select-Object -First 1
    }
    if ($latest) {
        Write-Host "Latest report: $($latest.FullName)"
        $summary = Join-Path $latest.FullName 'import-summary.txt'
        if (Test-Path -LiteralPath $summary) { Select-String -LiteralPath $summary -Pattern '^Final status:' | ForEach-Object { $_.Line } }
    } else { Write-Host 'No phase reports yet.' }
    return
}

if (!$targets.Count) { Write-Host 'No systems have GenerateDataQuality enabled.'; return }
Initialize-DataQualityToolPath -Settings $settings
if ($Action -eq 'Inspect') {
    $dq = Resolve-Executable -Name 'meta-data-quality'
    foreach ($key in $targets) {
        $checks = Join-Path $root "DataQualityWS\$key"
        if ((Test-DataQualityOptionalTransformDatabase $key) -and !(Test-Path -LiteralPath "$checks\workspace.meta")) { continue }
        Write-Host "Inspecting $checks"
        & $dq inspect --workspace $checks --show-cases
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
    }
    return
}

# Check the read context for each source before measurement.
Assert-DataQualityDeploymentConnections $settings.SqlConnections
$storeConnection = Get-DataQualityStoreConnection $settings.SqlConnections
if ($Action -eq 'Measure') {
    [Environment]::SetEnvironmentVariable('META_DQ_STORE', $storeConnection, 'Process')
    $sql = Resolve-Executable -Name 'meta-sql'
    foreach ($key in $targets) {
        if ((Test-DataQualityOptionalTransformDatabase $key) -and !(Test-Path -LiteralPath (Join-Path $root "DataQualityViews-$key.sql"))) {
            Write-Host "Skipping $key (optional, no generated checks)."
            continue
        }
        Write-Host "Running checks for $($settings.SystemNames[$key])"
        $sourceName = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($settings.SqlConnections[$key]).InitialCatalog.Replace("'", "''")
        & $sql execute --connection-env META_DQ_STORE --query "EXEC [MetaDQ].dbo.Measure @SourceDatabaseName=N'$sourceName';" --timeout-seconds 0
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
    }
    Write-Host "Open saved results in SQL Server with EXEC MetaDQ.dbo.Dashboard;"
}
