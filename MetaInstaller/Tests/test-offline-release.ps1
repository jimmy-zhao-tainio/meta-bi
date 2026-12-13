#requires -Version 5.1
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string] $Release,
    [string] $RuntimeRoot = "$env:ProgramFiles\dotnet",
    [string] $SqlConnectionEnv,
    [switch] $ImportOnly
)

$ErrorActionPreference = 'Stop'
$releasePath = (Resolve-Path -LiteralPath $Release).ProviderPath
$fixture = Join-Path ([IO.Path]::GetTempPath()) ('meta-release-test-' + [guid]::NewGuid().ToString('N').Substring(0, 12))
[void][IO.Directory]::CreateDirectory($fixture)
$install = Join-Path $fixture 'Installed Meta'
$bin = Join-Path $install 'bin'
$app = Join-Path $fixture "DQ team's application"
$mesh = Join-Path $app 'DataQuality.MetaMesh'
$configuration = Join-Path $app 'DataQuality.MetaDataQualityApplication'
$stage = Join-Path $fixture 'meta-bi-release'
$installer = Join-Path $stage 'install-meta-bi.exe'
$git = Get-Command git.exe -CommandType Application -ErrorAction SilentlyContinue

function Invoke-InstalledCommand {
    param([string] $File, [string[]] $Arguments)
    & $File @Arguments
    if ($LASTEXITCODE) { throw "$([IO.Path]::GetFileName($File)) $($Arguments[0]) failed (exit $LASTEXITCODE)." }
}

function Invoke-ApplicationCommand {
    param([string] $Operation)
    Push-Location -LiteralPath $app
    try { Invoke-InstalledCommand "$bin\meta-data-quality.exe" @($Operation) }
    finally { Pop-Location }
}

function Get-ApplicationSnapshot {
    foreach ($file in Get-ChildItem -LiteralPath $mesh, $configuration -File -Recurse) {
        "$($file.FullName) $((Get-FileHash -LiteralPath $file.FullName).Hash)"
    }
}

function Invoke-FixtureSql {
    param([string] $Catalog, [string] $Query)
    $connectionInfo['Initial Catalog'] = $Catalog
    $connection = [System.Data.SqlClient.SqlConnection]::new($connectionInfo.ConnectionString)
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        $command.CommandText = $Query
        $command.ExecuteScalar()
    } finally { $connection.Dispose() }
}

$environment = @{}
$overrides = @{
    PATH = "$bin;$env:SystemRoot\System32;$env:SystemRoot"
    DOTNET_ROOT = $RuntimeRoot
    DOTNET_ROOT_X64 = $RuntimeRoot
    DOTNET_HOST_PATH = $null
    NUGET_PACKAGES = (Join-Path $fixture 'empty-cache')
    META_RELEASE_TEST_SQL = $null
}
$database = 'MetaReleaseTest_' + [guid]::NewGuid().ToString('N')
$sourceCreated = $false
$ownsStore = $false
try {
    if ($SqlConnectionEnv) {
        $connectionString = [Environment]::GetEnvironmentVariable($SqlConnectionEnv)
        if (!$connectionString) { throw "Set $SqlConnectionEnv to the SQL Server test connection." }
        $connectionInfo = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($connectionString)
        if (!$ImportOnly -and (Invoke-FixtureSql master "SELECT DB_ID(N'MetaDQ');") -isnot [DBNull]) {
            throw 'Full deployment requires a disposable SQL Server instance with no MetaDQ database. Use -ImportOnly to exercise discovery against an existing instance.'
        }
        Invoke-FixtureSql master "CREATE DATABASE [$database];"
        $sourceCreated = $true
        Invoke-FixtureSql $database @'
CREATE TABLE dbo.Item (ItemId int NOT NULL PRIMARY KEY, RefId int NOT NULL);
CREATE TABLE dbo.Reference (RefId int NOT NULL PRIMARY KEY);
CREATE TABLE dbo.Output (ItemId int NOT NULL, RefId int NOT NULL);
INSERT dbo.Reference VALUES (1), (3);
INSERT dbo.Item VALUES (1, 1);
'@
        Invoke-FixtureSql $database @'
CREATE VIEW dbo.Output_Load AS
SELECT i.ItemId, r.RefId
FROM dbo.Item AS i INNER JOIN dbo.Reference AS r ON i.RefId = r.RefId;
'@
        $overrides.META_RELEASE_TEST_SQL = $connectionInfo.ConnectionString
    }

    foreach ($key in $overrides.Keys) {
        $environment[$key] = [Environment]::GetEnvironmentVariable($key)
        [Environment]::SetEnvironmentVariable($key, $overrides[$key], 'Process')
    }
    Push-Location -LiteralPath $fixture
    try {
        Expand-Archive -LiteralPath $releasePath -DestinationPath $stage
        $installers = @(Get-ChildItem -LiteralPath $stage -Filter 'install-*.exe' -File -Recurse)
        if ($installers.Count -ne 1 -or $installers[0].FullName -ne $installer) {
            throw 'The combined release must contain one install-meta-bi.exe at the archive root.'
        }
        # Older installers ignore unknown arguments and could change the current user's installation.
        $help = Invoke-InstalledCommand $installer @('--help') | Out-String
        if ($help -notmatch '--directory') { throw 'This installer does not support a disposable installation directory.' }
        Invoke-InstalledCommand $installer @('--directory', $bin)
        $foundation = [xml](Get-Content -LiteralPath "$bin\meta.release.xml" -Raw)
        $manifest = [xml](Get-Content -LiteralPath "$bin\release.xml" -Raw)
        $biFoundation = @($manifest.MetaRelease.Product | Where-Object name -EQ 'meta')
        $bi = @($manifest.MetaRelease.Product | Where-Object name -EQ 'meta-bi')
        if (@($manifest.MetaRelease.Product).Count -ne 2 -or $biFoundation.Count -ne 1 -or $bi.Count -ne 1 -or
            @($manifest.MetaRelease.Product | Where-Object { !$_.version -or !$_.foundationVersion -or $_.commit -notmatch '^[0-9a-f]{40,64}$' }).Count -or
            @($foundation.MetaRelease.Product).Count -ne 1 -or $foundation.MetaRelease.Product.name -ne 'meta' -or
            $foundation.MetaRelease.Product.commit -ne $biFoundation[0].commit -or
            $foundation.MetaRelease.Product.version -ne $biFoundation[0].version -or
            $foundation.MetaRelease.Product.foundationVersion -ne $biFoundation[0].foundationVersion -or
            $bi[0].foundationVersion -ne $biFoundation[0].foundationVersion -or
            $foundation.MetaRelease.flavor -ne $manifest.MetaRelease.flavor) {
            throw 'Missing or inconsistent Meta and Meta-BI release metadata.'
        }
        $expectedTools = @(
            'meta', 'meta-cli', 'meta-docs', 'meta-mesh', 'meta-weave',
            'meta-analytics', 'meta-convert', 'meta-data-quality', 'meta-data-type', 'meta-data-type-conversion',
            'meta-data-warehouse', 'meta-datavault-business', 'meta-datavault-raw', 'meta-lineage',
            'meta-multi-dimensional', 'meta-orchestration', 'meta-pipeline', 'meta-schema', 'meta-sql', 'meta-tabular',
            'meta-transform-binding', 'meta-transform-pattern', 'meta-transform-script'
        )
        $tools = @(Get-ChildItem -LiteralPath $bin -Filter 'meta*.exe' -File)
        foreach ($name in $expectedTools) {
            if ($name -notin $tools.BaseName) { throw "Missing installed CLI $name.exe." }
        }
        foreach ($tool in $tools) {
            Invoke-InstalledCommand $tool.FullName @('help') | Out-Null
        }
        Write-Host "Started $($tools.Count) product CLIs from the combined payload."
        $workspaces = @(
            'MetaCli', 'MetaDocs', 'MetaMesh', 'MetaWeave',
            'MetaSchema', 'MetaDataType', 'MetaDataTypeConversion', 'MetaRawDataVault', 'MetaBusinessDataVault',
            'MetaDataVaultImplementation', 'MetaDataWarehouse', 'MetaDataWarehouseImplementation', 'MetaAnalytics',
            'MetaTabular', 'MetaMultiDimensional', 'MetaSql', 'MetaSqlDeployManifest', 'MetaTransformScript',
            'MetaTransformPattern', 'MetaTransformPatternInstance', 'MetaSqlScript', 'MetaTransformBinding',
            'MetaPipeline', 'MetaOrchestration', 'MetaDataQuality', 'MetaLineage'
        )
        foreach ($name in $workspaces) {
            if (!(Test-Path -LiteralPath "$bin\$name\workspace.meta" -PathType Leaf)) { throw "Missing installed workspace $name." }
        }
        foreach ($name in @('MetaMesh', 'MetaDataQuality')) {
            Invoke-InstalledCommand "$bin\meta.exe" @('status', '--workspace', "$bin\$name")
        }
        foreach ($artifact in @('overview.json', 'table-monitoring.json', 'rule-alarms.sql')) {
            if (!(Test-Path -LiteralPath "$bin\Grafana\$artifact" -PathType Leaf)) { throw "Missing Grafana artifact $artifact." }
        }

        if ((Test-Path -LiteralPath "$bin\meta-dq.ps1") -or
            (Get-ChildItem -LiteralPath "$bin\DataQuality" -Recurse -File -Filter '*.ps1')) {
            throw 'The installed MetaDataQuality application still contains PowerShell scripts.'
        }
        Invoke-InstalledCommand "$bin\meta-data-quality.exe" @(
            'setup', '--application', $app, '--database', $database,
            '--connection-env', 'META_RELEASE_TEST_SQL', '--key', 'Fixture', '--target-view-suffix', '_Load'
        )
        foreach ($path in @("$mesh\instances\OperationStep.xml", "$configuration\instances\DatabaseSystem.xml", "$app\.gitignore")) {
            if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "Setup did not create '$path'." }
        }
        if (Get-ChildItem -LiteralPath $app -Recurse -File | Where-Object Extension -In '.ps1', '.cmd', '.exe', '.dll' |
            Select-Object -First 1) {
            throw 'Application setup copied scripts or product binaries.'
        }
        $snapshot = @(Get-ApplicationSnapshot)
        Invoke-ApplicationCommand 'status'

        # A previous split installation used the same bin directory for both products.
        # Require the upgrade to restore missing tools from each side of the bundle.
        Remove-Item -LiteralPath "$bin\meta-mesh.exe", "$bin\meta-data-quality.exe"
        Invoke-InstalledCommand $installer @('--directory', $bin)
        foreach ($name in @('meta-mesh.exe', 'meta-data-quality.exe')) {
            if ((Get-FileHash -LiteralPath "$bin\$name").Hash -ne
                (Get-FileHash -LiteralPath "$stage\payload\meta-bi\bin\$name").Hash) {
                throw "Upgrade did not restore $name."
            }
        }
        if (Compare-Object -ReferenceObject $snapshot -DifferenceObject @(Get-ApplicationSnapshot) -CaseSensitive) {
            throw 'Upgrading the combined installation modified the application.'
        }
        Invoke-ApplicationCommand 'status'

        if ($SqlConnectionEnv) {
            Invoke-ApplicationCommand 'import'
            Invoke-InstalledCommand "$bin\meta-mesh.exe" @('run', '--workspace', $mesh, '--operation', 'inspect')
            if (!(Test-Path -LiteralPath "$app\DataQualityViews-Fixture.sql" -PathType Leaf)) { throw 'Import did not generate the SQL pack.' }
            if ($git) {
                Invoke-InstalledCommand $git.Source @('-C', $app, 'init', '--quiet')
                foreach ($output in @('Fixture-Views.txt', 'Fixture/', 'SchemaWS/', 'TransformWS/', 'BindingWS/', 'DataQualityWS/', 'TestRuns/', 'DataQualityViews-Fixture.sql')) {
                    Invoke-InstalledCommand $git.Source @('-C', $app, 'check-ignore', '--quiet', '--', $output)
                }
            }
            if (!$ImportOnly) {
                if ((Invoke-FixtureSql master "SELECT DB_ID(N'MetaDQ');") -isnot [DBNull]) {
                    throw 'A MetaDQ database appeared during fixture setup. Use a disposable SQL Server instance.'
                }
                $ownsStore = $true
                Invoke-ApplicationCommand 'deploy'
                Invoke-ApplicationCommand 'run'
                $checks = Invoke-FixtureSql MetaDQ "SELECT COUNT(*) FROM dbo.RunCheck AS c JOIN dbo.RunLog AS r ON r.RunId = c.RunId WHERE r.SourceDatabaseName = N'$database' AND r.Status = N'Completed' AND c.CompletedAtUtc IS NOT NULL AND c.ErrorMessage IS NULL;"
                $findings = Invoke-FixtureSql MetaDQ "SELECT FindingCount FROM dbo.DashboardSummary(N'$database') WHERE Population = N'Sources';"
                $orphan = Invoke-FixtureSql MetaDQ "SELECT COUNT(*) FROM dbo.FindingLog AS f JOIN dbo.RunLog AS r ON r.RunId = f.RunId WHERE r.SourceDatabaseName = N'$database' AND f.CandidateKind = N'JoinOrphan' AND f.FindingGroupCount = 1 AND f.TotalSuspectCount = 1;"
                if ($checks -ne 2 -or $findings -ne 1 -or $orphan -ne 1) { throw "Expected two completed checks and one reported missing reference. Observed $checks checks, $findings dashboard findings and $orphan matching evidence rows." }
                Write-Host "SQL Server completed $checks checks and saved $findings finding."
            }
        }
        Write-Host 'Offline release verification passed.'
    } finally { Pop-Location }
} finally {
    foreach ($key in $environment.Keys) { [Environment]::SetEnvironmentVariable($key, $environment[$key], 'Process') }
    try {
        if ($ownsStore) {
            Invoke-FixtureSql master "IF DB_ID(N'MetaDQ') IS NOT NULL BEGIN ALTER DATABASE [MetaDQ] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [MetaDQ]; END;"
        }
        if ($sourceCreated) {
            Invoke-FixtureSql master "ALTER DATABASE [$database] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$database];"
        }
    } finally {
        if ([IO.Directory]::Exists($fixture)) { [IO.Directory]::Delete($fixture, $true) }
    }
}
