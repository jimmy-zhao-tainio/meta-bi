# MetaDataQuality application

Install the [combined Meta-BI release](../../docs/releases/RELEASES.md) and put its `bin` on PATH. The application runs compiled CLIs through MetaMesh. The examples below use PowerShell as a shell. No PowerShell scripts are needed at runtime.

## Create an application

In a terminal, run

```powershell
meta-data-quality setup
```

Select the databases you want together by number on the local default SQL Server instance (`.`). Include upstream databases that supply tables. Confirm a new folder outside the installation. Setup uses your current Windows account and saves no credentials.

Every import makes all selected schemas available for binding and discovers views and inline table-valued functions in each database. Databases without these transforms contribute their schemas only. New views are picked up on the next import.

For PowerShell ISE or unattended setup, repeat `--database` for each database in the chain.

```powershell
$app = 'C:\Apps\data-quality'
meta-data-quality setup --application $app --database SourceDb --database SalesDb --database ReportingDb
if ($LASTEXITCODE) { throw 'Application setup failed.' }
```

- Use `--reference ReferenceDb` if you explicitly want only the schema from a database even when it contains views.
- For a single database on another server, use `--database SalesDb --connection-env DQ_SALES_SQL`. Set that variable to its connection string in the shell or scheduler before running the application.
- Use `--target-view-suffix _Load` to map `dbo.Orders_Load` to `dbo.Orders`. Without a mapping, transforms remain targetless.
- `meta-data-quality setup --application C:\Apps\second-site --configuration C:\Apps\data-quality\DataQuality.MetaDataQualityApplication` reuses a modeled configuration in a fresh folder.

Keep `.gitignore`, `DataQuality.MetaMesh/` and `DataQuality.MetaDataQualityApplication/` in the application repository. The ignore file excludes exports, generated workspaces, SQL packs and logs. Existing script-based applications need a new setup. Recreate their settings in the application workspace. Setup does not execute or migrate previous settings scripts.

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
if ($LASTEXITCODE) { throw 'Review the run in MetaDQ.dbo.Dashboard.' }
```

Sources run in sequence. By default, up to four checks run concurrently per source. Each has 1,800 seconds from the start of execution. A timeout saves **Timed out** and lets other checks continue. New failures produce a nonzero exit code. Later runs skip a timed-out check until a manual retry succeeds.

## Schedule a nightly refresh

For local SQL Server with Windows authentication, run `meta-data-quality setup-schedule` in the application folder. Choose a time and confirm the task. The same setup is available as the `setup-schedule` Mesh operation.

In PowerShell ISE or an unattended shell, preview the task and then create it with an explicit local time.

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
| `OptionalImport` | Allow an import to have no transform modules. |
| `CheckGeneration` | Link an import whose checks should be generated, deployed and run. |
| `SourceSystem` | Link an import to each additional database system visible during binding. The executing system is always included first. |
| `TargetMapping` | Link an import to a regular expression and replacement. `PreviousMappingId` establishes precedence. |
| `IgnoredTargetColumn` | Name a target column to ignore if present when binding this import. |

Use a key starting with a letter, followed by letters, digits, underscores or hyphens. System names must be unique. For ordered records, link each member to its predecessor within the same collection.

The first matching target rule wins. Patterns use case-insensitive, culture-invariant .NET regular expressions against schema-qualified view names. Replacements can use captures such as `$1` or `${1}_Live`. Unmatched views and functions remain targetless. Run `import` after changing the mappings.

## Inspect or repeat an operation

`import` runs `sync` → `split` → `import-transforms` → `extract-schemas` → `bind` → `generate`. Each step is also a MetaMesh operation. For example, to repeat binding and generation after correcting the binding settings, run

```powershell
meta-mesh run --workspace .\DataQuality.MetaMesh --operation bind
if ($LASTEXITCODE) { throw 'Binding failed.' }
meta-mesh run --workspace .\DataQuality.MetaMesh --operation generate
if ($LASTEXITCODE) { throw 'Generation failed.' }
meta-data-quality inspect --workspace .\DataQualityWS\SalesDb --show-cases
```

The terminal shows a live progress bar. PowerShell ISE and redirected output use plain text with counts and elapsed time. Each import and binding pass has its own total. During a run, the count shows finished attempts out of the checks scheduled this time. The summary lists successes, errors, timeouts and checks skipped after earlier timeouts. For diagnostics, append `--verbose` to a `meta-mesh run` command.

`status` shows configured systems, available outputs and the latest report. Check `TestRuns/` for import failures and partial binding reports. Keep `TransformWS/`, `SchemaWS/`, `BindingWS/` and `DataQualityWS/` together when moving generated outputs. The application generates all supported checks. To select a subset manually, pass `--candidate-kind` once per family to `meta-data-quality from-transform-workspace`.

## Review in SSMS and Grafana

```sql
EXEC MetaDQ.dbo.Dashboard;
EXEC MetaDQ.dbo.Dashboard @SourceDatabaseName=N'SalesDb', @Transform=N'dbo.Orders_Load';
EXEC MetaDQ.dbo.Diagnostics;
```

**Checks** counts each registered check once per source. **Checks with results** includes successful clean results. **Open findings** counts target contract violations plus checks with at least one flagged placement awaiting review. Analysis limitations, execution errors and timeouts are separate. Diagnostics includes the binding, validation, generation and execution details.

The dashboard lists every placement, including **Not run** and **No suspect rows**. Copy **Check SQL** from SSMS or [Grafana](../../MetaDataQuality/Grafana/README.md). `dbo.[Check]` runs a pending check or opens saved evidence.

- **Dismiss finding** records a `dbo.MarkNoIssue` decision for that placement, including after a whole-source run. Dismissing the final flagged placement closes the finding and preserves the outcome.
- **Run again** (`@Run=1`) explicitly retries one check. Direct SQL execution is synchronous and uses the SQL client's timeout. Use the CLI for parallelism and per-check timeout recording.
- **Investigate** (`@Investigate=1`) requests live evidence. **Saved check query** returns the SQL captured for the run, including clean results and SQL errors. **Left input keys** and **Right input keys** return distinct, ordered key queries for each join comparison. Running these queries reads current source data.

The last valid result and review decision stay visible if a later attempt fails. Without a valid result the outcome is unknown. A later clean result clears the finding. A source-wide run applies to every placement of a check. A scoped run applies only to its selected transformation.

Current reporting uses registrations in `dbo.CheckSource`. `dbo.DashboardChecks` shows the last valid result and the latest attempt for each placement. After unregistering a source, use `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence` to read saved history. Use `dbo.TransformationCoverage`, `dbo.ConformanceFindings` and `dbo.CandidateCoverage` to inspect a particular assessment.

## Interpreting repeated rows

For a validated SQL Server view that supplies its target table's complete primary key, `OutputDuplicateRisk` measures the deployed view grouped by the mapped output columns. The summary counts repeated keys and all output rows in those groups. Separately, `JoinMultiplicityExplosion` measures matches per left input row at each replayable join, including joins that project right-side details. Two left rows sharing a key count as two affected inputs if each matches multiple right rows.

MetaDataQuality also generates checks for transforms that reduce rows to one per key. For a consumed `ROW_NUMBER() = 1` selection or an equality-correlated `TOP (1)`, `ForcedUniqueness` reports keys with multiple eligible rows and their input counts. `NonDeterministicRowSelection` reports each key with multiple possible winners. The summary counts affected keys (`FindingGroupCount`) and all competing first-place rows across those keys (`TotalSuspectCount`). A unique winner with several older versions appears only in the first check. Unordered `TOP (1)` and `ORDER BY (SELECT NULL)` make every eligible row a possible winner. For `ORDER BY Timestamp DESC, NEWID()`, only rows sharing the latest timestamp can win. For grouped projections of keys and `MIN` or `MAX`, `ConflictingDiscardedValues` reports groups whose aggregate inputs differ, including groups with both a value and NULL. Choosing an extreme may be intentional.

The checks measure the input to the reduction. It can be a bound table, derived table, or CTE. Referenced CTEs are replayed in declaration order, preserving their joins, filters, projections and duplicate rows. A ranking window can also read a join directly. Correlated lookups apply the driving table's filter. Window keys and deterministic ordering terms must be exposed columns. Inputs that need external session state or recursive CTE execution are outside this coverage. Inspection identifies the transform and operation for each detected site.
