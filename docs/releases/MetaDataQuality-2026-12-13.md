# MetaDataQuality release handoff · 13 December 2026

This snapshot covers [Meta-BI `2cdf8f4`](https://github.com/jimmy-zhao-tainio/meta-bi/tree/2cdf8f476c7eb25390a4339989294c042de688f1) on `main` and [Meta `442aafc`](https://github.com/jimmy-zhao-tainio/meta/tree/442aafc277c80a5bce0c6417a136456b9245727f) on `master`. Compare the installation's `release.xml` with the build records before updating a runbook. Internal source control may assign different commit IDs. [MetaDocs](https://metametabi.com/docs.html) is the product reference.

## What changed since the December 10 workflow

| Earlier instructions | Use at this revision |
|---|---|
| Package and install the two repositories separately | Build both from sibling checkouts and distribute one ZIP. |
| Copy product scripts into an application | Install the CLIs and create an application with `meta-data-quality setup`. MetaMesh runs the operations. |
| Invoke individual Mesh steps with `--verbose` for routine work | Use `meta-data-quality import`, `deploy`, `run` or `nightly`. Normal progress is available. |
| Copy Measure SQL, then call Explain | Copy **Check SQL** from the dashboard. The result includes the available follow-up commands. |
| Count every flagged result as open | **Open findings** reflects review decisions. The original outcome remains visible. |
| Write a rule to collect each table's row count | Whole-source runs collect table estimates automatically. Add rules for alarms. |

## 1. Build and install

Run in PowerShell in the Meta-BI checkout with `meta` alongside it. Supply the existing local or network package directory on the build machine.

```powershell
Set-Location C:\Git\meta-bi
.\scripts\build-offline.ps1 -PackageDirectory C:\NuGet -Package
if ($LASTEXITCODE) { throw 'Offline build failed.' }
Get-ChildItem .\MetaInstaller\Installer\bin\publish\meta-bi-offline-win-x64-*-framework-dependent-shared.zip
```

If both matching Release outputs already exist, `.\MetaInstaller\Installer\package-offline.ps1` packages them directly. Transfer the selected ZIP. The target needs the .NET 8 x64 Runtime. The package supplies the CLIs, including `meta-mesh` and `meta-lineage`, workspaces, application templates and Grafana files.

Stop running jobs. Extract the complete ZIP to an empty staging directory. From that directory, under the intended Windows account, run

```powershell
.\install-meta-bi.exe
if ($LASTEXITCODE) { throw 'Installation failed.' }
$env:PATH = "$env:LOCALAPPDATA\meta\bin;$env:PATH"
Get-Command meta-data-quality, meta-mesh, meta-convert | Select-Object Name, Source
```

The default installation updates the user PATH. `--directory C:\Tools\Meta\bin` selects a directory and leaves PATH management to the administrator. An in-place upgrade can leave obsolete files behind. Use an empty, versioned directory for a clean rollout and check the scheduled executable path if it moves. Keep applications outside the installation. See [release and smoke-test instructions](RELEASES.md).

## 2. Create and run an application

For a new application, `meta-data-quality setup` offers a database picker on the local default SQL Server instance using Windows authentication. For ISE and scripts, specify the inputs directly.

```powershell
$app = 'C:\Apps\data-quality'
meta-data-quality setup --application $app --database SalesDb --database ReportingDb --reference LookupDb
if ($LASTEXITCODE) { throw 'Setup failed.' }
Set-Location -LiteralPath $app
meta-data-quality status
meta-data-quality import
if ($LASTEXITCODE) { throw 'Import failed. See TestRuns.' }
meta-mesh run --workspace .\DataQuality.MetaMesh --operation inspect
if ($LASTEXITCODE) { throw 'Inspection failed.' }
```

Every selected schema participates in binding. Each `--database` supplies views and inline table-valued functions for discovery and receives table monitoring even without transforms. Use `--reference` for schema only. Target validation requires a target mapping. For example, setup option `--target-view-suffix _Load` maps `dbo.Orders_Load` to `dbo.Orders` when that naming convention applies.

Keep `.gitignore`, `DataQuality.MetaMesh/`, `DataQuality.MetaDataQualityApplication/` and authored `Rules/` in the application repository. Keep credentials, extracted SQL, generated workspaces, packs and logs out. For old script-based applications, recreate settings in a fresh folder. Setup with `--configuration` can reuse an existing modeled configuration. Preserve authored rules separately. Keep the existing MetaDQ database for history and reviews.

Import extracts, binds and generates the packs. Review `DataQualityViews-<system key>.sql` before first deployment. From the application folder run

```powershell
meta-data-quality deploy
if ($LASTEXITCODE) { throw 'Deployment failed.' }
meta-data-quality run
if ($LASTEXITCODE) { throw 'Check the run in MetaDQ.dbo.Dashboard.' }
```

For a large database, pause after deployment and run selected checks through SSMS. A standalone `run` uses the last deployment. After changing rules or source definitions, use the full sequence or `meta-data-quality nightly`.

## 3. Schedule and troubleshoot

```powershell
meta-data-quality setup-schedule --application $app --at 02:00 --preview
# Omit --preview to create the daily task.
meta-data-quality setup-schedule --application $app --at 02:00
```

The task runs `nightly` at local time under the creating account with local access and no stored password. Disable or edit **MetaDataQuality - data-quality** in Task Scheduler Library. The suffix is the application folder name. Existing tasks are left intact. For network access, configure the job account separately. It needs access to the application, source metadata, module definitions and source data, plus deployment rights on MetaDQ and permission to create it if absent.

- `nightly` runs import, deploy and run in order. A failed stage stops the sequence. Sources deploy separately on one SQL Server.
- Sources run sequentially. The default is four concurrent checks per source, 1,800 seconds per check and 120 seconds for deployment. Configure `Parallelism`, `CheckTimeoutSeconds` and `DeployTimeoutSeconds` in `DataQuality.MetaDataQualityApplication/instances/Application.xml`.
- A timeout lets the other checks continue. Automatic runs skip the timed-out check until a manual retry succeeds. A uniquely matched unchanged definition can keep its hold across renumbering.
- New timeouts, execution errors and missing table estimates can produce a nonzero exit code. A DQ alarm alone leaves successful execution successful. Look in `TestRuns/` for reports.

## 4. Author business rules

At this revision `rule add` opens an interactive wizard. For PowerShell scripts and ISE use **`rule set`**. Run the relevant examples from the application folder with actual table and column names.

```powershell
meta-data-quality rule set --database SalesDb --name "Closed orders" --table Orders --when State --equals Closed --required ClosedAt
meta-data-quality rule set --database SalesDb --name "Order key" --table Orders --unique Region --unique OrderNo
meta-data-quality rule set --database SalesDb --name "Date order" --table Orders --start OpenedAt --end ClosedAt
meta-data-quality rule set --database SalesDb --name "Discount" --table Orders --column Discount --min 0 --max 100
meta-data-quality rule set --database SalesDb --name "States" --table Orders --column State --allow Open --allow Closed
meta-data-quality rule set --database SalesDb --name "Reference data" --table Codes --fixed
meta-data-quality rule set --database SalesDb --name "Volume" --table Orders --row-count --compare-to refresh --direction both --warn-at 5% --critical-at 10%
meta-data-quality rule list --database SalesDb
```

One violation is critical by default. Range bounds are inclusive. Range and permitted-value rules skip NULLs. A required-value rule checks NULLs. Duplicate keys count every affected row. Reusing the same name edits the rule and can preserve omitted limits, bounds or filters.

For a custom condition, save a single supported SELECT in `Rules/Balance.sql`. Each returned row is a violation. Returning a single count row also reports a violation when that count is zero.

```sql
SELECT AccountId, ExpectedAmount, PostedAmount
FROM dbo.AccountBalance
WHERE ExpectedAmount <> PostedAmount OR ExpectedAmount IS NULL OR PostedAmount IS NULL;
```

```powershell
meta-data-quality rule set --database SalesDb --name "Balance" --query .\Rules\Balance.sql
if ($LASTEXITCODE) { throw 'Rule was not saved.' }
meta-data-quality nightly
```

A fixed-table rule scans the full table and detects content changes even at the same row count. The first successful scan establishes a baseline. A row-count rule uses estimated partition counts and cannot detect same-size edits. Compare against the previous whole-source refresh, previous measurement or initial baseline. See [rule changes, baseline resets and supported options](../../scripts/DataQuality/README.md).

## 5. Review checks in SSMS

```sql
EXEC MetaDQ.dbo.Dashboard;
EXEC MetaDQ.dbo.Dashboard @SourceDatabaseName=N'SalesDb', @Transform=N'dbo.Orders_Load', @Details=1;
EXEC MetaDQ.dbo.Diagnostics;
SELECT * FROM MetaDQ.dbo.TimedOutChecks;
```

**Checks** counts registered checks per source. **Checks with results** includes clean outcomes. **Open findings** counts target contract violations plus checks awaiting review. A shared check counts once while any flagged placement awaits review. Coverage limitations and execution errors are separate.

The SSMS grid lists all placements including **Not run** and **No suspect rows**. Copy **Check SQL** for the selected row. `dbo.[Check]` executes a pending check or opens saved evidence. Use the commands it returns.

| Action | Effect |
|---|---|
| Run again | Retry this check explicitly. SSMS uses the client timeout. |
| Failed attempt | Inspect a failure after an earlier valid result. |
| Show SQL | Retrieve saved SQL, including available input-key queries for joins. |
| Investigate | Request current evidence or recent saved table observations. |
| Dismiss finding | Record a no-issue review for the placement using `dbo.MarkNoIssue`. |

A failed attempt preserves the last valid outcome within that assessment and placement. Without one, the result is unknown. A clean run clears the finding. Reviews can carry across uniquely matched definitions. Only active registrations in `dbo.CheckSource` contribute to current reporting. History remains in `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence`.

When a check is missing, inspect diagnostics and target mapping. An unreplayable join produces a coverage diagnostic. Join multiplicity is measured per input row using the supported predicate, including composite keys. Projecting right-side detail columns does not suppress it. Output duplicate checks require a modeled population and uniqueness key.

## 6. Configure Grafana

Use the installed `bin\Grafana` artifacts with the MSSQL data source pointing at MetaDQ. Follow [Grafana setup and reader grants](../../MetaDataQuality/Grafana/README.md) for the Text panel settings and SQL permissions. Deploy current SQL to make new rankings available.

- **overview.json** shows checks, results, open findings, evidence and rule alarms. At this revision marking a finding **no issue** closes the review and can leave the measured alarm active.
- **table-monitoring.json** plots 30 days of history across registered sources. **Top** selects up to 5, 10 or 20 tables per column. Largest tables uses the latest count. Decreases and increases prioritize departures from previous changes. Volatility uses the standard deviation of daily changes over seven days, taking the final count per UTC day and skipping gaps.
- **rule-alarms.sql** is a separate alert query. Use Table format, a threshold above 0 for warnings and critical alarms or above 1 for critical only, and a contact point. Importing dashboards alone sends no notifications.

Whole-source runs collect estimates from partition metadata. A missing estimate leaves a gap. A single-check retry adds no trend point. Rankings alone raise no alarms. History is available in `dbo.TableCountHistory`, `dbo.TableChanges` and `dbo.RuleMeasurements`.

**Known limitation at this revision.** During a run, the alert query can temporarily return two severities for a rule changing from critical to clean, or omit a rule changing from clean to critical. Recheck after the run finishes. Monitor execution failures separately.

## Related changes

The combined installer also supplies [meta-lineage](../../MetaLineage/README.md). Its [AdventureWorks example](../../Demos/AdventureWorksBiStackDemo/Lineage/README.md) traces SQL and analytical dependencies through saved workspaces with `sources`, `targets` and `explain`. Lineage is independent of the nightly quality assessment.
