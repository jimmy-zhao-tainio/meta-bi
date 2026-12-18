# MetaDataQuality application

Install the [combined Meta-BI release](../../docs/releases/RELEASES.md) and put its `bin` on PATH. The application runs compiled CLIs through MetaMesh. The examples below use PowerShell as a shell. No PowerShell scripts are needed at runtime.

## Create an application

In a terminal, run

```powershell
meta-data-quality setup
```

Select databases by number on the local default SQL Server instance (`.`). Include upstream databases that supply tables. For each database, choose a suggested mapping, enter your own, reuse another database's settings or leave destinations unmapped. Review the preview and confirm a new folder outside the installation. Setup uses your current Windows account and saves no credentials.

Every import makes all selected schemas available for binding and discovers views and inline table-valued functions. Each `--database` also gets automatic [table monitoring](../../MetaDataQuality/Grafana/README.md#table-monitoring), even when it contains no transforms. A `--reference` database supplies schema only.

For PowerShell ISE or unattended setup, repeat `--database` for each database in the chain.

```powershell
$app = 'C:\Apps\data-quality'
meta-data-quality setup --application $app --database SourceDb --database SalesDb --database ReportingDb
if ($LASTEXITCODE) { throw 'Application setup failed.' }
```

- Use `--reference ReferenceDb` if you explicitly want only the schema from a database even when it contains views.
- For a single database on another server, use `--database SalesDb --connection-env DQ_SALES_SQL`. Set that variable to its connection string in the shell or scheduler before running the application.
- Use `--target-view-suffix _Load` to map `dbo.Orders_Load` to `dbo.Orders`. Add `--target-table-suffix _Live` to map it to `dbo.Orders_Live`. Repeat `--ignore-column` for destination columns to skip if present.
- `meta-data-quality setup --application C:\Apps\second-site --configuration C:\Apps\data-quality\DataQuality.MetaDataQualityApplication` reuses a modeled configuration in a fresh folder.

Keep `.gitignore`, `DataQuality.MetaMesh/`, `DataQuality.MetaDataQualityApplication/` and `Rules/` in the application repository. The ignore file excludes exports, generated workspaces, SQL packs and logs. Existing script-based applications need a new setup. Recreate their settings in the application workspace. Setup does not execute or migrate previous settings scripts.

## Destination validation

Source binding resolves the inputs of a transform. Destination validation checks a mapped view's output against its table. It is inactive without a mapping. The preview reads names from SQL Server and counts matches per view. A table can exist and still fail validation during import.

Run these in the existing application folder. `mapping list` works offline. Preview and interactive editing require database access and VIEW DEFINITION.

```powershell
meta-data-quality mapping list
meta-data-quality mapping edit --database SalesDb
meta-data-quality mapping preview
```

In scripts, use `mapping set`. Append `--preview` to try a change without saving. The first matching pattern wins. Quote regexes and replacements with single quotes in PowerShell.

```powershell
meta-data-quality mapping set --database SalesDb --suffix _Load --ignore-column LoadedAt
meta-data-quality mapping set --database SourceDb --copy-from SalesDb
meta-data-quality mapping set --database ReportingDb --suffix _Load --replace-with _Live
meta-data-quality mapping set --database ReportingDb `
    --pattern '^(dbo\.Summary.+)_Load$' --replacement '$1' `
    --pattern '^(.+)_Load$' --replacement '${1}_Live'
meta-data-quality import
meta-data-quality status
```

`--copy-from` copies mappings and ignored columns once. Changing a suffix or pattern keeps the ignored columns unless you supply a new list or `--clear-ignored`. Use `--none` to remove both. After any change, run `import` to rebuild and validate the transforms, then `deploy` to update the assessment. The next `nightly` also performs both steps.

## Add business rules

Run `meta-data-quality rule add` to see the available checks. Use `meta-data-quality help rule add row-count` for one command's options. The same commands work in PowerShell, ISE and scripts. Repeat a command with the same rule name to update it in place.

Run from the application folder or pass `--application`. With multiple checked databases, include `--database` on each change.

**One violation raises a critical alarm by default.** Use your own table or view and column names. Add `--schema` to override the default schema.

```powershell
Set-Location 'C:\Apps\data-quality'
meta-data-quality rule add missing-value --database SalesDb --name "Closed orders need dates" --table Orders --column ClosedAt --when State --equals Closed
meta-data-quality rule add duplicate-key --database SalesDb --name "Order key" --table Orders --column Region --column OrderNo
meta-data-quality rule add ordered-pair --database SalesDb --name "Date order" --table Orders --start OpenedAt --end ClosedAt
meta-data-quality rule add range --database SalesDb --name "Discount range" --table Orders --column Discount --min 0 --max 100
meta-data-quality rule add permitted-values --database SalesDb --name "Known states" --table Orders --column State --allow Open --allow Closed
meta-data-quality rule list
```

- `missing-value` counts NULLs. `--start` and `--end` check start ≤ end among rows with both values present.
- `duplicate-key` counts all rows in repeated key groups, including matching NULLs. Three rows with the same key give three affected rows, one repeated key and two excess rows.
- `--min` and `--max` are inclusive. Either bound can stand alone. Repeat `--allow` for each permitted value. SQL Server compares according to the column type and collation. Both checks exclude NULLs. Use a separate `missing-value` rule when the value is mandatory.
- `--when` and `--equals` restrict the population to one column matching a literal. An empty population has no percentage or alarm.
- For a new rule, `--warn-at 1 --critical-at 5` warns on the first violation and escalates at five. Table rules also accept percentages of checked rows. The highest threshold reached wins. Every violation is a finding regardless of alarm level.

### Monitor table changes

Each whole-source run reads SQL Server partition metadata once for the physical tables in the deployed MetaSchema. The next nightly refresh picks up new tables and retires removed ones. Previous counts remain in `MetaDQ.dbo.TableCountHistory`. A table reintroduced after retirement starts a new series. A single-check retry leaves these trends untouched.

An unavailable estimate leaves a gap. The run continues, prints a query identifying the affected tables and returns a failure code. Check permissions and rerun `nightly` after schema changes. Memory-optimized and external tables lack a supported estimate.

Monitoring alone adds no DQ checks. To raise alarms, choose a rule per table. Both use the existing nightly run and require no SQL Server Change Tracking configuration.

```powershell
meta-data-quality rule add fixed-table --database SalesDb --name "Legal provisions" --table Laws --ignore-column AuditId --ignore-column LoadedAt
meta-data-quality rule add row-count --database SalesDb --name "Event volume" --table Events --warn-at 5% --critical-at 10%
meta-data-quality nightly
```

- **Fixed** scans every row. Use it for small reference tables. The first successful scan sets the baseline. Changes to the row count, compared values or column definitions raise a critical alarm. Row order is irrelevant. Duplicates, NULLs and trailing spaces matter. Unsupported, masked or encrypted columns must be excluded. MetaDQ stores a count and a SHA-256 fingerprint. It cannot show the old row values or detect edits reversed between scans.
- **Row count** sums SQL Server's estimated [partition counts](https://learn.microsoft.com/en-us/sql/relational-databases/system-catalog-views/sys-partitions-transact-sql) without reading table rows. Use absolute limits such as `--warn-at 10000` or percentages of the reference. Growth from zero has no percentage and trips the highest configured percentage alarm when monitoring growth. Omitting limits on a new rule makes any count change critical. Equal counts cannot reveal edits.

| Row-count setting | Behavior |
|---|---|
| `--compare-to refresh` (default) | Each successful whole-source run advances the comparison. A single-check retry repeats the comparison. Before the first refresh the first successful count is the reference. |
| `--compare-to run` | Each successful measurement advances the comparison, including manual retries. |
| `--compare-to baseline` | Compare with the first count until you explicitly reset it. |
| `--direction both` (default), `growth` or `shrinkage` | To set different limits in each direction, create two named rules. |

Repeat `--ignore-column` for each column to exclude from a fixed table. Every name must exist and at least one column must remain. The list applies only to this rule. Destination mapping settings have no effect.

For a rules workspace created before column exclusions were available, refresh its model once from the installed release. Run this from the application directory, replacing `SalesDb` with the folder name under `Rules`. The saved rule instances stay in place.

```powershell
$bin = Split-Path -Parent (Get-Command meta-data-quality.exe).Source
Copy-Item -LiteralPath (Join-Path $bin 'DataQuality\MetaDataQualityRule\model.xml') -Destination '.\Rules\SalesDb\model.xml'
```

Update the rule and check the saved settings.

```powershell
meta-data-quality rule update --database SalesDb --name "Legal provisions" --ignore-column AuditId --ignore-column LoadedAt
meta-data-quality rule list --database SalesDb
meta-data-quality nightly
```

Supplying names replaces the list. Omitting them keeps it. Use `rule update --name "Legal provisions" --database SalesDb --clear-ignored-columns` to compare all columns again. Changing the set starts a new baseline on the next successful scan. Reordering it keeps the baseline.

Dismissing a finding clears its active alarm and preserves the original measurement and baseline. To replace the baseline, verify the table and run the following together. The next successful scan sets a new baseline. Previous measurements remain in `MetaDQ.dbo.TableChanges`.

```powershell
meta-data-quality rule reset-baseline --database SalesDb --name "Legal provisions"
meta-data-quality nightly
```

Expand a flagged rule in Grafana or run `EXEC MetaDQ.dbo.Dashboard;` for all comparisons. [Set up notifications](../../MetaDataQuality/Grafana/README.md#notify-the-bi-team) to alert the BI team.

### Write a query that returns violations

Save a single SQL Server SELECT in `Rules/Balance.sql` under the application folder. Create `Rules` first for an older application. Return enough information to locate and correct each exception.

```sql
WITH Totals AS (
    SELECT AccountId, SUM(Amount) AS Posted
    FROM dbo.Postings
    GROUP BY AccountId
)
SELECT b.AccountId, b.Budget, t.Posted, b.Budget - COALESCE(t.Posted, 0) AS Difference
FROM dbo.Budgets AS b
LEFT JOIN Totals AS t ON t.AccountId = b.AccountId
WHERE b.Budget <> COALESCE(t.Posted, 0)
ORDER BY b.AccountId;
```

```powershell
meta-data-quality rule add query --database SalesDb --name "Unbalanced account" --file .\Rules\Balance.sql
meta-data-quality nightly
```

Each returned row is a violation. Zero rows is clean. A query returning `COUNT(*)` alone always returns a row, even when the count is zero. Query rules take row-count alarms only.

Commit the SQL file alongside the rule. Generation rereads it using MetaTransformScript and stops on unsupported SQL, multiple statements or writes. Use the supported SELECT syntax, including CTEs. The saved check records the query and counts. In SSMS, open **Check SQL** and run **Investigate** for up to 20 rows from current data.

### Change rules

Edit a rule by name. Omitted alarm limits and filters stay in place. Use `off` to remove one limit and `--clear-filter` to remove a filter. Use matching units and keep the critical limit above the warning limit.

```powershell
meta-data-quality rule update --database SalesDb --name "Event volume" --warn-at 7%
meta-data-quality rule list --database SalesDb
meta-data-quality rule remove --database SalesDb --name "Date order"
```

Commit the changed `Rules/` workspace, even when empty. Avoid sensitive filter values because literals are saved with the rule.

After editing rules, rebuild the SQL from the last successful import. Generation runs offline and leaves deployed checks and results untouched.

```powershell
meta-data-quality generate
```

From another folder, use `meta-data-quality generate --application 'C:\Apps\data-quality'`. Review the SQL and run `meta-data-quality deploy` when ready. Changes to source definitions, schemas or destination mappings still require `import`.

The next `meta-data-quality nightly` imports, deploys and runs the updated checks together. A standalone `run` uses the last deployment. SQL Server resolves object and column references at execution. A missing column is an execution error. An alarm leaves the run successful if execution succeeded.

## Import, deploy and run

For local databases, the Windows account running the command or scheduled job needs access to the database schemas and module definitions. Checks need read access to the source. Deployment needs rights in the shared MetaDQ database on the same SQL Server and permission to create it if absent.

```powershell
Set-Location 'C:\Apps\data-quality'
meta-data-quality status
meta-data-quality import
if ($LASTEXITCODE) { throw 'Import, binding or generation failed.' }
meta-mesh run --workspace .\DataQuality.MetaMesh --operation inspect
if ($LASTEXITCODE) { throw 'Inspection failed.' }
```

Review `DataQualityViews-SalesDb.sql` before the first deployment.

```powershell
meta-data-quality deploy
if ($LASTEXITCODE) { throw 'Deployment failed.' }
meta-data-quality run
if ($LASTEXITCODE) { throw 'Review the run in MetaDQ.dbo.Diagnostics.' }
```

Sources run in sequence. By default, up to four checks run concurrently per source. Each has 1,800 seconds from the start of execution. A timeout saves **Timed out** and lets other checks continue. New failures produce a nonzero exit code. Later runs skip a timed-out check until a manual retry succeeds.

## Schedule a nightly refresh

For local SQL Server with Windows authentication, preview the schedule and then create it. Use 24-hour local time. The Mesh operation shows the command syntax. Only the CLI command with an explicit time can create a task.

```powershell
meta-data-quality setup-schedule --application 'C:\Apps\data-quality' --at 02:00 --preview
meta-data-quality setup-schedule --application 'C:\Apps\data-quality' --at 02:00
```

Windows runs the task daily under the account that created it, with local access only and no saved password. The account needs write access to the application folder and the SQL permissions above. Setup leaves existing tasks alone. To change the time or disable the task, open **Task Scheduler Library** and find **MetaDataQuality - data-quality** (the suffix is the application folder name).

For network access, configure the job account in Task Scheduler and use the installed `meta-data-quality.exe` with arguments `nightly --application "C:\Apps\data-quality"`. To run the refresh immediately, use

```powershell
meta-data-quality nightly --application 'C:\Apps\data-quality'
if ($LASTEXITCODE) { throw 'Check the latest report in C:\Apps\data-quality\TestRuns.' }
```

`nightly` runs the application's `import`, `deploy` and `run` operations in order. A failed import stops before deployment. A failed deployment stops before execution. Each source deploys separately. The CLI rejects overlapping application operations in the same folder and leaves `status` available.

Reviews carry forward when the same check and transformation can be identified. A timed-out check stays paused across refreshes even if its ID changes, provided its definition uniquely identifies the check in both assessments. Use **Run again** in SSMS to retry it.

To run only the deployed checks, schedule `run` with the application folder as the working directory. If your application predates the `nightly` operation, use `setup --configuration` as shown above to create a fresh application with your current settings.

To run directly against a deployed store, supply the variable containing its connection string. Omit `--source-database` to run all registered sources.

```powershell
$env:META_DQ_STORE = 'Server=your-server;Database=MetaDQ;Integrated Security=true;Encrypt=true'
meta-data-quality run --connection-env META_DQ_STORE --source-database SalesDb --parallelism 4 --timeout-seconds 1800
```

## Configure systems

Edit the records in `DataQuality.MetaDataQualityApplication/instances/`. The [sample workspace](../../MetaDataQuality/Workspaces/MetaDataQualityApplication) shows two systems, a source dependency and ordered mapping rules.

| Entity | Purpose |
|---|---|
| `Application` | Set `Parallelism`, `CheckTimeoutSeconds` and `DeployTimeoutSeconds`. Deployment defaults to 120 seconds. Zero disables the deployment timeout only. |
| `DatabaseSystem` | Use a unique local key as `Id`. Set `SystemName` for binding and `DefaultSchema`. Every system contributes a schema. For a custom connection, set `ConnectionEnvironmentVariable` and optionally `ExpectedDatabase` to check the catalog. |
| `LocalWindowsAuthentication` | Link a database system to use Windows authentication on the local SQL Server. Set `ExpectedDatabase` and omit `ConnectionEnvironmentVariable`. |
| `TransformImport` | Link a system whose views and inline table-valued functions should be imported. At least one system needs an import. |
| `OptionalImport` | Allow an import to have no transform modules. For monitored databases, a complete empty schema can also retire the last table. |
| `CheckGeneration` | Generate and run checks and monitor every modeled table. Configure each target database once. |
| `SourceSystem` | Link an import to each additional database system visible during binding. The executing system is always included first. |
| `TargetMapping` | Link an import to a regular expression and replacement. `PreviousMappingId` establishes precedence. |
| `IgnoredTargetColumn` | Name a target column to ignore if present when binding this import. |

Use a key starting with a letter, followed by letters, digits, underscores or hyphens. System names must be unique. For ordered records, link each member to its predecessor within the same collection.

The first matching target rule wins. Patterns use case-insensitive, culture-invariant .NET regular expressions against schema-qualified view names. Replacements can use captures such as `$1` or `${1}_Live`. Unmatched views and functions remain targetless. Run `import` after changing the mappings.

## Use the application from C#

Reference `MetaDataQuality.Core` for application workspaces and `MetaDataQuality.SqlServer` for reading sources and running registered checks. Supply the application folder, a connection string for the check store and a cancellation token.

```csharp
using MetaDataQuality.Core;
using MetaDataQuality.Core.Application;
using MetaDataQuality.SqlServer;

var status = ApplicationStatus.Read(folder);
var settings = status.Settings;
var sales = settings.FindImportSystem("Sales");
var workspaces = new ApplicationWorkspaces(folder, sales);
var inspection = await new MetaDataQualityInspectionService()
    .InspectWorkspaceAsync(workspaces.Checks, cancellationToken);

var runner = new SqlCheckRunner(storeConnectionString);
var result = await runner.RunAsync("Sales", settings.DqParallelism,
    settings.DqCheckTimeoutSeconds, cancellationToken);
```

`status.BindingBySystem` contains current source and destination counts. Inspection reads the saved check workspace and its binding evidence. The runner executes the deployed checks for one registered database. Use `RegisteredSourcesAsync()` to list database names.

To preview destinations against the live catalog and refresh the SQL inputs for all configured transform sources, use

```csharp
var source = SqlCheckSource.FromSystem(sales);
var preview = SqlSourceCatalog.ReadDestinations(source).Preview(sales.TargetMappings);
var count = await SqlModuleExport.SyncAsync(folder, settings, cancellationToken);
var modules = SqlModules.Split(folder, settings);
```

`SqlSourceCatalog.ReadModulesAsync(source)` streams the original SQL and catalog names without writing files. Sync uses those names for renamed objects and reads every required source before replacing previous exports.

For fresh output, `workspaces.DiscoverAsync(cancellationToken)` creates a check workspace from saved transforms and binding. SQL generation and deployment are separate operations.

To edit mappings under the application lock, use `DataQualityApplication.UpdateMappings(folder, current => current.WithMappings(sales.Key, [TargetMapping.ForSuffix("_Load")], []))`. When it returns `MappingUpdate.Saved`, reimport and deploy before running the new checks.

## Inspect or repeat an operation

`import` runs `sync` → `split` → `import-transforms` → `extract-schemas` → `bind` → `generate`. Each step is also a MetaMesh operation. For example, to repeat binding and generation after correcting the binding settings, run

```powershell
meta-mesh run --workspace .\DataQuality.MetaMesh --operation bind
if ($LASTEXITCODE) { throw 'Binding failed.' }
meta-data-quality generate
if ($LASTEXITCODE) { throw 'Generation failed.' }
meta-data-quality inspect --workspace .\DataQualityWS\SalesDb --show-cases
```

The terminal shows a live progress bar. PowerShell ISE and redirected output use plain text with counts and elapsed time. Each import and binding pass has its own total. During a run, the count shows finished attempts out of the checks scheduled this time. The summary lists successes, errors, timeouts and checks skipped after earlier timeouts. For diagnostics, append `--verbose` to a `meta-mesh run` command.

`meta-data-quality status` shows the application folder, databases, check status and next command. Use `meta-data-quality configuration` for concurrency, check and deployment timeouts, and database roles. Both accept `--application` from another directory.

Check `TestRuns/` for import failures and partial binding reports. Keep `TransformWS/`, `SchemaWS/`, `BindingWS/` and `DataQualityWS/` together when moving generated outputs. The application generates all supported checks. To select a subset manually, pass `--candidate-kind` once per family to `meta-data-quality from-transform-workspace`.

## Review in SSMS and Grafana

```sql
EXEC MetaDQ.dbo.Dashboard;
EXEC MetaDQ.dbo.Dashboard @SourceDatabaseName=N'SalesDb', @Transform=N'dbo.Orders_Load';
EXEC MetaDQ.dbo.Diagnostics;
```

**Checks** counts each displayed check once per source. **Checks with results** includes successful clean results. **Open findings** adds target contract violations to findings awaiting review. When one check flags two transformations, a source-wide run executes it once and reports two findings. Each has its own decision and reason. Analysis limitations, execution errors and timeouts are separate. Diagnostics includes the binding, validation, generation and execution details.

For example, if eight transformations use a left join and one uses an inner join, only the exception needs review when this pattern is flagged. A missing-filter finding likewise appears only on transformations that omit the filter.

An inferred reference or unique-key check applies only to transformations using the measured join direction. A transformation that joins the same tables in reverse can contribute evidence about the relationship without receiving that result.

The [Grafana overview](../../MetaDataQuality/Grafana/README.md) shows target contract violations, findings by check, rule alarms and review decisions. Expand a finding for evidence and copy **Check SQL** into SSMS when available.

In SSMS, the first `dbo.Dashboard` grid summarizes the selected scope. The second lists each check by object, including **Not run** and **No suspect rows**. Failed attempts come first. The **Object** column identifies a transform, table or query. Use `@Details=1` for category totals including reviewed findings, or for transform diagnostics. `dbo.[Check]` runs a pending check or opens saved evidence.

- **Dismiss finding** records a `dbo.MarkNoIssue` decision for that finding. On refresh, **Open findings** and **Awaiting review** each decrease by one and **Marked no issue** increases by one. The saved outcome stays visible.
- **Run again** (`@Run=1`) explicitly retries one check. Direct SQL execution is synchronous and uses the SQL client's timeout. Use the CLI for parallelism and per-check timeout recording.
- **Failed attempt** opens the error when a newer attempt failed after a valid result.
- **Show SQL** returns the saved query and any investigation queries without executing them. **Left input keys** and **Right input keys** include all join key columns.
- **Investigate** requests current evidence. For table changes it reads the last 20 saved observations.

A SQL execution error keeps the previous valid result and review visible. Without a valid result the outcome is unknown. A clean result clears the finding. **Timed out** replaces the current result and removes its active finding or alarm. Previous measurements and decisions remain in history. Automatic runs skip the check until a manual retry succeeds. A source-wide run applies to every transformation that uses the check. A scoped run applies only to its selected transformation.

### Refresh status

Each source publishes independently. `dbo.Dashboard` and Grafana display the same assessment. On first deployment, contract violations are visible immediately. After a later deployment, the previous findings, decisions and alarms stay visible until a whole-source run publishes the replacement.

| Refresh | What the dashboard shows |
|---|---|
| Pending | Waiting for the first whole-source run of the registered checks. |
| Running | Previous results and the number of checks finished out of those planned. |
| Failed | Results from before the interrupted run. |
| Incomplete | Timeouts and checks skipped after a timeout allow the other results to publish. SQL errors and missing table counts hold a replacement. Successful checks can still update the displayed assessment. |
| Current | The refresh completed successfully. |

`EXEC MetaDQ.dbo.Diagnostics;` and `dbo.DashboardChecks` follow the **registered** checks. Use their commands to inspect failures or retry a timed-out check. Manual checks update the displayed assessment only when it matches the registration. Run `meta-data-quality run` for a new whole-source refresh.

`dbo.AssessmentPublication` shows the registered, executing and published IDs and progress. `dbo.RunCheckSkip` links each skipped check to the original timeout, even when the check ID changes. A skip adds no execution or measurement.

After unregistering a source, use `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence` to read saved history. Use `dbo.TransformationCoverage`, `dbo.ConformanceFindings` and `dbo.CandidateCoverage` to inspect a particular assessment.

## Interpreting repeated rows

For a validated SQL Server view that supplies its target table's complete primary key, `OutputDuplicateRisk` measures the deployed view grouped by the mapped output columns. The summary counts repeated keys and all output rows in those groups. Separately, `JoinMultiplicityExplosion` measures matches per left input row at each replayable join, including joins that project right-side details. Two left rows sharing a key count as two affected inputs if each matches multiple right rows.

MetaDataQuality also generates checks for transforms that reduce rows to one per key. For a consumed `ROW_NUMBER() = 1` selection or an equality-correlated `TOP (1)`, `ForcedUniqueness` reports keys with multiple eligible rows and their input counts. `NonDeterministicRowSelection` reports each key with multiple possible winners. The summary counts affected keys (`FindingGroupCount`) and all competing first-place rows across those keys (`TotalSuspectCount`). A unique winner with several older versions appears only in the first check. Unordered `TOP (1)` and `ORDER BY (SELECT NULL)` make every eligible row a possible winner. For `ORDER BY Timestamp DESC, NEWID()`, only rows sharing the latest timestamp can win. For grouped projections of keys and `MIN` or `MAX`, `ConflictingDiscardedValues` reports groups whose aggregate inputs differ, including groups with both a value and NULL. Choosing an extreme may be intentional.

The checks measure the input to the reduction. It can be a bound table, derived table, or CTE. Referenced CTEs are replayed in declaration order, preserving their joins, filters, projections and duplicate rows. A ranking window can also read a join directly. Correlated lookups apply the driving table's filter. Window keys and deterministic ordering terms must be exposed columns. Inputs that need external session state or recursive CTE execution are outside this coverage. Inspection identifies the transform and operation for each detected site.
