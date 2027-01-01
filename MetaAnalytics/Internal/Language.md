# By language reference

[By](README.md) · [Tutorial](Tutorial.md) · [Examples](Examples.md) · **Reference** · [DAX and MDX](Translation.md)

[Definitions](#definitions) · [Roles](#roles-and-members) · [Brackets](#brackets) · [Sets and series](#sets-and-series) · [Functions](#functions) · [Order](#order-and-time) · [Reports](#reports) · [Missing values](#missing-values)

[Function index](Operations.md) · [Syntax and precedence](Grammar.md)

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

The following declarations are shared by the examples on this page.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats
```

For the first screening, `fill` gives 80 ÷ 100, or 80%. For both Monday
screenings it gives 84 ÷ 120, or 70%. See [Your first report](Tutorial.md).

## Definitions

| Form | Meaning |
|---|---|
| `analysis Festival` | Name the analysis. |
| `input sold: Number` | Require a numeric input from the model. |
| `role movie: Movie` | Use members of the domain `Movie` in the role `movie`. |
| `vacant = seats - sold` | Name a calculation. |
| `double(measure x) = x * 2` | Define a function with one parameter. |
| `show vacant by night` | Request a report. |

A **model** supplies the things you can count, the ways to group them
and the starting calculations. In the [cinema model](Lessons/Cinema.mas),
one row represents a screening. The model defines `sold` by summing
the ticket counts of the screenings in scope.

A **measure** is a calculation whose result depends on where you read
it. A **value** is a particular result. On Tuesday, `sold` evaluates to
48 for the whole cinema and 18 for *The Last Train to Kiruna*.

Names are case-sensitive. Top-level definitions may refer to later
definitions. Circular references are invalid. A local name hides an
outer name for the duration of its scope.

## Roles and members

A **domain** answers “which keys identify the same thing?” A movie with
key 2 is the same movie whether it appears as a feature or a trailer.
A **member** is one movie in that domain. A **role** determines which
screenings it selects. In [Two uses of the same table](Tables.md),
`Screening.Feature` and `Screening.Trailer` give two roles to `Movie`.

A **cell** is one place in a report. Its **context** is the set of
choices that apply there. The cell for *A Wedding in June* on Tuesday has both a movie
and a night. A total across movies still has a night.

| Expression | Tuesday, A Wedding in June, both movies selected |
|---|---|
| `current(movie)` | The set containing A Wedding in June |
| `one(current(movie))` | The key for A Wedding in June, 2 |
| `selected movie` | The Last Train to Kiruna and A Wedding in June |
| `count(selected movie)` | 2 |
| `sold` | 30 |
| `sold[movie: selected]` | 48 |
| `sold[night: previous(night)]` | 4 |

An empty movie set and a movie with no ticket sales are different. The
second still has a key.

## Brackets

`expression[role: choice]` evaluates the expression with a new choice
for that role. Other roles keep their choices.

| Choice | Effect |
|---|---|
| `sold[movie: selected]` | Restore the movies selected for the request. |
| `sold[movie: all]` | Use every movie available to the query. |
| `sold[movie: others]` | Use the members of the named set `others`. |
| `sold[night: previous(night)]` | Move to the preceding night key. |

A request can select two movies even when the report only displays one.
`selected` restores the selection. `all` can reach beyond it, within the
data the model makes available.

### One change or two

Suppose we want tickets for the most popular movie on the preceding
night. Which night should decide the winner?

| Tickets sold | Monday | Tuesday |
|---|---:|---:|
| The Last Train to Kiruna | 80 | 18 |
| A Wedding in June | 4 | 30 |

```mas
leader = top 1 movie by sold with ties
thenForWinner = sold[night: previous(night)][movie: leader]
winnerThen = sold[movie: leader][night: previous(night)]
show thenForWinner, winnerThen by night
```

With successive brackets, apply the **rightmost** first. Start on Tuesday.

- `thenForWinner` picks Tuesday's leader, *A Wedding in June*, then reads its Monday sales. The answer is **4**.
- `winnerThen` moves to Monday, then picks Monday's leader, *The Last Train to Kiruna*. The answer is **80**.

With several choices in **one** bracket, each choice sees the same
starting context. For example, find the current movie's best night
and the current night's best-selling movie.

```mas
peak = top 1 night by sold with ties
together = sold[night: peak, movie: leader]
show together by night, movie
```

Start at Tuesday's screening of *The Last Train to Kiruna*. Its best night
was Monday. Tuesday's best-selling movie was *A Wedding in June*. At the
intersection we find Monday's screening of that movie, **4** tickets.

Exchanging the two choices inside the bracket gives the same result.
For a change that combines a ranked set and `previous(night)`, use
successive brackets as in the earlier example. The report writer
requires those changes to be separate.

## Sets and series

A **set** chooses members. A **series** gives a reading for each visit.
On Tuesday, the set of movies contains *The Last Train to Kiruna* and
*A Wedding in June*. The series `sold by selected movie` contains 18 and 30.

| Form | Result |
|---|---|
| `selected movie where fill > 50%` | Movies more than half full |
| `top 1 movie by sold with ties` | All movies at the highest sales count |
| `a union b` | Members of either set |
| `a intersect b` | Members common to both |
| `a except b` | Members of `a` outside `b` |
| `a cross b` | Pairs drawn from the two sets |
| `count(a)` | Number of members |
| `one(a)` | The unique member's key, missing unless there is exactly one |
| `sum(sold by movie in a)` | Add one reading for each selected movie that also belongs to `a`. |
| `mean(fill by selected movie)` | Give each known movie rate equal weight. |

Set operations on pairs require the same roles in the same order.
Choosing a set in brackets reads the whole group together. Visiting the
members with `by` lets you calculate separately before combining. See
[What belongs in the total?](Totals.md).

### What changes during a visit?

| Expression | What happens for each member of `a` |
|---|---|
| `sold for m in a` | Bind `m`. Read `sold` in the surrounding cell. |
| `sold[movie: m] for m in a` | Bind `m` and replace the cell's movie with it for this reading. |
| `sold by movie in a` | Visit only members also in the current selection of movies. Read `sold` at each one. |

If `a` is `selected movie`, the last two expressions visit the same movies.
If `a` also contains movies outside that selection, only the explicit
replacement reads them. Other choices, such as the night, still apply.

Naming a series lets you reuse it. With `sales = sold by selected movie`,
`sum(sales)` and `mean(sales)` use the same population. A report can
also read expressions that the model cannot store as measures. For
example, a calculation that counts visits while holding a report cell
fixed needs that cell. Asking to publish it alone produces a diagnostic.

## Functions

```mas
change(measure x) = x - x[night: previous(night)]
```

Write `change(sold)` or `change(x: sold)`. Supply each parameter once.
A positional argument takes its written position. Choose the parameter
kind by what the function should be able to do.

| Parameter | Inside the function |
|---|---|
| `measure x` | Evaluate the argument wherever you read it. |
| `value x` | Keep the number, predicate result or member identities from the call. |
| `set group` | Choose the members again where the set is used. |
| `record r` | Read fields such as `r.full`. |
| `window w` | Apply a compatible time window with `x[w]`. |

A function sees the names in its definition and its parameters.
A caller can supply a threshold as a value and a calculation to test
against it as a measure. See [Keep a number while visiting other movies](Examples.md#keep-a-number-while-visiting-other-movies).

### Records

For each movie on Tuesday, we want to know how many seats remain and
whether the screening sold out. Group the two answers in a record.

```mas
room = {
    spare: seats - sold
    full: spare = 0
}
show room by movie
```

A field becomes available to the following fields. Outside the record,
write `room.spare` and `room.full`. In a report, `show room by movie`
expands the record into columns. With Tuesday selected, the first
column shows 2 and 70 empty seats. Both rows show `false` in the second.

## Order and time

| Question | Form |
|---|---|
| Which movies have the lowest sales? | `bottom 2 movie by sold with ties` |
| How do I name an order? | `order queue = movie by sold desc within night` |
| Which slot does this movie occupy? | `position(queue)` |
| Where does it rank, allowing shared places? | `place(queue)` |
| Which movie's sales are immediately ahead? | `sold[queue - 1]` |
| Which movies occupy the first two slots? | `queue[1..2]` |
| Which movies are at most one slot away? | `queue[-1..+1 relative]` |

Positions start at 1. In a relative range, 0 is the current position.
Ranges include both ends. `within night` restarts the order each night.
An exact cutoff or a positional reading needs a declared input order to
separate equal scores. `with ties` keeps the whole group at the cutoff.
Missing scores follow numeric scores.

`previous(night)` uses the preceding domain key. Calendar calculations
such as `period(calendar.Month, -1)` require a calendar binding.
A day absent from the domain and a day with no reading lead to different
comparisons. Try [The bicycle computer](Practice.md).

## Reports

```mas
show sold, seats, fill by movie across night total
```

A report chooses the output columns and where to evaluate them.
An analysis can request several reports.

| Clause | Use |
|---|---|
| `by movie` | One row per movie. |
| `by night, movie` | A row identified by both keys. |
| `across night` | A column group for each night. |
| `where` | Restrict the members used by the report. |
| `keep` | Decide which rows to display after evaluating a condition. |
| `order` | Set a display order. |
| `subtotal`, `total` | Evaluate the measures again at a broader level. |

A display condition can hide rows whose observations still contribute
to the total. `grouped(movie)` tests whether the displayed cell groups by
movie. A single selected movie can contribute to a total where that test
is false.

## Missing values

`missing x` asks whether a value is absent. `empty group` asks whether
a collection has no members. Zero is a known value.

In the festival analysis, missing capacity or zero capacity gives a
missing fill rate. A known zero sales count and a positive capacity
give a rate of 0%. The first night's change is missing because the
comparison requires a previous night.

[Function index →](Operations.md) · [Syntax and precedence](Grammar.md) · [Worked examples](Examples.md)
