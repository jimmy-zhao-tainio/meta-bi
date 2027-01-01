# Five worked examples

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

The first three reports change which movies contribute to a measure.
The last two show what happens when you pass a calculation or its
value to a function.

[Share of sales](#share-of-the-audience) · [Other movies](#everyone-else) · [Rankings](#two-ways-to-pick-a-winner) · [Measure parameters](#a-reusable-comparison) · [Value parameters](#keep-a-number-while-visiting-other-movies)

All five examples use the same [festival data](README.md#the-data).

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

Start a new file with the block below. Append any one example or all
five, once each. [Programme.mas](Lessons/Programme.mas) contains the
complete script.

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
fill = sold / seats
```

`Screening.NightID` and `Screening.MovieID` identify the night and
movie for each screening. The measure `fill` gives the occupancy of
any group of screenings. The results below show names in place of
keys and a dash when a calculation has no value.

## Share of the audience

**What share of the night's tickets went to each movie?**

On each row, `sold` gives the numerator. For the denominator, replace
the current movie with the movies selected for the report. Leave the
night unchanged.

```mas
house = sold[Screening.MovieID: selected]
share = sold / house
show sold, house, share by Screening.NightID, Screening.MovieID
```

| Night | Movie | sold | house | share |
|---|---|---:|---:|---:|
| Monday | The Last Train to Kiruna | 80 | 84 | 95.2% |
| Monday | A Wedding in June | 4 | 84 | 4.8% |
| Tuesday | The Last Train to Kiruna | 18 | 48 | 37.5% |
| Tuesday | A Wedding in June | 30 | 48 | 62.5% |

Here the report includes both movies. To see the difference between
`selected` and `all`, keep the same screenings and ask for just one
movie. Group by movie alone so that each row includes both nights.

<details>
<summary>What if the application selects just movie 2?</summary>

In a copy of the script, keep `house` and `share` and replace the
first `show` line with this block.

```mas
festivalSales = sold[Screening.MovieID: all]
festivalShare = sold / festivalSales
show sold, house, share, festivalSales, festivalShare by Screening.MovieID
```

This time each movie covers **both nights**. The application running
the report supplies the selection. Compare the row for *A Wedding in
June* under two requests.

| Movie keys requested | sold | house | share | festivalSales | festivalShare |
|---|---:|---:|---:|---:|---:|
| 1 and 2 | 34 | 132 | 25.8% | 132 | 25.8% |
| 2 only | 34 | 34 | 100% | 132 | 25.8% |

The same 34 tickets account for all sales in the second selection.
`[Screening.MovieID: all]` still includes every movie available to the query.
The [Shares case](Verification/README.md#reading-a-calculation) shows
how a caller supplies a selection.

</details>

## Everyone else

**How many tickets went to the other selected movies that night?**

`current(Screening.MovieID)` returns the set of movies in the current cell.
`except` removes that set from the report selection.

```mas
others = (selected Screening.MovieID) except current(Screening.MovieID)
elsewhere = sold[Screening.MovieID: others]
show sold, elsewhere by Screening.NightID, Screening.MovieID
```

| Night | Movie | sold | elsewhere |
|---|---|---:|---:|
| Monday | The Last Train to Kiruna | 80 | 4 |
| Monday | A Wedding in June | 4 | 80 |
| Tuesday | The Last Train to Kiruna | 18 | 30 |
| Tuesday | A Wedding in June | 30 | 18 |

With two movies, the numbers appear to swap places. With ten movies
selected, `others` on a single movie row would contain the remaining
nine. `sold[Screening.MovieID: others]` evaluates one total for the whole set.

## Two ways to pick a winner

**Did the best-selling movie also have the highest occupancy?**

`top 1` chooses the highest score. `with ties` keeps all movies sharing
that score. The result is a set of movies, so you can use it in brackets.

```mas
popular = top 1 Screening.MovieID by sold with ties
busiest = top 1 Screening.MovieID by fill with ties
show sold[Screening.MovieID: popular], sold[Screening.MovieID: busiest] by Screening.NightID
```

| Night | Tickets for the sales leader | Tickets for the occupancy leader |
|---|---:|---:|
| Monday | 80 | 80 |
| Tuesday | 30 | 18 |

On Tuesday, *The Last Train to Kiruna* leads on occupancy. The report
shows 18 because `fill` chooses the movie and `sold` supplies the value.
To display the winning rate instead, use `fill[Screening.MovieID: busiest]`.

## A reusable comparison

**Did sales and room capacity change in the same direction?**

A function can apply the same comparison to several measures.
Declaring `x` as a `measure` lets the function evaluate the argument
twice, once on the current night and once on the previous night.

```mas
change(measure x) = x - x[Screening.NightID: previous(Screening.NightID)]
show change(sold), change(seats) by Screening.NightID, Screening.MovieID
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

`change(fill)` means
`fill - fill[Screening.NightID: previous(Screening.NightID)]`.
The previous rate uses both the previous sales and the previous capacity.
Both movies gained ten percentage points on Tuesday.

</details>

## Keep a number while visiting other movies

**How many movies had higher occupancy than the one on this row?**

A `value` parameter keeps the result from the call. Use it as a fixed
threshold while `where` tests each selected movie. `count` returns the
number that pass.

```mas
above(value threshold) = count(selected Screening.MovieID where fill > threshold)
show fill, above(fill) by Screening.NightID, Screening.MovieID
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
