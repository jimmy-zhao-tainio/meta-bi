# 1. Add a calculation

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

Return to the [first festival](README.md#the-data). The cinema wants
**capacity, sales and empty seats** on the same row for each night.
The distributor already uses the ticket sales figure. How can we add
the cinema's calculation without changing the definitions they share?

## Separate the shared definitions from the report

In `Tickets.mas`, `model Festival` introduced the tables and reports
together. Here we'll write two sections in a new file.

- `module Festival` begins the **module**. It describes the data and
  defines the measures the cinema and distributor share.
- `analysis Festival` begins the **analysis**. It uses those measures
  to calculate empty seats and request the cinema's reports.

For this lesson the cinema supplies one table. Each screening includes
the movie title and night name alongside their IDs.

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

Start `First.mas` with the following module. If you already copied
[Cinema.mas](Lessons/Cinema.mas), you have this part.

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

`source Screening` describes the input table. To see how the module
connects a screening to a night, follow the name `Night`.

| Declaration | What it tells By |
|---|---|
| `domain Night(key NightID: Int32)` | A night is identified by its integer key. Monday and Tuesday are the two members of this domain. |
| `role night: Night` | The module calls the night of a screening `night`. The name after `:` tells us which domain supplies the choices. |
| `NightID: Night` | The `NightID` column of `Screening` contains a night key. |
| `night = NightID` in the `by` clause | Use that column to decide which screenings belong to each night. |

The same pattern connects `movie` to `MovieID`. The module defines
`sold` by adding tickets and `seats` by adding the capacities of the
rooms used for the screenings.

## Choose the inputs

Append the following analysis to `First.mas`. The name `Festival`
must match the module name exactly, including capitalisation.

```mas
analysis Festival

input sold: Number
input seats: Number
role night: Night
role movie: Movie

show sold by night
```

Here each `input` names a measure the analysis uses. `Number` means that
the measure returns a numeric value. When the module is in the same
file, By can find those measures even if you omit the `input` lines.

Why declare `night` again? The module connects a column to the `Night`
domain. The analysis gives that domain a name to use in reports. Here
we chose `night` in both places. We could have written `role evening: Night`
and `show sold by evening` in the analysis alone. That would change
the first column's name to `evening` and leave the sales unchanged.

From here on, append the new calculations and reports in lessons 1–3
to this analysis. Try the exercises in a separate copy.
[Festival.mas](Lessons/Festival.mas) already contains the finished sequence.

## Define the measure and request a report

```mas
vacant = seats - sold
show seats, sold, vacant by night
```

The first line names the calculation `vacant`. The commas after `show`
put three measures on each row. The second `show` adds a report and leaves
the first one intact.

| night | seats | sold | vacant |
|---:|---:|---:|---:|
| 1 | 120 | 84 | 36 |
| 2 | 120 | 48 | 72 |

`by night` applies to all three measures. By evaluates `seats` and `sold`
for the same night when it calculates `vacant`.

## Change the grouping

Write a single `show` line that gives the same three columns for each
movie over the entire festival. Keep the definition of `vacant`.

<details>
<summary>Compare your report</summary>

```mas
show seats, sold, vacant by movie
```

| movie | seats | sold | vacant |
|---:|---:|---:|---:|
| 1 | 120 | 98 | 22 |
| 2 | 120 | 34 | 86 |

Only the role after `by` changes. Both inputs to `vacant` now cover the
same movie across all nights.

</details>

## Use both keys

In `by night, movie` the comma adds a second key to the row.
How would you display just the empty seats for each combination of
night and movie?

<details>
<summary>Compare the two uses of a comma</summary>

```mas
show vacant by night, movie
```

| night | movie | vacant |
|---:|---:|---:|
| 1 | 1 | 20 |
| 1 | 2 | 16 |
| 2 | 1 | 2 |
| 2 | 2 | 70 |

Before `by`, commas separate the values to display. After `by`, they
separate the roles that identify a row. One row here happens to represent
one screening. A second screening of the same movie on the same night
would contribute to that same row.

</details>

[← Two uses of the same table](Tables.md) · [Next · Choose what to average →](Totals.md)
