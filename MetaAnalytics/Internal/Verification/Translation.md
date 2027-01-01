# How By generates DAX and MDX

[By manual](../README.md) · [Verification](README.md) · [Cases](Examples.md) · [Semantics](Language.md) · **DAX and MDX** · [Coverage](../Ledger.md)

Each deployment case has two kinds of generated files. `Measures.dax`
and `Measures.mdx` contain the expressions installed in the models.
`request.dax` and `request.mdx` retrieve the main report. Additional
reports use their own file names. [Open a case locally](#inspect-any-translation)
to compare the complete files. Excerpts below use line breaks for readability.

| To trace | Start with |
|---|---|
| A measure and its inputs | [Annual sums and margin](#1-bind-a-measure) · [Previous year](#2-carry-a-calculation-to-another-year) |
| The scope of a calculation | [Hidden rows](#3-keep-the-denominator-when-hiding-rows) · [Previous-year ranking](#4-move-the-entire-analysis) · [Fixed and repeated rankings](#5-keep-a-choice-while-moving-through-a-set) |
| Identities preserved during iteration | [Current members](#which-members-are-current) · [Function parameters](#what-survives-a-function-call) · [Nested ranking](#a-set-can-outlive-the-choice-that-produced-it) |
| The shape of a report | [Hierarchy order](#keeping-a-tree-in-order) · [Aggregation](#a-selection-retains-the-measures-aggregation) · [Variable row count](#a-report-with-a-variable-number-of-rows) |
| The boundary between generation and execution | [Model information and display order](#what-can-be-determined-before-the-query-runs) · [External predictions](#scoring-a-batch) |

## 1. Bind a measure

[Change.mas](../../Script/Examples/Analysis/Change.mas) declares numeric inputs
`revenue` and `profit`. The [annual fixture](../../DeploymentTests/Program.Reports.cs)
prefixes [Annual.mas.inc](../../DeploymentTests/Annual.mas.inc) with `model Change`,
the same header as the report file. Its `stored` block supplies both measures.

```mas
revenue = sum(Sales.RevenueAmount)
profit = sum(Sales.ProfitAmount)
```

The report defines `margin = profit / revenue`. Compare the generated
model expressions for each target.

**Tabular**

```dax
revenue = SUM('Sales'[RevenueAmount])
profit = SUM('Sales'[ProfitAmount])
margin = DIVIDE([profit], [revenue])
```

**Multidimensional**

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[margin] AS
  IIF(IsEmpty([Measures].[profit]) OR IsEmpty([Measures].[revenue]),
      NULL, Divide([Measures].[profit], [Measures].[revenue]))
```

The cube stores the two sums as base measures in its measure group. Only the
ratio needs a calculated member. A zero denominator yields a missing margin.
At a total, both models divide the two totals. Averaging the displayed
percentages would answer a different question.

## 2. Carry a calculation to another year

[Comparison](../../Script/Examples/Analysis/Comparison.mas) uses the same
[annual data](Language.md#reading-a-definition) under `model Comparison`.
Its function returns four fields each for revenue and profit.

```mas
comparison(measure x) = {
    current: x
    previous: x[year: previous(year)]
    change: current - previous
    growth: change / previous
}
sales = comparison(revenue)
earnings = comparison(profit)
show sales, earnings by year
```

Follow `sales.previous`. Its report column refers to a hidden calculation.
The generated name `__analysis_1` is local to this translation.

**DAX**

```dax
__analysis_1 =
  VAR __ByCurrent = SELECTEDVALUE('Year'[YearKey])
  VAR __ByPrior =
    MAXX(FILTER(ALL('Year'[YearKey]),
                NOT ISBLANK('Year'[YearKey]) && 'Year'[YearKey] < __ByCurrent),
         'Year'[YearKey])
  RETURN IF(NOT ISBLANK(__ByCurrent) && NOT ISBLANK(__ByPrior),
            CALCULATE([revenue], 'Year'[YearKey] = __ByPrior))
```

**MDX**

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[__analysis_1] AS
  IIF(Rank([Year].[YearKey].CurrentMember,
           [Year].[YearKey].[YearKey].Members) > 1,
      ([Measures].[revenue], [Year].[YearKey].CurrentMember.PrevMember),
      NULL), VISIBLE = 0
```

DAX searches the integer keys. MDX uses the preceding member of the
key-ordered level. This agreement depends on the cube's order. Sorting just
the displayed rows by caption would give no such guarantee.

The annual fixture adds 2027 after 2025. Revenue is 200 in both years.
Profit falls from 50 to zero. `sales.change` is zero, `earnings.growth`
is −1, and the margin on the extra revenue in **Change** is missing.
That last division has a denominator of zero.

## 3. Keep the denominator when hiding rows

In [Shares](../../Script/Examples/Analysis/Shares.mas),
`market = revenue[shop: selected]`. For the [outside shops](README.md#reading-a-calculation)
the client selected keys 1, 2 and 3. The displayed rows omit the middle shop.
The following excerpts are from the **report query** in `Shares/outside.dax`
and `Shares/outside.mdx`.

```dax
"market", CALCULATE([revenue],
  FILTER(ALL('Shop'[ShopKey]), 'Shop'[ShopKey] IN {1, 2, 3}))
```

```mdx
MEMBER [Measures].[market 1] AS
  Sum(Filter([Shop].[ShopKey].[ShopKey].Members,
    [Shop].[ShopKey].CurrentMember.Properties("KEY0", TYPED) = 1 OR
    [Shop].[ShopKey].CurrentMember.Properties("KEY0", TYPED) = 2 OR
    [Shop].[ShopKey].CurrentMember.Properties("KEY0", TYPED) = 3),
    [Measures].[revenue])
```

DAX supplies a filter. MDX sums an additive measure across the selected
members. For a ratio, By has to apply the choice to the numerator and
denominator before dividing. Summing individual ratios would change the
meaning. The Shares example tests additive revenue. For other aggregation
rules, see [Balances](#a-selection-retains-the-measures-aggregation).

The request supplies the three keys. By determines which shops qualify.
The [ranking definitions](../../DeploymentTests/MarketRankings.mas.inc) keep
the highest two and lowest two, then intersect them. With a tie this
intersection can contain several shops. `one(middle)` returns a key only
when exactly one qualifies. `count(high union low)` counts each shop once.
The Tabular translation uses `DISTINCT(UNION(...))`. The cube translation
uses `Union` with its default duplicate removal.

## 4. Move the entire analysis

[Concentration](../../Script/Examples/Analysis/Concentration.mas) contains six lines
of calculation. Consider the last two.

```mas
typicalMarket = mean(concentration by selected market)
trend = change(typicalMarket)
```

Going back one year changes the products, the qualifying leaders, each
market's denominator and possibly which markets have a defined concentration.
Freezing any of those before changing the year can change the answer.

| Decision | Tabular model | Multidimensional model |
|---|---|---|
| Recover the selected products | `ALLSELECTED` on the product key | A dynamic named set over `EXISTING` product members |
| Keep all ties for fifth place | `TOPN` on a missing flag and descending score | Filter by `Rank` among nonempty scores, then handle missing scores |
| Read each market separately | `AVERAGEX` on selected markets | `Avg` over the market set |
| Recompute at the preceding year | Apply the earlier key to `[typicalMarket]` | Evaluate `[Measures].[typicalMarket]` at the predecessor |

The same analysis can be requested directly as a report. A report can
also ask for the preceding value of a calculation that exists only there.

```mas
rounded = round(typicalMarket, 2)
prior = rounded[year: previous(year)]
earlier = prior[year: previous(year)]
show typicalMarket, trend, rounded, prior, earlier by year
```

After the [fixture changes](../../DeploymentTests/Fixture.cs), that report reads
as follows. Fractions show the expected values before display rounding.

| Year | Typical market | Trend | Rounded | Prior | Earlier |
|---|---:|---:|---:|---:|---:|
| 2023 | 1 | — | 1.00 | — | — |
| 2024 | 351/391 | −40/391 | 0.90 | 1.00 | — |
| 2026 | 35/38 | 35/38 − 351/391 | 0.92 | 0.90 | 1.00 |
| 2027 | 25/24 | 25/24 − 35/38 | 1.04 | 0.92 | 0.90 |

Why does the mean exceed one? In the third market the five qualifying
amounts total 27. The excluded product contributes −3. Total revenue is 24.
The two other markets each report one. Their mean is (1 + 1 + 27/24) / 3.

## 5. Keep a choice while moving through a set

Read [the two means](Examples.md#when-does-the-winner-get-chosen) at
shop 1 in 2025. Both calculations average over shops. The difference
is whether the ranking runs once or separately at each shop.

| By | DAX | MDX |
|---|---|---|
| `typical[region: strongest]` | Bind the selected regions to a table variable before iterating shops. | Give the selected regions a local alias at the incoming cell. Use that set inside the average. |
| `mean(revenue[region: strongest] by selected shop)` | Bind the selected regions inside the shop iteration. | Evaluate the ranking at each shop in the set. |

Why does the first MDX query contain `Head`, `Union` and `Tail`? The
calculation must run exactly once, including when several regions tie.
The writer prefixes the set with the current member, keeps duplicates
and binds an alias. Iterating the first entry evaluates the body in the
original cell. The remaining entries are precisely the winning regions.
This also works if the selected set is empty or contains the current
member. Summing one average per winning region would give 51⅔ here.
The correct answer is 43⅓.

Compare `stages.mdx` and `stages.dax` in the Regional fixture. Then
read `predecessor`. Reusing a model measure for previous revenue must
preserve the distinction between choosing the winners this year and
choosing them last year. The [binding step](../../Script/BoundReading.cs)
keeps the previous member operation available to both query writers.

## Which members are current?

Open `current.dax` and `current.mdx` in the [Shares case](../../DeploymentTests/MarketRankings.mas.inc).
Find the column called `peers`. Both queries start with three selected
shops and remove the shop of the current row. The DAX query reads the
key using `CALCULATETABLE(VALUES(…))` while the row is still available.
The MDX query uses `Exists` with `CurrentMember`. If either query reset
the role first, subtracting the whole selection would leave no peers.

Now find `available`. It uses the same `current(shop)` after a reset
to `all`. There the writer can read the entire key domain directly.
The answer grows from six shops to seven without a change of selection.

## What survives a function call?

In the [Regional reports](../../DeploymentTests/RegionalRankings.mas.inc), open
`capture` and compare `better` with `again`. Both calls supply revenue
twice. The first compares each candidate with the caller. The second
compares each candidate with itself.

| By | DAX | MDX |
|---|---|---|
| `value anchor` | Bind revenue to a scalar variable before entering the iterator. | Give the caller's tuple a local alias. Read revenue at that tuple when the comparison needs it. |
| `value group` | Bind the chosen keys to a table variable. | Retain the chosen members under a local set alias. |
| `set group` | Build the population inside the iterator. | Evaluate the set at each visited member. |

Follow `chains` for two levels of nesting. In region 1 before refresh,
shop 3 can climb from 100 through 130 to 1,070. The inner comparison
needs the first two amounts at once. Each call binds its own arguments,
even when both calls visit the same role.

The `implicit` and `explicit` queries show why the author of a query
must carry selection information through to the targets. Both return
shops 1, 2 and 3. Only the second request supplied those keys. The
writers retain that fact when a calculation goes back to `selected`.
Counting members could never recover it.

## Keeping a tree in order

Compare `tree` and `expanded` in the [Organisation fixture](../../DeploymentTests/Program.Organisation.cs).
Both start with a key and a parent key. The server follows those links
when the query runs. Moving an employee changes the paths after refresh.

The [DAX writer](../../../MetaConvert/AnalyticsToTabular/TabularReport.Hierarchy.cs)
uses a table of parent lookups. The [MDX writer](../../../MetaConvert/AnalyticsToMultiDimensional/CubeReport.Hierarchy.cs)
uses calculated members to visit the successive parents. Both put the
root key first for ordering and compare one numeric level at a time.
A shorter path wins when the keys so far are identical. In particular,
parent 90 precedes child −110 even though −110 is the smaller key.

The expansion set controls which paths appear. It never limits the
parent lookup. A cycle, an orphan or a path beyond the declared depth
still fails when every root is closed.

## A selection retains the measure’s aggregation

In [Balances](../../DeploymentTests/Balances.mas), `least[day: thisMonth]`
reads the smallest individual report in the month through the current
day. On March 5 the minimum is −12. On March 25 it is 15. The minimum
over both days is −12. Adding the two daily minima would give 3.

Tabular evaluates the bound measure under the date filter.
Multidimensional combines the cells of the selected days with the
operator declared in the model. Minima combine by minimum, maxima by
maximum, and sums and ordinary counts by addition. A distinct count
cannot be reconstructed from independent daily counts this way.

For `last(known(...))` both queries remove empty readings before finding
the extreme date. The DAX query keeps all ties at the cutoff. The MDX
query filters to the maximum date. Both require a unique endpoint.
The date itself comes from the bound attribute, so changing the order
of the surrogate keys cannot change the closing balance.

## A report with a variable number of rows

In [Routing](../../DeploymentTests/Routing.mas), read the two queries named
`pairs` next to the first report. The first report asks for a count
and a choice per ticket. The second asks for the ticket and desk
identities themselves. An unmatched ticket has a count of zero in
the first report and contributes no row to the second.

The projection keeps a population on the desk axis. Both writers
evaluate it inside the current ticket. DAX uses `GENERATE`, MDX
uses `Generate` and keeps the ticket in each result tuple. A single
global filter on desks would give both tickets the same options even
when their requests differed.

## What can be determined before the query runs?

In [Scorecard](../../DeploymentTests/Scorecard.mas), `measures()` reads
the visible measures in the bound model. Their names and kinds
are available when By projects the report. Each `m.value` still
refers to its measure. The writers can therefore expand a fixed
list of contributions and leave their evaluation to the server.
The host supplies no list of depot totals.

Compare [Trace](../../DeploymentTests/Trace.mas). The viewer can name
station 6 before it exists. Both writers intersect the requested
keys with existing members and preserve the requested order. If the
writer assigned final positions when the request was authored,
station 3 would have position 5 before station 6 had a reading.
In the first display its position changes from 4 to 5 on refresh.

## A set can outlive the choice that produced it

The [nested ranking](Examples.md#does-a-choice-survive-another-ranking)
chooses regions at an outer shop, then ranks candidate shops. The
translator must retain the chosen member identities before entering the
second ranking. Both the restriction on sales and `current(region)`
must refer to those same identities. Repeating the text of the first
ranking inside the second lets each candidate choose a new region.
That produces a plausible winner where all candidates should tie.

## Scoring a batch

[Transit](../../DeploymentTests/Transit.mas) produces two queries per target.
The first returns a journey key and the features in binding order.
The [projection](../../Script/Analysis/MeasureProjection.Predictions.cs)
attaches a prediction target to that request. The host can inspect
the target to find the provider input, destination table and columns.

The host submits the rows to the provider through
[`PredictionTarget.Score`](../../Script/Prediction.cs). Answers can come
back in any order. An explicit missing value is a valid answer. An
absent key, an invented key or a repeated key invalidates the batch.
The [deployment example](../../DeploymentTests/Program.Transit.cs)
checks both sets of answers before replacing the result table.

Once the models have processed that table, the second query reads the
forecast, subtracts it from the observed time and averages the errors.
Neither DAX nor MDX contacts the external model during report evaluation.

## Inspect any translation

Find the fixture in the [case catalogue](Examples.md). From the
repository root in PowerShell, run `prepare-<fixture>` with a fresh
directory. Pass the case subdirectory to [Compare.ps1](../Compare.ps1).
For **Shares**, the fixture is `portfolio`.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$run = "artifacts/by-shops-" + [guid]::NewGuid().ToString("N")
dotnet run --project $project -- prepare-portfolio $run
if ($LASTEXITCODE) { throw 'Portfolio preparation failed' }
.\MetaAnalytics\Internal\Compare.ps1 "$run/Shares"
```

For Concentration use `prepare` and pass the run directory itself. For the
three further examples in [composition](../../DeploymentTests/README.md#composing-analytical-definitions)
use `prepare-composition`. The HTML contains the original definitions, any
additional reports, the model definition, model expressions and query pairs.
Some bindings live in the fixture code, including input order, disconnected
roles and the client's selected keys.

For [Standing](Examples.md#who-came-third), open `competition.dax` and
`competition.mdx` in the run's `Standing` directory. Trace how each query
orders equal times. `FeedPosition` decides `clockPosition` when times tie.
Only time counts towards `clockPlace`.

Preparation leaves the queries ready to run. After the
[live portfolio run](../../DeploymentTests/README.md#members-selections-and-ranking),
set `$run` to that run’s directory. Supply the results from the **same
run** to insert a table above each query pair. Use `before.tsv` for the first reading, `unrefreshed.tsv`
for the stale models or `after.tsv` for the refreshed models.

```powershell
.\MetaAnalytics\Internal\Compare.ps1 "$run/Shares" -Results "$run/after.tsv" -OutFile "$run/Shares-after.html"
```

For Concentration use `after-report.tsv`. For the adjusted Addresses
model, pass the `Adjusted` subdirectory of the routes run and add
`-Example Adjusted`. The reader pairs results by request, row
and column. A query returning no rows has its own check. A returned row
with missing values still has cells.

### What runs where

The [deployment test](../../DeploymentTests/Program.cs) calls
[`ImportApplication`](../../Script/AnalyticsScriptService.cs) with a workspace,
the stored declarations file and the report file. The importer checks that
the headers name the same model, binds names and writes the analytical graph.
[Projection](../../Script/AnalysisConversion.cs) derives model measures and
requests from the reloaded graph. Both model
converters use MetaWeave. The [DAX](../../../MetaConvert/AnalyticsToTabular/TabularReport.cs)
and [MDX](../../../MetaConvert/AnalyticsToMultiDimensional/CubeReport.cs) writers
render the requests against those models. The fixture supplies data, deployment
and the client request. It specifies expected values independently of
the generated expressions. See [Concentration](../../DeploymentTests/Program.Checks.cs)
and the [report checks](../../DeploymentTests/Program.Reports.cs).

### Limits of the translation

A report expression may depend on information supplied only by the
request. For example, an exact cutoff uses the report's
declared input order. A ranked row restriction currently takes one row role.
A relative window needs a current member. An absolute slice such as
`field[1..3]` supplies the members for its own calculation. A declared
partition such as `within race` still needs its race axis.
Pair selections currently produce summaries and
the cube writer needs additive leaves for their arithmetic and ratios.
The generated examples establish specific compositions on the
given bindings. To check a new composition, inspect the target queries and run
the [native comparison](../../DeploymentTests/README.md#reproduce).
