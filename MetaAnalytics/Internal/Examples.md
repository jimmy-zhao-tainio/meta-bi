# Worked examples

[By](README.md) · [Tutorial](Tutorial.md) · **Examples** · [Reference](Language.md) · [DAX and MDX](Translation.md)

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

Each example below starts with the resulting inputs to the calculation.
Where we examine a single night, only that night's rows are shown.

| I want to… | Use |
|---|---|
| [Keep a total beside each detail](#share-of-the-audience) | `selected` |
| [Compare a movie with the rest](#everyone-else) | `current` and `except` |
| [Choose a movie by one number and report another](#two-ways-to-pick-a-winner) | `top` |
| [Apply the same calculation twice](#a-reusable-comparison) | a `measure` parameter |
| [Compare several movies with the one on my row](#keep-a-number-while-visiting-other-movies) | a `value` parameter |

Each example is a separate analysis using the same cinema model.
The [combined script](Lessons/Programme.mas) puts all five reports in
one analysis and declares their inputs and roles once.
For a fresh problem with different data, try [the cycling exercise](Practice.md).

## Share of the audience

**What share of Tuesday's tickets went to *A Wedding in June*?**

On Tuesday, rows 3 and 4 supply the ticket counts.

| Movie | sold |
|---|---:|
| The Last Train to Kiruna | 18 |
| A Wedding in June | 30 |

On a movie row, `sold` counts tickets for that movie. For the denominator
we need the tickets for both movies on the same night.

```mas
analysis Festival

input sold: Number
role movie: Movie
role night: Night

house = sold[movie: selected]
share = sold / house
show sold, house, share by night, movie
```

| Movie on Tuesday | sold | house | share |
|---|---:|---:|---:|
| The Last Train to Kiruna | 18 | 48 | 37.5% |
| A Wedding in June | 30 | 48 | 62.5% |

On the row for *A Wedding in June*, `sold` gives 30. Inside `house` we
restore both selected movies and keep Tuesday. That gives 18 + 30.
Both rows use the same denominator.

If you select only *A Wedding in June*, its share becomes 100%. To keep
both movies in the denominator, use `sold[movie: all]` with the same
two-movie catalogue.

## Everyone else

**How many tickets went to other movies that night?**

Monday's two screenings give these inputs.

| Movie | sold |
|---|---:|
| The Last Train to Kiruna | 80 |
| A Wedding in June | 4 |

The two movies are the whole Monday programme. For each movie, take it
out of the set and read the ticket count (`sold`) for the remaining movies.

```mas
analysis Festival

input sold: Number
role movie: Movie
role night: Night

others = (selected movie) except current(movie)
elsewhere = sold[movie: others]
show sold, elsewhere by night, movie
```

| Movie on Monday | sold | elsewhere |
|---|---:|---:|
| The Last Train to Kiruna | 80 | 4 |
| A Wedding in June | 4 | 80 |

On the row for *The Last Train to Kiruna*, the set `others` contains
only *A Wedding in June*. Reading `sold` for that set gives 4. With a longer
programme the same expression would combine all the other selected movies.

One person can attend both screenings. To count distinct people,
you would also need a way to identify them.

## Two ways to pick a winner

**Did the movie that sold the most tickets also fill the largest fraction
of its room?**

Each movie plays once per night. Each row therefore uses the ticket
count and capacity from a single screening.

| Screening | Night | Movie | sold | seats |
|---:|---|---|---:|---:|
| 1 | Monday | The Last Train to Kiruna | 80 | 100 |
| 2 | Monday | A Wedding in June | 4 | 20 |
| 3 | Tuesday | The Last Train to Kiruna | 18 | 20 |
| 4 | Tuesday | A Wedding in June | 30 | 100 |

Rank the movies once by the ticket count (`sold`) and once by the
fraction of available seats they filled (`sold / seats`).

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats
popular = top 1 movie by sold with ties
busiest = top 1 movie by fill with ties
show sold[movie: popular], sold[movie: busiest] by night
```

| Night | Tickets for the sales leader | Tickets for the fill leader |
|---|---:|---:|
| Monday | 80 | 80 |
| Tuesday | 30 | 18 |

On Tuesday, *A Wedding in June* leads with 30 tickets. *The Last Train to Kiruna*
fills the larger fraction of its room at 90%. The report asks for
**tickets** in both columns, so the second answer is 18. Change the
second expression to `fill[movie: busiest]` to see 90%.

`with ties` keeps every movie tied for first. If two movies both sell 25
and share the lead, reading `sold` for the winning set gives 50.

## A reusable comparison

**Did ticket sales and room size move together?**

| Movie | Monday sold | Tuesday sold | Monday seats | Tuesday seats |
|---|---:|---:|---:|---:|
| The Last Train to Kiruna | 80 | 18 | 100 | 20 |
| A Wedding in June | 4 | 30 | 20 | 100 |

For each movie, subtract Monday's ticket count from Tuesday's. Repeat
the subtraction for room capacity. The model calls those two inputs
`sold` and `seats`.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

change(measure x) = x - x[night: previous(night)]
show change(sold), change(seats) by night, movie
```

| Movie | Change in tickets | Change in room size |
|---|---:|---:|
| The Last Train to Kiruna | −62 | −80 |
| A Wedding in June | +26 | +80 |

A `measure` parameter lets the function read its argument twice, once
here and once on the previous night. For *A Wedding in June*, sales changed
by 30 − 4 and room size changed by 100 − 20.

Try `change(fill)`. The function now evaluates the division on each
night. You should recognise the two ten-point gains from
[lesson 3](Comparison.md).

## Keep a number while visiting other movies

**How many movies filled a greater fraction of their room than this one?**

Tuesday's screenings give these inputs.

| Movie | sold | seats |
|---|---:|---:|
| The Last Train to Kiruna | 18 | 20 |
| A Wedding in June | 30 | 100 |

Divide tickets sold by seats available. That gives the fill rates we
want to compare, 90% for *The Last Train to Kiruna* and 30% for *A Wedding in June*.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats
above(value threshold) = count(selected movie where fill > threshold)
show fill, above(fill) by night, movie
```

| Movie on Tuesday | fill | above(fill) |
|---|---:|---:|
| The Last Train to Kiruna | 90% | 0 |
| A Wedding in June | 30% | 1 |

Start on the row for *A Wedding in June*. The call gives `threshold` the
**value** 30%. When you visit *The Last Train to Kiruna*, `fill` becomes 90%
while `threshold` stays at 30%. Only one movie passes the test.

If you wrote `fill > fill` inside the test, both sides would follow
the visit. No movie would ever pass.

[Try a new problem · The bicycle computer →](Practice.md)
