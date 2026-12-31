# By

**By** · [Tutorial](Tutorial.md) · [Examples](Examples.md) · [Reference](Language.md) · [DAX and MDX](Translation.md)

A cinema wants to compare seat occupancy **by movie** and **by night**.
In By, you define occupancy once and choose the grouping in each report.

## The data

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

## The model

The **model** connects the names we’ll use in reports to the source
data. Here we need two totals, `sold` and `seats`, and two ways to
group screenings, `movie` and `night`.

```mas
module Festival

domain Movie(key MovieID: Int32)
domain Night(key NightID: Int32)
role movie: Movie
role night: Night

source Screening(
    key id: Int32,
    MovieID: Movie, Movie: String,
    NightID: Night, Night: String,
    Tickets: Int64, Capacity: Int64
) by movie = MovieID, night = NightID

sold = sum(Screening.Tickets)
seats = sum(Screening.Capacity)
```

`module Festival` names the model. Three declarations explain how a
report can group screenings by night.

| Declaration | Meaning |
|---|---|
| `domain Night(key NightID: Int32)` | `Night` is the collection of nights, each identified by an integer key. |
| `role night: Night` | `night` is the name we use in reports for the night of a screening. Its values come from `Night`. |
| `night = NightID` | The `Screening` source supplies the key for that role in its `NightID` column. |

The same pattern connects the `movie` role to `MovieID`.
In `MovieID: Movie`, the name after the colon refers to the domain.
In `Movie: String`, the name before the colon is the column containing
the title. Two movies with the same title still get separate results
if their IDs differ.

The last two lines define **measures**, calculations that By evaluates
for each group in a report. `sold` sums `Tickets` and `seats` sums
`Capacity`. Neither definition specifies a grouping.

## The analysis

The **analysis** declares the measures and roles it uses from the model.
It defines occupancy as `fill = sold / seats`. Each `show` specifies
how to group the screenings when evaluating `fill`.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats

show fill by movie
show fill by night
show fill by movie across night
```

`show fill by movie` gives one result per movie over both nights.
Here and below, we’ve labelled the keys and formatted `fill` as a percentage.

| Movie | fill |
|---|---:|
| The Last Train to Kiruna | 81.7% |
| A Wedding in June | 28.3% |

`show fill by night` gives one result per night across both movies.

| Night | fill |
|---|---:|
| Monday | 70% |
| Tuesday | 40% |

`show fill by movie across night` puts movies on rows and nights on
columns. Each cell gives occupancy for one movie on one night.

| Movie | Monday | Tuesday |
|---|---:|---:|
| The Last Train to Kiruna | 80% | 90% |
| A Wedding in June | 20% | 30% |

## Learn By

| Lesson | What you'll learn |
|---|---|
| 1 · [Your first report](Tutorial.md) | Define a measure and reuse it with a different grouping. |
| 2 · [What belongs in the total?](Totals.md) | Lay out a table and decide what gets equal weight. |
| 3 · [What changed?](Comparison.md) | Change one part of a calculation and keep the rest fixed. |

You can follow the whole tutorial on paper. To work with the files,
see [Open the examples locally](Local.md).

## Use By

- [Worked examples](Examples.md) cover shares, comparisons, rankings and reusable functions. Each starts with a question you can try yourself.
- [Language reference](Language.md) explains the concepts. Look up a [function](Operations.md) or check the [syntax](Grammar.md).
- [By, DAX and MDX](Translation.md) follows the festival calculations into the two target languages.

---

For maintainers · [Development cases and engine results](Verification/README.md) · [Coverage ledger](Ledger.md)
