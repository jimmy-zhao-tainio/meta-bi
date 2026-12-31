# By

By is a language for writing analytical reports. You define a calculation
once and choose how to group the results each time you use it.

A cinema needs ticket sales **by night** and **by movie**. Both reports
use the same four screenings.

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

The first report is `show sold by night`. The name `sold` tells By
what to calculate. The name `night` tells it which screenings belong
together.

A By script can contain two parts. The **model** describes the data
and the calculations it supplies. The **analysis** requests reports
and can define further calculations.

## The model

Start a new text file called `First.mas` with the following model.
The keyword `module` begins the definition. `Festival` is the name
of the model.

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

Read the definition from the calculation back to the data.
`sold = sum(Screening.Tickets)` defines a **measure**, a calculation
that By evaluates for each group. `Screening.Tickets` means the
`Tickets` column of the source named `Screening`.

The source lists each column as `name: type`. `Int32` and `Int64` are
integer types, and `String` holds text. The key `id` identifies a
screening. Which key identifies a night?

The first two screenings have different values of `id` and the same
`NightID`. They belong to the same night. A **domain** is a set of
members identified by keys. Here the members of `Night` are Monday
and Tuesday, with keys 1 and 2.

| Declaration | What it establishes |
|---|---|
| `domain Night(key NightID: Int32)` | A night has an integer key called `NightID`. |
| `role night: Night` | A **role** names a particular use of a domain. Here `night` means the night of the screening. |
| `NightID: Night` | The `NightID` column in `Screening` holds a key from the `Night` domain. |
| `night = NightID` | The `by` clause on the source connects the role to that column. |

`Night: String` holds the label, such as Monday. The report returns
the key, 1. Movies work the same way. Two movies with the same title
would still form separate groups if their keys differed.

## The analysis

Add this block below the model in `First.mas`. The name after `analysis`
must match the name after `module` exactly, including case.

```mas
analysis Festival

input sold: Number
role night: Night
role movie: Movie

show sold by night
```

`input sold: Number` tells you which numeric input this analysis uses.
The model supplies the measure `sold`. In a combined script, By can
also find `sold` without the `input` line. Keeping the line lets you
read the analysis on its own.

The two `role` lines give the analysis names for grouping by night
and by movie. An analysis must declare the roles it uses.

`show sold by night` asks for one result per night. These are the
expected rows for the four screenings above.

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

In the model, `night` connects the source column `NightID` to `Night`.
In the analysis, `night` is the name you put after `by`. The link
between the two declarations is the domain name, `Night`.

To see which name matters, replace **only the analysis** with this one.

```mas
analysis Festival

input sold: Number
role screeningNight: Night

show sold by screeningNight
```

The first column is now called `screeningNight`. The keys and sales
are unchanged. The model still says `by movie = MovieID, night = NightID`.

## Continue

| Lesson | What you will write |
|---|---|
| [1. Add a calculation](Tutorial.md) | A report with two existing measures and a third of your own. |
| [2. Choose what to average](Totals.md) | A table with a total and a separate calculation that weights each movie equally. |
| [3. Compare two nights](Comparison.md) | A calculation that changes the night for just one part of an expression. |
| [Five worked examples](Examples.md) | Shares, sets, rankings and functions in a single analysis. |
| [Practice on a bicycle log](Practice.md) | A new model and an analysis of readings taken at irregular intervals. |

MetaAnalytics translates these reports into DAX for tabular models
and MDX for cubes. [Working with the files](Local.md) explains how
to check a script and what you need to run a query.

[Language reference](Language.md) · [Functions](Operations.md) · [Syntax](Grammar.md) · [DAX and MDX](Translation.md)

For maintainers · [Verification](Verification/README.md) · [Coverage ledger](Ledger.md)
