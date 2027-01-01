# By

By is a language for writing analytical reports. It lets you define
**what to calculate** once and decide **how to group the data** each
time you use that calculation.

## One calculation, two reports

Suppose you're preparing the box office figures for a film festival.
You have one record of ticket sales for each screening and two people
waiting for a report.

- The cinema manager asks, “How many tickets did we sell **each night**?”
- The distributor asks, “How many tickets did we sell **for each movie**?”

Both reports add up tickets. They group the screenings differently.
In By, the two requests differ by a single word.

## The data

The cinema shows both movies on Monday and again on Tuesday.
It supplies three tables.

**Movie**

| MovieID | Title |
|---:|---|
| 1 | The Last Train to Kiruna |
| 2 | A Wedding in June |

**Night**

| NightID | Name |
|---:|---|
| 1 | Monday |
| 2 | Tuesday |

**Screening**

| id | MovieID | NightID | Tickets | Capacity |
|---:|---:|---:|---:|---:|
| 1 | 1 | 1 | 80 | 100 |
| 2 | 2 | 1 | 4 | 20 |
| 3 | 1 | 2 | 18 | 20 |
| 4 | 2 | 2 | 30 | 100 |

Each row of `Screening` describes one performance. `Tickets` is the
number of tickets sold for that performance. `Capacity` is the number
of seats in the room.

## Describe the tables

Start a text file called `Tickets.mas`. Append the code blocks on this
page in order.

```mas
model Festival

table Movie(key MovieID: Int32, Title: String)
table Night(key NightID: Int32, Name: String)

table Screening(
    key id: Int32,
    MovieID: Movie,
    NightID: Night,
    Tickets: Int64,
    Capacity: Int64
)
```

`model Festival` gives the model a name. Each `table` describes the
columns By expects the application to supply. The application chooses
where to read the data.

Read `key MovieID: Int32` in three parts. `MovieID` is the column name.
The type after `:` tells By that the column holds 32-bit integers.
`key` means that the value identifies one row in `Movie`. Similarly,
`NightID` identifies a night and `id` identifies a screening.
`String` holds text and `Int64` holds 64-bit integers.

Why does `MovieID` have the type `Int32` in one table and `Movie` in
the other?

| Declaration | What the value 2 means |
|---|---|
| `key MovieID: Int32` in `Movie` | This is the unique ID of *A Wedding in June*. |
| `MovieID: Movie` in `Screening` | This screening is of *A Wedding in June*. Several screenings can refer to that movie. |

Using a table name as a type makes the column a **reference**. By
uses the key of the named table to look up each value. The same rule
connects `Screening.NightID` to `Night`. The dot in `Screening.NightID`
means “the `NightID` column of `Screening`”.

## Define the calculation

```mas
sold = sum(Screening.Tickets)
```

`sum` adds the values of `Screening.Tickets` for the screenings in
the current group. The `=` gives this calculation the name `sold`.
By calls a named calculation like this a **measure**.

The definition of `sold` mentions neither nights nor movies. We choose
how to group the screenings when we ask for a report.

## Sales by night

```mas
show sold by Screening.NightID
```

`show` requests a report. `sold` says what to calculate. The reference
after `by` gives us one row per night. By evaluates `sold` separately
for each row.

| Screening.NightID | sold |
|---:|---:|
| 1 | 84 |
| 2 | 48 |

The first column contains the keys from `Night`. For Monday, key 1,
the group includes both movies.

## Sales by movie

Add a second report. Change only the column name after the dot.

```mas
show sold by Screening.MovieID
```

| Screening.MovieID | sold |
|---:|---:|
| 1 | 98 |
| 2 | 34 |

Now the first column contains the keys from `Movie`. For *The Last
Train to Kiruna*, key 1, the group includes both nights.

Both reports are in the same file. Each uses the original definition
of `sold`.

## Continue

What happens when a screening refers to two movies, one as the feature
and one as the trailer? [Two uses of the same table](Tables.md) builds
on the `model` and `table` declarations you've just learned.

### The model

In `Tickets.mas` you wrote the tables, the calculation and both reports
together under `model Festival`. Now suppose the cinema and the
distributor want to write their own reports while sharing a single
definition of ticket sales.

The numbered lessons split the work between two sections. Each has
its own opening line.

| Start a section with | What belongs there |
|---|---|
| `module Festival` | The data definitions and measures everyone shares. |
| `analysis Festival` | The calculations and reports a particular reader needs. |

For [lesson 1](Tutorial.md), leave `Tickets.mas` as it is. Start
`First.mas` with the [shared definitions in Cinema.mas](Lessons/Cinema.mas).
They describe the same four screenings in a single table and name the
two ways to group them, `night` and `movie`. Lesson 1 shows how to
use those names in your first `analysis`.

| Lesson | What you will write |
|---|---|
| [1. Add a calculation](Tutorial.md) | A report with capacity, ticket sales and empty seats on each row. |
| [2. Choose what to average](Totals.md) | Two ways to calculate occupancy when the rooms differ in size. |
| [3. Compare two nights](Comparison.md) | A calculation that changes the night for just one part of an expression. |
| [Five worked examples](Examples.md) | Shares, sets, rankings and functions in a single analysis. |
| [Practice on a bicycle log](Practice.md) | A new model and an analysis of readings taken at irregular intervals. |

MetaAnalytics translates these reports into DAX for tabular models
and MDX for cubes. [Working with the files](Local.md) explains how
to check a script and what you need to run a query.

[Language reference](Language.md) · [Functions](Operations.md) · [Syntax](Grammar.md) · [DAX and MDX](Translation.md)

For maintainers · [Verification](Verification/README.md) · [Coverage ledger](Ledger.md)
