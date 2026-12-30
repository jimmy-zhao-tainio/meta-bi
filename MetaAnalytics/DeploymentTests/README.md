# Concentration on two deployed models

The question is whether changing the data can change the leaders, their
shares, the population of markets and the preceding period without generating
another expression. The experiment keeps the original
[analysis](../Script/Examples/Analysis/Concentration.mas) intact.

## Reproduce

Use the repository's .NET 8 build environment on Windows x64. This is an
opt-in integration test. It needs a default SQL Server on localhost, SSAS
instances `localhost\TABULAR` and `localhost\MULTI`, and integrated
authentication. The Windows caller needs permission to create a test database
on each server, create users for existing logins and process the two models.
The fixture expects SQL logins for the two local SSAS service accounts
`NT SERVICE\MSOLAP$TABULAR` and `NT SERVICE\MSOLAP$MULTI`. It grants
them SELECT on the four new tables only.

Run from the repository root with a new directory.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$run = "artifacts/concentration-review"
dotnet build $project
dotnet run --no-build --project $project -- prepare $run
dotnet run --no-build --project $project -- run $run
```

`prepare` requires no server. It imports the binding module and analysis,
saves and reloads the MetaAnalytics workspace and checks it against the input
graph. Each production converter reads the reloaded graph and runs its
own forward MetaWeave. The intermediate measure graph is saved for inspection.

`run` loads the saved targets. It creates a fresh SQL database and uses the
same generated name on both SSAS instances. It deploys and processes each
target once, checks the original readings, commits the SQL mutation, repeats
the original queries against the unrefreshed models, processes both and
checks the new readings. It compares creation timestamps, database IDs, all
Tabular measure names and expressions, and all cube script commands across
the refresh. No conversion or deployment occurs between the readings.

The catalogs remain available under the name in `database.txt`. To query the
refreshed models again, run the following. This writes to `recheck-after`.
The corresponding `check-before` operation expects the original data.

```powershell
dotnet run --no-build --project $project -- check-after $run
dotnet test MetaAnalytics/Tests
dotnet test MetaTabular/Tests --filter FullyQualifiedName~AnalyticsToTabularConverterTests
dotnet test MetaMultiDimensional/Tests --filter FullyQualifiedName~AnalyticsToMultiDimensionalConverterTests
```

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
* In 2027 the four positive amounts sum to 29. The fifth product returns
  two. A missing product ranks below that return. A sixth amount of −2
  ties and is included. A sixth amount of −3 falls outside the cut, so
  the admitted sum is 27 and the total is 24. A ratio above one is valid.

## Evidence and scope

The run includes both source files, `RoundTrip.mas`, `Analytics`, `Measures`,
`Tabular`, `Multi`, both deployment workspaces, generated expressions, both
SQL scripts, the server definitions and `run.log`. Each of `before`,
`unrefreshed` and `after` contains the exact native queries with a
`readings.tsv` recording expected and observed values and native types.

This path supports unambiguous regular key relationships to one fact,
independent dimensions, single integer period coordinates and tied top
reductions. The cube Weave requires an additive source for a selected
reading. Summing ratios would change their meaning. A selected reduction can
still evaluate a calculated measure per member. Separate roles on a single
physical dimension require distinct bindings. Other client query shapes,
including a year subcube hiding the previous key, are outside this test.

## Reports on shared data

Each pair uses one SQL database and two independently deployed models per
engine. Run the following from the repository root with the same prerequisites
and fresh output directories. Each `run-*` deploys once, changes the data and
processes the existing models. Each `check-*` only queries the refreshed models.

```powershell
$project = "MetaAnalytics/DeploymentTests"
dotnet build $project
foreach ($pair in "annual", "seasonal") {
    $dir = "artifacts/review-$pair"
    foreach ($step in "prepare", "run", "check") {
        dotnet run --no-build --project $project -- "$step-$pair" $dir
        if ($LASTEXITCODE) { throw "$step-$pair failed" }
    }
}
dotnet test MetaAnalytics/Tests --filter FullyQualifiedName~AnalysisProjectionTests
```

In each directory, compare `initial.sql` and `mutation.sql` with the hand-written
answers in [Annual.cs](Annual.cs) or [Seasonal.cs](Seasonal.cs). The TSV files
pair every expected cell with the server value and its type. In each analysis
subdirectory, `request.dax` and `request.mdx` are the actual queries, alongside
the original script, bindings, workspaces, measures and server definitions.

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

The [third fixture](Routes.cs) runs three original analyses under four
bindings. It uses the same servers and authentication described above.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$dir = "artifacts/review-routes"
dotnet build $project
foreach ($step in "prepare", "run", "check") {
    dotnet run --no-build --project $project -- "$step-routes" $dir
    if ($LASTEXITCODE) { throw "$step-routes failed" }
}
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
The client requests three counts and the value of `potential` because
Unserved declares no report. The query writers generate the filters, set
operations and coordination of billing and shipping. SQL partitions select
the columns of each measure group independently.

Pair products use the full key domains and can grow quadratically. The cube
writer currently accepts additive readings of pair sets. A route that must
clear the original row filter is rejected for a calculation involving other
facts. Separate related dimensions let the row keep filtering those facts.

## Members, selections and ranking

The [portfolio data](Portfolio.cs) supplies hand-calculated answers for three
analyses. Use the same Windows and server prerequisites as above.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$dir = "artifacts/review-portfolio"
dotnet build $project
foreach ($step in "prepare", "run", "check") {
    dotnet run --no-build --project $project -- "$step-portfolio" $dir
    if ($LASTEXITCODE) { throw "$step-portfolio failed" }
}
dotnet test MetaAnalytics/Tests --filter "FullyQualifiedName~AnalysisProjectionTests|FullyQualifiedName~AnalysisCoordinateTests"
```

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

The binding module and its original analysis are imported together. This
allows a module such as Buyers to provide only relationships and attributes.
The analysis, bindings, generated queries and answers remain separate files.

## Grain, missing values and totals

Run the three original scripts against the shared [SQL fixture](Readings.cs)
with a fresh directory and the same servers as above.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$dir = "artifacts/readings"
dotnet build $project
foreach ($step in "prepare", "run", "check") {
    dotnet run --no-build --project $project -- "$step-readings" $dir
    if ($LASTEXITCODE) { throw "$step failed" }
}
```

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

Use the same commands with `"$step-sequences"` and a fresh directory.
[Sequences](Sequences.cs) exposes the row keys through views. The input
positions break ties after the authored ordering fields.

* **Visits** reads the second station and locates revisits in arrival
  order. The client asks for both the count and membership at every stop.
  Swapping two tied arrivals changes the second station from Mill to Park.
* **Observations** binds 10 January 2026 as the reporting date. Initially
  no reading qualifies. The first approval admits two samples taken on
  the same day. The last of those supplies temperature, pressure and age
  together. The next approval admits a later sample reported on the cutoff.

These queries use non-null member attributes. A missing position returns
an empty cell. The reporting date is a request input, so it can be changed
without changing the deployed model.

## Context and navigation

Use the same commands with `"$step-contexts"` and a fresh directory.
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

Use the same commands with `"$step-statistics"` and a fresh directory.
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

Run `"$step-detail"` with a fresh directory. [InvoiceData](InvoiceData.cs)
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

Use `"$step-proposal"` with a fresh directory. [ProposalData](ProposalData.cs)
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

Use the same commands with `"$step-labels"` and a fresh directory.
[LabelsData](LabelsData.cs) supplies one purchase for each customer and
country. The client supplies 1 March 2026 and country keys 1 and 3.
Both targets calculate completed years, eligibility, amounts and labels.
The anniversary of 29 February falls on 1 March in a common year.
Trimming removes outer spaces and preserves the two spaces in `DE  LEON`.
Amounts round halfway away from zero, including the refund of 4.125.
Refresh changes two birthdays, two suspension flags, a surname and prices
or quantities. No permission decisions are stored in the source tables.

## Session context

Run `"$step-session"` with a fresh directory. [SessionData](SessionData.cs)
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

Use `"$step-regional"` with a fresh directory. [RegionalData](RegionalData.cs)
includes sales either side of the year range. The model supplies revenue,
profit and their ratio. Within each region and quarter the report keeps
profitable shops and sorts them by revenue, with declared feed order
breaking ties. The subtotal and grand total read the underlying facts
again at their own coordinates. They include losses hidden by `keep`.

The first region shows no shops in 2020 Q2 and still reports a loss of 5.
After refresh another region offsets it exactly. Both engines must report
a zero margin for the quarter and an empty margin for a period with no
sales. Each expected row specifies all four coordinates in order.

## Parent hierarchies

Use `"$step-organisation"` with a fresh directory. [OrganisationData](OrganisationData.cs)
stores employee keys, immediate manager keys and individual payments.
The model binding declares 0 as the root marker and a maximum depth of
six links. The query checks one more link. Roots have no peers. Neither
the current employee nor their own pay belongs to their team.

The client requests counts of descendants, siblings and ancestors, plus
payroll over descendants. Employee 20 moves between roots, taking three
employees along. Two payments to one employee contribute to the sum.
Zero pay and a missing payment have different results.

The test then changes a parent to create an excessive depth, a cycle
and an orphan in turn. It restores the valid data, refreshes the same
models and checks the final values again.

## Cash flows

Run `"$step-cash"` with a fresh directory. [CashFlowsData](CashFlowsData.cs)
changes one contract five times including the initial load. Only dates,
amounts and identities are supplied. Payment key defines input order.
The native queries have capacity for four payments, reject overflow and
use actual days over 365. The posting table provides the fact relationship.

Two positive solutions leave yield empty. A repeated root counts once.
The February payment then gives a single negative rate, excluded by
the positive filter. Two subsequent schedules have a 10% yield, including
one with an irregular final interval. Both targets run the same scalar
expressions used by the original reference solver. It covers the regular
three-payment quadratic and a negative outlay followed by positive
receipts, with a residual check on the iterative solution.

## Dependency catalogue

Run `"$step-catalogue"` with a fresh directory. [CatalogueData](CatalogueData.cs)
supplies measures, consumers and direct links. The report lists financial
measures and their direct dependencies in feed order, including dependencies
in other units. The second report finds measures no report reaches.

Two paths converge on Units. A cycle initially has no incoming report link.
After refresh one report enters that cycle and both of its measures disappear
from the unused list. The same refresh changes a formula, a unit, a link
and display order. Traversal covers simple paths up to the bound of eight
nodes. Both queries check the bound against the node population.

## Stratified sampling

Use `"$step-sampling"` with a fresh directory. [Sampling](../Script/Examples/Analysis/Sampling.mas)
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

Use `prepare-composition`, `run-composition` and `check-composition` with
the same fresh directory. The three analyses share a relational fixture.

[Standing](Standing.mas) calculates each rider's gap to the rider ahead.
`localMean` works on elapsed times and on gaps. Each neighbour has their
own predecessor, who can be outside the window. A tied rider contributes
zero. The race leader contributes no gap. On the same row, `mean(gap by rider)`
includes the entire race and keeps the races separate.

[Incidents](Incidents.mas) passes three groups of buyers through one
definition. An order that is both late and damaged qualifies for the
narrowest group. Two different orders can qualify a buyer for the wider
group. The share of the wider group in the narrowest changes from one
half to two thirds after refresh.

[Outlook](Outlook.mas) passes a record containing a centre and spread
to a probability calculation. The analyst chooses the median and its
distance from the minimum. The test checks both tails against standard
normal table values and requires a missing result for zero spread.

[Model bindings](Program.Composition.cs) supply the source relationships,
the base sums, properties and stable ordering. The client requests the
summary fields for Incidents and Outlook. Standing declares its own
`show` report. [Expected values](CompositionData.cs) are used only for
comparison.
