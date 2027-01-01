# 1. Add a calculation

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

Return to the [first festival](README.md#the-data). The cinema wants
three numbers for each night. How many seats were available, how many
tickets sold, and how many seats stayed empty?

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

## Choose the inputs

Open [Tickets.mas](Lessons/Tickets.mas). Keep the tables and the
first report, `show sold by Screening.NightID`. Remove the last line,
which reports sales by movie. We'll use that space for the cinema's
new report.

`sold` already adds the ticket counts. Give the same treatment to
`Screening.Capacity`. Add `seats = sum(Screening.Capacity)` just below
the definition of `sold`.

<details>
<summary>Check the script so far</summary>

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

sold = sum(Screening.Tickets)
seats = sum(Screening.Capacity)

show sold by Screening.NightID
```

</details>

The two measures use the same screenings. Grouping by night gives
the total capacity of the rooms used that night and the tickets sold
for those rooms. Their difference is the number of empty seats.

From here on, append the main code blocks in lessons 1–3 to
`Tickets.mas`. Try the exercises in a separate copy.
[Festival.mas](Lessons/Festival.mas) contains the finished sequence.

## Define the measure and request a report

```mas
vacant = seats - sold
show seats, sold, vacant by Screening.NightID
```

The first line names the calculation `vacant`. The commas after `show`
put three measures on each row. The second `show` adds a report and leaves
the first one intact.

| Screening.NightID | seats | sold | vacant |
|---:|---:|---:|---:|
| 1 | 120 | 84 | 36 |
| 2 | 120 | 48 | 72 |

`by Screening.NightID` applies to all three measures. By evaluates `seats` and `sold`
for the same night when it calculates `vacant`.

## Change the grouping

Write a single `show` line that gives the same three columns for each
movie over the entire festival. Keep the definition of `vacant`.

<details>
<summary>Compare your report</summary>

```mas
show seats, sold, vacant by Screening.MovieID
```

| Screening.MovieID | seats | sold | vacant |
|---:|---:|---:|---:|
| 1 | 120 | 98 | 22 |
| 2 | 120 | 34 | 86 |

Only the reference after `by` changes. Both inputs to `vacant` now cover the
same movie across all nights.

</details>

## Use both keys

In `by Screening.NightID, Screening.MovieID` the comma adds a second key to the row.
How would you display just the empty seats for each combination of
night and movie?

<details>
<summary>Compare the two uses of a comma</summary>

```mas
show vacant by Screening.NightID, Screening.MovieID
```

| Screening.NightID | Screening.MovieID | vacant |
|---:|---:|---:|
| 1 | 1 | 20 |
| 1 | 2 | 16 |
| 2 | 1 | 2 |
| 2 | 2 | 70 |

Before `by`, commas separate the values to display. After `by`, they
separate the references that identify a row. One row here happens to represent
one screening. A second screening of the same movie on the same night
would contribute to that same row.

</details>

[← Two uses of the same table](Tables.md) · [Next · Choose what to average →](Totals.md)
