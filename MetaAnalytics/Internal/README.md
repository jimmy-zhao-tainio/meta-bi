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

We will write the ticket calculation once. To switch between the two
reports we will change just one word.

This script has two parts. The **model** describes the data and the
calculations it supplies. The **analysis** requests reports and can
define further calculations. Keeping the two parts separate lets us
use the same model for several analyses.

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

| Part of `sold = sum(Screening.Tickets)` | Meaning |
|---|---|
| `Screening.Tickets` | The dot selects the `Tickets` column of the source named `Screening`. |
| `sum(…)` | Add the values of that column for the screenings in the current group. |
| `sold =` | Give that calculation the name `sold` so reports can use it. |

We call such a calculation a **measure**. `seats` is a second measure
that sums `Capacity`. We will use it in [lesson 1](Tutorial.md).

`source Screening(…)` describes the columns the application supplies.
It gives each column a name and a type separated by `:`. `Int32` and
`Int64` hold 32-bit and 64-bit integers. `String` holds text.
`key id` says that `id` identifies a single screening.

To group screenings by night, we need to know which values identify
the same night. The **domain** `Night` defines that identity. Each
night is a **member** of the domain. The **role** `night` tells us
how a night is used here, as the night of a screening.

| Declaration | What it establishes |
|---|---|
| `domain Night(key NightID: Int32)` | A night has an integer key called `NightID`. |
| `role night: Night` | A **role** names a particular use of a domain. Here `night` means the night of the screening. |
| `NightID: Night` | The `NightID` column in `Screening` holds a key from the `Night` domain. |
| `night = NightID` | The `by` clause on the source connects the role to that column. |

In `NightID: Night`, the name after `:` is the domain. In `Night: String`,
the name before `:` is a column holding the label, such as Monday.
The report groups by key and returns that key, 1. Movies work the same
way. Two movies with the same title would still form separate groups
if their keys differed.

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
and by movie. In this two-section form, the analysis declares each role
it uses. We include `movie` now so the next report can use it.

`show` requests a report. `sold` tells By what to calculate.
`by night` asks for one result per night. These are the expected rows
for the four screenings above.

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
| [Two uses of the same table](Tables.md) | A new dataset with a feature and a trailer at each screening. Write the tables and reports together in one `model`. |
| [Practice on a bicycle log](Practice.md) | A new model and an analysis of readings taken at irregular intervals. |

MetaAnalytics translates these reports into DAX for tabular models
and MDX for cubes. [Working with the files](Local.md) explains how
to check a script and what you need to run a query.

[Language reference](Language.md) · [Functions](Operations.md) · [Syntax](Grammar.md) · [DAX and MDX](Translation.md)

For maintainers · [Verification](Verification/README.md) · [Coverage ledger](Ledger.md)
