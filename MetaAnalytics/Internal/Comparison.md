# 3. Compare two nights

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

Both movies filled a larger share of their seats on Tuesday, yet sales
fell from 84 to 48. The movies also swapped rooms. **How many tickets
would Tuesday's occupancy rates represent with Monday's room assignments?**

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

Continue in `Tickets.mas` from [lesson 2](Totals.md). We'll use
the same occupancy measure, `fill = sold / seats`.

<details>
<summary>Starting here? Copy the model from lesson 2.</summary>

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

fill = sold / seats
show fill by Screening.MovieID across Screening.NightID total

typical = mean(fill by selected Screening.MovieID)
show fill, typical by Screening.NightID
```

</details>

## Change one role

Each row has two **roles** that determine which screenings count.
`Screening.NightID` chooses the night and `Screening.MovieID` chooses
the movie. To compare a movie with itself on the previous night,
change just the night. Append these lines to `Tickets.mas`.

```mas
earlier = fill[Screening.NightID: previous(Screening.NightID)]
gain = fill - earlier
show fill, earlier, gain by Screening.NightID, Screening.MovieID
```

The brackets apply to the expression immediately to their left, `fill`.
Before the colon, `Screening.NightID` names the role to change. After it,
`previous(Screening.NightID)` supplies the preceding key in `Night`.

| Night | Movie | fill | earlier | gain |
|---|---|---:|---:|---:|
| Monday | The Last Train to Kiruna | 80% | — | — |
| Monday | A Wedding in June | 20% | — | — |
| Tuesday | The Last Train to Kiruna | 90% | 80% | +10 pp |
| Tuesday | A Wedding in June | 30% | 20% | +10 pp |

On the last row, `earlier` comes from the **second** row. The row just
above it belongs to a different movie. Reordering the display would
leave `previous(Screening.NightID)` unchanged.

A dash means **missing**. Monday has no predecessor. A zero gain would
mean both rates were known and equal. The table shows changes in
percentage points (pp).

## Change the capacity alone

For the proposed comparison we need Tuesday's `fill` and Monday's
`seats`. Which of those expressions should carry the brackets?

```mas
oldSeats = seats[Screening.NightID: previous(Screening.NightID)]
estimate = fill * oldSeats
show oldSeats, fill, estimate by Screening.NightID, Screening.MovieID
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
| `show estimate by Screening.NightID` | Once for the whole night, after pooling both movies |
| `show sum(estimate by selected Screening.MovieID) by Screening.NightID` | Once per movie, before the products are added |

The second keeps each movie's rate paired with its own previous
capacity. Append this version to `Tickets.mas` to compare it with actual sales.

```mas
sameRooms = sum(estimate by selected Screening.MovieID)
show sold, sameRooms by Screening.NightID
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

What would `(fill * seats)[Screening.NightID: previous(Screening.NightID)]`
measure on the Tuesday row for *A Wedding in June*? Compare it with
`estimate`.

<details>
<summary>Check which operands moved</summary>

The brackets apply to the entire parenthesised product. Both the rate and
the capacity come from Monday, giving **4** tickets. `estimate` moves
only capacity to Monday and keeps Tuesday's rate, giving **6**.

</details>

[← Choose what to average](Totals.md) · [Complete model](Lessons/Festival.mas) · [Next · Worked examples →](Examples.md)
