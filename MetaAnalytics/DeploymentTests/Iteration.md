# Iteration and independent coordinates

The [two-day report](Iteration.mas) runs through both the finite query binder
and the deployed model converters. Both use the following observations.

| id | recorded | amount |
|---:|---:|---:|
| 1 | 1 | 2 |
| 2 | 2 | 7 |

Day 1 is Monday. Day 2 is Tuesday. The [model](Program.Iteration.cs)
connects `day` to `recorded` and defines `units` as the sum of `amount`.
The request supplies `baseline` as an independent choice from the same
catalogue. The [SQL fixture](IterationData.cs) supplies its keys through a
view of the day table.

## What moves a reading?

With both days selected, each row of the report supplies one reporting day.

| Expression | Monday | Tuesday |
|---|---:|---:|
| `sum(units for d in selected day)` | 4 | 14 |
| `sum(units[day: d] for d in selected day)` | 9 | 9 |
| `sum(units by selected day)` | 9 | 9 |

`for` gives the visited member a name. The first expression reads the
reporting day's units twice. The second explicitly moves the reading to
each visited day. The third asks `by` to do that directly.

For `x` defined by the first expression, `x[day: baseline]` reads 4 in
both Monday baseline cells and 14 in both Tuesday baseline cells.
This catches an implementation that saves the reading before applying the
outer substitution.

## What can a selection admit?

Select Tuesday for `day` and Monday for `baseline`. Let
`c = (selected day) union (selected baseline)`.

| Expression | Result |
|---|---:|
| `count(c)` | 2 |
| `sum(units by day in c)` | 7 |
| `sum(units by baseline in c)` | 7 |
| `sum(units[day: d] for d in c)` | 9 |

`day in c` keeps Tuesday. `baseline in c` keeps Monday, and changing
the independent baseline leaves Tuesday's reading alone. Explicit
substitution visits both days. The report repeats these checks with
reversed operands and passes the collection through reusable definitions.

## Reproduce

Use the [local test servers](README.md#reproduce). The finite check reads
the [existing engine fixtures](../NativeTests/README.md). The deployment
check creates and retains fresh local databases. Use a new directory.

```powershell
dotnet run --project MetaAnalytics/NativeTests -- --iteration
$project = "MetaAnalytics/DeploymentTests"
$run = "artifacts/iteration-review"
dotnet run --project $project -- prepare-iteration $run
dotnet run --no-build --project $project -- run-iteration $run
dotnet run --no-build --project $project -- check-iteration $run
```

The deployment check changes the two amounts to 8 and 3. Before refresh,
both engines must still return the original readings. After refresh, the
restricted results must be 3 and 3, the complete union 11, and the two
matrix rows 16 and 6. The test compares every cell in all three phases.

The SQL foreign key enforces membership on this fixture. The finite
check also supplies unmatched references. Its explicit
`Link(..., unknownMember: 0)` routes them to an existing day 0 and
leaves the raw values accessible. Without that option the finite
binder rejects an unmatched reference before evaluating selections.
This fixture supplies the independent role and fallback through host code.
The [airport test](Applications.md) stores the choice in the script and
reopens it before projection.
