# Reviewing the 30 By sketches

Run from the root of the source tree. The fixture uses .NET 8 and a Windows x64 ADOMD client with integrated authentication. Use an account with read access to a Tabular model and a multidimensional cube. Queries supply their own finite input values. The named databases need no sales, payment or other test tables.

```powershell
dotnet restore MetaAnalytics/NativeTests
dotnet run --no-restore --project MetaAnalytics/NativeTests -- --out run
.\MetaAnalytics\NativeTests\Verify-By.ps1 -Evidence run
```

Each output path must be new. A sketch name limits the run. With no names, the runner visits all 30 in the order shown in the generated index. Failed checks return a nonzero exit code. The tester can generate queries without connecting or limit native execution to one engine.

```powershell
dotnet run --project MetaAnalytics/NativeTests -- --translate-only --out translated
dotnet run --project MetaAnalytics/NativeTests -- CashFlows Race --dax --out tabular
dotnet run --project MetaAnalytics/NativeTests -- CashFlows Race --mdx --out multi
.\MetaAnalytics\NativeTests\Verify-By.ps1 -Evidence run -Regenerated translated
```

The last command expects a full two-engine evidence directory. It independently decodes raw cells, checks the saved decoded values, compares them with the expected values, and optionally checks the input files, requests, layouts, expectations and generated queries byte for byte against a second translation. For the latter comparison use the original MDX cube name.

| Environment variable | Default |
| --- | --- |
| `META_ANALYTICS_DAX_SERVER` | `localhost\TABULAR` |
| `META_ANALYTICS_MDX_SERVER` | `localhost\MULTI` |
| `META_ANALYTICS_DAX_DATABASE` | `MetaBiCalendarMeasuresFixture` |
| `META_ANALYTICS_MDX_DATABASE` | `MetaBiCalendarMeasuresFixture` |
| `META_ANALYTICS_MDX_CUBE` | `Calendar Measures Fixture` |

For a direct check, open a saved `query.dax` or `query.mdx` in the corresponding SSMS query window, select the catalog and run it without changes. The raw cells go left to right. MDX uses the cube name in the FROM clause. Use unformatted cell values, since formatted output may round or hide values.

## What runs where

1. **Harness.** The four `Program*.cs` files containing the fixtures specify table rows, role and relationship bindings, additive measures, properties, external formulas, current coordinates and selections. They choose the report or additional By expressions to inspect. Input formulas such as `margin = profit / revenue` are analytical choices made by the fixture when a sketch declares margin as an input. The binder translates those formulas. Each sketch guide identifies these choices. Expected values are hard-coded or derived by independent arithmetic in the fixtures. They are never supplied to query generation.
2. **Model.** `AnalyticsScriptService` imports the exact example. `MetaAnalyticsWorkspaceBinding.Write` and `.Read` perform an in-memory round trip using the MetaAnalytics contract. The extra Performance report is imported separately with its appended source recorded. No production model is installed or modified.
3. **Finite query compiler.** `AnalysisQuery` reads that model through `AnalysisReader`. `QueryBinder` expands finite domains into a graph of scalar expressions. It resolves literal joins for enumerated coordinates, static member lookups, literal membership indexing, predecessor order and the shapes of records, reports and subtotals. It validates hierarchies, prepares calendar keys, parses session time, and computes strata, quotas and shuffled priorities. These choices affect results before either engine runs. Inputs appear as literals. Changing rows or structural context requires regenerating the query.
4. **Native execution.** `NativeWriter` emits DAX variables and a single ROW, or MDX calculated members and a single axis. Both sets of query files and expectations are written before the first connection opens. The engines evaluate the emitted expressions, which include admission decisions, comparisons, reductions, ranking and numeric algorithms. Literal coordinates and supplied attributes can appear directly in the output. The reports use an explicit inclusion cell for each candidate row.
5. **Decoding.** `AnalysisQuery.Results` removes excluded rows and inclusion cells. It preserves order and multiplicity. There is no client-side sort, grouping, aggregate or numeric adjustment after the query. `Verify-By.ps1` performs a separate reconstruction without calling any of that C# code.

This path is separate from the deployed-measure MetaWeave transformations. Native execution here establishes results for supplied finite inputs. It does not establish refreshable deployment, scalability, arbitrary live-model navigation, server security, writeback or full DAX and MDX coverage.

## How to inspect an observation

Every sketch has the unchanged `.mas`, its derivation, a description of harness responsibilities and a command. Each numbered subdirectory is one probe.

| File | Meaning |
| --- | --- |
| `inputs.tsv` | Ordered tables, typed observations and all input bindings at that request |
| `request.txt` | Report index, selected expressions, detail request or publication address |
| `expected.tsv` | Expected ordered values, independent of either target |
| `layout.tsv` | Physical slot, candidate row number and field |
| `query.dax`, `query.mdx` | Exact text submitted for the probe |
| `dax.raw.tsv`, `mdx.raw.tsv` | Unformatted scalar values returned by ADOMD, before report decoding |
| `dax.actual.tsv`, `mdx.actual.tsv` | Decoded values used for comparison |

All indices start at zero. In `inputs.tsv`, the first field is the binding kind and the second is its name. Table declarations give field names in order. Their first column identifies occurrences. The first role argument names its table and the second its default foreign key. Explicit links override the foreign key for one table. Sums and properties name a source and field. Dates use ISO calendar dates and enter expressions as Gregorian day numbers from 1 January 1. Numeric test values are compared across integral and floating representations. Text and missing values compare exactly. A present empty string is `text:`. Backslash, tab, carriage return and newline are escaped as `\\`, `\t`, `\r` and `\n`.

For ordinary selections all cells are results. For a report or detail table, each candidate starts with `included` and a numeric 0 or 1. At zero its remaining cells must be missing. At one, read the remaining fields in order. Axis fields follow the script's row roles then column roles. Missing child keys indicate subtotals. Numeric acceptance is `abs(actual - expected) <= 1e-7 * max(1, abs(expected))`. The output files retain the observed precision.

The offline check detects evidence inconsistencies. A reviewer still needs to judge the fixture choices and independently confirm the calculation in each sketch guide.
