# MetaAnalytics measure support ledger

This ledger counts target functions and other constructs mapped to
MetaAnalytics measures. The [v1 group ledger](Groups.md) records each
acceptance case and its runtime evidence. The baseline is revision 5 of
the research corpus, built from Microsoft’s references and function
discovery on SSAS 16.0.42.209.

The [By deployment tests](../DeploymentTests/README.md) check the results
of individual analyses. A report query can compute a result even when
the corresponding target function has no mapping in this ledger. For
example, the [cash flow tests](../DeploymentTests/README.md#cash-flows)
use scalar expressions to solve for yield. That result alone does not
establish a mapping for DAX `XIRR`.

| Ledger | Revision 5 records | Current product coverage |
|---|---:|---|
| [DAX](DAX.tsv) | 828 | 98 mapped, including joint key membership. 730 remain unmapped. |
| [MDX and MDX/VBA](MDX.tsv) | 416 | 72 mapped, including numeric set ordering and tuple lookup by index. 344 remain unmapped. |
| [Native cube aggregates](NativeCube.tsv) | 12 | Five native settings are generated and accepted by the deploy mapper. Distinct count also passed the live hierarchy rollup. Seven documented settings are unmapped. A supplemental product row records the invalid emitted `Average` value. |

The 1,256 baseline records include public contracts, language constructs,
operators and discovered overload records. A documented entry can cover more
than one form. For example, the DAX ledger marks the column forms of `MIN` and
`MAX` as generated and the two-expression forms as unmapped in the same entry.
Visual calculations, calculation items and metadata functions remain visible
with their documented contexts. Installed engine availability varies by
version. [DAX reference](https://learn.microsoft.com/en-us/dax/dax-function-reference) ·
[MDX reference](https://learn.microsoft.com/en-us/sql/mdx/mdx-function-reference-mdx?view=sql-server-ver17) ·
[Native cube aggregation reference](https://learn.microsoft.com/en-us/analysis-services/multidimensional-models/use-aggregate-functions?view=sql-analysis-services-2025)

## Generated forms

| MetaAnalytics form | DAX expression | Multidimensional measure setting |
|---|---|---|
| `SumAggregateFunction` | `SUM(column)` | `Sum` |
| `AverageAggregateFunction` | `AVERAGE(column)` | `Average` is emitted and rejected at deployment mapping |
| `CountAggregateFunction` | `COUNT(column)` | `Count` |
| `DistinctCountAggregateFunction` | `DISTINCTCOUNT(column)` | `DistinctCount` |
| `MinimumAggregateFunction` | `MIN(column)` | `Min` |
| `MaximumAggregateFunction` | `MAX(column)` | `Max` |
| `RatioMeasure` | `DIVIDE([numerator], [denominator])` | Explicit empty-operand guard and `Divide` over the same named operands |
| `MeasureArithmetic` | Named measure operands with an explicit missing-value policy | Named measure operands with an explicit empty-value policy |
| `ConditionalMeasure` | Evaluate a comparison or compound condition and choose the authored result with `IF` | Evaluate a comparison or compound condition and choose the authored result with `IIF` |
| `MeasureConstant` | Signed integer literal as a named measure | Signed integer literal as a named calculated member |
| `KeyedMeasure` | Require one nonblank key in scope for the score. Iterate `ALLSELECTED` for peers. | Shared score and a dynamic peer set evaluated in the selected subcube |
| `KeyedMeasureAverage` | `AVERAGEX` over present scores | `Avg` over the dynamic peer set |
| `KeyedMeasureSum` | `SUMX` over present scores | `Sum` over the dynamic peer set |
| `KeyedMeasureRank` | Count strictly greater scores and add one | Numeric `Rank` over present scores in the dynamic peer set |
| `CalendarMeasure` | Evaluate the named measure under the selected dates or at one eligible observation | Aggregate physical inputs over the day set and evaluate the calculation once, or select one observation |
| `PopulationTotal` | Apply the joint key filter to the named measure | Aggregate physical inputs over the admitted tuples and evaluate once |
| `PopulationSum` | Iterate admitted tuples with `SUMX`, weighting each answer by its count | Sum the product of the count and the answer at each tuple |
| `SelectedPopulationReading` | Restore the surrounding selection on the role keys before evaluating the reading | Bind the key set once per population in the query subcube and evaluate eligibility in the cell |
| `PopulationOrder` | Score eligible tuples with `ADDCOLUMNS` in the local or selected context | Order scored tuples with `BASC` or `BDESC` |
| `PopulationRank`, `PopulationPosition` | Count better tuples and check score multiplicity for position | Use numeric `Rank` and check its reverse for position |
| `PopulationOffset`, `PopulationItem` | Isolate the last score group of a `TOPN` prefix | Check the tuple at the requested index and read a one-tuple `Subset` |

Physical cube settings govern how a source-backed measure aggregates. MDX
`Sum(set, expression)` and `DistinctCount(set)` are separate expression
contracts. Ratios accept source or calculated operands in the same model
and return missing for a missing operand or a zero denominator. Caller-supplied
division fallbacks remain open.
[Tabular weave](../../MetaConvert/Weaves/AnalyticsToTabular/README.md) ·
[Multidimensional weave](../../MetaConvert/Weaves/AnalyticsToMultiDimensional/README.md)

The actual Multidimensional deployment mapper rejected the emitted
`Average` with AMO 19.84.1. The same probe accepted `AverageOfChildren`,
which averages leaf descendants along Time under its own empty-value rule.
Changing the emitted string to that setting would change the question from a
source-value mean to a time-axis aggregation. [Deploy mapper](../../MetaMultiDimensional/Core/Deploy/MetaMultiDimensionalDeployService.cs) ·
[AMO aggregate contract](https://learn.microsoft.com/en-us/dotnet/api/microsoft.analysisservices.aggregationfunction?view=analysisservices-dotnet)

## Shared and target-owned scope

MetaAnalytics owns analytical intent that can be stated once and realized
with equivalent behavior in Tabular and Multidimensional. Each converter can
use the target's native concepts to preserve that behavior. The DAX and MDX
corpora supply evidence and expose gaps in the shared model. Their coverage
counts track which contracts we have mapped.

The product goal is for users to author and maintain their analytical work
in MetaAnalytics. Use representative analyst workflows to find where users
can finish their work in MetaAnalytics and where they still need to switch
to a target model. Verify shared definitions on both targets. Several DAX
or MDX entries can serve the same analyst task.

When a construction depends on behavior specific to one target, keep it in
`MetaTabular` or `MetaMultiDimensional`. Record the affected form as
**Target-owned**, name the owning model, and cite the semantic difference
that matters to the result or evaluation context. A single corpus record
can cover several forms, so record the decision at the scope the evidence
supports. Target-owned forms stay in the corpus totals. Only forms with a
shared product mapping count toward mapped coverage.

Keep the gap open when the shared meaning is still uncertain or a generator
is missing an implementation. Probe a live engine when its behavior could
change the ownership decision.

## How to use the ledger

- Use `meta_analytics_status`, `generated_target` and
  `scope_of_product_mapping` together when deciding whether a particular
  form can be generated.
- `product_verification` records the strongest product evidence captured.
  The six aggregate branches passed conversion checks in each weave. Ratios
  and arithmetic over authored measures ran on both SSAS targets.
  Acceptance by the AMO mapper establishes deployment binding for the five
  named settings. Cube processing and query-result parity are separate checks.
- `revision_5_candidate_examples` and `native_engine_probe` hold research
  evidence. The keyed forms of DAX `SUMX` and `AVERAGEX` and MDX
  `Sum` and `Avg` have product runtime evidence. The DAX rank uses a count of greater
  scores, with the competition ranking behavior of `RANKX` in this scope.
- When a new form lands, retain its corpus ID and signature. Record the
  authored construct, admitted form, generated target and verification.
  Inspect metadata with `meta-weave emit-transformation --direction bind`.
  Inspect formulas in the [DAX](../../MetaConvert/AnalyticsToTabular/Measures)
  and [MDX](../../MetaConvert/AnalyticsToMultiDimensional/Measures) builders.
  Exercise both stages through `meta-convert`.

## Keyed evaluation verified on both targets

One authored `KeyedMeasure` links the source sum to its dimension-key
relationship. Its two consumers reference the same definition. The
Tabular model and the Multidimensional cube were generated from that same
workspace, deployed and fully processed on SSAS 16.0.42.209.

| Selected key | Score | Mean of selected scores | Descending rank |
|---|---:|---:|---:|
| A | 6 | 3 | 1 |
| B | 0 | 3 | 2 |
| C | Missing | 3 | Unranked |

Both targets also returned rank 2 when B was the only displayed subject
with A, B and C selected. Adding a peer D with score 6 gave A and D rank 1
and B rank 3. Each consumer has one logical score per peer. Physical
evaluation and caching are handled by the target engine.

A selection can contain a single key even at the grand total. With only A
selected, the A row has score 6, mean 6 and rank 1. The total keeps the
mean of 6 and leaves score and rank blank. With only B selected, the
same rule preserves a mean of zero. Tabular checks `ISINSCOPE` on the key
for both score and rank. The cube checks the current member's level.

Query-local checks of the generated calculations on the same SSAS instances
matched on source sum, score, mean and rank across 15 detail and total rows
for selections A, B, C, A–C and A–D. The Tabular checks also covered a
single-key card and iteration over the keys.

The Multidimensional route preserves source nulls and uses measure-group
fact existence before applying the zero rule. Its selection is bound in an
MDX subselect. A static named set admitted D into the first run. The
generated dynamic named set passed the selection and rank checks.
The cube route covers source sums and distinct counts of non-nullable
Int32 or Int64 columns. The regular dimension-key binding requires matching
physical key column names. Fabric execution remains outside this evidence.

## Distinct-count rollup

The authored measure binds `Distinct Customers` to `Purchases.CustomerKey`
with `DistinctCountAggregateFunction`. The purchase calendar declares Quarter
above Month, a month-to-quarter attribute relationship, and a regular
relationship from purchases to months. The same definitions generate
`DISTINCTCOUNT('Purchases'[CustomerKey])` in Tabular and a native
`DistinctCount` measure over `CustomerKey` in Multidimensional.

January contains A twice and B once. February contains A and C. April, in
Q2, contains D. A SQL `COUNT(DISTINCT CustomerKey)` rollup established the
expected results before querying either analytical engine.

| Coordinate | Expected | Tabular DAX subtotal | Tabular MDX drilldown | Multidimensional MDX drilldown |
| --- | ---: | ---: | ---: | ---: |
| January | 2 | 2 | 2 | 2 |
| February | 2 | 2 | 2 | 2 |
| Q1 | 3 | 3 | 3 | 3 |
| April | 1 | 1 | 1 | 1 |
| Q2 | 1 | 1 | 1 | 1 |
| All | 4 | 4 | 4 | 4 |

Both models were generated through `meta-convert` from the same C# workspace,
deployed, and fully processed on SSAS 16.0.42.209. This verifies non-null
integer customer keys in one purchase measure group. Blank-key behavior and
distinct counts alongside other measures in the same measure group were
outside the fixture.

### Customers and customer-months

The [Reach example](../Script/Examples/Reach.mas) uses one distinct count.
At the total, `customers` counts people across the period. On each row it
counts people in that month. `monthly` requires a month in scope.
Both `customerMonths` and `averageMonth` read the selected months on
every row, including the total.

| Selected months | Customers at total | Customer-months | Monthly mean |
|---|---:|---:|---:|
| January, February | 3 | 4 | 2 |
| January, April | 3 | 3 | 1.5 |
| January, February, April | 4 | 5 | 5/3 |
| April | 1 | 1 | 1 |

A bought twice in January and once in February. A contributes one person
and two customer-months to the first row. No one bought in both January
and April.

The MetaAnalytics CLI and both weaves generated the calculations. Query-local checks
on the existing SSAS fixtures matched all four readings at 12 coordinates
per engine. The cube queries used the deployed physical distinct count
and bound the generated peer set in the query. A separate sum fixture
confirmed zero for a key without facts and a missing sum when every
selected score is missing.

The two `meta-convert` routes can read the immediately preceding
MetaAnalytics contract. If the sole difference is the absence of
`KeyedMeasureSum`, conversion supplies an empty collection in memory.
The source workspace stays unchanged. To author sums in an older XML
workspace, first add the entity and its two required relationships.
For example, on a working copy called `Commerce` run

```powershell
meta model add-entity KeyedMeasureSum --workspace Commerce
meta model add-relationship KeyedMeasureSum KeyedMeasure --required true --workspace Commerce
meta model add-relationship KeyedMeasureSum Measure --required true --workspace Commerce
```

## Reusable populations

The [population example](../Script/Examples/Population.mas) gives the same
origin and destination pairs to several calculations.

```text
admit = if y > 0 then visits else missing
population eligible by origin, destination = admit

total = x[eligible]
overall = ratio[eligible]
accumulated = sum(known(ratio by eligible))
```

In the current selection, evaluate `admit` for each pair. A positive
count admits the pair. Zero and missing exclude it. A pair with three
visits enters the filter once. It contributes three copies of its own
ratio to `accumulated` if that ratio is known. In `overall`, the numerator
and denominator each aggregate over all admitted observations before
division. A population carries the rule, so it can also be used by a
measure added to the workspace later.

`PopulationRole` binds each role to a distinct direct relationship on
the occurrence measure's fact table. A population can have one or more
roles. Keys stay together as tuples. Counts, non-negative integer
constants, their sums and products, and choices among them can supply
occurrences. A comparison can inspect any available measure. The count
does not identify or order individual visits.

Both Weaves require the result, source and occurrence measure to share a
home table. The cube requires matching physical key names and standalone
dimensions. Its joint totals accept the same scalar inputs as calendar
totals. The product of visible role cardinalities bounds the number of
candidate tuples before filtering.

### Comparing a subject with its selection

```text
overall = ratio[eligible]
reference = ratio[selected(eligible)]
relative = overall / reference
selectedVisits = sum(known(ratio by selected(eligible)))
```

In a row showing one pair, `overall` uses that pair. `reference` asks the
same question across the pairs in the surrounding selection. A filter
on a different role, such as a date, still applies to both. The selection
belongs to the reading. The population declaration and the definition of
`ratio` stay the same.

`SelectedPopulationReading` references the result of a population total
or visit sum. Each result can have one such reference. Earlier workspaces
retain their local readings when converted. To author selected readings
from an earlier script, import into a fresh workspace with the current
contract.

**Evidence.** The two-role example was reopened from C# and converted to
both targets. A single-role control was reopened from XML. Its generated
expressions ran as query-scoped definitions on Tabular and Multidimensional
16.0.42.209. The rule admitted values above 50 with two visits each.

| Selection | Values on the day | Local totals | Selected total on each row | Selected visit sum |
|---|---|---|---:|---:|
| Both keys, 3 January | 30, 3000 | missing, 3000 | 3000 | 6000 |
| Both keys, 1 February | 100, 1000 | 100, 1000 | 1100 | 2200 |
| First key, 1 February | 100 | 100 | 100 | 200 |

The cube query used the generated set expression in a query-local named
set. Deployment of the dynamic cube set, correlated selections across
multiple roles and selection inside nested iterators remain unverified.
The MDX ledger credits the documented `*` spelling of Crossjoin and its
operator entry. The separately advertised function overload remains open.

## Order, position and navigation

An order names a way through a population. The measure that orders
the keys can differ from the measure read at a destination.

```text
order route = selected(pairs) by ratio desc
rank = place(route)
ordinal = position(route)
prior = x[route - 1]
following = x[route + 1]
leader = x[at(route, 1)]
change = x - prior
```

In [Order.mas](../Script/Examples/Order.mas), each admitted pair with a present
ratio occupies one slot, however many visits it has. The default direction
is ascending. `selected(pairs)` restores the surrounding selection on the
role keys before admission and scoring. Use `pairs` for the local context.

| Reading | Rule |
|---|---|
| `place(route)` | One plus the number of strictly better pairs. Ties share a rank and leave a gap. |
| `position(route)` | The one-based slot of the current pair, missing if tied. |
| `x[route - 1]` | Read `x` one slot earlier. Both the starting and destination slots must be unambiguous. |
| `x[at(route, 1)]` | Read `x` at the first slot. Only the destination needs to be unambiguous. |

Rank, position and relative steps require a complete current key in the
order. A step past either end returns missing. A missing value at the
destination stays missing. Navigation never skips ahead to find a value.
Each order uses one numeric measure on the population's fact table.

**Evidence.** A two-role control admitted six pairs twice each. Three
different values shared the highest score. Both engines returned the
following readings in descending order.

| Value | Score | Rank | Position | Previous value | Next value |
|---:|---:|---:|---:|---:|---:|
| 20, 30, 3000 | 15 | 1 | missing | missing | missing |
| 13 | 13 | 4 | 4 | missing | 11 |
| 11 | 11 | 5 | 5 | 13 | 10 |
| 10 | 10 | 6 | 6 | 11 | missing |

The first slot returned missing and the fourth returned 13 even on
excluded rows. Reversing the order gave the tied pairs rank 4. All 96
order readings per engine matched the expected numbers and missing
values across 12 coordinates. These were query-scoped definitions on
Tabular and Multidimensional 16.0.42.209 using an existing fact measure.
Deployment of the generated models and nested selections remain unverified.

## Calendar windows and observations

The [calendar script](../Script/Examples/Calendar.mas) names each measure
explicitly. A second author can use the same month-to-date window in the
saved workspace.

```text
module Retail
closing = last(sales[toDate(fiscal.Month)])
lastSale = last(known(sales[toDate(fiscal.Month)]))
```

`closing` reads the last calendar day even when its value is missing.
`lastSale` reads the last day with a value, including zero. The two
measures and `mtd` share one `CalendarWindow` and use three distinct
`CalendarResult` variants.

The calendar corpus separates date selection, observation selection and
scalar date operations. The shared measure construction needs two decisions.
First, choose a window of days from an ordered calendar. Then choose how to
evaluate the source measure in that window.
[DAX time intelligence](https://learn.microsoft.com/en-us/dax/time-intelligence-functions-dax) ·
[MDX function reference](https://learn.microsoft.com/en-us/sql/mdx/mdx-function-reference-mdx)

| Analyst intent | MetaAnalytics authoring | Tabular | Multidimensional |
|---|---|---|---|
| From the start of a period through the last visible day | `CalendarToDate` with the period level | Filter day rows to the anchor period and cutoff | `PeriodsToDate` at the declared level |
| Trailing N calendar days, including the anchor | `CalendarTrailingWindow` with `DayCount` | `TOPN` over dates at or before the anchor | `LastPeriods` |
| Whole current, earlier or later period | `CalendarPeriod` with a signed offset and a `WholeCalendarPeriod` selection | Find the period by ordered key and select all its days | Move the anchor's ancestor and select its day descendants |
| Same numbered day in a shifted period | `CalendarPeriod` with a `CorrespondingCalendarDay` selection | Count days through the anchor and select that position in the target period | Count days through the anchor and use `Subset` over target days |
| Total, opening/closing day, or first/last day with a value | `CalendarMeasure` references a `CalendarResult` specialized as `CalendarTotal`, `FirstCalendarDay`, `LastCalendarDay`, `FirstPresentCalendarObservation` or `LastPresentCalendarObservation` | Apply the selected dates to the named measure. A day pick with no eligible date returns blank. | `Sum` or `Aggregate` on physical inputs for totals. `Head` or `Tail` for individual observations, with `NonEmpty` for present-value modes. |

Several measures can reuse one window. Each `CalendarMeasure` supplies the
named source measure and the active fact relationship to the day key. Use a natural
hierarchy with a unique date-valued day key and distinct, chronologically
ordered period keys. A signed offset counts members at the chosen
level. A corresponding day outside the target period yields missing.
The generated calculations preserve other filters, such as region. Multidimensional queries
use the declared calendar hierarchy as the day or period coordinate. The
Weave orders its attributes by key, so member captions can be formatted
independently of chronology.

Both Weaves generated from the same MetaAnalytics C# workspace through
`meta-convert`. Both models processed on SSAS 16.0.42.209 and matched
14 measures at seven day or month and region coordinates. With February
3 and North, month-to-date was 100, quarter-to-date was 193, trailing
five days was 124, and the previous full month and corresponding day
were 93 and 30. The closing value was missing and the last present value
was zero. March 1 was day 60 of Q1, so the next quarter's corresponding
day was May 30 at 61. The engines returned missing for a target day
outside a shorter month, a missing target period and a region without facts.

### Reusing a calculation over a period

The [scope example](../Script/Examples/Scope.mas) defines the ratio once.

```text
ratio = x / y
overPeriod = ratio[toDate(period.Month)]
uniqueOverPeriod = identities[toDate(period.Month)]
```

The window applies to the whole definition. With daily inputs of 1/2
and 1/8, the period ratio is 2/10. Summing the daily ratios gives 5/8.
Both deployed models returned 0.2. When the same identity appeared on
both days the period count was one. Changing the second identity gave
two. A period without facts returned a missing ratio and zero identities.
When the requested period or corresponding day did not exist, the count
was missing. These readings used SSAS 16.0.42.209.

The cube Weave follows ratios, arithmetic, constants and conditions to
their physical inputs on one fact table. A distinct count requires a
non-nullable Int32 or Int64 key. It is aggregated over the entire day
set before the empty-count rule applies. A cube total whose dependencies
include another calendar reading or keyed iteration is rejected.

### Calendar boundaries

Integer day keys with a separate date column remain open. Shifting all
selected dates requires carrying the original set of days into the shift.
Fixed intervals need explicit endpoints. Scalar date construction, extraction
and arithmetic remain separate from date-window evaluation. These cases,
alternate date roles, and calendar subselects remain open. Native extension
and truncation policies can change which dates qualify. The shared
corresponding day uses its ordinal within the whole period to align days.
[DAX DATEADD](https://learn.microsoft.com/en-us/dax/dateadd-function-dax) ·
[MDX ParallelPeriod](https://learn.microsoft.com/en-us/sql/mdx/parallelperiod-mdx)

## Measure composition

The scalar corpus covers numeric expressions, missing and error behavior,
comparisons and branching, conversions, and text. The implemented shared
construction takes the results of named numeric measures and combines them
under the incoming filter context. Each operand can have an authored scope
of its own, such as a calendar window.

| Authored behavior | Tabular | Multidimensional |
|---|---|---|
| `MeasureArithmetic` adds, subtracts or multiplies two named measures | `+`, `-` or `*` | `+`, `-` or `*` |
| `PropagateMissingOperands` returns missing if either operand is missing | `ISBLANK` and `BLANK` guard | `IsEmpty` and `NULL` guard |
| `TreatMissingOperandsAsZero` substitutes zero for either missing operand, including when both are missing | `COALESCE(measure, 0)` | `CoalesceEmpty(measure, 0)` |
| `RatioMeasure` divides two named measures and returns missing for a missing operand or zero denominator | `DIVIDE` | `Divide` with an explicit empty-operand guard |

The Weaves require defined operands in the same analytics model. Operands
can come from different fact tables with their own bindings. Calculations
can reference other calculations. The Weaves reject direct
and indirect dependency cycles before producing a target workspace.
[DAX DIVIDE](https://learn.microsoft.com/en-us/dax/divide-function-dax) ·
[MDX empty values](https://learn.microsoft.com/en-us/sql/mdx/working-with-empty-values)

Both engines produced 65 expected results each from the same C# workspace.
The fixture compares calendar measures and sums from separate sales and
budget facts at five date and region coordinates. For February 3 and North,
the current month-to-date value was 100, the previous full month was 93,
and month-to-date budget was 80. The authored difference divided by the
previous month yielded `7 / 93`. The budget variance was 20, and budget
attainment was 125%. The tests distinguish a missing numerator, a real
zero numerator, a missing denominator, and a zero denominator without
discarding date or region filters.

The slice covers named numeric measures and explicit missing-value behavior.
Conditional measures and whole-number constants can also be operands.
Fractional constants, custom division fallbacks, conversions and text remain
open.

## Conditional measures

`MeasureComparison` compares two named numeric measures using a
`ComparisonOperator` specialized as equality, inequality or one of the four
ordering operators. A comparison can be reused
by several conditional measures. Each `ConditionalMeasure` supplies the
result measure for a true comparison and can supply results for false and
missing comparison inputs. Omitted false and missing branches return
missing. A selected result can itself be missing, in which case the measure
returns that value.

Both converters test the operands for missing values before comparing them.
Tabular uses `ISBLANK` and `IF`. Multidimensional uses `IsEmpty` and
`IIF`. `MeasureConstant` supplies signed 32-bit integers for thresholds,
flags or arithmetic operands. The Weaves validate the integer before
the syntax builders create a literal. Constants and conditional measures use an owning
table with a source-backed measure when targeting Multidimensional.
[DAX operators](https://learn.microsoft.com/en-us/dax/dax-operator-reference) ·
[MDX empty values](https://learn.microsoft.com/en-us/sql/mdx/working-with-empty-values)

The production Weaves generated both targets from the same authored
workspace. Both engines matched 50 expected results. The fixture exercises
all six operators, retains true ties, distinguishes a real zero from a
missing observation, and verifies each branch. One budget comparison
feeds an excess amount, a report measure that displays only overages, and
a choice between actual and planned values. The excess amount also feeds
a ratio.

The direct form uses one numeric comparison. A conditional measure can
also use a [compound condition](#compound-conditions). Nonnumeric
comparisons remain open.

## Compound conditions

A `MeasureCondition` combines one or more clauses using `AllClauses` or
`AnyClause` as its `ConditionCombination`.
A clause can reuse a named `MeasureComparison`, optionally negated, or
use `PresentValue` or `MissingValue` as its `PresenceExpectation`. A present
result can be zero. The conditional measure selects one direct comparison or one
compound condition and can reuse its existing true, false and missing
branches.

Comparison clauses with a missing operand are unknown. Negation preserves
unknown. Each generated formula checks whether a known clause settles the condition
before looking for unknown clauses. The remaining cases are determined
by the combination.

| Clause results | All | Any |
|---|---|---|
| True and unknown | Unknown | True |
| False and unknown | False | Unknown |
| Unknown and unknown | Unknown | Unknown |

The builders emit the checks in deterministic clause order. The Weaves track
every clause operand as a dependency of the conditional measure. Branches
and clauses participate in cycle validation. [DAX logical operators](https://learn.microsoft.com/en-us/dax/dax-operator-reference) ·
[MDX empty values](https://learn.microsoft.com/en-us/sql/mdx/working-with-empty-values)

Both engines matched 54 expected results from the same C# workspace. The
fixture covers decisive clauses with missing inputs, negation, zero as a
present value, reuse of one condition by two measures, and a ratio using
a compound conditional result. Direct single-comparison measures were
also exercised in the same workspace. The packaged converters accept
the published base-measure contract using the current contract during
conversion. The authored
workspace stays intact.

This slice combines comparisons and presence checks within one group.
Direct nesting of groups remains open.

## Modeled types and policies

MetaAnalytics expresses classification and policy through workspace entity
references. Concrete entities determine calculation behavior and binding
semantics, including hierarchy structure, relationship kind, cardinality and
cross-filter direction. For example, a relationship references a
`RelationshipKind` with exactly one variant such as `RegularRelationship`.
The Weaves require exactly one variant for every behavior record. Authors
can choose record IDs independently of the variant.

`DataProvider` and `DataCategory` carry names from external vocabularies.
The Weaves pass those names to the target models. The canonical workspace
defines the model, and `meta-analytics create` creates an empty workspace.
Authors supply the typed choices their analytical model uses. Several
records can reference the same choice within that workspace.
[Commerce demo](../../Demos/MetaAnalyticsCliIntegration/README.md)

## Relationship behavior

A relationship has an ID, typed endpoints and typed behavior references.
Omit the `ExplicitFilterPath` reference to use the
relationship for default filter propagation. A
`ReferentialIntegrityGuarantee` asserts that every source row has a matching
target key. These choices are independent. Tabular maps them to native
relationship settings. Multidimensional generates default cube usages and
binds each usage to the relationship's fact-side source column.

Use `meta-analytics add-relationship` with `--explicit-filter-path` and
`--referential-integrity-guarantee` to reference marker records authored
in the selected workspace.
The Tabular Weave uses the relationship ID as the native relationship name.
