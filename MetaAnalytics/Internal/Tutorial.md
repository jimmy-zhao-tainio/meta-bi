# 1. Your first report

[By](README.md) · **Tutorial** · [Examples](Examples.md) · [Reference](Language.md) · [DAX and MDX](Translation.md)

**How many tickets did the cinema sell each night?**

The festival has two screens. One seats 100 people, the other 20.
Each movie plays once a night. On Tuesday the movies swap screens.

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

## Connect the columns to the report

We want the sum of `Tickets` for each `NightID`. The [cinema model](Lessons/Cinema.mas)
lets us refer to the calculation as `sold` and the grouping as `night`.

```mas
module Festival

domain Movie(key MovieID: Int32)
domain Night(key NightID: Int32)
role movie: Movie
role night: Night

source Screening(
    key id: Int32,
    MovieID: Movie, Movie: String,
    NightID: Night, Night: String,
    Tickets: Int64, Capacity: Int64
) by movie = MovieID, night = NightID

sold = sum(Screening.Tickets)
seats = sum(Screening.Capacity)
```

Two lines supply what we need for this report.

- `sold = sum(Screening.Tickets)` defines a **measure** called `sold`.
  It sums the ticket counts for whichever screenings the report selects.
- `by movie = MovieID, night = NightID` connects the model’s **roles** to
  the columns of `Screening`. We’ll use `night` to group by `NightID`.

## Write a report

Start an analysis called `Festival`. Declare `sold` as a numeric input
and `night` as a role drawn from the model’s `Night` domain. Then
request a report with `show`. The tables below include the names
beside the keys returned by the reports.

```mas
analysis Festival

input sold: Number
role night: Night

show sold by night
```

| NightID | Night | sold |
|---:|---|---:|
| 1 | Monday | 84 |
| 2 | Tuesday | 48 |

The grouping belongs to `show`. You can reuse `sold` in another
report without changing its definition.

## Name a calculation

How many seats were left empty? Ask the model for one more number,
`seats`, and give the difference a name.

```mas
analysis Festival

input sold: Number
input seats: Number
role night: Night

vacant = seats - sold
show seats, sold, vacant by night
```

| NightID | Night | seats | sold | vacant |
|---:|---|---:|---:|---:|
| 1 | Monday | 120 | 84 | 36 |
| 2 | Tuesday | 120 | 48 | 72 |

The line with `=` defines a **measure**, a calculation you can use
wherever you need a number. The commas in `show` put three numbers
side by side.

## Try changing the rows

Which movie left more seats empty over the whole festival?

Add this declaration just below `role night: Night`.

```mas
role movie: Movie
```

Now replace the last line. Leave `vacant` alone.

```mas
show seats, sold, vacant by movie
```

<details>
<summary>Check your answer</summary>

| MovieID | Movie | seats | sold | vacant |
|---:|---|---:|---:|---:|
| 1 | The Last Train to Kiruna | 120 | 98 | 22 |
| 2 | A Wedding in June | 120 | 34 | 86 |

*The Last Train to Kiruna* left 20 seats empty on Monday and 2 on
Tuesday. *A Wedding in June* left 16 and 70. Both reports account for
the same 108 empty seats.

</details>

## Keep the question, change the view

We now know **how many** seats were empty. To compare a movie in the
small room with one in the large room, we need to know **what fraction**
of the room it filled.

[Next · What belongs in the total? →](Totals.md)

[All three lessons in one script](Lessons/Festival.mas)
