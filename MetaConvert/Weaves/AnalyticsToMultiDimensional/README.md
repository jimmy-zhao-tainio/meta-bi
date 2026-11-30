# Analytics to MultiDimensional Weave

This is the sanctioned forward `MetaWeave` correspondence from
`MetaAnalytics` to `MetaMultiDimensional`. Its requirements define the
admitted source domain, and its transformations populate the shared
multidimensional database, cube, dimensions, measure groups, measures,
relationships, perspectives, roles, cultures and translations.

Tables containing measures become measure groups. Other tables become
dimensions. Relationships from a measure-group table to a dimension table
become dimension usages. The six concrete neutral aggregate-function entities
map to `Sum`, `Average`, `Count`, `DistinctCount`, `Min` and `Max`.

Analytics role permission `Read` maps to the native multidimensional read access
`Allowed`. Other permission values remain explicit and are checked by deployment.

The source and target contracts are:

- [`MetaAnalytics`](../../../MetaAnalytics/Workspaces/MetaAnalytics)
- [`MetaMultiDimensional`](../../../MetaMultiDimensional/Workspaces/MetaMultiDimensional)

Tabular-style table and attribute permissions are outside the shared mapping.
The `UnsupportedSecurity` requirement rejects them before target construction;
dimension and cell permissions can then be authored in the resulting
`MetaMultiDimensional` workspace. `MeasureAggregateFunction` requires every
source-backed measure to reference a source attribute and exactly one concrete
aggregate-function entity. `RatioMeasure` and `MeasureArithmetic` evaluate
the named operands in the current cube context and preserve the authored
missing-value semantics. The Weave rejects dependency cycles before
generating the cube.
[Measure composition evidence](../../../MetaAnalytics/MeasureSupport/README.md#measure-composition)

`ConditionalMeasure` guards empty comparison operands before evaluating
the numeric predicate. Absent false and missing branches return empty.
It and `MeasureConstant` belong to a table with a source-backed measure.
[Conditional measure evidence](../../../MetaAnalytics/MeasureSupport/README.md#conditional-measures)

A `MeasureCondition` combines comparison and presence clauses with
`AllClauses` or `AnyClause`. The Weave generates explicit checks for known and
unknown clauses in the current cube context.
[Compound condition evidence](../../../MetaAnalytics/MeasureSupport/README.md#compound-conditions)

Source classification and policy fields are entity references. The
`AnalyticsTypeVariant` requirement checks that each behavior choice has
exactly one concrete variant. The Weave derives calculation, binding and
permission behavior from those variants. External provider and category
names are projected as declared.
[Modeled types](../../../MetaAnalytics/MeasureSupport/README.md#modeled-types-and-policies)

For `KeyedMeasure`, this weave binds a source sum to a standalone dimension
key. The physical key names must match on the fact and dimension sides of
the regular relationship. The source sum preserves nulls during processing.
The generated score uses measure-group fact existence to distinguish no
facts from a missing total. Its consumers use MDX `Avg` and numeric `Rank`
over a shared dynamic peer set. Bind the selected keys with an MDX subselect
and place the displayed subjects on the outer axis. The peer set then
retains the selected keys when the outer axis displays only one subject.
Perspective memberships and measure translations for these calculations
require their own mapping.

Default filter paths produce cube dimension usages, each bound to its
fact-side source column through `DimensionUsage.FactKeySourceName`.
Explicit filter paths have no default cube usage.

For `CalendarMeasure`, evaluate at a day or period coordinate in the
declared calendar hierarchy. The Weave orders its attributes by key and
binds the relationship's fact-side day column. Totals and boundary
observations use the same authored date windows as Tabular.
[Calendar contract and evidence](../../../MetaAnalytics/MeasureSupport/README.md#calendar-windows-and-observations)

Execute the weave into a new target workspace:

```text
meta-weave execute \
  --workspace . \
  --source-workspace ../../../MetaAnalytics/Workspaces/<analytics-workspace> \
  --target-workspace ../../../MetaMultiDimensional/Workspaces/MetaMultiDimensional \
  --xml <new-target-workspace>
```

`forward` is the default direction. The output surface may instead be selected
with `--csharp` or `--sql`.

Inspect a modeled population or requirement as WeaveScript:

```text
meta-weave emit-transformation \
  --workspace . \
  --direction forward \
  --name DimensionUsage

meta-weave emit-requirement \
  --workspace . \
  --direction forward \
  --name UnsupportedSecurity
```

The product converter executes this packaged weave. A complete population
witness is compared with the C# reference retained by the test suite, including
the native role-permission mapping.
