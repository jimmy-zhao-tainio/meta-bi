#requires -Version 5.1
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string] $MetaRelease,
    [Parameter(Mandatory)][string] $MetaBiRelease,
    [string] $RuntimeRoot = "$env:ProgramFiles\dotnet",
    [string] $SqlConnectionEnv,
    [switch] $ImportOnly
)

$ErrorActionPreference = 'Stop'
$metaReleasePath = (Resolve-Path -LiteralPath $MetaRelease).ProviderPath
$biReleasePath = (Resolve-Path -LiteralPath $MetaBiRelease).ProviderPath
$fixture = Join-Path ([IO.Path]::GetTempPath()) ('meta-release-test-' + [guid]::NewGuid().ToString('N').Substring(0, 12))
[void][IO.Directory]::CreateDirectory($fixture)
$install = Join-Path $fixture 'Installed Meta'
$bin = Join-Path $install 'bin'
$app = Join-Path $fixture "DQ team's application"
$mesh = Join-Path $app 'DataQuality.MetaMesh'
$metaStage = Join-Path $fixture 'meta-release'
$biStage = Join-Path $fixture 'meta-bi-release'
$git = Get-Command git.exe -CommandType Application -ErrorAction SilentlyContinue

function Invoke-InstalledCommand {
    param([string] $File, [string[]] $Arguments)
    & $File @Arguments
    if ($LASTEXITCODE) { throw "$([IO.Path]::GetFileName($File)) $($Arguments[0]) failed (exit $LASTEXITCODE)." }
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
    PATH = "$bin;$env:SystemRoot\System32;$env:SystemRoot;$env:SystemRoot\System32\WindowsPowerShell\v1.0"
    DOTNET_ROOT = $RuntimeRoot
    DOTNET_ROOT_X64 = $RuntimeRoot
    DOTNET_HOST_PATH = $null
    NUGET_PACKAGES = (Join-Path $fixture 'empty-cache')
    META_BIN_PATH = $null
    META_DQ_INSTALLED_BIN = $null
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
        Expand-Archive -LiteralPath $metaReleasePath -DestinationPath $metaStage
        Expand-Archive -LiteralPath $biReleasePath -DestinationPath $biStage
        Invoke-InstalledCommand "$metaStage\install-meta.exe" @('--help') | Out-Null
        Invoke-InstalledCommand "$biStage\install-meta-bi.exe" @('--help') | Out-Null
        # Use the same payload overlay as the installers in a disposable directory.
        [void][IO.Directory]::CreateDirectory($bin)
        Copy-Item -Path "$metaStage\payload\meta\bin\*" -Destination $bin -Force -Recurse
        Copy-Item -Path "$biStage\payload\meta-bi\bin\*" -Destination $bin -Force -Recurse
        $foundation = [xml](Get-Content -LiteralPath "$bin\meta.release.xml" -Raw)
        $manifest = [xml](Get-Content -LiteralPath "$bin\release.xml" -Raw)
        $biFoundation = @($manifest.MetaRelease.Product | Where-Object name -EQ 'meta')
        if (@($manifest.MetaRelease.Product).Count -ne 2 -or
            @($manifest.MetaRelease.Product | Where-Object { !$_.version -or $_.commit -notmatch '^[0-9a-f]{40,64}$' }).Count -or
            $biFoundation.Count -ne 1 -or $foundation.MetaRelease.Product.commit -ne $biFoundation[0].commit -or
            $foundation.MetaRelease.flavor -ne $manifest.MetaRelease.flavor) {
            throw 'Meta and Meta-BI packages disagree on the Meta source revision or use different release flavors.'
        }
        $tools = @(Get-ChildItem -LiteralPath $bin -Filter 'meta*.exe' -File)
        foreach ($tool in $tools) {
            Invoke-InstalledCommand $tool.FullName @('help') | Out-Null
        }
        Write-Host "Started $($tools.Count) product CLIs from the combined payload."
        Invoke-InstalledCommand "$bin\meta.exe" @('status', '--workspace', "$bin\MetaMesh")
        if (!(Test-Path -LiteralPath "$bin\Grafana\overview.json" -PathType Leaf)) { throw 'Missing Grafana dashboard.' }

        $config = Join-Path $fixture 'data-quality-settings.ps1'
        @'
@{ Systems = @{ Fixture = @{
    SystemName = '__DATABASE__'
    ExpectedDatabase = '__DATABASE__'
    ConnectionEnv = 'META_RELEASE_TEST_SQL'
    TargetViewSuffix = '_Load'
    GenerateDataQuality = $true
} } }
'@.Replace('__DATABASE__', $database) | Set-Content -LiteralPath $config -Encoding UTF8
        & "$bin\DataQuality\DataQuality.MetaMesh\setup.ps1" -ApplicationDirectory $app -SettingsPath $config
        if (Get-ChildItem -LiteralPath $app -Recurse -File | Where-Object Extension -In '.cmd', '.exe' |
            Select-Object -First 1) {
            throw 'Application setup copied product scripts.'
        }
        if (Get-ChildItem -LiteralPath $app -Recurse -File -Filter '*.ps1' | Where-Object Name -NE 'data-quality-settings.ps1') {
            throw 'Application setup copied product scripts.'
        }
        $configHash = (Get-FileHash -LiteralPath "$app\data-quality-settings.ps1").Hash
        $workspaceHash = (Get-FileHash -LiteralPath "$mesh\instances\OperationStep.xml").Hash
        Invoke-InstalledCommand "$bin\meta-mesh.exe" @('run', '--workspace', $mesh, '--operation', 'status', '--verbose')

        Copy-Item -Path "$metaStage\payload\meta\bin\*" -Destination $bin -Force -Recurse
        Copy-Item -Path "$biStage\payload\meta-bi\bin\*" -Destination $bin -Force -Recurse
        if ((Get-FileHash -LiteralPath "$app\data-quality-settings.ps1").Hash -ne $configHash -or
            (Get-FileHash -LiteralPath "$mesh\instances\OperationStep.xml").Hash -ne $workspaceHash) {
            throw 'Refreshing the product payload modified the application.'
        }
        Invoke-InstalledCommand "$bin\meta-mesh.exe" @('run', '--workspace', $mesh, '--operation', 'status', '--verbose')

        if ($SqlConnectionEnv) {
            foreach ($operation in @('import', 'inspect')) {
                Invoke-InstalledCommand "$bin\meta-mesh.exe" @('run', '--workspace', $mesh, '--operation', $operation, '--verbose')
            }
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
                foreach ($operation in @('deploy', 'run')) {
                    Invoke-InstalledCommand "$bin\meta-mesh.exe" @('run', '--workspace', $mesh, '--operation', $operation, '--verbose')
                }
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
