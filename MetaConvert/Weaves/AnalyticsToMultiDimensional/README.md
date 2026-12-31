# Analytics to MultiDimensional Weave

This is the sanctioned forward `MetaWeave` correspondence from
`MetaAnalytics` to `MetaMultiDimensional`. Its requirements define the
admitted source domain, and its transformations populate the shared
multidimensional database, cube, dimensions, measure groups, measures,
relationships, perspectives, roles, cultures and translations.

Tables containing measures become measure groups. Other tables become
dimensions. Relationships from a measure-group table to a dimension table
become dimension usages. The Weave emits six physical aggregate settings
for source-backed measures. With AMO 19.84.1 the deployment mapper accepts
`Sum`, `Count`, `DistinctCount`, `Min` and `Max`. It [rejects `Average`](../../../MetaAnalytics/MeasureSupport/README.md#generated-forms).
`AverageOfChildren` averages values along the Time dimension. Substituting
it would change the meaning of a mean over source rows. Calculated MDX
expressions using `Avg` are separate from these physical settings.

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

For `KeyedMeasure`, this weave binds a source sum or a distinct count of
a non-nullable Int32 or Int64 column to a standalone dimension key.
The physical key names must match on the fact and dimension sides of
the regular relationship. The source sum preserves nulls during processing.
The generated score uses measure-group fact existence to distinguish no
facts from a missing total. Its consumers use MDX `Sum`, `Avg` and numeric `Rank`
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
For a total, `CalendarScalarScope` follows the named calculation's
dependencies. `MdxScalarOperand` binds each input in its own scope.
Physical sums use `Sum`. Counts, distinct counts and extrema use
`Aggregate` on the physical measure. The scalar calculation then
runs once. Hidden members hold intermediate calculations. Constants
retain their original values. A day pick evaluates the original
measure at one day. An empty date set returns an empty cell.

The cube rejects nested calendar totals, keyed dependencies and
physical inputs from another fact table within a total. A distinct
count requires a non-nullable Int32 or Int64 key. For hidden physical
measures the cube replaces parentheses in the name with underscores
and checks for collisions. The source measure identity is preserved.
[Calendar contract and evidence](../../../MetaAnalytics/MeasureSupport/README.md#calendar-windows-and-observations)

`PopulationMdxKeys` constructs a set of joint dimension keys. As for keyed
measures, each role requires a standalone dimension whose key source name
matches the corresponding fact column.

`PopulationMdxBinding` uses the current cell's keys for local readings.
For `SelectedPopulationReading` it references one dynamic named set per
population. Supply the selection in the subselect and display subjects
on the outer axis. Only the candidate keys are shared. The occurrence
measure filters those tuples in the cell so unrelated dimensions can
still change eligibility.

`MdxTotalScope` feeds both calendar windows and admitted tuples through
the same scalar dependencies. For `PopulationTotal` a ratio divides two
aggregates over the set. The empty calendar guard belongs only to date
windows. For `PopulationSum` the cube evaluates the measure at each tuple
and multiplies by its occurrence count before summing.
[Population contract](../../../MetaAnalytics/MeasureSupport/README.md#reusable-populations)

`PopulationOrderMdxBinding` filters the local or selected key set to
admitted tuples with scores. [Order](https://learn.microsoft.com/en-us/sql/mdx/order-mdx?view=sql-server-ver17)
uses `BASC` or `BDESC` across the whole tuple set. The current tuple and
the set use the same role sequence.

`PopulationOrderMdxExpression` checks uniqueness with numeric
[Rank](https://learn.microsoft.com/en-us/sql/mdx/rank-mdx?view=sql-server-ver17).
Among `N` tuples, a group of `t` equal scores has `N - t` strictly better
or worse tuples. Its forward and reverse ranks therefore sum to
`N + 2 - t`. Only a unique score gives `N + 1`. The same check applies
to the tuple at the destination, independently of how the engine orders
ties. A strict branch guards the zero-based index before `Item` and
`Subset` read the destination.
[Order contract](../../../MetaAnalytics/MeasureSupport/README.md#order-position-and-navigation)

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
