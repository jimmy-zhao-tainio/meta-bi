# 2. Choose what to average

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

For each night, compare **overall occupancy** with the **mean occupancy
of the two movies**. You can use the same measure for both. The
difference is where you put `by`.

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

The [Festival model](README.md#the-model) connects `night` to `NightID`
and `movie` to `MovieID`. It defines
`sold = sum(Screening.Tickets)` and `seats = sum(Screening.Capacity)`.

<details>
<summary>Starting a new analysis on this page?</summary>

Use these declarations with the [model definition](README.md#the-model).
If you followed lesson 1, you already have them.

```mas
analysis Festival

input sold: Number
input seats: Number
role night: Night
role movie: Movie
```

</details>

## Put nights in columns

Append these lines to the [lesson 1 analysis](Tutorial.md#choose-the-inputs).

```mas
fill = sold / seats
show fill by movie across night total
```

`by movie` identifies the rows of a matrix. `across night` identifies
the columns. `total` asks for a fresh evaluation of `fill` over both
movies for **each night**.

The DAX and MDX queries return a row for each cell in this example.
Here are the expected values. A dash marks an absent movie key. That
row gives the total for the night.

| movie | night | fill |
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
show sold, fill by movie across night
    where night in 2..2
    keep sold > 20
    total
```

`where night in 2..2` retains only Tuesday. The two ends of the key
range are inclusive. `keep` tests each movie on that night. Only
*A Wedding in June* passes.

| movie | night | sold | fill |
|---:|---:|---:|---:|
| 2 | 2 | 30 | 0.30 |
| — | 2 | 48 | 0.40 |

The total still includes the 18 tickets for *The Last Train to Kiruna*.
`keep` affects which detail cells you see. By evaluates the total for
the whole night, even when only one detail cell remains.

</details>

## Give each movie equal weight

To average the two occupancy rates, tell By to evaluate `fill` once per
movie **before** it takes the mean.

```mas
typical = mean(fill by selected movie)
show fill, typical by night
```

| Night | fill | typical |
|---|---:|---:|
| Monday | 70% | 50% |
| Tuesday | 40% | 60% |

Read the two occurrences of `by` from the report inward.

1. `show … by night` fixes the night for the entire row.
2. `selected movie` supplies the movies selected for the report. Here both are selected.
3. `fill by selected movie` produces a **series**, one occupancy rate per selected movie on that night.
4. `mean` averages the known rates. Each movie with a rate contributes once.

## Write the reverse comparison

The cinema now wants one row per **movie**. Show its occupancy across
the festival beside its average nightly occupancy. Which role belongs
inside `mean`? Which identifies the rows of the report?

<details>
<summary>Compare the expressions and the results</summary>

```mas
nightly = mean(fill by selected night)
show fill, nightly by movie
```

| Movie | fill | nightly |
|---|---:|---:|
| The Last Train to Kiruna | 81.7% | 85% |
| A Wedding in June | 28.3% | 25% |

The outer `by movie` holds the movie fixed. The inner `by selected night`
varies the night. If both clauses named `movie`, the calculation would
no longer ask for one rate per night.

</details>

[← Add a calculation](Tutorial.md) · [Next · Compare two nights →](Comparison.md)
