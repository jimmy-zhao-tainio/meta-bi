# By verification

[Language guide](../README.md) · [Coverage ledger](../Ledger.md)

These pages record the development of By through the original scripts,
test data, generated queries and results from both engines.

How much did the margin change? What margin did we earn on the extra revenue?

```mas
change(measure x) = x - x[year: previous(year)]

margin = profit / revenue
marginChange = change(margin)
incrementalMargin = change(profit) / change(revenue)
```

| Year | Revenue | Profit | Margin | Change in margin | Margin on extra revenue |
|---|---:|---:|---:|---:|---:|
| 2024 | 100 | 20 | 20% | — | — |
| 2025 | 150 | 45 | 30% | +10 points | 50% |

The margin rose from 20% to 30%. The extra 50 of revenue earned 25 of
profit. The position of the division sign tells you which question you asked.

[Complete analysis](../../Script/Examples/Analysis/Change.mas) ·
[Input rows and expected values](../../DeploymentTests/Annual.cs) ·
[Read the DAX and MDX](Translation.md)

## Reading a calculation

A measure like `margin` can be read for a year, for a shop, or for the
whole business. Wherever you read it, divide profit there by revenue there.

A **role** is one choice you can vary. In `x[year: previous(year)]` the
brackets change the year. Everything else stays in place. Pass `margin`
as `x` and the entire division moves with it. The first year has no
predecessor, so the change is missing.

A **set** tells you who qualifies. A **series** tells you what to read
for each of them. Consider three shops with revenues of 80, 120 and 200.

```mas
market = revenue[shop: selected]
marketShare = revenue / market

high = top 2 shop by marketShare with ties
low = bottom 2 shop by marketShare with ties
middle = high intersect low

rest(set chosen) = (selected shop) except chosen
outside = rest(middle)
```

The shares are 20%, 30% and 50%. The middle shop is in both pairs.
Keep it in the market but leave it out of the report.

```mas
outerAmount = revenue[shop: outside]
outerMean = mean(revenue by shop in outside)
show revenue, market, outerAmount, outerMean by shop in outside
```

| Shop | Revenue | Market | Outer amount | Outer mean |
|---|---:|---:|---:|---:|
| 1 | 80 | 400 | 280 | 140 |
| 3 | 200 | 400 | 280 | 140 |

`outside` does three jobs here. It chooses the displayed rows, sets the
scope of one calculation, and supplies the observations for another.
The request still selects three shops. The market remains 400.

Now change shop 1 to 180. Shop 1 becomes the middle shop, shops 2 and 3
appear, the market reaches 500 and the mean becomes 160. Try predicting
what happens if two shops tie. The [full example](../../DeploymentTests/MarketRankings.mas)
also shows how to count the overlapping member once.

## Try it locally

Run from the repository root in PowerShell with .NET 8. Choose unused
output paths. First save [Comparison](../../Script/Examples/Analysis/Comparison.mas)
as a MetaAnalytics workspace and read it back.

```powershell
dotnet build MetaAnalytics/Cli
$cli = "MetaAnalytics/Cli/bin/Debug/net8.0/meta-analytics.dll"
$src = "MetaAnalytics/Script/Examples/Analysis/Comparison.mas"
$work = "artifacts/by-comparison"
dotnet $cli from script-file --path $src --output-xml $work
dotnet $cli to script-path --workspace $work --out "$work.mas"
Get-Content "$work.mas"
```

The file contains the analytical definitions. To generate native code, supply
a model that gives the inputs their meaning. The following fixture supplies
the [annual bindings](../../DeploymentTests/Annual.mas) and prepares
both targets offline. It creates no databases.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$run = "artifacts/by-annual"
dotnet build $project
dotnet run --no-build --project $project -- prepare-annual $run
.\MetaAnalytics\Internal\Compare.ps1 "$run/Comparison"
```

Open the `Compare.html` file printed by the script. Repeat with
`"$run/Change"` for the first example on this page. The viewer reads
the generated files verbatim and writes a new local HTML file. Use
`-OutFile` to choose another destination. Add [`-Results`](Translation.md#inspect-any-translation)
to compare expected values with both engines. For a live run with SQL Server
and both Analysis Services instances, see the
[deployment instructions](../../DeploymentTests/README.md#reproduce).

## Read several analyses together

The [offline reader](../Reader.ps1) accepts one or more completed deployment
runs. Each directory is the one passed to the corresponding `run` command.
Choose a new output directory. For example, after running the annual,
regional and routes fixtures, use

```powershell
$runs = "artifacts/by-annual", "artifacts/by-regional", "artifacts/by-routes"
.\MetaAnalytics\Internal\Reader.ps1 -Runs $runs -OutDirectory artifacts/by-book
```

Open `index.html`. Start with **Comparison** for the difference between
a current and a previous value. In **Regional**, compare `stages` and
`predecessor` to see how moving the brackets changes the answer.
In **Unserved**, compare the two averages that share one numerator.
In **Balances**, look up April 30 (day 9). Compare the most recent
daily total with the sum of the most recent readings for each account.
In **Terms**, follow the same annuity factor into a loan payment and a
bond price. In **Routing**, follow a ticket with two matching desks
from the assignment report to the list of candidates. In **Scorecard**,
open `edits` and compare the two totals after reassignment. In **Transit**,
trace the feature columns into a [revised forecast](Examples.md#compare-a-forecast-with-what-happened).
In **CatalogueFacts**, compare the two roles on Vouchers. Who can read
the table and who can update it?

The reader follows the order of the [example library](Examples.md).
It pairs expected and returned values next to each query. It reads
`after` by default. Choose `-Phase before`, `-Phase unrefreshed` or
`-Phase recheck-after` for another saved state. Keep each run's result
files and generated queries together. The reader works offline.

## Where to go next

- [Language](Language.md) covers names, expressions, collections, order, time, reports, grammar and bindings.
- [Example library](Examples.md) follows the thirty original sketches and the calculations they led to, from choosing the grain to comparing forecasts.
- [From By to DAX and MDX](Translation.md) traces the calculations into the generated models and queries.
- [Coverage ledger](../Ledger.md) records the analytical questions, the evidence for each and the remaining gaps.
- [Incidents](../../DeploymentTests/Incidents.mas) is a good test of your mental model. Decide whether two problems must occur on the same order, then use one definition to compare both interpretations.

These are internal working notes for MetaAnalytics.Script. The examples distinguish
what the model can preserve, what the converters can express and what the
deployed engines have actually returned.
