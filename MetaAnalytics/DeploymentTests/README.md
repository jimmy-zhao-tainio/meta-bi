# By deployment tests

These tests run By analyses on Tabular and Multidimensional models backed
by SQL Server. A run changes the source data, queries both models before
and after refresh, and checks that their deployed definitions stay fixed.

- [Concentration](#concentration-on-two-deployed-models) follows one analysis from source to results.
- Use the [group index](#named-test-groups) to find the command for another analysis.
- To test queries with embedded input values and no deployment, see [Native tests](../NativeTests/README.md).

## Concentration on two deployed models

The [analysis](../Script/Examples/Analysis/Concentration.mas) calculates
the share of each market’s revenue earned by the top five products. The
test changes the leaders, their shares, the set of markets and the
available years. It checks which products qualify when several tie for
fifth place and which year counts as the previous one when a year is missing.

## Reproduce

Run the PowerShell commands from the repository root with .NET 8 on
Windows x64. Use a new directory for each test group. The `prepare` step
runs offline. To inspect the generated models without creating any databases,
stop after that step.

The `run` step needs a default SQL Server on localhost, SSAS
instances `localhost\TABULAR` and `localhost\MULTI`, and integrated
authentication. The Windows caller needs permission to create a test database
on each server, create users for existing logins and process the two models.
The fixture expects SQL Server logins for the two local SSAS service accounts
`NT SERVICE\MSOLAP$TABULAR` and `NT SERVICE\MSOLAP$MULTI`. It grants
them SELECT on the four new tables for Concentration. The databases
remain on the servers after the test.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$run = "artifacts/concentration-review"
dotnet build $project
if ($LASTEXITCODE) { throw "Build failed" }
dotnet run --no-build --project $project -- prepare $run
if ($LASTEXITCODE) { throw "Preparation failed" }
dotnet run --no-build --project $project -- run $run
if ($LASTEXITCODE) { throw "Deployment test failed" }
```

`prepare` reads two files headed `model Concentration`. [Bindings.mas](Bindings.mas)
supplies the `stored` block and [Concentration.mas](../Script/Examples/Analysis/Concentration.mas)
supplies the report. `ImportApplication` combines them in one model.
The client saves and reloads the MetaAnalytics workspace and checks it against the input
graph. Each production converter runs its Weave's `bind` direction, builds
the corresponding DAX or MDX syntax trees and renders them into the deployment
model. The intermediate measure graph is saved for inspection.

`run` loads the saved targets. It creates a fresh SQL database and uses the
same generated name on both SSAS instances. It deploys and processes each
target once, checks the original readings, commits the SQL mutation, repeats
the original queries against the unrefreshed models, processes both and
checks the new readings. It compares creation timestamps, database IDs, all
Tabular measure names and expressions, and all cube script commands across
the refresh. No conversion or deployment occurs between the readings.

The catalog name is in `database.txt`. To query the refreshed models again,
use `check-after`. It writes the individual readings to `recheck-after/`
and the report to `recheck-after-report.tsv`. The corresponding
`check-before` operation expects the original data.

```powershell
dotnet run --no-build --project $project -- check-after $run
```

The model and converter tests run separately.

```powershell
dotnet test MetaAnalytics/Tests
dotnet test MetaTabular/Tests --filter FullyQualifiedName~AnalyticsToTabularConverterTests
dotnet test MetaMultiDimensional/Tests --filter FullyQualifiedName~AnalyticsToMultiDimensionalConverterTests
```

The [offline reader](../Internal/Verification/README.md#read-several-analyses-together)
can show the returned values beside the queries. In the report TSV files,
row numbers begin at one. A `RowCount` entry at row zero records that the
query returned exactly zero rows with the expected number of columns.

## Where the calculation lives

| Responsibility | Owner |
|---|---|
| Revenue, product, market and year inputs | [Bindings.mas](Bindings.mas) declares the dimensions, keys, fact relationships and SUM of revenue. This replaces the finite harness's table, role and sum registrations. |
| Share, leaders, concentration, mean and change | The original analysis. A numeric input binds to an existing measure of the same name. Each declared role binds to its named domain. |
| Evaluation at another coordinate | MetaAnalytics projects an expression to a measure with an explicit relationship. Previous re-evaluates the complete operand at the greatest available integer key below the current key. No predecessor produces an empty cell. |
| Selected scope and reductions | A selected reading restores the external selection. A reduction reads its operand at each selected member. The ranked subset has a separate score, a positive cutoff and includes every tie at that cutoff. Missing scores rank after any number. |
| Native implementation | The Tabular Weave uses ALLSELECTED, TOPN, iterators and an earlier-key lookup. The Multidimensional Weave uses dynamic sets, Rank, NonEmpty, Sum, Avg and a key-ordered predecessor. Target requirements check the relationship, fact, operation and score dependencies. |
| Test infrastructure | SQL fixture rows, physical connections, import partitions, deployment, refresh, member selections and row coordinates, expected values and comparison. The partition queries only project columns. Each deployment adapter checks that removing its physical bindings restores the converted model. |

The old finite harness fixed the coordinate, supplied data, roles and the
additive input. Its binder found the predecessor from those data and produced
queries with finite inputs. Here the deployed measures obtain their
populations and predecessor from the processed model. Native probes request
named measures at coordinates. DAX uses a constant to retain empty rows and
filters grouped output to address a particular row. MDX uses subselects for
external selections, an axis for a displayed row and WHERE for the year.
No test query supplies a denominator, rank, aggregate, period lookup or delta.

## Independent expectations

[Fixture.cs](Fixture.cs) contains the literal rows. The expected fractions
in [Program.Checks.cs](Program.Checks.cs) are specified independently of
both translators. The comparison distinguishes empty cells from zero and
uses an absolute tolerance of 1e-10 for numbers.

* In 2023 each market has six products tied at three. All six count.
  In 2024 market 1 has five threes and a one. Its concentration is 15/16.
  Market 2 remains at one. Their mean is 31/32 and its change is −1/32.
  Pooling the products instead gives 30/34. Selecting products 2 to 6
  admits all five and changes the first market's last share to 1/13.
* After the amendment, 2024 totals are 23 and 17. Dropping the smallest
  product in each yields 21/23 and 15/17. The new mean is 351/391.
  The pooled calculation includes both products tied at fifth place.
* In 2026 market 1 has scores proportional to 9, 8, 7, 5, 3, 3, 2, 1.
  The fifth-place tie admits six products worth 35/38. Product 7 now
  leads through two sales of four and five. Market 2 has three products,
  market 3 has 32/38, market 4 has zero revenue and market 5 has no rows.
  The last two have undefined shares. The mean of the three defined
  concentrations is 35/38. For markets 1 and 2 it is 73/76, including
  when displaying only the row for market 2. The preceding key is 2024.
* In 2027 the four positive amounts sum to 29 in each of markets 1, 2
  and 3. Product 5 contributes −2. Product 6 has no sales record in
  market 1, ties at −2 in market 2 and falls below the cutoff at −3 in
  market 3. In market 3 the leaders account for 27 out of a total of 24.
  Excluding the −3 from the numerator raises the share above 100%.

## Evidence and scope

The run includes both source files, `RoundTrip.mas`, `Analytics`, `Measures`,
`Tabular`, `Multi`, both deployment workspaces, generated expressions, both
SQL scripts, the server definitions and `run.log`. Each of `before`,
`unrefreshed` and `after` contains the exact native queries with a
`readings.tsv` recording expected and observed values and native types.

The [client](Program.cs) also appends a report to the original analysis.
Compare `request.dax` and `request.mdx` with `after-report.tsv`.
The columns include the rounded mean for each year and its two predecessors.
In 2026 those keys are 2024 and 2023. The [projection check](../Tests/AnalysisProjectionTests.cs)
compares the full measure graph with and without a trend report.

This path supports unambiguous regular key relationships to one fact,
independent dimensions, single integer period coordinates and tied top
reductions. The cube Weave requires an additive source for a selected
reading. Summing ratios would change their meaning. A selected reduction can
still evaluate a calculated measure per member. Separate roles on a single
physical dimension require distinct bindings. Other client query shapes,
including a year subcube hiding the previous key, are outside this test.

## Named test groups

Choose a group for the [PowerShell loop](#reports-on-shared-data).
The group name is the suffix of all three commands. For example, `annual`
uses `prepare-annual`, `run-annual` and `check-annual`. The
[command dispatcher](Program.cs) lists the available operations.

| Group | Analyses | What to inspect |
|---|---|---|
| `annual` | Change, Comparison | [Margins and year-on-year changes](#annual-and-seasonal-results) |
| `seasonal` | Leaders, Defending | [Tied winners across seasons](#annual-and-seasonal-results) |
| `routes` | Airports, Addresses, Adjusted, Unserved | [Routes and pairs](#routes-and-pairs) |
| `portfolio` | Buyers, Shares, Performance | [Members, selections and ranking](#members-selections-and-ranking) |
| `readings` | Grain, Missing, Totals | [Grain, missing values and totals](#grain-missing-values-and-totals) |
| `sequences` | Visits, Observations | [Ordered records](#ordered-records) |
| `contexts` | Race, Comparable, Revisions | [Context and navigation](#context-and-navigation) |
| `statistics` | Regression, Uncertainty | [Statistical readings](#statistical-readings) |
| `detail` | Invoice | [Drill through](#drill-through) |
| `proposal` | Expansion | [Scenarios and proposals](#scenarios-and-proposals) |
| `labels` | Labels | [Member expressions](#member-expressions) |
| `session` | Session | [Session context](#session-context) |
| `regional` | Regional | [Regional matrix](#regional-matrix) |
| `organisation` | Organisation | [Parent hierarchies](#parent-hierarchies) |
| `balances` | Balances | [Sparse calendars and closing balances](#calendars-and-contract-terms) |
| `terms` | Terms | [Contract terms and growth factors](#calendars-and-contract-terms) |
| `routing` | Routing | [Tickets and desks](#matching-display-and-definitions) |
| `crosswalk` | Crosswalk | [Units in two hierarchies](#matching-display-and-definitions) |
| `trace` | Trace | [Display order](#matching-display-and-definitions) |
| `scorecard` | Scorecard | [Changes to measure definitions](#matching-display-and-definitions) |
| `codes` | Codes | [Parsing and text comparisons](#matching-display-and-definitions) |
| `numbers` | Numbers | [Numeric conversions and overflow](#matching-display-and-definitions) |
| `quantiles` | Quantiles | [Draws and distributions](#matching-display-and-definitions) |
| `cataloguefacts` | CatalogueFacts | [Storage and permissions](#storage-and-permissions) |
| `transit` | Transit | [External scoring](#external-scoring) |
| `cash` | CashFlows | [Cash flows](#cash-flows) |
| `catalogue` | Catalogue | [Dependency catalogue](#dependency-catalogue) |
| `sampling` | Sampling | [Stratified sampling](#stratified-sampling) |
| `composition` | Standing, Incidents, Outlook | [Composing analytical definitions](#composing-analytical-definitions) |

## Reports on shared data

Each group shares one SQL database. Each analysis gets its own model on
each engine. Use the [same prerequisites](#reproduce) as Concentration.
Run the loop from the repository root with a fresh directory per group.
Replace `"annual", "seasonal"` with the [group names](#named-test-groups)
you want to run. For offline generation only, keep just `"prepare"` in
the inner loop.

```powershell
$project = "MetaAnalytics/DeploymentTests"
dotnet build $project
if ($LASTEXITCODE) { throw "Build failed" }
foreach ($group in "annual", "seasonal") {
    $dir = "artifacts/review-$group"
    foreach ($step in "prepare", "run", "check") {
        dotnet run --no-build --project $project -- "$step-$group" $dir
        if ($LASTEXITCODE) { throw "$step-$group failed" }
    }
}
```

The `run` step deploys once, changes the data and refreshes the existing
models. The `check` step repeats the queries on the refreshed models.
Compare `before.tsv`, `unrefreshed.tsv`, `after.tsv` and `recheck-after.tsv`
in the group directory. Each row gives the expected and returned values,
the native type and the comparison result. Each analysis subdirectory
contains the original script, bindings, workspaces, measures, server
definitions and the queries `request.dax` and `request.mdx`.

### Annual and seasonal results

Compare `initial.sql` and `mutation.sql` with the expected results in
[Annual.cs](Annual.cs) or [Seasonal.cs](Seasonal.cs). To run the projection
tests separately, use the following filter.

```powershell
dotnet test MetaAnalytics/Tests --filter FullyQualifiedName~AnalysisProjectionTests
```

| Analysis | What distinguishes the answers |
|---|---|
| [Change](../Script/Examples/Analysis/Change.mas) | In 2025 the original margin rises from 20% to 30%. Its change is 10 percentage points. Incremental margin is 25/50, or 50%. After refresh the revenue in 2027 equals 2025, so incremental margin is empty. |
| [Comparison](../Script/Examples/Analysis/Comparison.mas) | The same definition produces two ordered records. For 2027 the preceding key is 2025. Revenue is unchanged and profit falls from 50 to zero. The following year's profit growth is undefined. |
| [Leaders](../Script/Examples/Analysis/Leaders.mas) | Riders 1 and 3 tie on 12 points. After refresh riders 2 and 4 tie on 16. Rider 2's updated name, team and age must travel together. |
| [Defending](../Script/Examples/Analysis/Defending.mas) | Riders 1 and 4 tie on 13 in 2027. Following that pair through 2024, 2025 and 2027 yields 10 + 6, 3 + 4 and 13 + 13. Repeating each season's winning score would answer a different question. |

### Division of responsibility

[The fixture](Program.Reports.cs) supplies the bindings, additive source measures
and physical data. It maps the three member properties explicitly. The contest
coordinate uses a separate SQL view of the same season keys and captions.
The binding promises matching keys. The view contains no ranking or totals.
Change declares no report, so its client chooses the three outputs and the
year axis. The other three scripts specify the report themselves.

`AnalysisConversion.Project` resolves the ordered fields, measure dependencies,
ranked membership and coordinates. The two measure Weaves produce the deployed
models. The target report writers use their identities to emit the queries.
The client submits these unchanged and compares rows in key order. It never
calculates an observed value, filters winners or joins the answers.

The captured set here uses two roles of one domain and a separate ranked
domain. The cube writer requires an additive measure when combining that set.
These runs exercise direct key relationships and complete dimension keys.
They do not establish support for arbitrary report shapes or arbitrary
non-additive calculations over captured sets.

## Routes and pairs

Use `routes` in the [PowerShell loop](#reports-on-shared-data). The
[route fixture](Routes.cs) runs three analyses under four bindings.
For this group and `portfolio`, the following filter runs both the
projection and coordinate tests.

```powershell
dotnet test MetaAnalytics/Tests --filter "FullyQualifiedName~AnalysisProjectionTests|FullyQualifiedName~AnalysisCoordinateTests"
```

* **Airports** retains every ordered pair. The domestic passenger count is
  empty for international routes, including routes with traffic. A domestic
  flight carrying zero people has a measured value of zero.
* **Addresses** places billing and shipping on the same country axis. In
  **Adjusted**, the identical script reads sales plus a regional adjustment.
  Only the order follows the chosen address. After refresh, country 10 has
  15 billed and 60 delivered. The same 9 enters both, giving 24 and 69.
* **Unserved** subtracts observed routes from all off-diagonal pairs. The
  diagonal flight counts as served but cannot remove an off-diagonal pair.
  Initially three unserved routes have demand 5, 7 and 8 + 3. After refresh
  six have demand 13, 19, 8 + 3, 17 and two missing values. Both engines must
  preserve both endpoints when applying that set to the second fact table.

[Bindings](Program.Routes.cs) supply the source aggregates, including the
adjusted revenue formula, the fact for each relational input and the foreign
key for each route. Plain SQL views expose separate copies of the same keys.
The model provider guarantees that those copies represent the same domain.
Unserved declares no report. The client requests its counts and `potential`
and adds definitions for cross-border requests. Combining those pairs with
served routes gives 211 across seven routes and eight requests, then 388
across ten routes and eleven requests. The empty selection has zero requests
and a missing average. The query writers generate the filters, set
operations and coordination of billing and shipping. SQL partitions select
the columns of each measure group independently.

Pair products use the full key domains and can grow quadratically. The cube
writer sums the additive inputs to ratios and arithmetic over the selected
pairs, then evaluates the calculation. A route that must
clear the original row filter is rejected for a calculation involving other
facts. Separate related dimensions let the row keep filtering those facts.

## Members, selections and ranking

Use `portfolio` in the [PowerShell loop](#reports-on-shared-data).
The [portfolio data](Portfolio.cs) supplies hand-calculated answers for
three analyses. See [Routes and pairs](#routes-and-pairs) for the test filter.

**Buyers** asks two questions about the same orders. One intersects the two
sets of orders before finding their buyers. The other finds the buyers of
each set first. Buyer 1 initially belongs only to the second result. After
the delivery date changes, buyer 1 belongs to neither. Buyer 2 has two
qualifying orders and appears once. Buyer 5 has no orders.

The [binding](Program.Portfolio.cs) exposes each order as a member keyed by
its own identifier. A SQL view supplies the unmodified date and damage
attributes plus captions. The compiler counts occurrences on the fact key.
The client requests both memberships for every buyer, expressed as 1 or 0.
The comparison operands here are non-null attributes of the same row.

**Shares** reads one revenue measure at three scopes. The client requests
the five named values by shop. It selects shops 1, 2 and 3, then shops 2
and 6 in a separate query against the same deployed model. In the first
selection, revenue rises from 400 to 500. In the second it stays at 470.
The unrestricted denominator rises from 1000 to 1250 in both. The client
supplies integer keys. The target writers compute the totals and ratios.
The cube sums additive measures for the explicit selection. The full domain
is the dimension available to the query under the current permissions.

[MarketRankings](MarketRankings.mas.inc) extends Shares. With shops 1 and 2
selected, both score 9,600 on revenue times remaining market revenue.
Using the whole market breaks the tie. Both a simple sum and a sum of
rounded values must use the selected market. The empty selection has no rows.

In the `outside` request, choose shops 1, 2 and 3. Intersect the top two
and bottom two by share, then remove that intersection from the selection.
The displayed pair changes from (1, 3) to (2, 3). The union includes the
middle shop once. Compare the pooled cost rate of the outside pair with
the mean of their rates in the [expected rows](Portfolio.cs).

`current` reads the current shop set before choosing its complement,
inside an iteration, at an explicit pair and after restoring the selected
or entire domain. After refresh the three selected shops stay fixed,
the full domain grows to seven and the two outside keys sum to five.

**Performance** specifies its own report. The binding supplies the line
table and cost measure. The script calculates volume, revenue, profit and
margin. The ranking uses margin after aggregation. An exact `top` keeps
the earlier input member at a tie. The role binding declares the input
order using a unique, non-null integer position. An exact cut requires
that binding. With `with ties`, every member at the cutoff qualifies.

Shops 2 and 5 tie at 20% for fifth place. Shop 5 precedes shop 2 in
`FeedPosition` and takes the last place. Changing only shop 2's position
moves it ahead of shop 5 after refresh. A second refresh admits shop 7
and drops shop 1. The report displays the chosen members in key order.

The Buyers `stored` block supplies keys, relationships and attributes.
The report defines the calculations. The client appends any additional
reports to the report text before calling `ImportApplication`.
The analysis, bindings, generated queries and answers remain separate files.

## Grain, missing values and totals

Use `readings` in the [PowerShell loop](#reports-on-shared-data).
The three scripts share a [SQL fixture](Readings.cs).

The client supplies source bindings and requests named results. The only
view exposes line identities. All prices, quantities and amounts come from
the tables. Each refresh checks the original deployed definitions.

* **Grain** multiplies at line identity, then averages totals over observed
  orders, customers and days. The added free order participates in all
  three means. Unused dimension keys participate in none.
* **Missing** starts with no rows. The next three readings contain only
  unknown amounts, a mix of known and unknown amounts, and two amounts
  that cancel. The script decides when sales are zero or missing.
  Completeness is returned as 1 or 0.
* **Totals** sums across warehouses and products, then picks the last
  populated day in the bound day order. The query selects the day.
  The deployed measures calculate stock and both margins. Overall margin
  divides total profit by total revenue. Typical margin averages the
  individual shop margins. The fixture selects all shops.

## Ordered records

Use `sequences` in the [PowerShell loop](#reports-on-shared-data).
[Sequences](Sequences.cs) exposes the row keys through views. The input
positions break ties after the authored ordering fields.

* **Visits** reads the second station and locates revisits in arrival
  order. The client asks for both the count and membership at every stop.
  Swapping two tied arrivals changes the second station from Mill to Park.
* **Observations** binds 10 January 2026 as the reporting date. Initially
  no reading qualifies. The first approval admits two samples taken on
  the same day. The last of those supplies temperature, pressure, age and
  its key together. The next approval admits a later sample reported on
  the cutoff. The added reading `readingKey = latest.SampleKey` changes
  from missing to 2 to 5.

These queries use non-null member attributes. A missing position returns
an empty cell. The reporting date is a request input, so it can be changed
without changing the deployed model.

## Context and navigation

Use `contexts` in the [PowerShell loop](#reports-on-shared-data).
[Contexts](Contexts.cs) contains the raw rows and expected cells.

* **Race** orders riders inside each race by time, bib and declared input
  position. The client asks for podium membership and the size of the
  relative window at each rider. A withdrawn rider remains last, counts
  towards window size and contributes no time to the mean.
* **Comparable** uses ordered day keys and distinct quarter keys. Fiscal
  years 1 and 3 are consecutive observed years. At day 8 only the pairs
  (1,1) and (2,2) qualify in the earlier year. Matching each column
  separately would include two more days and return 320 instead of 20.
* **Revisions** binds two model names to measures in one deployed catalog.
  The client selects version keys (1,2) and (2,3) against the same facts.
  The rate comes from a single row. The original amount is read outside
  any scenario overrides.

The generated queries implement navigation, matched period sets and
version selection. The fixture supplies dimension identities, base sums,
the calendar level mapping and the requested axes. The cube requires an
additive measure for the matched day sets.

## Statistical readings

Use `statistics` in the [PowerShell loop](#reports-on-shared-data).
[StatisticsData](StatisticsData.cs) supplies the raw series and expected
values. Both clients request the same fields from the original scripts.

* **Regression** pairs measurements from separate tables by day. Only
  complete pairs enter the fit. Zero is a reading. Constant temperature
  leaves the slope undefined. Constant consumption at varying temperatures
  gives slope zero and an undefined R². Further refreshes change the slope
  from 0.38 to −0.41. The prediction at 25 is shared by all rows, while
  the residual uses each day's temperature and consumption.
* **Uncertainty** uses inclusive interpolated percentiles, the sample
  standard deviation and a two-sided normal interval for the mean.
  The threshold moves from one standard deviation above the mean to one
  below. Missing shipments contribute no duration. The interval level
  is a literal. For MDX the writer computes its normal quantile once.
  Both engines evaluate the sample statistics and tail probability from
  the deployed data.

The client supplies the day axis, the requested outputs and base sums.
The model has at most one observation from each series per key and a
single threshold row. The fit is univariate with an intercept. The
probability reading assumes a normal distribution fitted to one sample.

## Drill through

Use `detail` in the [PowerShell loop](#reports-on-shared-data).
[InvoiceData](InvoiceData.cs)
includes two identical items on invoice 70, a full refund and a sale
whose recorded amount differs from quantity times price. The line view
exposes raw columns and a unique key. Customer and product come from
the relationships on the fact.

The client requests region and shop coordinates with
`report.Drill("revenue", region, shop)`. Each engine queries the declared
detail at that coordinate, including the line identity so repeated rows
remain distinguishable. Moving line 5 changes both sets of detail after
refresh. A coordinate with no transactions yields an empty result.

## Scenarios and proposals

Use `proposal` in the [PowerShell loop](#reports-on-shared-data).
[ProposalData](ProposalData.cs)
supplies one budget row per year and region. The model defines profit as
`(price - cost) * volume`. Only the analysis defines the changes to price
and volume. The client requests the publication at the same grain and
checks the logical destination `Planning.proposal` and both field names.
Publication returns proposed values. It performs no writeback.

Scenario assignments read the original measures together. The projection
substitutes them through arithmetic and ratios with propagating missing
values. Both targets calculate the original, the scenario result and
their difference. A cost change alters profit without changing the
proposal. Refresh also introduces a new year with a loss that turns into
a gain and a second region with zero volume.

## Member expressions

Use `labels` in the [PowerShell loop](#reports-on-shared-data).
[LabelsData](LabelsData.cs) supplies one purchase for each customer and
country. The client supplies 1 March 2026 and country keys 1 and 3.
Both targets calculate completed years, eligibility, amounts and labels.
The anniversary of 29 February falls on 1 March in a common year.
Trimming removes outer spaces and preserves the two spaces in `DE  LEON`.
Amounts round halfway away from zero, including the refund of 4.125.
Refresh changes two birthdays, two suspension flags, a surname and prices
or quantities. No permission decisions are stored in the source tables.

## Session context

Use `session` in the [PowerShell loop](#reports-on-shared-data).
[SessionData](SessionData.cs)
stores raw sales and one quote per currency and day. Two requests share
the same deployed models. The client supplies the instant, UTC offset,
culture, allowed regions, currency and selected period. The binding maps
currency codes to keys. By resolves the local date from the clock and
offset at projection time. The engines select regions, sum the sales for
the selected day and multiply by the quote for that day and currency.

The two users see 31 and 30 December respectively. Removing the EUR quote
leaves both selected regions in the second report with empty amounts.
The region selection is a report filter. It provides no access control.

## Regional matrix

Use `regional` in the [PowerShell loop](#reports-on-shared-data).
[RegionalData](RegionalData.cs)
includes sales either side of the year range. The model supplies revenue,
profit and their ratio. Within each region and quarter the report keeps
profitable shops and sorts them by revenue, with declared feed order
breaking ties. The subtotal and grand total read the underlying facts
again at their own coordinates. They include losses hidden by `keep`.

The first region shows no shops in 2020 Q2 and still reports a loss of 5.
After refresh another region offsets it exactly. Both engines must report
a zero margin for the quarter and an empty margin for a period with no
sales. Each expected row specifies all four coordinates in order.

The `choices` and `transposed` queries distinguish changing two coordinates
together from changing them in succession. [RegionalRankings](RegionalRankings.mas.inc)
compares shops by the fraction of each shop's revenue earned in the current
region. In region 1 in 2020, 80/100 beats 90/130. Rounding those scores to
whole numbers creates a tie. Retaining both yields 170, while the declared
feed order picks 80 for an exact cutoff.

The remaining [regional reports](RegionalRankings.mas.inc) move the same choice
across a mean, an order and a previous-year calculation. `subset` limits the
shops to 2 and 3. `stages` and `predecessor` distinguish choosing a region
before changing year from choosing it afterwards. `ahead` checks the value
one position earlier under both orders. The expected rows include missing
scores, a tie with different shop populations and a gap in the year keys.
See the [hand calculation](../Internal/Verification/Examples.md#when-does-the-winner-get-chosen).

`capture` compares a caller's reading with a fresh reading inside nested
iterations. `restricted` repeats the comparison without the overall winner.
It also ranks shops by their distance from half the caller's revenue.
`implicit` and `explicit` supply the same members two ways. `filters` follows
the restrictions through each role to the sales input. `absent` checks
that a missing reading survives a call, even when the quarter becomes
populated after refresh. See [the two parameter choices](../Internal/Verification/Examples.md#one-choice-or-several).

Three requests test the relationship between the displayed rows and the
values in them. In `levels`, `grouped(shop)` distinguishes the only visible
shop from its regional subtotal. In `gaps`, a zero profit has a value and
stays out of the list of missing quarters. In `hurdle`, a quarter can
drop out even as profit increases because the comparison amount rises
faster. Each expectation is in [RegionalData](RegionalData.cs).

The [chosen](../Internal/Verification/Examples.md#does-a-choice-survive-another-ranking)
request follows the winning region into a sum and a nested ranking.
Each outer shop elects its own region. Ranking all shops by that fixed
region key must leave all three tied. Repeating the election inside
the ranking incorrectly leaves shop 3 alone.

## Parent hierarchies

Use `organisation` in the [PowerShell loop](#reports-on-shared-data).
[OrganisationData](OrganisationData.cs)
stores employee keys, immediate manager keys and individual payments.
The model binding declares 0 as the root marker and a maximum depth of
six links. The query checks one more link. Roots have no peers. Neither
the current employee nor their own pay belongs to their team.

The client requests counts of descendants, siblings and ancestors, plus
payroll over descendants. Employee 20 moves between roots, taking three
employees along. Two payments to one employee contribute to the sum.
Zero pay and a missing payment have different results.

`navigation` reads exact generations, including one child without a pay
row. `tree` checks the full preorder, including a new negative key under
90. `expanded` opens only the three highest paid employees with ties.
`roots` closes every branch and reads salaries directly. The harness
compares rows in server order.

The test then changes a parent to create an excessive depth, a cycle
and an orphan in turn. It checks rejection with the original query,
partial expansion and all branches closed. It restores the valid data, refreshes the same
models and checks the final values again.

## Calendars and contract terms

Use `balances` and `terms` in the [PowerShell loop](#reports-on-shared-data).
See [Cash flows](#cash-flows) for the separate `cash` group.

- [Balances](Balances.mas) uses a sparse calendar with keys deliberately
  out of order. The [fixture](BalanceData.cs) supplies three accounts,
  dates and observations. Compare the April row (key 9) before and after
  refresh. The selected-date request supplies keys 3, 4, 6, 7 and 9.
  The remaining reports use the full role. The clock, choice of reporting
  days, closing balances and aggregation requests are in the script.
- [Terms](Terms.mas) reads the [contract terms](TermsData.cs) directly.
  The script defines accrual, straight-line depreciation, a payment in
  arrears, a coupon price at a payment boundary, a quotation in 32nds
  and growth factors. The second contract starts at zero interest.
  The growth report checks logarithm and root domains and combines
  positive annual factors across both contracts.

## Matching, display and definitions

Use the [PowerShell loop](#reports-on-shared-data) with `routing`,
`crosswalk`, `trace`, `scorecard`, `codes`, `numbers` and `quantiles`.
Each directory contains one model per engine. The client supplies the
two orders for Trace and selects which authored requests to run in
[Program.Reports.cs](Program.Reports.cs).

| Analysis | What to compare |
|---|---|
| [Routing](Routing.mas) | [Tickets and desks](RoutingData.cs) have no required transaction between them. The assignment report retains five tickets. The pairs report expands four matches before refresh and six after it. |
| [Crosswalk](Crosswalk.mas) | [Two trees](CrosswalkData.cs) describe the same units with different keys. Compare depth and descendant count when one tree changes shape. |
| [Trace](Trace.mas) | [The client](Program.Reports.cs) supplies 4,2,1,6,3 and 3,2,6,4,1. In the [observations](TraceData.cs), station 5 changes from 999 to 234. It contributes only to the off-screen total. Station 6 enters after refresh. The script chooses neighbours, coverage positions and the printed path. |
| [Scorecard](Scorecard.mas) | The [model definition](Program.Scorecard.cs) defines two base measures and two equivalent totals with different dependencies. Compare the scenario effect on both with the individual changes in [the expected rows](ScorecardData.cs). No inventory is supplied to the report. |
| [Codes](Codes.mas) | [Inputs](CodesData.cs) include a sign, malformed text, case differences and literal punctuation. In the diagnostic query an absent character and a failed parse produce different flags. |
| [Numbers](Numbers.mas) | [Rows](NumbersData.cs) exercise byte overflow, invalid bases, zero choices, angles and negative integers. The script derives parity, cosine and hyperbolic sine. |
| [Quantiles](Quantiles.mas) | The [SQL fixture](QuantileData.cs) supplies two uniform draws from the Park–Miller sequence with seed 1 and fixed probabilities including 0 and 1. By transforms the draws. Refresh changes the distribution of draw 10 while keeping the draw itself. |

## Storage and permissions

Use `cataloguefacts` in the [PowerShell loop](#reports-on-shared-data).
The [fixture](CatalogueFactsData.cs) creates three tables and two empty
roles in the isolated database. SQL views expose partition settings,
role identities and explicit object permissions from the SQL Server
catalogue. [CatalogueFacts](CatalogueFacts.mas) identifies compressed
tables and counts direct SELECT and UPDATE grants. A DENY and an
UPDATE-only role check that the mere presence of a row is insufficient.

The [run](Program.CatalogueFacts.cs) first rebuilds the Journals index
with PAGE compression and checks that its contents are unchanged.
It then transfers the SELECT grant on Vouchers without moving the UPDATE
grant. At each change, compare the stale reading with the next refresh.
The partition setting is observable even if the table saves no space.
The test does not determine a user's effective access.

## External scoring

Use `transit` in the [PowerShell loop](#reports-on-shared-data).
[Transit](Transit.mas) specifies the inputs to a timetable and the
comparison to make with its answers. [The host](Program.Transit.cs)
binds the journey key and result measure. It runs `features.dax` and
`features.mdx` against their respective models, submits each batch to
the deployed SQL function and checks the answers before replacing
`dbo.Estimates` in one transaction. This example uses whole numbers
for the features and scores.

The [SQL function](TransitData.cs) owns the distance rule and the mean
over tied neighbours. The generated queries own the journey totals,
leg counts, signed delays and their mean. Compare `before-dax-inputs.tsv`
with `after-dax-inputs.tsv` and do the same for MDX. Neither input file
changes when the second training time changes. In the corresponding
`*-scores.tsv` files, keys 2 and 4 change by six and three minutes.
Before refresh both reports still read the old predictions.

## Cash flows

Use `cash` in the [PowerShell loop](#reports-on-shared-data).
[CashFlowsData](CashFlowsData.cs)
changes one contract five times including the initial load. Only dates,
amounts and identities are supplied. Payment key defines input order.
The native queries have capacity for four payments, reject overflow and
compare actual days over 365 with equal periods. The posting table
provides the fact relationship.

[The additional By definitions](Program.Cash.cs) discount the first
payment at position zero and read the following payments in key order.
After refresh, the four dates are at years 0, 1, 2 and 4. Periodic
discounting uses exponents 0, 1, 2 and 3. At 6% the two present values
are about 11.047 and 14.526 respectively.

Two positive solutions leave yield empty. A repeated root counts once.
The February payment then gives a single negative rate, excluded by
the positive filter. Two subsequent schedules have a 10% yield, including
one with an irregular final interval. Both targets run the same scalar
expressions used by the original reference solver. It covers the regular
three-payment quadratic and a negative outlay followed by positive
receipts, with a residual check on the iterative solution.

## Dependency catalogue

Use `catalogue` in the [PowerShell loop](#reports-on-shared-data).
[CatalogueData](CatalogueData.cs)
supplies measures, consumers and direct links. The report lists financial
measures and their direct dependencies in feed order, including dependencies
in other units. The second report finds measures no report reaches.

Two paths converge on Units. A cycle initially has no incoming report link.
After refresh one report enters that cycle and both of its measures disappear
from the unused list. The same refresh changes a formula, a unit, a link
and display order. Traversal covers simple paths up to the bound of eight
nodes. Both queries check the bound against the node population.

## Stratified sampling

Use `sampling` in the [PowerShell loop](#reports-on-shared-data).
[Sampling](../Script/Examples/Analysis/Sampling.mas)
requests 500 customers without replacement and a distinct visitor count.
[The binding](Program.Sampling.cs) supplies the grouping column, a unique
feed order, the two frame sizes and the fact that records visits.
[The SQL fixture](SamplingData.cs) exposes enrolment as a projection of
the customer keys and their region keys.

The compiler allocates the draw proportionally by largest remainder and
shuffles positions using the specified seed. Equal remainders follow first
appearance. The native queries identify the groups in that order and
resolve the positions against current members. They count observed visitors
exactly, which satisfies the requested tolerance.

Both engines check all 502 memberships. Exclusions change from 162 and
177 to 178 and 179 after feed positions change. Reach rises from three
to four. Moving one customer into the other group keeps the total at 502
but invalidates the declared 251/251 frame. Both requests must reject it.
The test restores the original split and checks all values again. A new
frame size requires a new projection.

## Composing analytical definitions

Use `composition` in the [PowerShell loop](#reports-on-shared-data).
The three analyses share a relational fixture.

[Standing](Standing.mas) calculates each rider's gap to the rider ahead.
`localMean` works on elapsed times and on gaps. Each neighbour has their
own predecessor, who can be outside the window. A tied rider contributes
zero. The race leader contributes no gap. On the same row, `mean(gap by rider)`
includes the entire race and keeps the races separate.

The three further requests reuse this order. `competition` compares
place with position under one and two explicit keys. `cut` decides who
qualifies and who fits in two seats. `slots` reads absolute positions
with only race on the display. The refresh moves rider 4 ahead of rider 1
in feed order. Both tie for second in race 2. No rider holds slot seven.

[Incidents](Incidents.mas) compares three groups of buyers. The `both`
group includes everyone who received a late order and a damaged order.
The `joint` group includes those who experienced both problems on the
same order. The remaining buyers in `both` form the `separate` group.
The fraction of buyers in `both` who also belong to `joint` rises from
1/2 to 2/3 after refresh.

[Outlook](Outlook.mas) passes a record containing a centre and spread
to a probability calculation. The analyst chooses the median and its
distance from the minimum. The test checks both tails against standard
normal table values and requires a missing result for zero spread.

[Model bindings](Program.Composition.cs) supply the source relationships,
the base sums, properties and stable ordering. The client requests the
summary fields for Incidents and Outlook. Standing declares its own
`show` report. [Expected values](CompositionData.cs) are used only for
comparison.
