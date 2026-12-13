# Windows x64 binary release

## Build from local sources

Run from the Meta-BI checkout with the Meta checkout beside it. Supply the offline NuGet folder once, using a local or network path.

```powershell
.\scripts\build-offline.ps1 -PackageDirectory C:\NuGet -Package
```

Distribute the single `meta-bi-offline-win-x64-*-framework-dependent-shared.zip` under `MetaInstaller\Installer\bin\publish`. It includes Meta, Meta-BI, their workspaces, the DataQuality application templates and Grafana. Packaging reads both Git commits into `release.xml`.

If you already built both checkouts at these revisions, run `.\MetaInstaller\Installer\package-offline.ps1` to package their Release outputs directly.

## Install or upgrade

The target needs the .NET 8 x64 Runtime. Stop jobs using the tools. Extract the ZIP and run `install-meta-bi.exe` as the account that will use both products. For example, with the selected ZIP in `C:\ReleaseInbox` run

```powershell
$release = Get-ChildItem C:\ReleaseInbox\meta-bi-offline-*.zip | Sort-Object LastWriteTime -Descending | Select-Object -First 1
$stage = Join-Path $env:TEMP ([guid]::NewGuid().ToString('N'))
Expand-Archive -LiteralPath $release.FullName -DestinationPath $stage
& "$stage\install-meta-bi.exe"
if ($LASTEXITCODE) { throw 'Meta-BI installation failed.' }
$env:PATH = "$env:LOCALAPPDATA\meta\bin;$env:PATH"
```

The installer updates `%LOCALAPPDATA%\meta\bin` and adds it to user PATH. To install directly into another directory without changing PATH, use `install-meta-bi.exe --directory C:\Tools\Meta\bin`. Keep applications outside the installation.

## Create the standalone MetaDataQuality repository

Put the installed `bin` on PATH. Run `meta-data-quality setup` in a terminal to select local databases and a new application folder. Setup uses Windows authentication on the local default SQL Server instance. For unattended setup or PowerShell ISE, pass the database names directly.

```powershell
$app = 'C:\Apps\data-quality'
meta-data-quality setup --application $app --database SalesDb
if ($LASTEXITCODE) { throw 'Application setup failed.' }
git -C $app init
git -C $app add -- .gitignore DataQuality.MetaMesh DataQuality.MetaDataQualityApplication
```

The repository owns the MetaMesh operations and the application configuration. Its ignore rules exclude SQL exports, generated workspaces, packs and logs. For older script-based applications, recreate the configuration in a fresh folder. Setup does not import the old settings scripts.

## Run the application

Run under a Windows account with access to the selected databases. Scheduled jobs use the scheduler's configured account.

```powershell
Set-Location 'C:\Apps\data-quality'
meta-data-quality status
meta-data-quality import
if ($LASTEXITCODE) { throw 'Import, bind, or generation failed.' }
meta-mesh run --workspace .\DataQuality.MetaMesh --operation inspect
if ($LASTEXITCODE) { throw 'Inspection failed.' }
```

After reviewing the generated pack, deploy it and run the registered checks.

```powershell
meta-data-quality deploy
if ($LASTEXITCODE) { throw 'Deployment failed.' }
meta-data-quality run
if ($LASTEXITCODE) { throw 'Check the run in MetaDQ.dbo.Dashboard.' }
```

For daily refresh, deployment and execution on local SQL Server, run `meta-data-quality setup-schedule` from the application folder. In ISE, use `meta-data-quality setup-schedule --at 02:00`. Append `--preview` to see the task without creating it. To run only deployed checks, schedule `run` from the application folder.

The default is four concurrent checks and a 30-minute timeout per check. [Application settings and manual retry instructions](../../scripts/DataQuality/README.md) cover scheduling and review. The Grafana dashboard and import instructions ship in `bin\Grafana`.

## QA smoke test

Copy `MetaInstaller\Tests\test-offline-release.ps1` alongside the ZIP. To test deployment and execution, use a disposable SQL Server instance with no `MetaDQ` database.

```powershell
$env:META_QA_SQL = 'Server=qa-test;Database=master;Integrated Security=true;Encrypt=true'
.\test-offline-release.ps1 -Release $release.FullName -SqlConnectionEnv META_QA_SQL
```

Omit `-SqlConnectionEnv` to test installation, upgrade and application setup without SQL Server. Use `-ImportOnly` to test import, binding and SQL generation against a server that already hosts MetaDQ.
