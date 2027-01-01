# The bicycle computer

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

A bicycle computer records total kilometres since installation. You
copied its display on three mornings. **During which interval did you
ride more kilometres per day?**

**Logbook**

| id | Taken | Kilometres |
|---:|---:|---:|
| 1 | 1 | 410 |
| 2 | 3 | 470 |
| 3 | 8 | 570 |

`Taken` is a day number. There is one reading per recorded day.

## Write the model

Start a new file, `Cycling.mas`. Write the model and the declarations
for its analysis before looking at the solution.

- Name the model `Cycling`. Give the `Day` domain an integer key named
  `DayKey`. Its members are the three days with readings, 1, 3 and 8.
- Describe `Logbook` using the column names above. Use `id` as the key
  of a reading. Connect the role `day` to the column that identifies
  the day of the reading.
- Define `odometer` as a sum of `Kilometres`. Start the analysis with
  the role and the numeric input it needs.

Which side of the source's `=` sign takes `Taken`? Where does `DayKey`
appear?

<details>
<summary>Compare your model and analysis declarations</summary>

```mas
module Cycling

domain Day(key DayKey: Int32)
role day: Day
source Logbook(key id: Int32, Taken: Day, Kilometres: Int64)
    by day = Taken

odometer = sum(Logbook.Kilometres)
```

In the cinema, both the domain key and the source column were called
`NightID`. Here they have different names. `DayKey` belongs to `Day`.
`Taken: Day` says what the source column contains. In `by day = Taken`,
the role goes on the left and the **source column** on the right.

The analysis uses `Day` again. It need not mention either key name.

```mas
analysis Cycling

role day: Day
input odometer: Number
```

</details>

Use `by day` so that each group contains one reading. Summing the
display across days would count the same kilometres repeatedly.

## 1. Find the distance

Give each interval's distance on its ending day. Write a measure called
`distance` and a report showing it beside `odometer`. What should the
first row contain?

<details>
<summary>Hint</summary>

Use [the bracket rule](Comparison.md#change-one-role). The role is
`day` and the measure to shift is `odometer`.

</details>

<details>
<summary>Check the distance</summary>

```mas
distance = odometer - odometer[day: previous(day)]
show odometer, distance by day
```

Day 1 has no earlier reading, so the distance is missing. Day 3 gives
60 km and day 8 gives 100 km.

</details>

## 2. Find the elapsed time

Add a measure called `days`. Use the same difference as before, this
time on the day keys. The expression `one(current(day))` gives the key
of the single day on the current row.

<details>
<summary>Check the intervals</summary>

```mas
dayNumber = one(current(day))
days = dayNumber - dayNumber[day: previous(day)]
show dayNumber, days by day
```

The preceding key for day 8 is 3. The intervals last two and five days.

</details>

## 3. Write the comparison once

Rewrite the analysis with one function for both differences. Keep the
model unchanged. Use the function to report the reading, elapsed
days, distance and kilometres per day. Decide whether the parameter
should be a `measure` or a `value`.

<details>
<summary>Compare your complete analysis</summary>

```mas
analysis Cycling

role day: Day
input odometer: Number

elapsed(measure x) = x - x[day: previous(day)]
dayNumber = one(current(day))
days = elapsed(dayNumber)
distance = elapsed(odometer)
pace = distance / days
show odometer, days, distance, pace by day
```

| day | odometer | days | distance | pace |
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

Suppose the domain now contains every day from 1 through 8, but the
logbook still has the same three readings. On day 8, what changes in
`days` and `distance`?

<details>
<summary>Check the effect of the missing reading</summary>

`previous(day)` now selects day 7. The key exists, so `days` is 1.
There is no reading for day 7, so `distance` and `pace` are missing.
A previous key need not have an observation.

</details>

[← Two uses of the same table](Tables.md) · [Order and time](Language.md#order-and-time) · [Work with the scripts](Local.md)
