# The bicycle computer

[By](README.md) · [Worked examples](Examples.md) · **Practice** · [Reference](Language.md)

You noted the odometer reading on three mornings. The bicycle computer
reports the cumulative distance in kilometres.

The `Logbook` table contains one row per reading. `Taken` is the day
number and `Kilometres` is the distance on the display.

| id | Taken | Kilometres |
|---:|---:|---:|
| 1 | 1 | 410 |
| 2 | 3 | 470 |
| 3 | 8 | 570 |

**During which interval did you ride more kilometres per day?**

The model uses `Taken` for the `day` role and defines a measure called `odometer`.

```mas
module Cycling

domain Day(key DayKey: Int32)
role day: Day
source Logbook(key id: Int32, Taken: Day, Kilometres: Int64)
    by day = Taken

odometer = sum(Logbook.Kilometres)
```

Each day has exactly one reading, so the sum for day 3 is just 470.
The model contains only the three day keys shown above.

Start a new analysis with the declarations below.

```mas
analysis Cycling

role day: Day
input odometer: Number
```

## 1. Find the distance

Give each interval's distance on its ending day. What should the first
row contain?

<details>
<summary>One way to do it</summary>

```mas
distance = odometer - odometer[day: previous(day)]
show odometer, distance by day
```

Day 3 gives 60 km. Day 8 gives 100 km. On day 1 the previous reading
is missing, so the distance is missing too.

</details>

## 2. Find the time

The interval ending on day 8 lasted five days. How would you get that
number from the day keys? Use `one(current(day))` to get the key on
the current row.

<details>
<summary>One way to do it</summary>

```mas
dayNumber = one(current(day))
days = dayNumber - dayNumber[day: previous(day)]
show dayNumber, days by day
```

The previous key for day 8 is 3. The two intervals last 2 and 5 days.

</details>

## 3. Write the comparison once

You now have two differences. Keep the three declarations at the top of
the analysis and replace everything below them. Write a function for the
repeated part, then divide distance by elapsed days.

<details>
<summary>Compare your analysis with the solution</summary>

```mas
elapsed(measure x) = x - x[day: previous(day)]
dayNumber = one(current(day))
days = elapsed(dayNumber)
distance = elapsed(odometer)
pace = distance / days
show odometer, days, distance, pace by day
```

| Day | Odometer | Days elapsed | Distance | Kilometres per day |
|---:|---:|---:|---:|---:|
| 1 | 410 | — | — | — |
| 3 | 470 | 2 | 60 | 30 |
| 8 | 570 | 5 | 100 | 20 |

The **first interval** has the higher daily distance. The second covers
more ground but takes two and a half times as long.

[Complete script with model](Lessons/Cycling.mas)

</details>

## Change the model

Suppose the model contains every day from 1 to 8, even the days you
took no reading. What would `previous(day)` find on day 8?

<details>
<summary>Check your answer</summary>

Day 7. The calculation would now ask for a missing reading. Choosing
the previous day and choosing the previous day *with an observation*
are different instructions. Always check which days the model supplies.

</details>

[Return to the worked examples](Examples.md) · [Look up roles and members](Language.md#roles-and-members)
