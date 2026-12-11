# Data Quality Application

Standalone MetaDQ application tooling for SQL Server. Configure any number of SQL Server systems; no particular warehouse topology, database names, target naming convention or audit columns are assumed.

## Run through MetaMesh

Start setup with the installed release's `bin` on PATH. Keep `--verbose` so Mesh displays the interactive prompts.

```powershell
$bin = Split-Path (Get-Command meta-mesh.exe -CommandType Application).Source
meta-mesh run --workspace "$bin\DataQuality\DataQuality.MetaMesh" --operation setup --verbose
```

Choose a new application folder. Supply an existing trusted `data-quality-settings.ps1` that uses `ConnectionEnv`, or configure the systems interactively. Setup writes the Mesh workspace, settings and a repository ignore file. The workspace calls `meta-dq.ps1` from the installed release. Keep the application folder outside the installation directory. See the [release instructions](../../docs/releases/RELEASES.md) to create its repository.

```powershell
$mesh = 'C:\DQ\Sales\DataQuality.MetaMesh'
meta-mesh run --workspace $mesh --operation import --verbose
meta-mesh run --workspace $mesh --operation inspect --verbose
meta-mesh run --workspace $mesh --operation deploy --verbose
meta-mesh run --workspace $mesh --operation run --verbose
```

`import` runs `sync` → `split` → `import-transforms` → `extract-schemas` → `bind` → `generate`. Each is also an independent Mesh operation. For example, after fixing a binding configuration, run `bind` and `generate` again. The operations call the numbered application phase scripts below and use their exit codes, clean-import requirement, workspaces and reports. `status` shows configured systems, available outputs and the latest phase report. Use `meta-mesh operations --workspace $mesh` to list the operations.

If existing schema workspaces predate function extraction or omit SQL Server view-column nullability, run `extract-schemas`, then `bind` using the existing transform imports. Run `generate` and `deploy` to publish the refreshed assessment.

Review the generated SQL before running `deploy`. Use `run` to execute the deployed checks against current data. The source connections supply read access. Deployment registers the checks in MetaDQ on the same SQL Server. Each run saves its results there. In SSMS, open the dashboard with

```sql
EXEC MetaDQ.dbo.Dashboard;
```

The summary shows **Checks**, **Checks with results**, **Open findings** and **Checks awaiting review**. A check shared by several transformations counts once within its source. Open findings count target contract violations plus checks with at least one flagged placement awaiting review. Marking the last flagged placement as no issue closes the finding and preserves its outcome. Coverage diagnostics have a separate count. The final grid lists each registered placement under **Check** and **Outcome**, including **Not run** and **No suspect rows**. Copy **Run check** from a pending row to run just that placement. Use **Explain SQL** to inspect saved results. Grafana provides the same command for pending checks. Expanding a finding shows its outcome and evidence. [Grafana dashboard](../../MetaDataQuality/Grafana/README.md)

Use `EXEC MetaDQ.dbo.Diagnostics;` for transformation outcomes, conformance findings, candidate generation, execution errors and the check list. **Next step** opens saved evidence or runs a pending check for its transformation. For one source or transformation, run:

```sql
EXEC MetaDQ.dbo.Dashboard @SourceDatabaseName=N'YourDatabase';
EXEC MetaDQ.dbo.Dashboard @SourceDatabaseName=N'YourDatabase', @Transform=N'dbo.YourView';
```

| Population | Meaning |
|---|---|
| Assessed transformations | **Validated** has a saved validation. **Binding failed** has blocking binding evidence. **Validation failed** reached validation and has a violation or limitation. **Outcome unavailable** is an attempted assessment with neither a validation nor diagnostic evidence. |
| Conformance findings | A **target contract violation** identifies an observed structural incompatibility. **Binding limitation** and **validation limitation** identify questions the assessment could not settle. **Join comparison limitation** identifies a join occurrence for which DQ could not construct a comparison and is counted separately from Binding's limitations. The detail carries the original site, field, diagnostic, explanation and modeled observed/expected values. |
| Check candidates | **Generated measurement** produces counts from source data. **Generated pattern review** exposes a modeled transform pattern for human judgment. **Cannot generate** retains the modeled skip reason. **Awaiting promotion** is eligible for selection. **No SQL produced** retains any remaining candidate for which the generator emitted no check. |
| Latest check outcome | **Not run** has no execution for this assessment and placement. **Waiting to run** and **Running** describe a saved run in progress. **Execution error** carries the check error. **Run interrupted** identifies an unfinished check in an ended run. Successful data checks report **Suspect rows found** or **No suspect rows**. **Transform pattern identified** records a pattern for review. **Measurement unavailable** identifies a completed record with no counts or declared pattern evidence. |
| Review decision | **Awaiting review** and **Dismissed by reviewer** apply to reviewable results. **Not applicable** covers other outcomes. Marking a finding as no issue preserves the result, reviewer, timestamp and reason. Later runs retain the decision for the same check definition and placement. |

Each placement appears once in its outcome/decision group. The same definition can have different decisions across placements, so adding distinct-check counts across groups can double-count it. Checks without a recorded placement have a separate count. The dashboard reads saved results. `Measure` starts a run and records execution errors if a registered source has become unavailable.

**History and SQL access.** In MetaDQ, `dbo.Assessment` identifies each registered snapshot and its Binding analysis, and `dbo.CheckSource.AssessmentId` selects the current one. Reinstalling the same pack reuses its snapshot. `dbo.TransformationCoverage`, `dbo.ConformanceFindings` and `dbo.CandidateCoverage` are queryable by assessment ID. Candidate coverage has one row per placement, or one row with a NULL transform for an unplaced candidate. Current reporting reads the sources registered in `dbo.CheckSource`. After unregistering a source, use `dbo.AssessmentHistory`, `dbo.MeasurementRuns` and `dbo.MeasurementEvidence` to read its saved assessments, runs, outcomes and review decisions. `dbo.DashboardChecks` shows the last valid result and the latest attempt for each current placement. A source-wide run applies to every placement of a measured check. A scoped run applies to its selected transformation.

Open a saved result using its `dbo.Explain` command from the dashboard. **Saved check query** is the exact read-only SQL saved for that run and check in `dbo.RunCheck.MeasurementSql`, including the source database, CTEs and candidate filter. Clean results and SQL errors expose it too. Rerunning it reads today's source data. The original outcome and counts stay in MetaDQ. **Check detail query** returns the check's underlying detail. **Evidence query** reproduces the evidence grid when one is displayed. **Match probe query**, when present, measures matches per input row. You can copy these queries independently.

For a join check, **Checked input**, **Compared input** and **Join condition** identify the direction and predicate. **Left input keys** and **Right input keys** are copyable SQL queries. Each lists distinct, ordered keys from that input, including its CTE or derived-table filters. A check covering several joins numbers the comparisons. The saved row count covers all of them. An unmatched lookup row may simply be unused. An unmatched referencing row may point to a missing lookup record. An ordinary join alone does not establish a foreign key.

To capture this information for new runs, update the tools, regenerate the DQ workspace and SQL pack from the transform and binding workspaces, deploy the pack, then run the checks. Earlier runs retain the evidence originally saved. Running a saved key query reads current source data.

Runs made before SQL capture report that their saved check definition is unavailable. Some older runs contain only references to views. Explain lists those references separately. Their definitions may have changed since the run.

**Upgrading an existing application.** Refresh the installed application tooling and run `generate` and `deploy` to register the assessment from the retained Binding and DQ workspaces. Then use `run` to get current results. Historical runs from packs that predate assessment registration retain their original evidence and have a NULL assessment ID. A workspace without a referenced binding analysis shows **Unavailable** and NULL structural totals. A changed or missing referenced analysis stops generation. A pack that fails before deployment reports its error through the application and leaves the previous registration in place. An assessment registered with zero findings shows zero.

When upgrading an existing site, refresh the installed tooling and the application's Mesh workspace, preserve `data-quality-settings.ps1` and the imported workspaces, then run `generate` and `deploy`. The deployment rejects older generated packs that install source objects. Existing source objects stay under the source owner's control.

Guided setup records the database name you supplied. Existing settings can keep a logical system name and use the database in the connection string. Rerunning a phase refreshes its working outputs in this site. Use setup with the same settings and a new site folder to retain an earlier complete corpus.

## Configure

Copy the example to a local settings file:

```powershell
Copy-Item .\data-quality-settings.example.ps1 .\data-quality-settings.ps1
```

Edit the Systems dictionary. Each key identifies a local workspace and export. Use a unique key beginning with a letter, followed by letters, digits, underscores or hyphens; generated-workspace names and Windows device names are reserved.

| System setting | Meaning | Default |
| --- | --- | --- |
| SystemName | Logical SQL system/database identity used by binding and corpus target qualification | Key |
| ExpectedDatabase | Physical catalog the Mesh must verify before deploying or measuring checks | Database/Initial Catalog in connection string |
| ConnectionString | Local SQL Server connection string; specify Database/Initial Catalog | None |
| ConnectionEnv | Name of an environment variable containing the connection string; alternative to ConnectionString | None |
| ImportTransforms | Synchronize and import views and T-SQL functions; false means schema-only | true |
| AllowEmptyTransforms | Allow no transform modules or an omitted manual export | false |
| SourceSystems | Other configured system keys visible when binding this system; the executing system is always included | Empty |
| DefaultSchema | Schema for one-part SQL identifiers | dbo |
| TargetMappings | Ordered regex Pattern/Replacement rules for deriving view targets | None |
| TargetViewSuffix | Legacy suffix-only target mapping; cannot be combined with TargetMappings | None |
| IgnoreTargetColumnsIfPresent | Optional target column names ignored during binding for this system only | Empty |
| GenerateDataQuality | Discover and generate checks for this system; requires ImportTransforms | false |

All configured systems participate in schema extraction. SourceSystems are explicit references, not an ordered pipeline or inferred transitive dependency. A schema-only system can be referenced by any transform system. At least one system must import transforms. All SystemName values must be unique. For a single-database application, configure a single system and omit SourceSystems.

TargetMappings are evaluated against the schema-qualified view base name (without the file extension or corpus system prefix), in order. Patterns use case-insensitive, culture-invariant .NET regular expressions; only the first matching rule is applied. Replacement uses .NET capture syntax such as `$1` or `${1}_Live`. Use single-quoted PowerShell strings to preserve the dollar signs. Unmatched views and functions are targetless. The corpus import adds its configured system prefix after mapping. Existing TargetViewSuffix settings continue to strip the suffix when no TargetMappings setting is supplied.

Example:

```powershell
TargetMappings = @(
    @{ Pattern = '^(dbo\.Summary.+)_LoadView$'; Replacement = '$1' }
    @{ Pattern = '^(.+)_LoadView$'; Replacement = '${1}_Live' }
)
```

Changing target mappings requires reimporting transforms (step 2) and rebinding (step 4); schema extraction and raw SQL export need not be repeated if those inputs are unchanged.

The example uses environment variables so connection strings need not be written to disk. Set them in the shell before running:

```powershell
$env:DQ_REFERENCE_SQL = "Server=.;Database=ReferenceDb;Integrated Security=true;Encrypt=true"
$env:DQ_SALES_SQL = "Server=.;Database=SalesDb;Integrated Security=true;Encrypt=true"
```

Use your SQL Server's actual connection settings and certificate configuration. Database-level VIEW DEFINITION is required for synchronization. Connection strings are needed only for database operations. Do not commit the local settings or SQL exports.

Optional top-level settings: MetaBinPath (or META_BIN_PATH) if the tools are not on PATH; DqDeployTimeoutSeconds (default 120, zero means no timeout).

The original fixed database-role settings and command-line role parameters have been replaced by Systems. Migrate each old database to one entry and explicitly configure source relationships, target mappings, ignored columns and DQ selection.

## Run

For direct script use, set PATH to the product bin and run from this toolkit directory in Windows PowerShell. Use `-Root <application-directory>` to target a separate application folder. For source development, add this toolkit directory to PATH to run its Mesh workspace.

```powershell
.\0-step-sync-sql-objects.ps1
.\1-step-split-sql-objects.ps1
.\2-step-import-transform-workspaces.ps1
.\3-step-extract-schemas.ps1
.\4-step-bind-transforms.ps1
.\5-step-run-data-quality.ps1
```

Run the numbered scripts in order, stopping at the first nonzero exit code. Review the generated SQL before explicitly running .\6-step-deploy-data-quality.ps1. Deployment creates or updates the shared MetaDQ database.

Alternatively run .\run-data-quality.ps1 -SyncSqlObjects -RunSchemaExtract -RunBinding -RunDQ. Deployment remains opt-in via -RunDQDeploy. The wrapper and numbered scripts use the same local configuration. Without -SyncSqlObjects, provide manual exports named <key>-Views.txt for the configured transform systems.

## Phases and outputs

0. Query sys.objects, sys.schemas and sys.sql_modules for user-defined views, scalar functions and table-valued functions. Preserve ANSI settings and Unicode definitions, normalize module headers to current catalog names, and stage all configured transform exports before per-file replacement. No database writes occur. Generated dq-schema views are excluded by default; -IncludeDataQualityViews overrides that exclusion. Encrypted or inaccessible definitions, unsupported headers and standalone GO inside a module fail explicitly. CLR functions are not included. Empty optional exports replace old files; the set of local file replacements is not transactional.
1. Split exports on standalone GO lines into <key>/Views, Tvf, Functions and _Unmatched; preserve immediately preceding ANSI settings and write a split manifest.
2. Import views and inline TVFs into TransformWS/<key> and TransformWS/Corpus. Scalar and multistatement functions are reported as skipped. Apply the configured ordered target mappings (or legacy TargetViewSuffix) per system. Use current CLI output arguments (--output-xml). On mixed bulk import failure, retry the reported successful subset and retain all original failure records.
3. Extract SchemaWS/<key> for every configured system.
4. Bind each transform system using its own schema as target and the configured source schemas, default schema and column ignores. Allow partial binding with a per-system report; skip an absent optional transform workspace.
5. For each system with GenerateDataQuality enabled, create DataQualityWS/<key>, inspect, promote and generate DataQualityViews-<key>.sql. The numbered step requires a clean step 2 report. Runtime join checks use validated scripts. DQ inspection also shows target contract violations and analysis limitations from every assessed script in the referenced Binding workspace. Use `meta-data-quality inspect --workspace <quality-workspace> --show-cases` to see affected fields and evidence. Keep the Binding and DQ workspaces together when copying the run. Review findings and generated SQL before deployment.
6. Register the generated packs for the selected systems in MetaDQ. A source must grant read access. Use an account with deployment rights in MetaDQ and permission to create MetaDQ only if it does not exist.

For a validated SQL Server view that supplies its target table's complete primary key, `OutputDuplicateRisk` measures the deployed view grouped by the mapped output columns. The summary counts repeated keys and all output rows in those groups. Separately, `JoinMultiplicityExplosion` measures matches per left input row at each replayable join, including joins that project right-side details. Two left rows sharing a key count as two affected inputs if each matches multiple right rows.

Step 5 can also generate checks for transforms that reduce rows to one per key. For a consumed `ROW_NUMBER() = 1` selection or an equality-correlated `TOP (1)`, `ForcedUniqueness` reports keys with multiple eligible rows and their input counts. `NonDeterministicRowSelection` reports each key with multiple possible winners. The summary counts affected keys (`FindingGroupCount`) and all competing first-place rows across those keys (`TotalSuspectCount`). A unique winner with several older versions appears only in the first check. Unordered `TOP (1)` and `ORDER BY (SELECT NULL)` make every eligible row a possible winner. For `ORDER BY Timestamp DESC, NEWID()`, only rows sharing the latest timestamp can win. For grouped projections of keys and `MIN` or `MAX`, `ConflictingDiscardedValues` reports groups whose aggregate inputs differ, including groups with both a value and NULL. Choosing an extreme may be intentional.

The checks measure the input to the reduction. It can be a bound table, derived table, or CTE. Referenced CTEs are replayed in declaration order, preserving their joins, filters, projections and duplicate rows. A ranking window can also read a join directly. Correlated lookups apply the driving table's filter. Window keys and deterministic ordering terms must be exposed columns. Inputs that need external session state or recursive CTE execution are outside this coverage. Inspection identifies the transform and operation for each detected site.

Steps 1–6 create local TestRuns/<timestamp>_<step> reports with CLI logs, import TSVs and summaries; inspect the binding partial reports before relying on DQ coverage. The splitter self-test is available as .\test-splitter.ps1; the configuration self-test is .\test-data-quality-settings.ps1. Neither requires SQL Server.

Keep the local settings, raw exports, generated directories, SQL output and test-run logs private. The folder's .gitignore allows only public tooling and synthetic fixtures.
