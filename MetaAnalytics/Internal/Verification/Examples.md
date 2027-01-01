# By verification cases

[By manual](../README.md) · [Verification](README.md) · **Cases** · [Semantics](Language.md) · [DAX and MDX](Translation.md) · [Coverage](../Ledger.md)

The [offline reader](README.md#read-several-analyses-together) recognises
45 cases. The original 30 retain their sketch numbers. Each case links
to its source. Excerpts below use the declarations in that source and
any additional definitions supplied by its test fixture.

| Original cases | What the tests distinguish |
|---|---|
| [Grain, Totals, Missing, Labels, Invoice](#what-counts-as-one-observation) | Orders, customers, dates and individual lines |
| [Shares, Change, Comparison, Leaders, Performance, Regional](#what-changes-when-the-question-moves) | Row context, selection and the scope of a ranking |
| [Airports, Addresses, Unserved, Buyers, Organisation, Catalogue](#keep-the-right-identities-together) | Identities that must stay together when filtering or traversing relationships |
| [Visits, Observations, Race, Comparable, Defending](#which-order-matters) | Input order, time, competition rank and the period used to choose winners |
| [Session, Revisions, Expansion](#supply-a-context-then-vary-it) | Inputs supplied by the caller and changes defined by the analysis |
| [Uncertainty, Regression, Sampling, CashFlows](#ask-what-the-data-can-support) | Observations, estimates and model assumptions |
| [Concentration](#put-it-together) | A change in the mean share held by leading products across markets |

## Additional cases

The 15 further cases include a second binding of **Addresses** called
**Adjusted**. The first column is the suffix of the deployment command.
For example, `prepare-composition` generates three case directories.
[Inspect a translation](Translation.md#inspect-any-translation) or
[compare native results](#check-a-reading).

| Fixture | Source | Check |
|---|---|---|
| `routes` | [Adjusted](../../DeploymentTests/Program.Routes.cs) | Only the order amount follows the new address. |
| `composition` | [Incidents](../../DeploymentTests/Incidents.mas) | Two incidents on one order versus two orders for one buyer. |
| `composition` | [Standing](../../DeploymentTests/Standing.mas) | [Place and position](#who-came-third) can disagree at a tie. |
| `composition` | [Outlook](../../DeploymentTests/Outlook.mas) | The observations supply both parameters of a normal distribution. |
| `balances` | [Balances](../../DeploymentTests/Balances.mas) | [Closing balances](#what-did-we-know-at-month-end) depend on the date chosen for each account. |
| `terms` | [Terms](../../DeploymentTests/Terms.mas) | [The same annuity factor](#one-factor-two-contracts) contributes to a loan payment and a bond price. |
| `codes` | [Codes](../../DeploymentTests/Codes.mas) | [Conversion failure](Language.md#reading-a-failed-calculation) differs from an absent input. |
| `numbers` | [Numbers](../../DeploymentTests/Numbers.mas) | Byte shifts discard overflow. |
| `quantiles` | [Quantiles](../../DeploymentTests/Quantiles.mas) | Inverse probabilities at the endpoints return missing values. |
| `routing` | [Routing](../../DeploymentTests/Routing.mas) | [Ambiguous names](#when-a-name-is-ambiguous) produce several candidate desks. |
| `crosswalk` | [Crosswalk](../../DeploymentTests/Crosswalk.mas) | The same unit has different keys in two hierarchies. |
| `trace` | [Trace](../../DeploymentTests/Trace.mas) | [Display order](#when-the-viewer-chooses-the-order) changes a station's neighbours. |
| `scorecard` | [Scorecard](../../DeploymentTests/Scorecard.mas) | [Two equal totals](#when-two-equal-totals-mean-different-things) diverge under reassignment. |
| `cataloguefacts` | [CatalogueFacts](../../DeploymentTests/CatalogueFacts.mas) | [Storage and grants](../Ledger.md#where-external-evidence-comes-from) change independently of the visible data. |
| `transit` | [Transit](../../DeploymentTests/Transit.mas) | [A revised forecast](#compare-a-forecast-with-what-happened) changes the errors on four unchanged journeys. |

## What counts as one observation?

| By | Question | Model fixture |
|---|---|---|
| 09 [Grain](../../Script/Examples/Analysis/Grain.mas) | Should a customer who places two orders count twice? | [readings](../../DeploymentTests/Readings.cs) |
| 10 [Totals](../../Script/Examples/Analysis/Totals.mas) | Which quantities can be added across shops, products or days? | [readings](../../DeploymentTests/Readings.cs) |
| 15 [Missing](../../Script/Examples/Analysis/Missing.mas) | Can a zero mean both no orders and two offsetting orders? | [readings](../../DeploymentTests/Readings.cs) |
| 16 [Labels](../../Script/Examples/Analysis/Labels.mas) | On which date does a leap-day birthday cross the age threshold? | [labels](../../DeploymentTests/LabelsData.cs) |
| 29 [Invoice](../../Script/Examples/Analysis/Invoice.mas) | Can an analyst recover two identical items behind one amount? | [detail](../../DeploymentTests/InvoiceData.cs) |

In **Grain**, four line amounts of 10, 20, 40 and 50 make three orders
worth 30, 40 and 50. Two customers placed them all on the same day.

```text
revenue = sum(line.quantity * line.price for line in sales)
perOrder = mean(revenue by order)
perCustomer = mean(revenue by customer)
perDay = mean(revenue by day)
```

Read `revenue by order` as “calculate revenue once for each order”.
The three means are 40, 60 and 120. The refresh introduces a free order.
Its zero counts in the mean. An unused order key contributes no observation.

In **Totals**, the binding supplies `margin` as profit divided by revenue.

| Shop | Profit | Revenue | Margin |
|---|---:|---:|---:|
| 1 | 2 | 10 | 20% |
| 2 | 36 | 90 | 40% |

```mas
overall = margin[shop: selected]
typical = mean(margin by selected shop)
```

`overall` evaluates the division once for the selection, giving 38/100.
`typical` evaluates it twice and averages the results, giving 30%.
Choose 38% for the margin on all sales and 30% for the average shop.

Now read the stock calculation in the same file. On day two the warehouses
hold 15 units in total. Day three has no observation. Taking the last known
daily total gives 15. When day three reports seven, the answer becomes seven.
The order of the reductions expresses what to carry forward.

## What changes when the question moves?

| By | Question | Model fixture |
|---|---|---|
| 06 [Shares](../../Script/Examples/Analysis/Shares.mas) | What share of the selection does the current shop represent? What share of all shops? | [portfolio](../../DeploymentTests/Portfolio.cs) |
| 19 [Change](../../Script/Examples/Analysis/Change.mas) | How does a change in margin differ from the margin on additional sales? | [annual](../../DeploymentTests/Annual.cs) |
| 18 [Comparison](../../Script/Examples/Analysis/Comparison.mas) | Can the same definition return a complete comparison for sales and again for earnings? | [annual](../../DeploymentTests/Annual.cs) |
| 01 [Leaders](../../Script/Examples/Analysis/Leaders.mas) | Who leads after adding each rider's scores? What if two riders tie? | [seasonal](../../DeploymentTests/Seasonal.cs) |
| 17 [Performance](../../Script/Examples/Analysis/Performance.mas) | Which five shops qualify when two tie for the last place? | [portfolio](../../DeploymentTests/Portfolio.cs) |
| 21 [Regional](../../Script/Examples/Analysis/Regional.mas) | When a report hides a loss-making shop, does the region still bear its loss? | [regional](../../DeploymentTests/RegionalData.cs) |

In **Shares**, imagine displaying shop 1 while the analyst has selected shops
1 and 2. The [small example](../../NativeTests/Program.cs) gives the three shops
revenues of 20, 30 and 50.

```text
local = revenue
market = revenue[shop: selected]
world = revenue[shop: all]
```

The current row gives 20. Restoring the selection gives 50. Clearing the shop
restriction gives 100. The two shares are 40% and 20%. The deployed
[additional reports](../../DeploymentTests/Program.Portfolio.cs) make this
distinction visible even when only the winning shop appears. Hiding the
runner-up leaves its revenue in the selected denominator.

The [deployed case](README.md#reading-a-calculation) uses different data.
[MarketRankings](../../DeploymentTests/MarketRankings.mas.inc) excludes the
middle shop from three selected shops to form the set `outside`. The two remaining shops have
cost rates of 40/80 and 50/200. Their mean is 37.5%. Their pooled rate is
90/280, about 32.14%. The entire selection costs 186/400, or 46.5%.

```mas
rate = cost / revenue
marketRate = rate[shop: selected]
outerRate = rate[shop: outside]
typicalRate = mean(rate by shop in outside)
```

In the [refreshed data](../../DeploymentTests/Portfolio.cs), shop 1 replaces
shop 2 in the middle. The market rate is 39.4%, the pooled rate for the
outside shops is 19.375% and their mean rate is 17.5%.

Follow shop 1 in `Shares-current`. It starts with 80 of the selected
400 and ends with 180 of 500. The other two shops still earn 320.

```mas
rest(set chosen) = (selected shop) except chosen
here = current(shop)
identity = one(here)
peers = revenue[shop: rest(here)]
check = sum(identity by shop in outside)
```

On that row `identity` is 1. Inside `check`, the same definition visits
shops 1 and 3, then 2 and 3 after refresh. The sum changes from 4 to 5.
At the pair as a whole, `identity[shop: outside]` is missing both times.

In **Change**, the function `change` takes a measure as its argument.
The [annual fixture](Language.md#reading-a-definition) supplies revenue
and profit for 2024 and 2025.

```text
change(measure x) = x - x[year: previous(year)]
margin = profit / revenue
marginChange = change(margin)
incrementalMargin = change(profit) / change(revenue)
```

Sales climb from 100 to 150 and profit from 20 to 45. Margin rises from
20% to 30%, a gain of ten percentage points. The additional 50 of sales
earns 25 of profit, a 50% incremental margin. After the data changes, look
at 2027. Its predecessor is 2025, and unchanged revenue leaves the incremental
margin undefined even though the change in margin is known.

**Performance** makes another distinction easy to miss. In the deployed
fixture, shops 2 and 5 tie at 20%. Shop 5 is earlier in the declared input
order and takes fifth place. Changing just that order gives the place to
shop 2. The report can still display the winners in key order. Compare
**Leaders**, where `with ties` admits both riders who score 12.

### When does the winner get chosen?

Take the [Regional data](../../DeploymentTests/RegionalData.cs) for 2025
before the refresh. You are looking at shop 1.

| Revenue | Shop 1 | Shop 2 | Shop 3 |
|---|---:|---:|---:|
| Region 1 | 20 | 50 | 10 |
| Region 2 | 20 | 30 | — |

```text
strongest = top 1 region by revenue with ties
typical = mean(revenue by selected shop)
fixedWinner = typical[region: strongest]
perShop = mean(revenue[region: strongest] by selected shop)
```

In `fixedWinner`, both regions tie at shop 1. The calculation keeps
that pair for every shop. Their totals are 40, 80 and 10. The mean is **43⅓**.

In `perShop`, the ranking runs once per shop. Shop 1 keeps both regions,
shop 2 keeps region 1 and shop 3 keeps region 1. The readings are 40, 50
and 10. The mean is **33⅓**.

A result of **51⅔** indicates that the query added the two regional
means, 26⅔ and 25. Those means have different denominators.

Now keep the same shop and ask what the winners sold in the preceding
year. The last year in the domain before 2025 is 2020. In that year
the regions sold 50 and 60 at shop 1.

```text
priorRevenue = revenue[year: previous(year)]
inWinner = revenue[region: strongest]
lastForCurrent = priorRevenue[region: strongest]
lastForPrior = inWinner[year: previous(year)]
```

The two regions tied in 2025 sold **110** in 2020. The region that
led in 2020 sold **60** that year.
Open [the complete calculations](../../DeploymentTests/RegionalRankings.mas.inc)
and compare the `stages`, `ahead` and `predecessor` reports.

### Does a choice survive another ranking?

Remove the year restriction. Across all years, the winning regions at
shops 1, 2 and 3 have keys 1, 1 and 2. To see *which* region a calculation
reads, use its key as a tracer in [Regional](../../DeploymentTests/RegionalRankings.mas.inc).

```text
regionKey = one(current(region))
fixedKeys = sum(regionKey by selected shop)[region: strongest]
visitedKeys = sum(regionKey[region: strongest] by selected shop)
ranked = top 1 shop by regionKey with ties
peerCount = count(current(shop))[shop: ranked][region: strongest]
show fixedKeys, visitedKeys, peerCount by shop
```

| Shop | fixedKeys | visitedKeys | peerCount |
|---|---:|---:|---:|
| 1 | 3 | 4 | 3 |
| 2 | 3 | 4 | 3 |
| 3 | 6 | 4 | 3 |

At shop 3, `fixedKeys` reads 2 three times. `visitedKeys` repeats
the ranking at each shop and reads 1 + 1 + 2. The last column changes the
test. Rank the three shops by the **already chosen** region key. All
three must tie, even when the chosen region has no sales at a shop.
If shop 3 wins alone, the inner ranking has reopened the outer choice.

### One choice or several?

Now include every year, still before refresh. Start in region 1.

| Revenue | Shop 1 | Shop 2 | Shop 3 |
|---|---:|---:|---:|
| Region 1 | 1,070 | 130 | 100 |
| Region 2 | 80 | 50 | 840 |

```mas
leaders = top 1 shop by revenue with ties
hold(value group) = mean(revenue[shop: group] by selected region)
choose(set group) = mean(revenue[shop: group] by selected region)

locked = hold(leaders)
reranked = choose(leaders)
```

`locked` keeps shop 1, the leader in region 1. Its revenues of 1,070
and 80 give a mean of **575**.

`reranked` chooses shop 1 in region 1 and shop 3 in region 2. The
mean of 1,070 and 840 is **955**. The only change in the two functions
is the parameter kind.

Try reading the table with shop 1 excluded. Shop 2 now wins in region 1.
Following it gives **90**. Choosing afresh gives **485**. Start from
region 2 and the first answer changes to **470**, while the second stays
at **485**.

In the [Regional reports](../../DeploymentTests/RegionalRankings.mas.inc),
`capture` shows all three shops. `restricted` starts with shops 2 and 3
across both regions, so its overall winner is shop 3.

## Keep the right identities together

| By | Question | Model fixture |
|---|---|---|
| 03 [Airports](../../Script/Examples/Analysis/Airports.mas) | How can a route remain visible when its domestic passenger count is empty? | [routes](../../DeploymentTests/Routes.cs) |
| 04 [Addresses](../../Script/Examples/Analysis/Addresses.mas) | Which part of revenue follows the shipping address, and which part stays assigned to the original country? | [routes](../../DeploymentTests/Routes.cs) |
| 07 [Unserved](../../Script/Examples/Analysis/Unserved.mas) | Which ordered pairs have demand but no flight? | [routes](../../DeploymentTests/Routes.cs) |
| 05 [Buyers](../../Script/Examples/Analysis/Buyers.mas) | Must both incidents have happened on the same order? | [portfolio](../../DeploymentTests/Portfolio.cs) |
| 11 [Organisation](../../Script/Examples/Analysis/Organisation.mas) | Whose pay moves with a manager when a whole branch changes parent? | [organisation](../../DeploymentTests/OrganisationData.cs) |
| 26 [Catalogue](../../Script/Examples/Analysis/Catalogue.mas) | Which measures can a report reach through other definitions, including cycles? | [catalogue](../../DeploymentTests/CatalogueData.cs) |

In **Organisation**, compare three views of the same employees.

```mas
organisation = hierarchy employee under employee.manager
depth = count(ancestors(employee))
childCount = count(descendants(employee, 1))
leaders = top 3 employee by salary with ties

show depth, childCount by employee
show depth, childCount by organisation
show depth, childCount by expand(organisation, leaders)
```

Compare [the ordered rows](../../DeploymentTests/OrganisationData.cs).
The first view uses key order. The second follows each
branch to the end. The third opens employees 80, 10 and 20.

| Expanded view | Visible employees in order |
|---|---|
| Before | 10, 20, 50, 30, 80, 90 |
| After | 10, 30, 80, 90 |

Why did 20 disappear? The same three people still earn the highest
salaries. Employee 20 now reports to 90, whose branch is closed.
In the full tree, 20 still has one child and three descendants.

In **Unserved**, one route carries two requests. The [fixture](../../DeploymentTests/Program.Routes.cs)
defines the `Requests` source inside `stored` and appends `Reports.mas.inc`
to the report file. The excerpt below uses `served`, the distinct origin
and destination pairs in the flights.

```mas
input requests: Requests
requested = distinct (origin, destination) in requests
crossBorder = requested where origin.country != destination.country
either = served union crossBorder
combinedDemand = demand[either]
perRoute = combinedDemand / count(either)
perRequest = requestMean[either]
```

The [model](../../DeploymentTests/Program.Routes.cs) defines `requestMean`
as demand divided by the number of requests. The union contains seven
routes. Eight requests on those routes total 211. The two averages are
**211/7** and **211/8**. An origin and destination belong together throughout
the calculation. Filtering by lists of origins and destinations separately
would admit trips absent from the union.

Read the parentheses in **Buyers** before the variable names.

```text
late = orders where delivered > promised
damaged = orders where damage > 0
sameOrder = buyers of (late intersect damaged)
eitherOrder = (buyers of late) intersect (buyers of damaged)
```

Buyer 1 has one late order and another damaged order. Buyer 2 has an order
that arrived both late and damaged. Intersecting order identities first
retains only buyer 2. Intersecting buyer identities retains both. The name
`eitherOrder` still requires **both** kinds of incident.

Follow the same idea into [Incidents](../../DeploymentTests/Incidents.mas).
It names the two populations `joint` and `both`, then derives `separate`
by subtraction. Its `profile` function accepts any of the three populations.
The [expected results](../../DeploymentTests/CompositionData.cs) include a
mean over buyers. Buyer 2 has two qualifying orders and one vote in that mean.

## Which order matters?

| By | Question | Model fixture |
|---|---|---|
| 08 [Visits](../../Script/Examples/Analysis/Visits.mas) | In a journey through A, B and A, which occurrence is the revisit? | [sequences](../../DeploymentTests/Sequences.cs) |
| 13 [Observations](../../Script/Examples/Analysis/Observations.mas) | Which approved reading was most recent among those already reported on a given date? | [sequences](../../DeploymentTests/Sequences.cs) |
| 14 [Race](../../Script/Examples/Analysis/Race.mas) | Which riders are within two positions of this rider, inside this race? | [contexts](../../DeploymentTests/Contexts.cs) |
| 12 [Comparable](../../Script/Examples/Analysis/Comparable.mas) | Which days in the prior fiscal year match the elapsed quarter by both week and weekday? | [contexts](../../DeploymentTests/Contexts.cs) |
| 02 [Defending](../../Script/Examples/Analysis/Defending.mas) | How did the winners of each season perform in every other season? | [seasonal](../../DeploymentTests/Seasonal.cs) |

In **Race**, `field[1..3]` fixes the first three positions.
`field[-2..+2 relative]` moves with the rider. Follow this into
[Standing](../../DeploymentTests/Standing.mas), where a moving average takes
a rider's gap as its argument. Each neighbour has their own predecessor.
The first neighbour's predecessor can be outside the window. Matching the
previous rider's time contributes a gap of zero. The leader has no predecessor.

### Who came third?

In the second [Standing report](../../DeploymentTests/Standing.mas), read
the [first race](../../DeploymentTests/Contexts.cs) before the correction.

```text
order clock = rider by time asc within race
order field = rider by time asc, bib asc within race
```

| Bib | Time | `place(clock)` | `position(clock)` | `place(field)` |
|---:|---:|---:|---:|---:|
| 32 | 12 | 3 | 3 | 4 |
| 12 | 12 | 3 | 4 | 3 |
| 14 | 15 | 5 | 5 | 5 |

On time alone both riders came third. Bib 32 appears first in the
[input order](../../DeploymentTests/Program.Composition.cs). Adding bib as
a scoring key gives third place to bib 12 outright.

Now follow bib 12 in clock order. The rider immediately ahead is bib 32,
so `clockPlace[clock - 1]` still reads **3**. Moving back one position can
leave the place unchanged. Compare the [expected results](../../DeploymentTests/CompositionData.cs)
for both races.

### Who gets a seat?

The next Standing report uses the same order twice.

```mas
qualifies = clockPlace <= 2
seated = clockPosition <= 2
reserve = if qualifies and not seated then time else 0
```

After refresh, two riders tie for second in race 2. Rider 4 arrives
earlier in the feed and takes the second seat. Rider 1 also qualifies.
The reserve reading on that row is **23**.

Now remove the rider from the display. `time[at(clock, 1)]` still has a
meaning for each race. The slot identifies the rider. At slot six in
race 2 there is a rider with a missing time. At slot seven there is
no rider. Looking up the place distinguishes the two.

### Which cells need attention?

In the [regional matrix reports](../../DeploymentTests/RegionalRankings.mas.inc)
a missing value has two jobs. The author leaves profit off the shop
rows so it appears only on subtotals and totals. A second report finds
quarters for which nobody reported profit.

```mas
summaryProfit = if grouped(shop) then missing else profit
show revenue, summaryProfit by region, shop subtotal region total

unreported = missing profit
show profit by year across quarter keep unreported and grouped(quarter)
```

Look at the first quarter of 2025 in region 2. Only one shop survives
`keep`. At the regional subtotal, `count(current(shop))` is still 3.
`one(current(region))` returns 2, even in the next quarter when no
profit has been reported. At the grand total it returns missing.

After refresh, profit in 2020 Q2 is exactly zero. The quarter stays
out of the gap report. In 2025 Q2 the first figures arrive and the gap
closes. In the third report, `keep profit > hurdle` compares profit with
one tenth of revenue. In 2025 Q1, profit rises from 16 to 17 and the
quarter drops out. Its hurdle rose from 13 to 18.
Compare the [expected rows](../../DeploymentTests/RegionalData.cs).

### Follow the winners

In **Defending** both `contest` and `season` range over seasons. The row
chooses the riders to follow. The column chooses when to read their points.

```text
leaders = top 1 rider by points with ties
winners = leaders[season: contest]
performance = points[rider: winners]
show performance by contest across season
```

The [refreshed results](../../DeploymentTests/Seasonal.cs) make the distinction
particularly clear.

| Winning season | Points in 2024 | Points in 2025 | Points in 2027 |
|---|---:|---:|---:|
| 2024 | 10 | 3 | 13 |
| 2025 | 4 | 8 | 9 |
| 2027 | 16 | 7 | 26 |

Two riders win in 2027 with 13 each. In the bottom left cell, look up
those same riders in 2024. They earned 10 and 6, giving 16. The winner of
2024 earned only 10. A calculation that picked the winners afresh in
each column could get the entire diagonal right and still answer the
wrong question.

## Supply a context, then vary it

| By | Question | Model fixture |
|---|---|---|
| 27 [Session](../../Script/Examples/Analysis/Session.mas) | Which date, currency and regions does this request supply? | [session](../../DeploymentTests/SessionData.cs) |
| 28 [Revisions](../../Script/Examples/Analysis/Revisions.mas) | What changes if the approved and latest versions are reassigned? | [contexts](../../DeploymentTests/Contexts.cs) |
| 30 [Expansion](../../Script/Examples/Analysis/Expansion.mas) | If both price and volume change, what is the new profit and what values should the proposal contain? | [proposal](../../DeploymentTests/ProposalData.cs) |

Read the bindings beside the source here. [Session](../../DeploymentTests/Program.Session.cs)
supplies the clock, offset and allowed regions. A report selection alone
provides no access control. [Revisions](../../DeploymentTests/Program.Contexts.cs)
maps qualified names to measures in the test model. [Expansion](../../DeploymentTests/Program.Proposal.cs)
defines how price, cost and volume enter profit. The By scenario defines
what to change. The publication request returns a proposal for inspection
without writing to a planning system.

## Ask what the data can support

| By | Question | Model fixture |
|---|---|---|
| 22 [Uncertainty](../../Script/Examples/Analysis/Uncertainty.mas) | Which readings describe the sample, and which depend on fitting a normal distribution? | [statistics](../../DeploymentTests/StatisticsData.cs) |
| 23 [Regression](../../Script/Examples/Analysis/Regression.mas) | Which days have both readings? What happens to the slope when temperature is constant? | [statistics](../../DeploymentTests/StatisticsData.cs) |
| 24 [Sampling](../../Script/Examples/Analysis/Sampling.mas) | Which customers enter the survey? Is the visitor count exact? | [sampling](../../DeploymentTests/SamplingData.cs) |
| 25 [CashFlows](../../Script/Examples/Analysis/CashFlows.mas) | What should a single yield mean when two positive rates both fit the payments? | [cash](../../DeploymentTests/CashFlowsData.cs) |

**CashFlows** separates finding candidate rates from choosing a single
rate. The two-root schedule admits 10% and 20%. Both are positive, so
`one(returns where rate > 0)` returns a missing value. A repeated root gives one distinct
rate. The [cash-flow fixture](../../DeploymentTests/README.md#cash-flows)
describes the schedules and bounds the implementation handles.

Keep the payments and change just the clock.

```text
periodValue = presentValue(flows, rate: 6%, basis: periodic)
periodReturns = solve periodRate where presentValue(flows, periodRate, basis: periodic) = 0
periodYield = one(periodReturns)
```

In the final schedule the last receipt arrives two years after the
previous one. The dated calculation yields 10% per year. Counting that
gap as one period gives about 12.33% per period. The [additional
request](../../DeploymentTests/Program.Cash.cs) keeps a negative root when
it is unique. The original script asks for a positive rate.

For **Sampling**, the [binding](../../DeploymentTests/Program.Sampling.cs)
supplies two groups of 251 customers each. Changing the split can invalidate
the design even if the total remains 502. The requested reach tolerance
allows the implementation to count distinct visitors exactly.

For a different use of the distribution in **Uncertainty**, open
[Outlook](../../DeploymentTests/Outlook.mas). The author chooses the median
as the centre and the distance from the minimum as the spread. Those are
modelling choices. Checking that the two tail probabilities add to one tests
arithmetic. It tells us nothing about the fit to future sales.

## Put it together

**20 [Concentration](../../Script/Examples/Analysis/Concentration.mas)** combines
the denominator in Shares, the ties in Leaders, the choice of grain in
Totals and the reusable change calculation.

```text
change(measure x) = x - x[year: previous(year)]
share = revenue / revenue[product: selected]
leaders = top 5 product by share with ties
concentration = sum(share by product in leaders)
typicalMarket = mean(concentration by selected market)
trend = change(typicalMarket)
```

In the [initial data](../../DeploymentTests/Fixture.cs), each market has six
products with equal sales in 2023. All six qualify. In 2024 one product in
the first market falls from three to one. Predict the result before opening
the [expected readings](../../DeploymentTests/Program.Checks.cs).

| 2024 reading | Value | How to get it |
|---|---:|---|
| First market | 15/16 | Five products each earn three out of sixteen. |
| Second market | 1 | Six products tie. |
| Typical market | 31/32 | Give each market one vote. |
| Trend | −1/32 | Compare the typical market with the previous year's value of one. |
| Concentration across both markets | 30/34 | Pool revenue by product before ranking. |

Select only the first market. Its concentration stays at 15/16. The trend
becomes −1/16. The text of `change` says nothing about products, markets
or ranking. Its argument carries all three decisions into the previous year.

## What did we know at month end?

No account reported in April. On March 25 two accounts reported 15
and 50. A third last reported −12 on March 5. What belongs on the
April statement?

```text
closing(measure x, set days) = last(known(x by day in days))
thisMonth = during(day.traded, monthStart(day.traded)..day.traded)
history = through(day.traded)
monthLast = closing(balance, thisMonth)
throughLast = closing(balance, history)
carried = sum(throughLast by selected account)
```

| Question | April 30 | After the first account reports −5 for March 31 |
| --- | ---: | ---: |
| Last report in April | missing | missing |
| Total reported on the most recent reporting day | 65 | −5 |
| Sum of each account’s last balance | 53 | 33 |

The late report adds a row. Both March 25 readings remain in the
[data](../../DeploymentTests/BalanceData.cs). Find the two populations in
[Balances](../../DeploymentTests/Balances.mas) and follow which accounts
can affect the last date in each expression.

## One factor, two contracts

For fixed payments in arrears, one unit paid each period has a present
value called the annuity factor. At zero interest, it is simply the
number of payments.

```text
growth(measure rate, measure periods) = (1 + rate) ^ periods
annuity(measure rate, measure periods) = if rate = 0 then periods else (1 - 1 / growth(rate, periods)) / rate

factor = annuity(deal.rate, deal.periods)
payment = deal.principal / factor
redemption = deal.principal / growth(deal.rate, deal.periods)
price = deal.coupon * factor + redemption
```

The loan asks which payment repays the principal. The bond starts with
a known payment and asks what the coupons and final redemption are
worth. In [Terms](../../DeploymentTests/Terms.mas), compare the second
contract before and after the [rate change](../../DeploymentTests/TermsData.cs).

## When a name is ambiguous

Two tickets ask for Alpha. Each should get a single desk if the name
is unique. With no match, send the ticket to the standby desk. With
several matches, leave the choice to the operator.

```text
options = selected desk where same(desk.label, ticket.wanted)
reserve = selected desk where desk.standby = 1
available = count(options)
uniqueDesk = one(options)
assigned = if available = 0 then one(reserve) else uniqueDesk
show available, uniqueDesk, assigned by ticket
```

In [Routing](../../DeploymentTests/Routing.mas), ticket 1 starts at desk
10. After refresh, desks 40 and 50 both answer to Alpha. The ticket
still has a row. Its count is two and its assignment is missing.

The candidate report uses the same definition to select a set of
desks for each ticket.

```text
name = desk.label
show name by ticket, desk in options
```

Ticket 1 now appears twice. Ticket 5, assigned to standby in the first
report, has no match to display here. [Crosswalk](../../DeploymentTests/Crosswalk.mas)
uses the same construction to follow a unit across a reorganisation.
The two trees have different keys. Match by the unit's stable identity
and read its depth and descendants on each side.

## When the viewer chooses the order

The [two display requests](../../DeploymentTests/Program.Reports.cs)
supply station keys in the orders `4, 2, 1, 6, 3` and `3, 2, 6, 4, 1`.
They put station 2 after different predecessors.

```text
screen = displayed(point)
slot = position(screen)
previousValue = magnitude[screen - 1]
neighbours = screen[-1..+1 relative]
localMean = mean(magnitude by point in neighbours)
```

In [Trace](../../DeploymentTests/Trace.mas), the first answer is 36 and
the second is 18. The station itself still reads 12. The two local
means are 18 and 22. Follow the path printed alongside the readings
to see which neighbours entered each mean. Station 6 first appears
after refresh and takes its requested position in each display.

Now look at station 5. The viewer left it out of both arrangements.
It still belongs to the selection. This expression visits all the
selected stations and adds the readings that have no display position.

```text
offScreen = sum((if missing(slot) then magnitude else 0) by selected point)
```

The answer changes from 999 to 234 on refresh. Neither number
enters a visible neighbourhood.

## When two equal totals mean different things

The [model](../../DeploymentTests/Program.Scorecard.cs) defines two
totals for the same depot.

```text
received = sum(Transfer.arrivals)
shipped = sum(Transfer.departures)
throughput = received + shipped
independent = sum(Transfer.arrivals) + sum(Transfer.departures)
```

The two totals always agree on the original data. Now ask what
happens if the depot receives what it shipped and ships half of
what it received.

```text
scenario reroute {
    received = original(shipped)
    shipped = original(received) / 2
}
changes = assignments(reroute)
net = sum(a.value - a.original for a in changes)
check = throughput[reroute] - throughput
control = independent[reroute] - independent
```

After refresh, depot 1 receives 20 and ships 15. The scenario changes
those figures to 15 and 10. The two assignments contribute −5 each.
Throughput falls from 35 to 25. The raw transactions still add up to
35. Replacing a reference by its definition can change the answer
when the reference itself is open to reassignment.

In [Scorecard](../../DeploymentTests/Scorecard.mas), compare this second
report with the first. Its two indicators use different goals and
share one definition of progress. The same report lists the functions
in the analysis, including the function that prints the list.

## Compare a forecast with what happened

[Transit](../../DeploymentTests/Transit.mas) sends distance and stop count
to a predictor named `timetable`. The [training data](../../DeploymentTests/TransitData.cs)
contain three examples. The second run changes only the middle example.

| Length (km) | Stops | Initial time (min) | Revised time (min) |
|---:|---:|---:|---:|
| 10 | 1 | 14 | 14 |
| 10 | 3 | 24 | 30 |
| 20 | 2 | 32 | 32 |

The [report](../../DeploymentTests/Transit.mas) uses the observed journey
times to calculate signed errors. The predictor has no access to those times.

```mas
model Transit

role journey: Journey
input distance: Number
input calls: Number
input elapsed: Number
input timetable: Predictor

features = {stops: calls, length: distance}
expected = predict(timetable, features)
delay = elapsed - expected
bias = mean(delay by selected journey)
show elapsed, expected, delay, bias by journey
```

All four journeys stay fixed across the two runs.

| Length | Stops | Elapsed | First forecast | Revised forecast | Revised delay |
|---:|---:|---:|---:|---:|---:|
| 9 | 1 | 15 | 14 | 14 | +1 |
| 11 | 3 | 28 | 24 | 30 | −2 |
| 20 | 2 | 30 | 32 | 32 | −2 |
| 10 | 2 | 20 | 19 | 22 | −2 |

Why does the fourth forecast move by only three minutes? That journey
is equally close to the training examples at (10 km, 1 stop) and
(10 km, 3 stops). This particular
predictor averages tied neighbours. The mean signed delay across the
four journeys goes from **+1** to **−1.25** minutes. See the [predictor binding](Language.md#external-predictions)
for the input and result contracts.

## Check a reading

- The [finite suite](../../NativeTests/README.md) runs DAX and MDX with data
  embedded in the queries. It supplies explicit bindings and chooses which
  definitions to inspect when a script has no `show`. In a full run, open
  `10-Totals/01` and compare `inputs.tsv`, `expected.tsv`, `query.dax`,
  `query.mdx` and the two `*.actual.tsv` files.
- The [deployment suite](../../DeploymentTests/README.md) builds models backed
  by SQL tables. The **Model fixture** links open the data and
  expectations. Each link gives the command suffix, so `readings` means
  `prepare-readings`, `run-readings` and `check-readings`. Concentration
  has its own [reproduction steps](../../DeploymentTests/README.md#reproduce).
  Compare the readings before the data change, while the models are stale,
  and after refreshing the same deployments.

The two suites can use different populations. For example, the small
**Shares** query selects two of three shops. The deployed fixture tests
several selections and adds a seventh shop. Compare each result with the
inputs for that request.
