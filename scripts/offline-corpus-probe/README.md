# Offline Corpus Probe

This folder contains an offline corpus harness for exported SQL Server transform scripts. It is external test tooling around the `meta-bi` CLIs.

The harness is designed for production-style corpus discovery. One bad script should not stop the run; every import failure is logged, scalar/multistatement functions are reported as skipped by default, binding can skip broken objects explicitly, and DataQuality generation is blocked unless the required corpus imports are complete enough.

## Prepare

Install or unpack the `meta-bi` release so these commands are available on `PATH`:

- `meta-transform-script`
- `meta-schema`
- `meta-transform-binding`
- `meta-data-quality`
- `meta-convert`
- `meta-sql`

If the executables are not on `PATH`, set `MetaBinPath` in `probe-settings.ps1` or set `META_BIN_PATH`.

Copy `probe-settings.example.ps1` to `probe-settings.ps1` and configure the local database names and connections. Do not commit the local settings.

Run step 0 to refresh the raw SQL exports from SQL Server, or continue to supply manual SSMS exports beside `run-probe.ps1`. Step 0 uses Windows PowerShell's built-in System.Data.SqlClient and a read-only query against sys.objects, sys.schemas and sys.sql_modules. It requires database-level VIEW DEFINITION, an explicit database in each of the four transform connection strings, and does not read table rows or execute module definitions. SQL CLR modules are not included. The generated dq schema is excluded by default to avoid feeding the probe's output back into its input; use -IncludeDataQualityViews to include it deliberately. Encrypted/inaccessible modules, unsupported headers, and standalone GO inside a module fail before any export is replaced. An empty persistent extract is valid, and refreshes the old file to an empty export. All lanes are fetched before publishing, with per-file atomic replacement on the local filesystem (not a cross-file transaction).

Required transform exports:

- `Extract-Views.txt`
- `DataWarehouse-Views.txt`
- `Staging-Views.txt`

Optional transform export:

- `ExtractPersistent-Views.txt`

The persistent extract lane is still used for schema extraction and as a source schema during binding. Its transform export file may be omitted when that database has no exported views/functions.

These files are local corpus inputs. Do not commit them.

Edit `probe-settings.ps1` before running step 2 or later. At minimum set:

- `ExtractSystem`
- `ExtractPersistentSystem`
- `MgmtSystem` (normally `MgmtDb`)
- `StagingSystem`
- `DataWarehouseSystem`
- `ExtractDefaultSchema`, `ExtractPersistentDefaultSchema`, `StagingDefaultSchema`, `DataWarehouseDefaultSchema` if a database does not use `dbo`
- `PlatformTargetColumnsToIgnoreIfPresent` for platform-maintained target columns that should be ignored only when present

Before step 0, set the four transform SQL connections; before step 3, also configure the management connection:

- `ExtractSql`
- `ExtractPersistentSql`
- `MgmtSql`
- `StagingSql`
- `DataWarehouseSql`

Step 6 uses `StagingSql` and `DataWarehouseSql` to deploy the generated DQ SQL. Optionally set `DqDeployTimeoutSeconds` if the default batch timeout is too short.

`probe-settings.example.ps1` shows a complete local SQL Server shape.

## Run

Run the numbered scripts in order (step 0 is optional if you already have current SSMS exports). Stop before step 6 to review the generated SQL; deployment changes databases and is never part of synchronization.

```cmd
powershell -NoProfile -ExecutionPolicy Bypass -File .\0-step-sync-sql-objects.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\1-step-split-sql-objects.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\2-step-import-transform-workspaces.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\3-step-extract-schemas.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\4-step-bind-transforms.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\5-step-run-data-quality.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\6-step-deploy-data-quality.ps1
```

Steps 1–6 create a `TestRuns\<timestamp>_<step>\` report folder. Step 0 prints counts and writes the local exports. Stop at the first nonzero exit code and inspect that step's `import-summary.txt` and logs.

The old all-in-one wrapper is still available for ad hoc runs:

```cmd
powershell -NoProfile -ExecutionPolicy Bypass -File .\run-probe.ps1 -ExtractSystem <extract-db> -ExtractPersistentSystem <extract-persistent-db> -MgmtSystem MgmtDb -StagingSystem <staging-db> -DataWarehouseSystem <warehouse-db>
```

For the all-in-one wrapper, pass `-SyncSqlObjects` to fetch exports first (the wrapper also requires its usual database and connection parameters/environment variables). Deployment is still opt-in: pass `-RunDQDeploy` or set `RUN_DQ_DEPLOY=1`. Existing output workspaces are not appended to; the legacy `-NoClean` mode is rejected. The numbered scripts use the local settings file.

## What The Steps Do

0. `0-step-sync-sql-objects.ps1` reads SQL Server view and T-SQL function definitions, preserves ANSI_NULLS and QUOTED_IDENTIFIER, and writes the same local raw files consumed by step 1.
1. `1-step-split-sql-objects.ps1` splits `Extract-Views.txt`, `DataWarehouse-Views.txt`, `Staging-Views.txt`, and `ExtractPersistent-Views.txt` when the optional persistent extract transform export exists.
2. `2-step-import-transform-workspaces.ps1` imports split `Views` and inline `Tvf` files into per-area TransformScript workspaces, then imports the same required files into `TransformWS\Corpus`. Only views whose object name ends with `_TargetView` receive a target; the target name is the view name without that suffix, qualified by the configured system name in the corpus workspace.
3. `3-step-extract-schemas.ps1` extracts `SchemaWS\Extract`, `SchemaWS\ExtractPersistent`, `SchemaWS\Mgmt`, `SchemaWS\Staging`, and `SchemaWS\DataWarehouse`.
4. `4-step-bind-transforms.ps1` builds `BindingWS\Extract`, `BindingWS\ExtractPersistent`, `BindingWS\Staging`, and `BindingWS\DataWarehouse`.
5. `5-step-run-data-quality.ps1` creates per-area workspaces under `DataQualityWS` for `Staging` and `DataWarehouse`, inspects/promotes all cases, and writes `DataQualityViews-Staging.sql` and `DataQualityViews-DataWarehouse.sql`.
6. `6-step-deploy-data-quality.ps1` executes the generated `DataQualityViews-*.sql` files against the matching source databases. Those scripts create/update the source-side `dq` views and the shared `[MetaDQ]` operational database objects.

Step 4 passes `--execute-system-default-schema-name` for each database when the matching default schema setting is present. `meta-transform-binding` requires this when any transform uses a one-part source table name.

Targetless views are still imported and source-bound. They do not create target rowset validation, so ordinary helper views do not get compared to target tables just because their file names resemble table names.

Step 4 also passes `--ignore-target-columns-if-present` using `PlatformTargetColumnsToIgnoreIfPresent`, `--allow-partial`, and a per-area `--partial-report` written to the active `TestRuns` folder. This keeps the offline corpus probe moving when only some target tables contain platform-maintained columns, or when exported views reference tables that are missing from the offline test databases. Strict all-or-nothing binding remains the CLI default outside this harness.

Step 4 includes `ExtractPersistent` and `Mgmt` as source schemas for binding passes. This lets views reference persistent extract or management objects without folding them into the ordinary extract, staging, or warehouse schema. If `TransformWS\ExtractPersistent` does not exist because no persistent extract transform export was present, the direct `ExtractPersistent` transform binding pass is skipped.

Step 5 passes the matching `BindingWS\<area>` to `meta-data-quality from-transform-workspace` for `Staging` and `DataWarehouse` only. `Extract` and `ExtractPersistent` are not DQ targets. DQ scans only transform scripts that have validation-backed binding rows, so objects skipped during partial binding do not appear in generated DQ SQL.

Step 6 deploys `DataQualityViews-Staging.sql` with `STAGING_SQL` and `DataQualityViews-DataWarehouse.sql` with `DATA_WAREHOUSE_SQL` through `meta-sql execute --quiet`. Each generated SQL file includes the same idempotent `[MetaDQ]` operational pack, so rerunning the step updates procedures and creates missing tables without writing probe reports into workspace folders.

Scalar UDFs, multistatement TVFs, and unknown function wrappers are split into separate folders and written to `import-skipped.tsv`. They are intentionally not counted as required corpus import failures unless a future harness flag explicitly enables importing them.

## Splitter

`split-sql-objects.ps1` splits raw SQL exports on standalone `GO` lines and writes:

- `Views\<schema>.<object>.sql`
- `Tvf\<schema>.<object>.sql`
- `Functions\Scalar\<schema>.<object>.sql`
- `Functions\MultiStatementTvf\<schema>.<object>.sql`
- `Functions\Unknown\<schema>.<object>.sql`
- `_Unmatched\batch-0001.sql`

It keeps immediately preceding `SET ANSI_NULLS` and `SET QUOTED_IDENTIFIER` batches with the object batch, preserves comments and blank lines, and writes `split-manifest.tsv`.

Run it directly:

```cmd
powershell -NoProfile -ExecutionPolicy Bypass -File split-sql-objects.ps1 -InputFile DataWarehouse-Views.txt -OutputPath DataWarehouse -Overwrite
```

Run the synthetic splitter self-test:

```cmd
powershell -NoProfile -ExecutionPolicy Bypass -File test-splitter.ps1
```

The self-test uses `Tests\sample-objects.sql` and does not require SQL Server.

## Reports

Each run creates:

- `TestRuns\<timestamp>\import-successes.tsv`
- `TestRuns\<timestamp>\import-failures.tsv`
- `TestRuns\<timestamp>\import-skipped.tsv`
- `TestRuns\<timestamp>\import-summary.txt`
- `TestRuns\<timestamp>\split-summary.txt`
- `TestRuns\<timestamp>\logs\*.log`
- `TestRuns\<timestamp>_4-binding\binding-*-partial.tsv` when Step 4 skips broken transform scripts

The import phase uses current MetaCli XML output arguments (`--output-xml`, replacing `--new-workspace`), writes a CLI log and import manifest/report per workspace, and retries the successful subset once when a mixed-success import does not create its output workspace. Original failure records remain intact. Step 5 checks the latest completed numbered import report rather than the most recent unrelated report and requires a clean step 2. The top-level TSV reports are meant for quick filtering and grouping. Failure rows carry `FailureKind`, `ErrorSummary`, `Line`, and `Column` when the installed `meta-transform-script` build reports them; older builds still fall back to summarized command output.

## Settings

System/database names are required because they become corpus target prefixes and binding execute systems. Schema extraction also requires connection strings. The harness does not invent local SQL Server defaults.

Set these in `probe-settings.ps1`:

- `ExtractSystem`
- `ExtractPersistentSystem`
- `MgmtSystem`
- `StagingSystem`
- `DataWarehouseSystem`
- `ExtractDefaultSchema`
- `ExtractPersistentDefaultSchema`
- `StagingDefaultSchema`
- `DataWarehouseDefaultSchema`
- `PlatformTargetColumnsToIgnoreIfPresent`
- `DqDeployTimeoutSeconds`
- `ExtractSql`
- `ExtractPersistentSql`
- `MgmtSql`
- `StagingSql`
- `DataWarehouseSql`
- `MetaBinPath` if the CLIs are not on `PATH`

Or use matching environment variables:

- `EXTRACT_SYSTEM`
- `EXTRACT_PERSISTENT_SYSTEM`
- `MGMT_SYSTEM`
- `STAGING_SYSTEM`
- `DATA_WAREHOUSE_SYSTEM`
- `EXTRACT_DEFAULT_SCHEMA`
- `EXTRACT_PERSISTENT_DEFAULT_SCHEMA`
- `STAGING_DEFAULT_SCHEMA`
- `DATA_WAREHOUSE_DEFAULT_SCHEMA`
- `PLATFORM_TARGET_COLUMNS_TO_IGNORE_IF_PRESENT`
- `DQ_DEPLOY_TIMEOUT_SECONDS`
- `EXTRACT_SQL`
- `EXTRACT_PERSISTENT_SQL`
- `MGMT_SQL`
- `STAGING_SQL`
- `DATA_WAREHOUSE_SQL`
- `META_BIN_PATH`

## Generated Files

Keep raw corpus files and generated output local:

- `Extract-Views.txt`, `ExtractPersistent-Views.txt`, `DataWarehouse-Views.txt`, `Staging-Views.txt`, `*-Views.txt`
- `Extract\`, `ExtractPersistent\`, `DataWarehouse\`, `Staging\`
- `TransformWS\`, `SchemaWS\`, `BindingWS\`, `DataQualityWS\`
- `TestRuns\`
- `DataQualityViews.sql`, `DataQualityViews-*.sql`
