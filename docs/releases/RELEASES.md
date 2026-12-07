# Windows x64 binary release

## Build from local sources

Run from the Meta-BI checkout with the paired Meta checkout beside it. The example uses an offline feed at `C:\NuGet`.

```powershell
$ErrorActionPreference = 'Stop'

.\scripts\build-offline.ps1 -PackageDirectory C:\NuGet

..\meta\Meta\Installer\package-offline.ps1 -PackageDirectory C:\NuGet
if ($LASTEXITCODE) { throw 'Meta packaging failed.' }

.\MetaInstaller\Installer\package-offline.ps1 -MetaRepo ..\meta -PackageDirectory C:\NuGet
if ($LASTEXITCODE) { throw 'Meta-BI packaging failed.' }
```

The packagers restore and publish from the checkouts using `C:\NuGet`. Meta-BI builds against the selected Meta checkout and records both source commits in `release.xml`.

For a clean SDK 9.0.101 installation, stage the third-party dependencies and these `8.0.11` packages in `C:\NuGet`. The default packaging command also restores the Windows x64 runtime packs.

| Purpose | Package IDs |
| --- | --- |
| Targeting packs | `Microsoft.NETCore.App.Ref`, `Microsoft.AspNetCore.App.Ref`, `Microsoft.WindowsDesktop.App.Ref` |
| App host and single-file installer | `Microsoft.NETCore.App.Host.win-x64`, `Microsoft.NET.ILLink.Tasks` |
| Windows x64 publishing | `Microsoft.NETCore.App.Runtime.win-x64`, `Microsoft.AspNetCore.App.Runtime.win-x64`, `Microsoft.WindowsDesktop.App.Runtime.win-x64` |

Distribute the two zips from the same build:

- `Meta\Installer\bin\publish\meta-offline-win-x64-*-framework-dependent-shared.zip` in the Meta checkout
- `MetaInstaller\Installer\bin\publish\meta-bi-offline-win-x64-*-framework-dependent-shared.zip` in the Meta-BI checkout

The default needs the .NET 8 x64 Runtime on the target server. To ship the runtime with the tools, add `-SelfContained` to both packaging commands. The corresponding zips end in `self-contained-shared.zip`.

## Install or upgrade

Copy both zips to the server. Run in PowerShell as the account that will use the tools.

```powershell
$metaZip = Get-ChildItem C:\ReleaseInbox\meta-offline-*.zip | Sort-Object LastWriteTime -Descending | Select-Object -First 1
$biZip = Get-ChildItem C:\ReleaseInbox\meta-bi-offline-*.zip | Sort-Object LastWriteTime -Descending | Select-Object -First 1
$stage = Join-Path $env:TEMP ([guid]::NewGuid().ToString('N'))
Expand-Archive -LiteralPath $metaZip.FullName -DestinationPath "$stage\meta"
Expand-Archive -LiteralPath $biZip.FullName -DestinationPath "$stage\meta-bi"
& "$stage\meta\install-meta.exe"
if ($LASTEXITCODE) { throw 'Meta installation failed.' }
& "$stage\meta-bi\install-meta-bi.exe"
if ($LASTEXITCODE) { throw 'Meta-BI installation failed.' }
$env:PATH = "$env:LOCALAPPDATA\meta\bin;$env:PATH"
```

Stop jobs using that installation before installing a newer pair. Both installers copy into `%LOCALAPPDATA%\meta\bin` and add it to user PATH. Keep applications outside that directory.

## Create the standalone DQ repository

Run on the application authoring machine with the installed `bin` on PATH. Use a new directory and follow the setup prompts. For existing credential-free settings, supply their path when prompted. Keep connection values in environment variables or the scheduler's secret configuration.

```powershell
$bin = Split-Path (Get-Command meta-mesh.exe -CommandType Application).Source
& "$bin\meta-mesh.exe" run --workspace "$bin\offline-corpus-probe\Probe.MetaMesh" --operation setup --verbose
$app = 'C:\Apps\data-quality' # Folder entered during setup
git -C $app init
git -C $app add -- .gitignore probe-settings.ps1 Probe.MetaMesh
```

The application repository holds the workspace, settings and optional authored rules. Its ignore rules exclude SQL exports, generated workspaces, packs and logs. Existing probe folders can migrate by reusing their settings in a new application folder. The app folder stays separate from the product installation.

## Run the application

On the server, supply the environment variables named in `probe-settings.ps1` and set the application path.

```powershell
$mesh = 'C:\Apps\data-quality\Probe.MetaMesh'
meta-mesh run --workspace $mesh --operation import --verbose
if ($LASTEXITCODE) { throw 'Import, bind, or generation failed.' }
meta-mesh run --workspace $mesh --operation inspect --verbose
if ($LASTEXITCODE) { throw 'Inspection failed.' }
```

After reviewing the generated pack, deploy it. Schedule `run` to measure the current assessment.

```powershell
meta-mesh run --workspace $mesh --operation deploy --verbose
if ($LASTEXITCODE) { throw 'Deployment failed.' }
meta-mesh run --workspace $mesh --operation run --verbose
if ($LASTEXITCODE) { throw 'Measurement failed.' }
```

The Grafana dashboard and import instructions ship in `bin\Grafana`.

## QA smoke test

Copy `MetaInstaller\Tests\test-offline-release.ps1` alongside the zips. To test deployment and measurement, use a disposable SQL Server instance with no `MetaDQ` database.

```powershell
$env:META_QA_SQL = 'Server=qa-test;Database=master;Integrated Security=true;Encrypt=true'
.\test-offline-release.ps1 -MetaRelease $metaZip.FullName -MetaBiRelease $biZip.FullName -SqlConnectionEnv META_QA_SQL
```

Omit `-SqlConnectionEnv` to test the package payloads and application setup without SQL Server. Use `-ImportOnly` to test import, binding and SQL generation against a server that already hosts MetaDQ.
