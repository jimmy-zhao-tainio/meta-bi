# MetaAnalytics measure support ledger

This ledger records the functions and forms that the current MetaAnalytics
model and its sanctioned weaves can generate. The baseline is revision 5 of
the research corpus, built from Microsoft’s references and SSAS
16.0.42.209 function discovery. The product snapshot covers shared
arithmetic and conditional measures, keyed evaluation and
calendar windows.
The [v1 group ledger](Groups.md) tracks acceptance status, DAX and MDX
corpus coverage, and runtime evidence for each capability group.

| Ledger | Revision 5 records | Current product coverage |
|---|---:|---|
| [DAX](DAX.tsv) | 828 | 89 mapped, including numeric comparisons and compound condition operators. 739 remain unmapped. |
| [MDX and MDX/VBA](MDX.tsv) | 416 | 63 mapped, including numeric comparisons and compound condition operators. 353 remain unmapped. |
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
| `KeyedMeasure` | Evaluate the shared score over keys from `ALLSELECTED` | Shared score and a dynamic peer set evaluated in the selected subcube |
| `KeyedMeasureAverage` | `AVERAGEX` over present scores | `Avg` over the dynamic peer set |
| `KeyedMeasureRank` | Count strictly greater scores and add one | Numeric `Rank` over present scores in the dynamic peer set |
| `CalendarMeasure` | Capture the last visible day, build and apply a date window, then total or select an observation | Bind the last day of the current hierarchy member, construct a day set, then sum it or select an observation |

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
with equivalent behavior in Tabular and Multidimensional. Each Weave can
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
  evidence. For example, `SUMX` was exercised in a native Tabular probe and
  remains unmapped in the product. The keyed forms of `AVERAGEX` and MDX
  `Avg` have product runtime evidence. The DAX rank uses a count of greater
  scores, with the competition ranking behavior of `RANKX` in this scope.
- When a new form lands, retain its corpus ID and signature. Record the
  authored construct, admitted form, generated target and verification.
  Inspect the current weave with `meta-weave emit-transformation` and
  exercise it through the normal conversion path.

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

The Multidimensional route preserves source nulls and uses measure-group
fact existence before applying the zero rule. Its selection is bound in an
MDX subselect. A static named set admitted D into the first run. The
generated dynamic named set passed the selection and rank checks.
The cube route covers source sums and regular dimension-key bindings with
matching physical key column names. Fabric execution remains outside
this evidence.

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

## Calendar windows and observations

The calendar corpus separates date selection, observation selection and
scalar date operations. The shared measure construction needs two decisions.
First, choose a window of days from an ordered calendar. Then choose how to
evaluate the source measure in that window.
[DAX time intelligence](https://learn.microsoft.com/en-us/dax/time-intelligence-functions-dax) ·
[MDX function reference](https://learn.microsoft.com/en-us/sql/mdx/mdx-function-reference-mdx)

| Analyst intent | MetaAnalytics authoring | Tabular Weave | Multidimensional Weave |
|---|---|---|---|
| From the start of a period through the last visible day | `CalendarToDate` with the period level | Filter day rows to the anchor period and cutoff | `PeriodsToDate` at the declared level |
| Trailing N calendar days, including the anchor | `CalendarTrailingWindow` with `DayCount` | `TOPN` over dates at or before the anchor | `LastPeriods` |
| Whole current, earlier or later period | `CalendarPeriod` with a signed offset and a `WholeCalendarPeriod` selection | Find the period by ordered key and select all its days | Move the anchor's ancestor and select its day descendants |
| Same numbered day in a shifted period | `CalendarPeriod` with a `CorrespondingCalendarDay` selection | Count days through the anchor and select that position in the target period | Count days through the anchor and use `Subset` over target days |
| Total, opening/closing day, or first/last day with a value | `CalendarMeasure` references a `CalendarResult` specialized as `CalendarTotal`, `FirstCalendarDay`, `LastCalendarDay`, `FirstPresentCalendarObservation` or `LastPresentCalendarObservation` | Apply the selected dates to the source sum and filter missing observations for the present-value modes | `Sum`, `Head` or `Tail`, with `NonEmpty` for the present-value modes |

Several measures can reuse one window. Each `CalendarMeasure` supplies the
source sum and the active fact relationship to the day key. Use a natural
hierarchy with a unique date-valued day key and distinct, chronologically
ordered period keys. A signed offset counts members at the chosen
level. A corresponding day outside the target period yields missing.
The Weaves preserve other filters, such as region. Multidimensional queries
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

This slice covers anchor-based calculations over source sums. Integer
day keys with a separate date column remain open. Shifting all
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

| Authored behavior | Tabular Weave | Multidimensional Weave |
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

Both Weaves test the operands for missing values before comparing them.
Tabular uses `ISBLANK` and `IF`. Multidimensional uses `IsEmpty` and
`IIF`. `MeasureConstant` supplies signed 32-bit integers for thresholds,
flags or arithmetic operands. The Weaves validate the integer before
generating a literal. Constants and conditional measures use an owning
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
unknown. Each Weave checks whether a known clause settles the condition
before looking for unknown clauses. The remaining cases are determined
by the combination.

| Clause results | All | Any |
|---|---|---|
| True and unknown | Unknown | True |
| False and unknown | False | Unknown |
| Unknown and unknown | Unknown | Unknown |

The Weaves generate the checks in deterministic clause order and track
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
