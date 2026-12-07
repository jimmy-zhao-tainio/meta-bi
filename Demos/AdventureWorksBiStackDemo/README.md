# AdventureWorks full BI stack

The load SQL uses explicit casts where SQL aliases or monetary types cross into
different destination contracts. Raw integer fields remain integers. All 120
scripts have regenerated schema-aware Binding against the extracted SQL Server
contracts; conversion-graph reachability cannot approve an unconverted expression.

The [conversion alignment](CONVERSION-REVIEW.md) explains the corrected defaults,
load casts, catalog ownership and the mesh's input/output path conventions.

## A complete BI stack built by an agent

The AdventureWorks stack was fully designed and built by an agent using the
public Meta and meta-bi command-line tools. Its starting inputs were a live
`AdventureWorks2022` database and a short
[business request](BUSINESS-REQUIREMENTS.md) for sales trends, channel and
product analysis, geography, salesperson quotas, and visible data-quality
risks.

The agent made the architectural decisions that turn those inputs into a BI
system. It selected sales order, sales line, and salesperson quota as separate
fact grains; kept tax and freight at order grain; created shared date, product,
geography, customer, channel, and salesperson dimensions; derived the
Online/Store channel from source evidence; and declined to publish gross margin
because AdventureWorks lacks complete historical cost coverage.

The implementation is preserved as models rather than summarized after the
fact. Every generated workspace was created through its owning CLI. The demo's
MetaMesh workspace names 28 participating workspaces, 29 operations, and 614
ordered executable steps covering discovery, model authoring, conversion,
deployment, transformation import and binding, pipeline construction,
execution, verification, and analytical deployment. The generated results are
checked in alongside that construction record.

## What the agent built

Each product owns a concrete part of the resulting stack:

| Engineering concern | AdventureWorks result | Modeled capability |
| --- | --- | --- |
| Discover the live source | 6 schemas, 71 tables, 20 views, 744 fields, and 90 relationships | `meta-schema` extracts a reviewable `MetaSchema` source contract. |
| Preserve source history | 71 Raw hubs, 90 links, 71 satellites, and 341 satellite attributes | `meta-datavault-raw` and `meta-convert` turn the source contract into `MetaRawDataVault`, then into 232 deployable `MetaSql` tables through an explicit implementation model. |
| Establish business meaning | 14 Business hubs, 19 links, 14 satellites, stable business names, and the Online/Store derivation | `meta-datavault-business` authors `MetaBusinessDataVault` concepts separately from the source-shaped Raw layer. |
| Fix analytical grain | 3 facts, 8 conformed dimensions, 10 warehouse measures, 40 dimension attributes, and 19 fact-to-dimension relationships | `meta-data-warehouse` authors `MetaDataWarehouse`; `meta-convert` projects it through an implementation model into an 11-table physical warehouse. |
| Make transformations provable | 53 source-to-Raw, 47 Raw-to-Business, and 20 Business-to-warehouse transformations, all validated against the current contracts | `meta-transform-script` models the T-SQL program; Binding validates its resulting contracts through `MetaSchema` and the selected `MetaDataType` catalog. Casts are authored before Binding. |
| Turn evidence into quality checks | 200 executable checks across 68 joins and 15 ranked row reductions | The generated SQL checks join matches, competing rows and ties for first place. |
| Operate the load | 3 pipelines containing 120 transformation tasks, plus one inferred orchestration plan over the same 120 tasks | `meta-pipeline` executes and records work; `meta-orchestration` derives and governs runtime dependencies. |
| Publish portable analytics | 11 analytical tables, 72 attributes, 11 base measures, 3 hierarchies, and 19 relationships | `meta-analytics` carries engine-neutral `MetaAnalytics`; `meta-convert` and `meta-tabular` produce and operate the Analysis Services model. |
| Model the conversion itself | One requirement and 24 executable Analytics-to-Tabular transformations | `meta-weave` executes a `MetaWeave` correspondence whose WeaveScript projection is readable and editable modeled transformation. |

## Prerequisites

- the `meta` and `meta-bi` CLIs on `PATH`;
- a local SQL Server instance with `AdventureWorks2022` restored;
- permission to create the four demo-owned databases;
- Analysis Services Tabular only when running the optional Tabular deployment and processing operations.

`SOURCE-SETUP.md` covers the source database. `prepare-adventureworks-db.ps1` can download and restore the official backup on a local development machine.

## Environment

The examples below use the local default SQL Server instance:

```powershell
$env:AW_SOURCE_SQL = "Server=.;Database=AdventureWorks2022;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:AW_ADMIN_SQL = "Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:AW_DQ_SQL = "Server=.;Database=MetaDQ;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:AW_RDV_SQL = "Server=.;Database=AdventureWorksRawVault;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:AW_BDV_SQL = "Server=.;Database=AdventureWorksBusinessVault;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:AW_DW_SQL = "Server=.;Database=AdventureWorksAnalytics;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:AW_PIPELINE_SQL = "Server=.;Database=AdventureWorksMetaPipeline;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
```

## Build the stack

Run from the mesh workspace:

```powershell
cd AdventureWorksBiStackDemo.MetaMesh

meta-mesh run --operation validate-source
meta-mesh run --operation sync-source-schema

meta-mesh run --operation create-raw-vault
meta-mesh run --operation deploy-raw-vault
meta-mesh run --operation create-source-raw-transforms
meta-mesh run --operation create-source-raw-pipeline

meta-mesh run --operation create-business-vault
meta-mesh run --operation deploy-business-vault
meta-mesh run --operation create-raw-business-transforms
meta-mesh run --operation create-raw-business-pipeline

meta-mesh run --operation create-dimensional-warehouse
meta-mesh run --operation deploy-dimensional-warehouse
meta-mesh run --operation create-business-warehouse-transforms
meta-mesh run --operation create-business-warehouse-pipeline

meta-mesh run --operation create-orchestration
meta-mesh run --operation deploy-pipeline-runtime
meta-mesh run --operation create-data-quality
meta-mesh run --operation deploy-data-quality
meta-mesh run --operation create-analytics
meta-mesh run --operation create-tabular
```

The three transform boundaries are strictly bound to modeled source and target schemas before their pipelines are authored. Orchestration is inferred from those pipeline tasks and binding effects.

Binding and execution explicitly select the mesh's `data-type` workspace through
`--data-type-workspace`; omission loads the packaged authored workspace. Schema
generation accepts separate catalog and conversion workspace options; this demo
currently omits those options and uses the packaged workspaces. It authors its required
casts directly in load SQL, so it does not need an `apply-conversions` step.

Workspace references identify inputs that must exist when an operation starts.
Operations address their generated destinations through paths under the mesh root,
so checked-in generated outputs are not prerequisites for regeneration. Run the
operations in the documented order so each consuming operation has its inputs.

## Run and verify

Execute the inferred graph across all three pipelines, then reconcile the result to the source:

```powershell
meta-mesh run --operation run-etl
meta-mesh run --operation verify-stack
```

For an inspected layer-by-layer run, use `load-raw-vault`, `load-business-vault`, and `load-dimensional-warehouse` instead of `run-etl`.

The verification operation checks Raw and Business Vault counts, warehouse fact
grains, source-to-warehouse measures, native Raw product types and exact values,
deployed Data Quality results, and the latest task-level pipeline evidence.
The live alignment loaded 31,465 orders, 121,317 lines and 163 quota rows through
120 successful tasks. The Data Quality pack checks all 68 joins in the 20 warehouse transforms.
The demo promotes 170 join checks and 30 ranked-row checks. Each ranked reduction has a check for competing rows and a check for ties at the winning position. A duplicate-output check requires a declared output population and uniqueness key.
`verify-stack` executes the deployed review once and reports the total checks,
checks with findings and per-family finding groups. Findings do not automatically
fail verification. Missing checks, SQL execution errors and failures in the
other reconciliations still fail the operation.

## Data Quality findings

On the loaded demo, 25 of the 68 orphan checks and 14 of the 34 left-join checks
returned rows. All 68 fanout checks found zero input rows with multiple matches.
Each check evaluates the inputs at the particular join. For example, a person
profile can legitimately have no corresponding salesperson.
From the demo directory, run `meta-data-quality inspect --workspace Runs/dq/DataQuality`
to see the promoted checks alongside coverage diagnostics. The table below describes the earlier
167-check pack for comparison.

| Check family | Checks with findings | Observed situation |
| --- | ---: | --- |
| JoinMultiplicityExplosion | 14 | Repeated use of lookup keys, including multiple lines per order |
| OutputDuplicateRisk | 14 | The same join-key groupings, reviewed alongside actual output grains |
| JoinOrphan | 12 | Related records unused by the consuming side, such as products never ordered |
| OuterJoinNullExpansion | 5 | Missing relationships corresponding to nullable source references |

These are **45 nonempty checks**, not 45 bad records or 45 confirmed transform
defects. Independent source comparisons explain the returned groups; forward
reference probes found no missing lookups or duplicate applicable lookup keys,
and the fact grains were verified separately. The historical investigation below
records the counts and comparisons for that run.

Inspect the findings on the local SQL Server instance:

```sql
EXEC MetaDQ.dbo.Dashboard @SourceDatabaseName = N'AdventureWorksAnalytics';
```

Copy and run the SQL in the **Explain SQL** column for the assessment and
evidence. The list comes from the most recent saved run. The runtime evidence
is labelled with its scope and uses current data. See
[DQ-REVIEW.md](DQ-REVIEW.md) for the individual findings and supporting probes.
The former expectation of no findings is superseded by this interpretation;
the verifier does not hardcode 45 as an allowed-failure threshold.

The final SQL alignment verification passed through the modeled `verify-stack`
operation. Independent source comparisons found zero missing, extra or changed
selected business rows across the eight reviewed warehouse outputs, including
binary comparison of text. All 120 scripts were rebound against the selected
catalog, and the latest task evidence contains 53, 47 and 20 successful tasks
for the three pipelines. The demo mesh tour repeated the complete SQL load,
stack verification, Tabular deployment and full processing on local services.

## Tabular runtime

The MetaAnalytics and MetaTabular workspaces are complete without Analysis Services. The runtime operations target the local `.\TABULAR` instance and deploy the model as `AdventureWorksSales`:

```powershell
meta-mesh run --operation deploy-tabular
meta-mesh run --operation process-tabular
```

`deploy-tabular` replaces the target database and deploys metadata without processing. `process-tabular` performs the full refresh. `drop-tabular` removes the deployed database.

The deployment operation also grants the local `NT Service\MSOLAP$TABULAR` service account read access to `AdventureWorksAnalytics`. The verified deployment contains 11 tables, 72 columns, 11 measures, and 19 relationships and completes a full refresh on `.\TABULAR`. A direct model query returns Sales Amount `109846381.425`, Total Due `123216786.1159`, and Quota Amount `95714000`, matching the relational verification.

The demo mesh tour repeated deployment and full processing. Independent queries
compare these three measures with their source SQL totals.

## Cleanup

```powershell
meta-mesh run --operation cleanup
```

Cleanup drops `AdventureWorksRawVault`, `AdventureWorksBusinessVault`, `AdventureWorksAnalytics`, and `AdventureWorksMetaPipeline`, then removes transient pipeline execution evidence under `Runs\ops\RunArtifacts`. It keeps the checked-in modeled workspaces. It does not remove the source database or an external Tabular database.
