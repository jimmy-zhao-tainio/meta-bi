# 2. What belongs in the total?

[By](README.md) · [1. Your first report](Tutorial.md) · **2. Totals** · [3. What changed?](Comparison.md)

**Did the movies do better on Tuesday?**

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

The [cinema model](README.md#the-model) connects `movie` to `MovieID`
and `night` to `NightID`. It defines the two measures we’ll use.

```mas
sold = sum(Screening.Tickets)
seats = sum(Screening.Capacity)
```

To compare screenings in rooms of different sizes, divide tickets sold
by capacity.

Here is the analysis up to the first report of this lesson. If you’re
continuing from [lesson 1](Tutorial.md), add only the two lines
starting with `fill` and `show`.

## Put nights in columns

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats
show fill by movie across night total
```

| Movie | Monday | Tuesday |
|---|---:|---:|
| The Last Train to Kiruna | 80% | 90% |
| A Wedding in June | 20% | 30% |
| **Total** | **70%** | **40%** |

`by movie` puts movies in rows. `across night` puts nights in columns.
Where a row and a column meet, **both choices apply**. Read across
the row for *The Last Train to Kiruna*. On Monday, 80 ÷ 100 gives 0.8.
On Tuesday, 18 ÷ 20 gives 0.9. We write these fractions as percentages
throughout the guide.

Both movies gained ten percentage points. Why did the total go down?

## Read the bottom row

`total` asks for the same measure across the movies together.
The night still applies. Take Monday's column and collect the inputs
to the division.

| Movie on Monday | sold | seats | sold / seats |
|---|---:|---:|---:|
| The Last Train to Kiruna | 80 | 100 | 80% |
| A Wedding in June | 4 | 20 | 20% |
| **Both movies** | **84** | **120** | **70%** |

Each seat has the same weight. On Monday, five seats in six belonged
to *The Last Train to Kiruna*. On Tuesday, five seats in six belonged to
*A Wedding in June*, the movie with the lower fill rate. **The movies swapped
rooms.** That explains how the cinema could sell fewer tickets while
each movie filled more of its room.

## Give each movie equal weight

The festival programmer has a different question. Take each movie's
fill rate and average the two. What does that say about the programme?

```mas
typical = mean(fill by selected movie)
show fill, typical by night
```

| Night | fill | typical |
|---|---:|---:|
| Monday | 70% | 50% |
| Tuesday | 40% | 60% |

Read the calculation from the inside out.

1. `selected movie` gives the movies in the request. Here we have *The Last Train to Kiruna* and *A Wedding in June*.
2. `fill by selected movie` gives one reading per movie. On Monday we get 80% and 20%.
3. `mean(…)` gives each reading equal weight. On Monday that gives 50%.

The two uses of `by` are related. In `show … by night` we see a row for
each night. Inside `mean(…)` we use one value for each movie and return
just the average.

## Try changing the question

Imagine two screens with 60 seats each. Keep Tuesday's fill rates of
90% and 30%. What would `fill` and `typical` say?

<details>
<summary>Check your answer</summary>

*The Last Train to Kiruna* sells 54 tickets and *A Wedding in June* sells 18. The cinema fills 72 of 120
seats, or **60%**. The average of 90% and 30% is **60%** too. Equal room
sizes make the two ways of weighting the movies agree.

</details>

We can put a number on the effect of swapping rooms. To do it, we'll
need Tuesday's fill rates and Monday's room sizes in the same calculation.

[← Your first report](Tutorial.md) · [Next · What changed? →](Comparison.md)
