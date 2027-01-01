# Reviewing the 30 By sketches

The runner translates the [30 original By analyses](../Script/Examples/Analysis)
into DAX and MDX. Each query includes its input values. The test compares
the results returned by the two engines with independent expectations.
For tests that load data and refresh models, see the
[deployment suite](../DeploymentTests/README.md).

Run the PowerShell commands from the repository root with .NET 8.
Choose a new directory for each `--out` argument.

## Generate the queries offline

```powershell
dotnet restore MetaAnalytics/NativeTests
if ($LASTEXITCODE) { throw "Restore failed" }
dotnet run --no-restore --project MetaAnalytics/NativeTests -- --translate-only --out translated
```

Open `translated/README.md` for the index of analyses and their queries.
The status in `translated/checks.tsv` is `TRANSLATED`. This step opens
no server connection.

## Run the queries on Analysis Services

The runner uses a Windows x64 ADOMD client with integrated authentication.
Your account needs read access to a Tabular model and a multidimensional
cube. The queries supply the test data, so the databases need no fixture
tables. Set the environment variables for any defaults you need to change.

| Environment variable | Default |
| --- | --- |
| `META_ANALYTICS_DAX_SERVER` | `localhost\TABULAR` |
| `META_ANALYTICS_MDX_SERVER` | `localhost\MULTI` |
| `META_ANALYTICS_DAX_DATABASE` | `MetaBiCalendarMeasuresFixture` |
| `META_ANALYTICS_MDX_DATABASE` | `MetaBiCalendarMeasuresFixture` |
| `META_ANALYTICS_MDX_CUBE` | `Calendar Measures Fixture` |

Run all 30 analyses on both engines and verify the saved results.

```powershell
dotnet run --project MetaAnalytics/NativeTests -- --out run
if ($LASTEXITCODE) { throw "Native checks failed" }
.\MetaAnalytics\NativeTests\Verify-By.ps1 -Evidence run
```

To run specific analyses on one engine, use their exact names and a target
switch. With no names the runner follows the full index. With no switch
it runs both engines. A failed check gives a nonzero exit code.

```powershell
dotnet run --project MetaAnalytics/NativeTests -- CashFlows Race --dax --out tabular
dotnet run --project MetaAnalytics/NativeTests -- CashFlows Race --mdx --out multi
```

For a direct check, open a saved `query.dax` or `query.mdx` in the
corresponding SSMS query window, select the catalog and run it unchanged.
MDX uses the cube name in the FROM clause. Read the raw cells from left
to right. Formatted values may hide precision or missing results.

## Check the table lesson and iteration

These two checks use the same connections as the 30 analyses. They
compare the returned cells directly and need no output directory.

```powershell
dotnet run --project MetaAnalytics/NativeTests -- --tables
if ($LASTEXITCODE) { throw "Table checks failed" }
dotnet run --project MetaAnalytics/NativeTests -- --iteration
if ($LASTEXITCODE) { throw "Iteration checks failed" }
```

`--tables` reads the [complete lesson script](../Internal/Lessons/Trailers.mas)
and checks all nine reports after export and reimport. The
[test](Program.Tables.cs) supplies the two tables printed in the
[lesson](../Internal/Tables.md#the-data). The named selection, direct
iteration and function call must each return 98, 34 and a missing
value in movie key order. Switching to trailers gives 30, 80 and 22.

`--iteration` checks [which choices change during a visit](../Internal/Language.md#what-changes-during-a-visit).
The [test](Program.Iteration.cs) supplies two days, independently
selects the reporting day and baseline, then checks the results with
both days available. It also checks the unknown member.

## Verify a saved run

`Verify-By.ps1` requires all 30 analyses and both engines. It decodes the
raw cells independently, checks the saved decoded values and compares
them with the expected values. The single-engine runs above cover only
two analyses each and cannot serve as the evidence directory.

With both `run` and `translated` available, compare the inputs, requests,
layouts, expectations and generated queries byte for byte. Use the same
MDX cube name for both runs.

```powershell
.\MetaAnalytics\NativeTests\Verify-By.ps1 -Evidence run -Regenerated translated
```

## What runs where

1. **Test data and expectations.** The fixture files specify table rows,
   role and relationship bindings, additive measures, properties, external
   formulas, current coordinates and selections. They choose the report or
   extra By expressions to inspect. If a script accepts `margin` as an input,
   the fixture can supply `margin = profit / revenue`. Each analysis guide
   identifies these choices. The binder translates the formulas. Expected
   values come from separate arithmetic or fixed test cases and never enter
   query generation.
2. **Model.** `AnalyticsScriptService` imports the exact example.
   `MetaAnalyticsWorkspaceBinding.Write` and `.Read` perform an in-memory
   round trip using the MetaAnalytics contract. The extra Performance report
   is imported separately with its appended source recorded. No production
   model is installed or modified.
3. **Query generation.** `AnalysisQuery` reads the model through
   `AnalysisReader`. `QueryBinder` expands finite domains into a graph of
   scalar expressions. It resolves joins for enumerated coordinates, static
   member lookups, literal membership indexing, predecessor order and the
   shapes of records, reports and subtotals. It validates hierarchies,
   prepares calendar keys, parses session time and computes strata, quotas
   and shuffled priorities. Changing rows or structural context requires
   regenerating the query.
4. **Native execution.** `NativeWriter` emits DAX variables and a single
   `ROW`, or MDX calculated members and a single axis. The runner writes both
   sets of queries and expectations before opening the first connection.
   The engines evaluate admission decisions, comparisons, reductions,
   ranking and numeric algorithms. Literal coordinates and supplied
   attributes can appear directly in the output.
5. **Decoding.** `AnalysisQuery.Results` removes excluded rows and inclusion
   cells. It preserves order and multiplicity. There is no client-side
   sort, grouping, aggregate or numeric adjustment after the query.
   `Verify-By.ps1` reconstructs the results independently of the C# decoder.

These checks establish results for the supplied finite inputs. The
MetaWeave transformations for deployed measures run separately. The
finite tests leave refresh, scalability, arbitrary live-model navigation,
server security, writeback and full DAX and MDX coverage untested.

## How to inspect an observation

Each analysis directory contains the original `.mas` file and a guide
with the derivation, fixture choices and command. Each numbered
subdirectory contains one probe. The files with engine results appear
only after native execution.

| File | Meaning |
| --- | --- |
| `inputs.tsv` | Ordered tables, typed observations and all input bindings at that request |
| `request.txt` | Report index, selected expressions, detail request or publication address |
| `expected.tsv` | Expected ordered values, independent of either target |
| `layout.tsv` | Physical slot, candidate row number and field |
| `query.dax`, `query.mdx` | Exact text submitted for the probe |
| `dax.raw.tsv`, `mdx.raw.tsv` | Unformatted scalar values returned by ADOMD, before report decoding |
| `dax.actual.tsv`, `mdx.actual.tsv` | Decoded values used for comparison |

Analysis and probe directories use one-based numbering. In a partial
run each analysis keeps its original number. The indices in the value
files and the slot and row numbers in `layout.tsv` start at zero.

### Read the input bindings

In `inputs.tsv`, the first field is the binding kind and the second is
its name. Table declarations list fields in order. The first column of
each table identifies occurrences. The first role argument names its
table and the second names its default foreign key. Explicit links
override the foreign key for one table. A sum names a table and column.
A property names a role and column.

Dates use ISO calendar dates and enter expressions as Gregorian day
numbers from 1 January 1. A present empty string is `text:`. The escape
sequences for backslash, tab, carriage return and newline are `\\`, `\t`,
`\r` and `\n`.

### Compare the cells

For ordinary selections all cells are results. For a report or detail
table, each candidate row starts with an `included` cell.

| `included` | How to read the remaining cells |
|---|---|
| 0 | All fields must be missing. Skip this row. |
| 1 | Read the fields in order. The row roles precede the column roles. Missing child keys indicate subtotals. |

Text and missing values compare exactly. Numeric checks allow integral
and floating representations and use
`abs(actual - expected) <= 1e-7 * max(1, abs(expected))`. The output files
retain the observed precision.

The offline check detects inconsistencies in saved evidence. A reviewer
still needs to check the fixture choices and independently confirm the
calculation in each analysis guide.
