# 1. Add a calculation

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

The cinema wants **capacity, sales and empty seats** on the same row
for each night. The model already supplies the first two measures.
Define the third in the analysis.

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

<details>
<summary>Model definition for these four screenings</summary>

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

</details>

## Choose the inputs

Keep the model in `First.mas` and replace everything from
`analysis Festival` onwards with this block. If you started here, copy
the model above first. The new input, `seats`, uses the model's sum of
`Screening.Capacity`.

```mas
analysis Festival

input sold: Number
input seats: Number
role night: Night
role movie: Movie

show sold by night
```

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

[← First report](README.md) · [Next · Choose what to average →](Totals.md)
