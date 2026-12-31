# 3. What changed?

[By](README.md) · [1. Your first report](Tutorial.md) · [2. Totals](Totals.md) · **3. What changed?**

**How many tickets would Tuesday's fill rates represent in Monday's rooms?**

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

Dividing `sold` by `seats` gives the fill rate for each screening.

| Screening | Night | Movie | sold | seats | fill |
|---:|---|---|---:|---:|---:|
| 1 | Monday | The Last Train to Kiruna | 80 | 100 | 80% |
| 2 | Monday | A Wedding in June | 4 | 20 | 20% |
| 3 | Tuesday | The Last Train to Kiruna | 18 | 20 | 90% |
| 4 | Tuesday | A Wedding in June | 30 | 100 | 30% |

Sales fell from 84 tickets to 48. To explain the difference, we'll
change the fill rates first, then swap the rooms.

## Look back one night

Start with the same two measures, both roles and the definition of
`fill` from [lesson 2](Totals.md). The new calculation begins at
`earlier`.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats
earlier = fill[night: previous(night)]
gain = fill - earlier
show fill, earlier, gain by night, movie
```

| Night and movie | fill | earlier | gain |
|---|---:|---:|---:|
| Monday, The Last Train to Kiruna | 80% | — | — |
| Monday, A Wedding in June | 20% | — | — |
| Tuesday, The Last Train to Kiruna | 90% | 80% | +10 points |
| Tuesday, A Wedding in June | 30% | 20% | +10 points |

Find the Tuesday screening of *A Wedding in June*. To read `earlier`, look up
Monday's screening of the same movie. Moving up one row would give you
*The Last Train to Kiruna* instead. The brackets change only the night.

Monday has no previous night in the model. The dash means **missing**.
A zero in the gain column would mean the fill rate stayed the same.

## Bring back just the room size

Now move the brackets. We want to keep Tuesday's rate and borrow
Monday's capacity.

```mas
oldSeats = seats[night: previous(night)]
estimate = fill * oldSeats
show oldSeats, fill, estimate by night, movie
```

Here are the two Tuesday rows.

| Movie | oldSeats | fill | estimate |
|---|---:|---:|---:|
| The Last Train to Kiruna | 100 | 90% | 90 |
| A Wedding in June | 20 | 30% | 6 |

This is a way to account for the difference. It assumes the same
fractions would apply in the other rooms. We have no observations of
how many people would actually have bought tickets there.

## Add the estimates

```mas
sameRooms = sum(estimate by selected movie)
show sold, sameRooms by night
```

| Night | sold | sameRooms |
|---|---:|---:|
| Monday | 84 | — |
| Tuesday | 48 | 96 |

With Monday's rooms, the higher fill rates account for **12 more tickets**
(84 to 96). Changing the allocation at those rates accounts for **48 fewer**
(96 to 48). Together that gives the drop of **36** we set out to explain.

## Why does the placement of `by` matter?

What would happen if we showed `estimate` directly by night,
without first calculating it for each movie?

<details>
<summary>Check your answer</summary>

At Tuesday's total, `fill` is 40% and `oldSeats` is 120.
Their product is **48**. We lost the fact that *The Last Train to Kiruna*
had the large room on Monday. Reading the product separately for each
movie keeps each rate with its own room size and gives **96**.

</details>

You can now read the last line of the [whole analysis](Lessons/Festival.mas)
backwards. The report asks for `sameRooms`. That measure sums the
estimates. Each estimate uses a fill rate here and a capacity one night
earlier. Every change of question has a place in the expression.

[← Totals](Totals.md) · [Next · Try the worked examples →](Examples.md) · [See the DAX and MDX](Translation.md)
