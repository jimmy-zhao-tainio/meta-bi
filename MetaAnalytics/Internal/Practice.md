# The bicycle computer

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

A bicycle computer records total kilometres since installation. You
copied its display on three mornings. **During which interval did you
ride more kilometres per day?**

**Day**

| DayKey |
|---:|
| 1 |
| 3 |
| 8 |

**Logbook**

| id | Taken | Kilometres |
|---:|---:|---:|
| 1 | 1 | 410 |
| 2 | 3 | 470 |
| 3 | 8 | 570 |

`Taken` gives the day of each reading. There is one reading per
recorded day.

## Write the model

Start a new file, `Cycling.mas`. Use the same approach as in
[the ticket sales example](README.md#describe-the-tables).

- Name the model `Cycling`. Describe the two tables above.
- Use `DayKey` as the key of `Day` and `id` as the key of `Logbook`.
- Define `odometer` as the sum of `Logbook.Kilometres`.

Which type should you give `Taken` to connect each reading to its day?

<details>
<summary>Compare your model</summary>

```mas
model Cycling

table Day(key DayKey: Int32)
table Logbook(key id: Int32, Taken: Day, Kilometres: Int64)

odometer = sum(Logbook.Kilometres)
```

In the cinema, the reference and the key were both called `NightID`.
Here they have different names. The type in `Taken: Day` tells By to
look up the value of `Logbook.Taken` in the key column of `Day`,
which is `DayKey`.

</details>

Use `by Logbook.Taken` so that each group contains one reading.
Summing the display across days would count the same kilometres
repeatedly.

## 1. Find the distance

Give each interval's distance on its ending day. Write a measure called
`distance` and a report showing it beside `odometer`. What should the
first row contain?

<details>
<summary>Hint</summary>

Use [the bracket rule](Comparison.md#change-one-role). Change
`Logbook.Taken` for the second reading of `odometer`.

</details>

<details>
<summary>Check the distance</summary>

```mas
distance = odometer - odometer[Logbook.Taken: previous(Logbook.Taken)]
show odometer, distance by Logbook.Taken
```

Day 1 has no earlier reading, so the distance is missing. Day 3 gives
60 km and day 8 gives 100 km.

</details>

## 2. Find the elapsed time

Add a measure called `days`. Use the same difference as before, this
time on the day keys. The expression `one(current(Logbook.Taken))`
gives the key of the single day on the current row.

<details>
<summary>Check the intervals</summary>

```mas
dayNumber = one(current(Logbook.Taken))
days = dayNumber - dayNumber[Logbook.Taken: previous(Logbook.Taken)]
show dayNumber, days by Logbook.Taken
```

The preceding key for day 8 is 3. The intervals last two and five days.

</details>

## 3. Write the comparison once

Keep everything through the definition of `odometer`. Replace the
rest with one function for both differences and a report showing the
reading, elapsed days, distance and kilometres per day. Decide whether
the parameter should be a `measure` or a `value`.

<details>
<summary>Compare your solution</summary>

```mas
elapsed(measure x) = x - x[Logbook.Taken: previous(Logbook.Taken)]
dayNumber = one(current(Logbook.Taken))
days = elapsed(dayNumber)
distance = elapsed(odometer)
pace = distance / days
show odometer, days, distance, pace by Logbook.Taken
```

| Logbook.Taken | odometer | days | distance | pace |
|---:|---:|---:|---:|---:|
| 1 | 410 | — | — | — |
| 3 | 470 | 2 | 60 | 30 |
| 8 | 570 | 5 | 100 | 20 |

The first interval has the higher daily distance. A `measure` parameter
lets `elapsed` evaluate its argument on two different days. A `value`
parameter would keep the reading from the day of the call.

[Complete script with model](Lessons/Cycling.mas)

</details>

## Change the domain

Suppose `Day` now contains every day from 1 through 8, but
`Logbook` still has the same three readings. On day 8, what changes in
`days` and `distance`?

<details>
<summary>Check the effect of the missing reading</summary>

`previous(Logbook.Taken)` now selects day 7. The key exists, so `days` is 1.
There is no reading for day 7, so `distance` and `pace` are missing.
A previous key need not have an observation.

</details>

[← Worked examples](Examples.md) · [Order and time](Language.md#order-and-time) · [Work with the scripts](Local.md)
