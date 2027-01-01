# 3. Compare two nights

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

Both movies filled a larger share of their seats on Tuesday, yet sales
fell from 84 to 48. The movies also swapped rooms. **How many tickets
would Tuesday's occupancy rates represent with Monday's room assignments?**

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

Use these lines with the [model definition](README.md#the-model).
If you followed lesson 2, you already have them.

```mas
analysis Festival

input sold: Number
input seats: Number
role night: Night
role movie: Movie

fill = sold / seats
```

</details>

## Change one role

Keep `fill = sold / seats` from [lesson 2](Totals.md). Append these lines.

```mas
earlier = fill[night: previous(night)]
gain = fill - earlier
show fill, earlier, gain by night, movie
```

The brackets change the night for the expression immediately to their
left. `previous(night)` chooses the preceding key in the night domain.
The movie stays fixed.

| Night | Movie | fill | earlier | gain |
|---|---|---:|---:|---:|
| Monday | The Last Train to Kiruna | 80% | — | — |
| Monday | A Wedding in June | 20% | — | — |
| Tuesday | The Last Train to Kiruna | 90% | 80% | +10 pp |
| Tuesday | A Wedding in June | 30% | 20% | +10 pp |

On the last row, `earlier` comes from the **second** row. The row just
above it belongs to a different movie. Reordering the display would
leave `previous(night)` unchanged.

A dash means **missing**. Monday has no predecessor. A zero gain would
mean both rates were known and equal. The table shows changes in
percentage points (pp).

## Change the capacity alone

For the proposed comparison we need Tuesday's `fill` and Monday's
`seats`. Which of those expressions should carry the brackets?

```mas
oldSeats = seats[night: previous(night)]
estimate = fill * oldSeats
show oldSeats, fill, estimate by night, movie
```

The Tuesday rows give the two estimates.

| Movie | oldSeats | fill | estimate |
|---|---:|---:|---:|
| The Last Train to Kiruna | 100 | 90% | 90 |
| A Wedding in June | 20 | 30% | 6 |

## Keep the movie in the calculation

The cinema needs one result per night. Compare where the multiplication
happens in these two reports.

| Expression | When does the multiplication happen? |
|---|---|
| `show estimate by night` | Once for the whole night, after pooling both movies |
| `show sum(estimate by selected movie) by night` | Once per movie, before the products are added |

The second keeps each movie's rate paired with its own previous
capacity. Append this version to the analysis to compare it with actual sales.

```mas
sameRooms = sum(estimate by selected movie)
show sold, sameRooms by night
```

| Night | sold | sameRooms |
|---|---:|---:|
| Monday | 84 | — |
| Tuesday | 48 | 96 |

Grouping by night alone gives **48** on Tuesday. It loses the room
assignments. Calculating per movie first gives **96**, assuming
Tuesday’s rates would hold in Monday’s rooms. The data alone cannot
tell us how many tickets people would actually have bought.

## Move the brackets

What would `(fill * seats)[night: previous(night)]` measure on the
Tuesday row for *A Wedding in June*? Compare it with `estimate`.

<details>
<summary>Check which operands moved</summary>

The brackets apply to the entire parenthesised product. Both the rate and
the capacity come from Monday, giving **4** tickets. `estimate` moves
only capacity to Monday and keeps Tuesday's rate, giving **6**.

</details>

[← Choose what to average](Totals.md) · [Complete analysis](Lessons/Festival.mas) · [Next · Worked examples →](Examples.md)
