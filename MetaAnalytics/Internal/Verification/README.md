# Verifying By on two engines

[By manual](../README.md) · **Verification** · [Cases](Examples.md) · [Semantics](Language.md) · [DAX and MDX](Translation.md) · [Coverage](../Ledger.md)

A case follows a By calculation from its source to a result on both
Analysis Services engines. Compare each engine with the independent
expectation. Both translators can make the same mistake, as the
[nested ranking](Examples.md#does-a-choice-survive-another-ranking) illustrates.

| What do you want to check? | Where to look |
|---|---|
| Which case tests a particular operation? | The [coverage ledger](../Ledger.md) links each claim to its source and states its limits. |
| What should a calculation return? | The [case catalogue](Examples.md) links the analysis, data and expected results. The [semantics notes](Language.md) explain the rules used by the tests. |
| What did the translators generate? | [Prepare a case offline](#try-it-locally) and inspect the [model expressions and report queries](Translation.md). |
| Can each engine evaluate an expression over fixed inputs? | The [finite suite](../../NativeTests/README.md) embeds the test data in its queries. |
| Does the same deployed calculation still work after a data change? | The [deployment suite](../../DeploymentTests/README.md#reproduce) checks the original, unrefreshed and refreshed models. [Open saved results](#read-several-analyses-together) to compare them offline. |

See [Language and documentation findings](Findings.md) for open design
questions and corrections to the manual.

## Reading a calculation

The **Shares** case tests the difference between selecting shops, displaying
shops and calculating a total. The client selects shops 1, 2 and 3. The
`outside` report excludes any shop that belongs to both the top two and
the bottom two by market share.

| Selected shop | Revenue before refresh | Revenue after refresh |
|---:|---:|---:|
| 1 | 80 | 180 |
| 2 | 120 | 120 |
| 3 | 200 | 200 |

[Shares.mas](../../Script/Examples/Analysis/Shares.mas) declares the `shop`
role and the `revenue` input. The [fixture](../../DeploymentTests/Program.Portfolio.cs)
supplies `revenue` as a stored measure and appends the calculations from
[MarketRankings.mas.inc](../../DeploymentTests/MarketRankings.mas.inc) to the report.
These excerpts isolate the expressions used in the check.

```mas
local = revenue
market = revenue[shop: selected]
marketShare = local / market
```

```mas
rest(set chosen) = (selected shop) except chosen
high = top 2 shop by marketShare with ties
low = bottom 2 shop by marketShare with ties
middle = high intersect low
outside = rest(middle)
outerAmount = revenue[shop: outside]
outerMean = mean(revenue by shop in outside)
```

In the report, `by shop in outside` restricts the rows. The same set
provides a single group for `outerAmount` and individual shops for
`outerMean`. The selection still includes all three shops.

| Phase | Displayed keys | `market` | `outerAmount` | `outerMean` |
|---|---|---:|---:|---:|
| Before refresh | 1, 3 | 400 | 280 | 140 |
| After refresh | 2, 3 | 500 | 320 | 160 |

The [expected rows](../../DeploymentTests/Portfolio.cs) repeat the last
three values on each displayed row. If the refreshed market reads 320,
the report has lost shop 1 from the denominator. If the keys stay 1 and 3,
the ranking still reflects the original data. Compare the
[generated queries](Translation.md#3-keep-the-denominator-when-hiding-rows).

## Try it locally

The following two checks run offline. Use PowerShell from the repository
root with the [.NET 8 build environment](../../DeploymentTests/README.md#reproduce).
The commands create fresh output paths.

### Round-trip an analysis

Import [Comparison.mas](../../Script/Examples/Analysis/Comparison.mas)
into a workspace, then export its definitions. This file begins with
`model Comparison` and declares two numeric inputs and a year role.
The next step supplies the stored measures.

```powershell
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force artifacts | Out-Null
$work = "artifacts/by-comparison-" + [guid]::NewGuid().ToString("N")
$src = "MetaAnalytics/Script/Examples/Analysis/Comparison.mas"
$cli = "MetaAnalytics/Cli/bin/Debug/net8.0/meta-analytics.dll"
dotnet build MetaAnalytics/Cli
if ($LASTEXITCODE) { throw 'CLI build failed' }
dotnet $cli from script-file --path $src --output-xml $work
if ($LASTEXITCODE) { throw 'Import failed' }
dotnet $cli to script-path --workspace $work --out "$work.mas"
if ($LASTEXITCODE) { throw 'Export failed' }
Get-Content "$work.mas"
```

Look for the `comparison` function and `show sales, earnings by year`.
The exported file contains the report definitions. It has no sales data.

### Generate both translations

The [annual fixture](../../DeploymentTests/Program.Reports.cs) prefixes the
`stored` block in [Annual.mas.inc](../../DeploymentTests/Annual.mas.inc) with
`model Comparison` or `model Change` to produce each `Bindings.mas`.
The [deployment code](../../DeploymentTests/Program.cs) imports that file
and the matching report file together with `ImportApplication`. It exports
the reloaded model as a single `RoundTrip.mas`. These commands generate
both translations without creating a database.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$run = "artifacts/by-annual-" + [guid]::NewGuid().ToString("N")
dotnet build $project
if ($LASTEXITCODE) { throw 'Deployment test build failed' }
dotnet run --no-build --project $project -- prepare-annual $run
if ($LASTEXITCODE) { throw 'Annual preparation failed' }
.\MetaAnalytics\Internal\Compare.ps1 "$run/Comparison"
.\MetaAnalytics\Internal\Compare.ps1 "$run/Change"
```

Open the two printed paths. Each `Compare.html` pairs model expressions
and report queries. In **Comparison**, trace `sales.previous` to the
[preceding year](Translation.md#2-carry-a-calculation-to-another-year).
In **Change**, compare `marginChange` and `incrementalMargin` with
[the expected results](../../DeploymentTests/Annual.cs).

The viewer creates a new file each time. Use `-OutFile` with an unused
path for a second rendering. For measured results, follow the
[live deployment steps](../../DeploymentTests/README.md#reports-on-shared-data)
and pass the matching [results file](Translation.md#inspect-any-translation).

## Read several analyses together

[Reader.ps1](../Reader.ps1) combines **completed deployment runs**.
Pass each run's root directory once. The example assumes you saved the
annual, regional and routes runs under the paths below. Substitute the
directories you used. A prepared directory alone has no result file.

```powershell
$runs = "artifacts/by-annual", "artifacts/by-regional", "artifacts/by-routes"
$book = "artifacts/by-book-" + [guid]::NewGuid().ToString("N")
.\MetaAnalytics\Internal\Reader.ps1 -Runs $runs -OutDirectory $book
```

Open `index.html`. The reader includes only the cases in those runs.
Each case must occur once. Keep its query files and results together.

| Phase | What to compare |
|---|---|
| `before` | The deployed models against the original expectations |
| `unrefreshed` | The same models after the source changed, before processing |
| `after` (default) | The processed models against the revised expectations |
| `recheck-after` | A later check against the refreshed models, if saved |

For a different phase, use a fresh output directory and add, for example,
`-Phase before`. In **Regional**, inspect `stages` and `predecessor`.
In **Unserved**, compare the two means calculated over different units.
The [case catalogue](Examples.md) lists the other runs and their files.
