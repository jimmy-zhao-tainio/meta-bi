# Analytics to Tabular Weave

This is the sanctioned forward `MetaWeave` correspondence from
`MetaAnalytics` to `MetaTabular`. Its requirements define the admitted
source domain, and its 24 transformations carry that domain into the
corresponding tabular populations. The modeled queries in this workspace are
the authored conversion truth; emitted SQL provides their editable inspection
surface.

The source and target contracts are:

- [`MetaAnalytics`](../../../MetaAnalytics/Workspaces/MetaAnalytics)
- [`MetaTabular`](../../../MetaTabular/Workspaces/MetaTabular)

A source-backed base measure relates to an `AggregateFunction` with one
concrete function entity: `SumAggregateFunction`,
`AverageAggregateFunction`, `CountAggregateFunction`,
`DistinctCountAggregateFunction`, `MinimumAggregateFunction`, or
`MaximumAggregateFunction`. These are the aggregate forms projected by the
sanctioned weave through
[`AnalyticsToTabularConverter`](../../AnalyticsToTabular/AnalyticsToTabularConverter.cs).

The `TabularMeasure` transformation projects source-backed measures,
ratios and keyed calculations into DAX. A `RatioMeasure` relates a measure
to a numerator and denominator in the same analytics model. The operands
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
`AllClauses` or `AnyClause`. The Weave tests for a decisive known result before
selecting the missing branch.
[Compound condition evidence](../../../MetaAnalytics/MeasureSupport/README.md#compound-conditions)

`PopulationDaxBinding` builds the product of the role keys in the current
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

`PopulationOrderDaxExpression` captures the current tuple before restoring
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

For example, an analytics workspace with the Commerce sample's measures can
add a unit-price measure using the normal Meta CLI:

```powershell
"Id`tName`tTableId`nmeasure:unit-price`tUnit Price`ttable:sales" |
    meta bulk-insert Measure --from tsv --stdin --workspace <analytics-workspace>
"Id`tMeasureId`tNumeratorMeasureId`tDenominatorMeasureId`nratio:unit-price`tmeasure:unit-price`tmeasure:sales-amount`tmeasure:quantity" |
    meta bulk-insert RatioMeasure --from tsv --stdin --workspace <analytics-workspace>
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

Execute the weave into a new target workspace:

```text
meta-weave show
meta-weave execute \
  --workspace . \
  --source-workspace ../../../Demos/MetaAnalyticsCliIntegration/Commerce \
  --target-workspace ../../../MetaTabular/Workspaces/MetaTabular \
  --xml <new-target-workspace>
```

`forward` is the default direction. Use `--direction <name>` for another
direction. `--target-workspace` supplies the target model contract; its
instances are not copied. The required `--xml <path>`, `--csharp <path>`, or
`--sql <path>` option selects where the new result is created. A rejected
source creates no output workspace.

Inspect a requirement and its violation query as readable WeaveScript:

```text
meta-weave emit-requirement \
  --workspace . \
  --direction forward \
  --name MeasureAggregateFunction
```

Inspect any transformation as readable WeaveScript:

```text
meta-weave emit-transformation \
  --workspace . \
  --direction forward \
  --name TabularMeasure
```

Replace a transformation by sending its complete script through standard
input. For example, in PowerShell:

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
  --direction forward `
  --name TabularModel
```

Both inspection and replacement require an explicit direction. The emitted
text is an editable projection of the semantic model; the workspace stores
the replacement query graph, not a `.sql` file.

The product converter executes this packaged weave. Its sample and complete
population witnesses remain structurally identical to the frozen C# reference
converter retained by the test suite.
