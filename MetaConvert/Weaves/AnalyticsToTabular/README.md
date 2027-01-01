# Analytics to Tabular Weave

Use `meta-convert` to produce the complete Tabular model. From the repository
root, choose a new output directory and run the Commerce example.

```powershell
meta-convert analytics-to-tabular --workspace Demos/MetaAnalyticsCliIntegration/Commerce --output-xml CommerceTabular
```

For C# or SQL workspace output, use `--output-csharp` or `--output-sql`
in place of `--output-xml`.

The [converter](../../AnalyticsToTabular/AnalyticsToTabularConverter.cs)
runs the `bind` direction of this Weave. It checks the
[`MetaAnalytics`](../../../MetaAnalytics/Workspaces/MetaAnalytics) definitions
and binds tables, columns, relationships, measures and other metadata in
[`MetaTabular`](../../../MetaTabular/Workspaces/MetaTabular). Direct
`meta-weave execute --direction bind` yields only this intermediate result.
The converter matches each bound measure to its definition by ID.
[`MeasureDax`](../../AnalyticsToTabular/Measures/MeasureDax.cs) builds a
[DAX syntax model](../../../MetaAnalytics/Workspaces/MetaAnalyticsDax)
and `DaxSyntax.Write` supplies the measure's `Expression`.

## Measure behavior

A source-backed measure uses one concrete `AggregateFunction` variant.
Choose `SumAggregateFunction`,
`AverageAggregateFunction`, `CountAggregateFunction`,
`DistinctCountAggregateFunction`, `MinimumAggregateFunction`, or
`MaximumAggregateFunction`.

A `RatioMeasure` relates a measure to a numerator and denominator in
the same analytics model. The operands
can be source-backed or calculated. The ratio returns missing when an
operand is missing or the denominator is zero. A `MeasureArithmetic` uses
two named measures and explicitly propagates missing values or substitutes
zero before addition, subtraction or multiplication. The Weave rejects
dependency cycles through calculated measure references.
[Measure composition evidence](../../../MetaAnalytics/MeasureSupport/README.md#measure-composition)

`ConditionalMeasure` uses a reusable numeric `MeasureComparison` and
selects a named result for each outcome. Absent false and missing branches
return blank. `MeasureConstant` supplies signed integer thresholds and
results. [Conditional measure evidence](../../../MetaAnalytics/MeasureSupport/README.md#conditional-measures)

A `MeasureCondition` combines comparison and presence clauses with
`AllClauses` or `AnyClause`. The generated DAX tests for a decisive known result before
selecting the missing branch.
[Compound condition evidence](../../../MetaAnalytics/MeasureSupport/README.md#compound-conditions)

The [population expression](../../AnalyticsToTabular/Measures/MeasureDax.Populations.cs)
builds the product of the role keys in the current
context. A single role needs only `VALUES`. `PopulationTotal` passes the
filtered tuples together to `CALCULATE` with `KEEPFILTERS`. Splitting the
filter by role would admit combinations the author excluded.
`PopulationSum` uses `SUMX` to weight each present answer by its occurrence
count.

For `SelectedPopulationReading`, an outer `CALCULATE` applies
`ALLSELECTED` to each role key. The candidate tuples and the admission
rule must both see that context. Restoring the keys after filtering
would lose peers excluded by the current row. Other columns retain
their filters. [Population contract](../../../MetaAnalytics/MeasureSupport/README.md#reusable-populations)

For ordered populations, the expression captures the current tuple before restoring
the selected role keys in `CALCULATETABLE`. A subject needs every role
key in scope and a single tuple in the scored population. The `IN`
comparison uses all keys together. Rank counts strictly better scores
plus one. Position also requires exactly one tuple with the current score.

For slot `j`, `TOPN(j, ...)` includes all ties at the boundary. A second
`TOPN(1, ...)` in reverse order isolates that entire group. Only a
singleton yields the requested measure. The bounds check precedes the
lookup so a step beyond the end cannot return the last tuple.
[Order contract](../../../MetaAnalytics/MeasureSupport/README.md#order-position-and-navigation)

Source classification and policy fields are entity references. The
`AnalyticsTypeVariant` requirement checks that each behavior choice has
exactly one concrete variant. The Weave derives calculation, binding and
permission behavior from those variants. External provider and category
names are projected as declared.
[Modeled types](../../../MetaAnalytics/MeasureSupport/README.md#modeled-types-and-policies)

To add a unit-price measure, set `$analytics` to the path of a working
copy of the Commerce workspace. Convert the updated copy into a new workspace.

```powershell
"Id`tName`tTableId`nmeasure:unit-price`tUnit Price`ttable:sales" |
    meta bulk-insert Measure --from tsv --stdin --workspace $analytics
"Id`tMeasureId`tNumeratorMeasureId`tDenominatorMeasureId`nratio:unit-price`tmeasure:unit-price`tmeasure:sales-amount`tmeasure:quantity" |
    meta bulk-insert RatioMeasure --from tsv --stdin --workspace $analytics
meta-convert analytics-to-tabular --workspace $analytics --output-xml CommerceWithPrice
```

The conversion produces `DIVIDE([Sales Amount], [Quantity])`.

`KeyedMeasure` binds a source measure and its active regular many-to-one
relationship to a declared dimension key. It contributes one score per
selected key. Keys with no facts score zero. Keys with facts retain the
source measure's result, including a missing result.
`KeyedMeasureSum`, `KeyedMeasureAverage` and `KeyedMeasureRank` reference that same definition.
Score and rank require the declared key in scope (`ISINSCOPE`) and a single
nonblank subject. A card or total filtered to one key still shows the
selected average while leaving the score and rank blank.
The generated peer expression uses `ALLSELECTED` on the declared key column
before evaluating each score. Sum and average exclude missing scores and
return blank when no scores are present. Rank
uses the subject's score from the same scored population and counts the
present scores strictly above it. Ties share a rank and leave gaps.

An explicit filter path generates an inactive Tabular relationship. The
referential-integrity guarantee controls the native integrity setting. The
relationship ID supplies the native name.

A `CalendarMeasure` finds the last visible day in the declared calendar,
then replaces filters on that calendar with the days from the authored
window. It preserves unrelated filters while evaluating the named
measure, including its calculated dependencies. An empty date set
returns blank even when the measure would otherwise replace missing
input with zero.
[Calendar contract and evidence](../../../MetaAnalytics/MeasureSupport/README.md#calendar-windows-and-observations)

Target-specific calculated columns, row filters, KPIs, calculation groups and items,
partitions, their perspective memberships, and KPI translations are authored
in the resulting `MetaTabular` workspace.

## Inspect the binding

From this directory, inspect the aggregate requirement and the measure
binding as WeaveScript.

```powershell
meta-weave show --workspace .
meta-weave emit-requirement --workspace . --direction bind --name MeasureAggregateFunction
meta-weave emit-transformation --workspace . --direction bind --name TabularMeasure
```

To replace a transformation in a working copy, send its complete query
through standard input.

```powershell
@'
SELECT
    m.Id AS Id,
    m.Name AS Name,
    '1500' AS CompatibilityLevel,
    m.DefaultCulture AS DefaultCulture,
    m.Description AS Description
FROM AnalyticsModel AS m;
'@ | meta-weave update-transformation `
  --workspace . `
  --direction bind `
  --name TabularModel
```

The workspace stores the replacement query as a graph. Rebuild
`meta-convert` to pick up changes to the packaged Weave.
