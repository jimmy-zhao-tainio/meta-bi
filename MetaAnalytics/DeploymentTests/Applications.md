# Which end of the flight?

The [SQL fixture](ApplicationData.cs) assigns airport keys 1 to A and 2 to B.

| id | Origin | Destination | PassengerCount |
|---:|---|---|---:|
| 1 | A | B | 10 |
| 2 | B | A | 10 |

All four applications use the same [Travel model](Travel.mas).
Tabular requires distinct names for the column and the measure on Flight.

```mas
model Travel

stored {
    domain Airport(key AirportID: Int32)
    source Flight(key id: Int32, Origin: Int32, Destination: Int32, PassengerCount: Int64)
    passengers = sum(Flight.PassengerCount)
}

role airport: Airport
input passengers: Number
show passengers by airport

apply airport unresolved
```

The last line leaves the choice of airport open. The [test](Program.Applications.cs)
imports that model afresh for each reading and either resolves the choice
or leaves it open. To distinguish the two routes, change the passenger count
on flight 1 to 13.

| Final line | Initially (A, B) | After refresh (A, B) |
|---|---:|---:|
| `apply airport via Flight.Origin` | 10, 10 | 13, 10 |
| `apply airport via Flight.Destination` | 10, 10 | 10, 13 |
| `apply airport independent` | 20, 20 | 23, 23 |
| `apply airport unresolved` | Projection must fail | No deployment |

In this model, `Airport` has no stored relationship to `Flight`.
The `apply` clause records how the report will use it.
`independent` lets the report vary the airport without restricting flights.
`unresolved` records a decision that remains open. Importing
`model Travel` followed by `apply airport via Flight.Origin` resolves that
decision in the saved workspace. A caller cannot override a resolved role.

The Multidimensional engine requires a dimension for each measure group.
When Flight has no related dimension, the converter uses the declared
flight key as a hidden fact hierarchy. Airport still has no relationship
to Flight.

## What if a reference stops matching?

The second fixture adds airport 0 (Unknown) and uses these four flights.

| id | Origin | Destination | PassengerCount |
|---:|---|---|---:|
| 1 | A | B | 10 |
| 2 | B | A | 10 |
| 3 | Unknown | B | 5 |
| 4 | A | B | 3 |

Both reports start at 5, 13 and 10 for Unknown, A and B. Change flight 1's
origin to 42, which is absent from the catalogue.

| Application | On refresh | Unknown | A | B |
|---|---|---:|---:|---:|
| `apply airport via Flight.Origin` | Refresh fails, previous snapshot retained | 5 | 13 | 10 |
| `apply airport via Flight.Origin unknown 0` | Refresh succeeds | 15 | 3 | 10 |

The fallback must name an existing member. It belongs to this route alone.
For several sources, use a comma between paths, as in
`apply airport via Flight.Origin unknown 0, Transfer.Hub`.
Each source can supply one path to the role.

`AnalysisConversion.ProjectSqlServer` compiles the relationships and
partition queries together. Use its `Projection` for the two Weaves and
`Partition(schema, table, columns)` for the physical imports. A separate
key carries the fallback so the original observation remains accessible.
The SQL guard aborts processing on a failed lookup. Multidimensional wraps
the partition in a SELECT, so the guard uses a checked conversion inside
that statement. The ordinary `Project` API expects source-enforced keys
and refuses a fallback that requires a computed source column.

## What if the airports arrive after the flights?

The [arrival test](Program.Arrivals.cs) holds the two observations fixed.

| id | Origin | Destination | PassengerCount |
|---:|---:|---:|---:|
| 1 | 41 | 0 | 10 |
| 2 | 42 | 0 | 7 |

Airport 0 (Unknown) is always in the catalogue. Add 41, add 42, then
remove 41. Refresh both applications after each change.

| Catalogue | Unknown | 41 | 42 | Total | Strict refresh |
|---|---:|---:|---:|---:|---|
| 0 | 17 | absent | absent | 17 | Rejected |
| 0, 41 | 7 | 10 | absent | 17 | Rejected |
| 0, 41, 42 | empty | 10 | 7 | 17 | Succeeds |
| 0, 42 | 10 | absent | 7 | 17 | Rejected |

The three member columns show the fallback report. An absent member has
no row. An empty reading has a row and no value. The test queries the
ungrouped measure separately on each engine and checks the original SQL
rows at every step. Strict processing first succeeds when both references
resolve. Removing 41 leaves that last successful snapshot available.

## Two references to one catalogue

The [cinema dataset](../Internal/Tables.md) supplies a movie catalogue
and four screenings. [Festival](Festival.mas) uses both references in the
same report. The movie playing as the feature selects the row and the
advertised movie selects the column. The share denominator clears only
the trailer filter.

The [SQL fixture](FestivalData.cs) supplies one physical Movie table. Its
computed `MovieID_Name` exposes Title under the caption column name used
by the Multidimensional adapter. All four calculations and groupings come
from the saved model. Both deployments must read the same physical
catalogue through independent coordinates.

Change screening 1 to a screening of feature 3 with trailer 1 and zero
sales. Add a second screening of feature 2 with trailer 3 and five sales.

| Report | Before refresh | After refresh |
|---|---|---|
| Feature 1, 2, 3 | 98, 34, empty | 18, 39, 0 |
| Trailer 1, 2, 3 | 30, 80, 22 | 30, empty, 27 |
| Feature 2, trailer 3 | 4 | 9 |
| Share for feature 2, trailer 3 | 4/34 | 9/39 |

Both matrices retain all nine pairs. The check compares all keys, values
and missing cells before the SQL change, after it and after processing.
The deployment identities and analytical definitions must stay unchanged.

## Reproduce

Use the [local test servers](README.md#reproduce) and a fresh run directory.

```powershell
$project = "MetaAnalytics/DeploymentTests"
$run = "artifacts/airport-review"
dotnet run --project $project -- prepare-applications $run
dotnet run --no-build --project $project -- run-applications $run
dotnet run --no-build --project $project -- check-applications $run

$run = "artifacts/policy-review"
dotnet run --no-build --project $project -- prepare-policies $run
dotnet run --no-build --project $project -- run-policies $run
dotnet run --no-build --project $project -- check-policies $run

$run = "artifacts/arrival-review"
dotnet run --no-build --project $project -- prepare-policies $run
dotnet run --no-build --project $project -- run-arrivals $run
dotnet run --no-build --project $project -- check-arrivals $run

dotnet run --project MetaAnalytics/NativeTests -- --application

$run = "artifacts/festival-review"
dotnet run --project $project -- prepare-festival $run
dotnet run --no-build --project $project -- run-festival $run
dotnet run --no-build --project $project -- check-festival $run
dotnet run --project MetaAnalytics/NativeTests -- --tables
```

`prepare-applications` saves and reloads each workspace, exports
`RoundTrip.mas`, reimports it into a fresh workspace and compares the
reloaded graphs. Projection receives only the second graph. Each resolved
application produces Tabular and Multidimensional models and report queries.

`run-applications` deploys each pair once against a single SQL database.
It checks the two airport keys and both readings before changing flight 1,
after changing it but before refresh, and after refresh. The middle check
must still return the original readings. Both foreign keys are enforced by
SQL. This experiment covers valid references.

`check-applications` repeats the final queries against the retained databases.
The run directory contains the database name, SQL and per-cell TSV results.

The policy commands use a separate SQL database that permits the bad
reference. Each target reads its previously saved partition at refresh.
The finite native check supplies only the observations and report context.
It also tests null keys and access to the original source values.
