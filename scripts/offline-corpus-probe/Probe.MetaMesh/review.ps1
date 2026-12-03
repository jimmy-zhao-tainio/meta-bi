param([Parameter(Mandatory)][ValidateSet('Status','Inspect','VerifyTargets','Measure')][string]$Action)
$root = Split-Path -Parent $PSScriptRoot
. (Join-Path $root '0-probe-common.ps1')
$settings = Get-ProbeSettings -RootFull $root
$targets = @(Get-ProbeDqDatabases)

if ($Action -eq 'Status') {
    Write-Host "Probe: $root"
    foreach ($key in Get-ProbeSchemaDatabases) {
        $db = Get-ProbeSystemConfig $key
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
Initialize-ProbeToolPath -Settings $settings
if ($Action -eq 'Inspect') {
    $dq = Resolve-Executable -Name 'meta-data-quality'
    foreach ($key in $targets) {
        $checks = Join-Path $root "DataQualityWS\$key"
        if ((Test-ProbeOptionalTransformDatabase $key) -and !(Test-Path -LiteralPath "$checks\workspace.meta")) { continue }
        Write-Host "Inspecting $checks"
        & $dq inspect --workspace $checks --show-cases
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
    }
    return
}

# Verify every write target before the first deployment or measurement.
Assert-ProbeDqDeploySqlConnections $settings.SqlConnections
foreach ($key in $targets) {
    $config = Get-ProbeSystemConfig $key
    $builder = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($settings.SqlConnections[$key])
    $expected = if ($config.ExpectedDatabase) { $config.ExpectedDatabase } else { $builder.InitialCatalog }
    if (!$expected) { throw "Specify Database/Initial Catalog in the $key connection string." }
    $connection = [System.Data.SqlClient.SqlConnection]::new($builder.ConnectionString)
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        $command.CommandText = 'SELECT CASE WHEN DB_ID(@expected) = DB_ID() THEN 1 ELSE 0 END;'
        $null = $command.Parameters.Add('@expected', [System.Data.SqlDbType]::NVarChar, 128)
        $command.Parameters['@expected'].Value = $expected
        if ($command.ExecuteScalar() -ne 1) {
            throw "Connection for '$key' selects '$($connection.Database)'. Expected '$expected'."
        }
    } finally { $connection.Dispose() }
}
if ($Action -eq 'Measure') {
    Set-ProbeSqlConnectionEnvironment $settings.SqlConnections
    $sql = Resolve-Executable -Name 'meta-sql'
    foreach ($key in $targets) {
        if ((Test-ProbeOptionalTransformDatabase $key) -and !(Test-Path -LiteralPath (Join-Path $root "DataQualityViews-$key.sql"))) {
            Write-Host "Skipping $key (optional, no generated checks)."
            continue
        }
        Write-Host "Measuring $($settings.SystemNames[$key])"
        & $sql execute --connection-env (Get-ProbeConnectionEnvName $key) --query 'EXEC dq.Run @All = 1;' --timeout-seconds 0
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
    }
}
