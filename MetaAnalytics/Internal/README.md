# By

By is a language for writing analytical reports. You define a calculation
once and choose how to group the results each time you use it.
MetaAnalytics can translate these reports into DAX and MDX.

A cinema needs ticket sales **by night** and **by movie**. Both reports
use the same four screenings.

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

## The model

A **model** describes the data available to a report. The first line,
`module Festival`, defines a model named `Festival`.

The model has two **domains**, `Movie` and `Night`. A domain is a set of
members identified by a key. Two movies with the same title still get
separate results if their keys differ.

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

`source Screening` declares the columns in the table. Each column has
a name followed by its type. The keyword `key` marks `id` as the key
of a screening.

Four parts of the definition connect a screening to the `Night` domain.

| Declaration | What it establishes |
|---|---|
| `domain Night(key NightID: Int32)` | A night has an integer key called `NightID`. |
| `role night: Night` | A **role** names a particular use of a domain. Here `night` means the night of the screening. |
| `NightID: Night` | The `NightID` column in `Screening` holds a key from the `Night` domain. |
| `night = NightID` | The `by` clause on the source connects the role to that column. |

`Night: String` holds the label. The report below returns the key.
The same distinction applies to `Movie` and `MovieID`.

The last two lines of the model define **measures**. By evaluates a
measure for each group in a report. Here `sold` sums ticket sales and
`seats` sums capacity.

## The analysis

An **analysis** uses the model to define calculations and request reports.
When the two parts belong to the same script, the name after `analysis`
must match the name after `module`.

```mas
analysis Festival

input sold: Number
role night: Night
role movie: Movie

show sold by night
```

`input sold: Number` declares a numeric input. The model supplies the
measure of the same name. `show` requests a report, and `by night`
gives one row per night.

| night | sold |
|---:|---:|
| 1 | 84 |
| 2 | 48 |

## Change one word

Keep the declarations. Replace the report line with this one.

```mas
show sold by movie
```

| movie | sold |
|---:|---:|
| 1 | 98 |
| 2 | 34 |

## Why declare the role twice?

The model uses `night` to connect `Screening.NightID` to the domain
`Night`. The analysis gives that domain a name to use in reports.
The two names can differ. If the analysis declares `role screeningNight: Night`,
its report uses `screeningNight`. The model stays the same.

```mas
show sold by screeningNight
```

## Continue

| Lesson | What you will write |
|---|---|
| [1. Add a calculation](Tutorial.md) | A report with two existing measures and a third of your own. |
| [2. Choose what to average](Totals.md) | A table with a total and a separate calculation that weights each movie equally. |
| [3. Compare two nights](Comparison.md) | A calculation that changes the night for just one part of an expression. |
| [Five worked examples](Examples.md) | Shares, sets, rankings and functions in a single analysis. |
| [Practice on a bicycle log](Practice.md) | An analysis of readings taken at irregular intervals. |

[Working with the files](Local.md)
explains how to import and export the scripts and what you need to run a query.

[Language reference](Language.md) · [Functions](Operations.md) · [Syntax](Grammar.md) · [DAX and MDX](Translation.md)

For maintainers · [Verification](Verification/README.md) · [Coverage ledger](Ledger.md)
