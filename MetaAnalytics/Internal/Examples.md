# Five worked examples

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

The first three reports change which movies contribute to a measure.
The last two show what happens when you pass a calculation or its
value to a function.

[Share of sales](#share-of-the-audience) · [Other movies](#everyone-else) · [Rankings](#two-ways-to-pick-a-winner) · [Measure parameters](#a-reusable-comparison) · [Value parameters](#keep-a-number-while-visiting-other-movies)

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

Start with the block below. Append any one example or all five, once
each. [Programme.mas](Lessons/Programme.mas) contains the finished analysis.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats
```

The tables show both nights, with names in place of keys. A dash means
the calculation has no value.

## Share of the audience

**What share of the night's tickets went to each movie?**

On each row, `sold` gives the numerator. For the denominator, replace
the current movie with the movies selected for the report. Leave the
night unchanged.

```mas
house = sold[movie: selected]
share = sold / house
show sold, house, share by night, movie
```

| Night | Movie | sold | house | share |
|---|---|---:|---:|---:|
| Monday | The Last Train to Kiruna | 80 | 84 | 95.2% |
| Monday | A Wedding in June | 4 | 84 | 4.8% |
| Tuesday | The Last Train to Kiruna | 18 | 48 | 37.5% |
| Tuesday | A Wedding in June | 30 | 48 | 62.5% |

Here the report includes both movies. To see the difference between
`selected` and `all`, use a report with a single grouping role. The
current query writers accept an explicit list of selected keys only
for that form.

<details>
<summary>What if the application selects just movie 2?</summary>

Keep `house` and `share`. Try this report in a separate copy.

```mas
festivalSales = sold[movie: all]
festivalShare = sold / festivalSales
show sold, house, share, festivalSales, festivalShare by movie
```

This time each movie covers **both nights**. The application running
the report supplies the selection. Compare the row for *A Wedding in
June* under two requests.

| Movie keys requested | sold | house | share | festivalSales | festivalShare |
|---|---:|---:|---:|---:|---:|
| 1 and 2 | 34 | 132 | 25.8% | 132 | 25.8% |
| 2 only | 34 | 34 | 100% | 132 | 25.8% |

The same 34 tickets account for all sales in the second selection.
`[movie: all]` still includes every movie available to the query.
The [Shares case](Verification/README.md#reading-a-calculation) shows
how a caller supplies a selection.

</details>

## Everyone else

**How many tickets went to the other selected movies that night?**

`current(movie)` returns the set of movies in the current cell.
`except` removes that set from the report selection.

```mas
others = (selected movie) except current(movie)
elsewhere = sold[movie: others]
show sold, elsewhere by night, movie
```

| Night | Movie | sold | elsewhere |
|---|---|---:|---:|
| Monday | The Last Train to Kiruna | 80 | 4 |
| Monday | A Wedding in June | 4 | 80 |
| Tuesday | The Last Train to Kiruna | 18 | 30 |
| Tuesday | A Wedding in June | 30 | 18 |

With two movies, the numbers appear to swap places. With ten movies
selected, `others` on a single movie row would contain the remaining
nine. `sold[movie: others]` evaluates one total for the whole set.

## Two ways to pick a winner

**Did the best-selling movie also have the highest occupancy?**

`top 1` chooses the highest score. `with ties` keeps all movies sharing
that score. The result is a set of movies, so you can use it in brackets.

```mas
popular = top 1 movie by sold with ties
busiest = top 1 movie by fill with ties
show sold[movie: popular], sold[movie: busiest] by night
```

| Night | Tickets for the sales leader | Tickets for the occupancy leader |
|---|---:|---:|
| Monday | 80 | 80 |
| Tuesday | 30 | 18 |

On Tuesday, *The Last Train to Kiruna* leads on occupancy. The report
shows 18 because `fill` chooses the movie and `sold` supplies the value.
To display the winning rate instead, use `fill[movie: busiest]`.

## A reusable comparison

**Did sales and room capacity change in the same direction?**

A function can apply the same comparison to several measures.
Declaring `x` as a `measure` lets the function evaluate the argument
twice, once on the current night and once on the previous night.

```mas
change(measure x) = x - x[night: previous(night)]
show change(sold), change(seats) by night, movie
```

| Night | Movie | change(sold) | change(seats) |
|---|---|---:|---:|
| Monday | The Last Train to Kiruna | — | — |
| Monday | A Wedding in June | — | — |
| Tuesday | The Last Train to Kiruna | −62 | −80 |
| Tuesday | A Wedding in June | +26 | +80 |

Try adding `change(fill)` to the list after `show`. Which part of the
division will the brackets move?

<details>
<summary>Expand the call</summary>

`change(fill)` means `fill - fill[night: previous(night)]`. The previous
rate uses both the previous sales and the previous capacity. Both movies
gained ten percentage points on Tuesday.

</details>

## Keep a number while visiting other movies

**How many movies had higher occupancy than the one on this row?**

A `value` parameter keeps the result from the call. Use it as a fixed
threshold while `where` tests each selected movie. `count` returns the
number that pass.

```mas
above(value threshold) = count(selected movie where fill > threshold)
show fill, above(fill) by night, movie
```

| Night | Movie | fill | above(fill) |
|---|---|---:|---:|
| Monday | The Last Train to Kiruna | 80% | 0 |
| Monday | A Wedding in June | 20% | 1 |
| Tuesday | The Last Train to Kiruna | 90% | 0 |
| Tuesday | A Wedding in June | 30% | 1 |

On the last row, `threshold` stays at 30% while `fill` takes the value
of each candidate movie. If the test were `fill > fill`, both sides
would change together and no movie could pass.

[← Compare two nights](Comparison.md) · [Next · The bicycle computer →](Practice.md) · [Function parameters](Language.md#functions)
