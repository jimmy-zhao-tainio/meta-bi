# 2. Choose what to average

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

For each night, compare **overall occupancy** with the **mean occupancy
of the two movies**. You can use the same measure for both. The
difference is where you put `by`.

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

Continue in `Tickets.mas` from [lesson 1](Tutorial.md). We'll use
`sold` for the number of tickets sold and `seats` for the available capacity.

<details>
<summary>Starting here? Copy the model from lesson 1.</summary>

Save this as `Tickets.mas`.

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

vacant = seats - sold
show seats, sold, vacant by Screening.NightID
```

</details>

## Put nights in columns

Append these lines to `Tickets.mas`.

```mas
fill = sold / seats
show fill by Screening.MovieID across Screening.NightID total
```

`by Screening.MovieID` gives the matrix one row per movie.
`across Screening.NightID` gives it one column per night.
`total` asks for a fresh evaluation of `fill` over both movies
for **each night**.

The DAX and MDX queries return a row for each cell in this example.
Here are the expected values. A dash marks an absent movie key. That
row gives the total for the night.

| Screening.MovieID | Screening.NightID | fill |
|---:|---:|---:|
| 1 | 1 | 0.80 |
| 1 | 2 | 0.90 |
| 2 | 1 | 0.20 |
| 2 | 2 | 0.30 |
| — | 1 | 0.70 |
| — | 2 | 0.40 |

To display the matrix, put each value under its night. The guide adds
the names and formats the ratios as percentages.

| Movie | Monday | Tuesday |
|---|---:|---:|
| The Last Train to Kiruna | 80% | 90% |
| A Wedding in June | 20% | 30% |
| **Total** | **70%** | **40%** |

Both movies improved. Why did the total fall? By evaluates `sold / seats`
again for the whole night, giving each seat equal weight. On Tuesday
the movie with lower occupancy moved into the larger room.

<details>
<summary>What happens to the total if you hide one screening?</summary>

Try this variation in a separate copy. Which value will you see in the
total for Tuesday, 30% or 40%?

```mas
show sold, fill by Screening.MovieID across Screening.NightID
    where Screening.NightID in 2..2
    keep sold > 20
    total
```

`where Screening.NightID in 2..2` retains only Tuesday. The two ends
of the key range are inclusive. `keep` tests each movie on that night. Only
*A Wedding in June* passes.

| Screening.MovieID | Screening.NightID | sold | fill |
|---:|---:|---:|---:|
| 2 | 2 | 30 | 0.30 |
| — | 2 | 48 | 0.40 |

The total still includes the 18 tickets for *The Last Train to Kiruna*.
`keep` affects which detail cells you see. By evaluates the total for
the whole night, even when only one detail cell remains.

</details>

## Give each movie equal weight

To average the two occupancy rates, tell By to evaluate `fill` once per
movie **before** it takes the mean. Append these lines to `Tickets.mas`.

```mas
typical = mean(fill by selected Screening.MovieID)
show fill, typical by Screening.NightID
```

| Night | fill | typical |
|---|---:|---:|
| Monday | 70% | 50% |
| Tuesday | 40% | 60% |

Read the two occurrences of `by` from the report inward.

1. `show … by Screening.NightID` fixes the night for the entire row.
2. `selected Screening.MovieID` supplies the movies selected for the report. Here both are selected.
3. `fill by selected Screening.MovieID` produces a **series**, one occupancy rate per selected movie on that night.
4. `mean` averages the known rates. Each movie with a rate contributes once.

## Write the reverse comparison

In a separate copy, give the cinema one row per **movie**. Show its
occupancy across the festival beside its average nightly occupancy.
Which reference belongs inside `mean`? Which identifies the rows of
the report?

<details>
<summary>Compare the expressions and the results</summary>

```mas
nightly = mean(fill by selected Screening.NightID)
show fill, nightly by Screening.MovieID
```

| Movie | fill | nightly |
|---|---:|---:|
| The Last Train to Kiruna | 81.7% | 85% |
| A Wedding in June | 28.3% | 25% |

The outer `by Screening.MovieID` holds the movie fixed. The inner
`by selected Screening.NightID` varies the night. Each night
contributes one occupancy rate to the mean.

</details>

[← Add a calculation](Tutorial.md) · [Next · Compare two nights →](Comparison.md)
