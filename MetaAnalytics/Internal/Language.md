# By language reference

[By](README.md) · **Reference** · [Function index](Operations.md) · [Syntax and precedence](Grammar.md) · [DAX and MDX](Translation.md)

[Definitions](#definitions) · [Roles](#roles-and-members) · [Reports](#reports) · [Sets and series](#sets-and-series) · [Brackets](#brackets) · [Functions](#functions) · [Order](#order-and-time) · [Missing values](#missing-values)

## Definitions

A **model** describes the tables a report uses and defines the calculations
available to it. A **measure** is a calculation. A **value** is the result
of evaluating it for a particular choice of rows.

The examples on this page use the [festival dataset](README.md#the-data).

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

Use the following definitions at the start of the file. The examples
below build on them.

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

| Declaration | Meaning |
|---|---|
| `model Festival` | Name the model. |
| `table Movie(key MovieID: Int32, Title: String)` | A movie has an integer key and a text title. |
| `MovieID: Movie` in `Screening` | Use the key of `Movie` to identify the movie at each screening. |
| `sold = sum(Screening.Tickets)` | Add the ticket counts for the screenings in the current group. |
| `fill = sold / seats` | Define a new measure using two existing measures. |
| `double(measure x) = x * 2` | Define a function with one parameter. |
| `show fill by Screening.NightID` | Request one occupancy rate per night. |

Names are case-sensitive. A calculation can refer to a definition
that appears later. Circular references are invalid. A local name
hides an outer name for the duration of its scope.

## Roles and members

The **domain** of a movie reference consists of the movies available
for selection. Each movie is a **member**, identified by its key.
The two screenings with `MovieID` 2 refer to the same movie,
*A Wedding in June*.

A **role** determines how a choice of movie affects the screenings
included in a calculation. Here `Screening.MovieID` connects each
screening to the film being shown. The [trailer example](Tables.md#choose-a-reference)
uses two references to the same table. Choosing the movie as a feature
and choosing it as a trailer select different screenings.

A cell's **context** determines which members contribute to its value.
The report selection sets the starting scope. Rows and columns narrow it
for each cell. A calculation can change it again.

Suppose both movies are selected. On the Tuesday row for *A Wedding in
June* in a report grouped by `Screening.NightID, Screening.MovieID`, the following expressions
have different scopes.

| Expression | Result |
|---|---|
| `current(Screening.MovieID)` | A set containing *A Wedding in June* |
| `one(current(Screening.MovieID))` | Its key, 2 |
| `selected Screening.MovieID` | The two selected movies |
| `count(selected Screening.MovieID)` | 2 |
| `sold` | 30 |
| `sold[Screening.MovieID: selected]` | 48 |
| `sold[Screening.NightID: previous(Screening.NightID)]` | 4 |

## Reports

```mas
show sold, seats, fill by Screening.MovieID across Screening.NightID total
```

Each `show` requests a separate report. The list before the first
clause controls the values to display. In this example the three measures
are evaluated for every combination of movie and night, then again for
each night's total.

| Clause | Effect |
|---|---|
| `by Screening.MovieID` | One row per movie. |
| `by Screening.NightID, Screening.MovieID` | One row per combination of keys. |
| `across Screening.NightID` | Use night as a column axis. The result carries the night key on each row. |
| `where Screening.NightID in 1..2` | Limit the column axis to an inclusive range of integer keys. |
| `keep sold > 20` | Show a detail cell only if its sales exceed 20. Totals retain the full group. |
| `order Screening.MovieID by sold desc` | Sort the innermost row role by a displayed measure. Supply an input order to break ties. |
| `subtotal Screening.NightID` | With `by Screening.NightID, Screening.MovieID`, keep the night key and evaluate again across movies. |
| `total` | Drop all row keys and evaluate again at each column key. |

The examples in the table are alternatives. For a matrix, use distinct
role names with integer keys and give each displayed calculation a name.
With several row roles, specify the immediate parent when sorting, as in
`order Screening.MovieID by sold desc within Screening.NightID` for `by Screening.NightID, Screening.MovieID`.

The [matrix in lesson 2](Totals.md#put-nights-in-columns) shows the
query rows and their layout on the page. `grouped(Screening.MovieID)` asks whether
the cell still identifies a movie. It is false on the total even if
only one movie passes `keep`.

An application can supply a list of keys for a single row role
(`SelectedKeys`). It can also supply separate integer selections by role
(`RoleSelections`). For example, a report with one row role and one
`across` role can select different keys for each. The latter option
requires a member report without nested rows, a row set or a separate
matrix calculation. See [two requests for the same movie](Examples.md#share-of-the-audience).

## Sets and series

A **set** specifies members. A **series** contains a value for each
member visited. For Tuesday, `selected Screening.MovieID` is a set of movies.
`sold by selected Screening.MovieID` is a series containing 18 and 30.

In the forms below, `a` and `b` stand for compatible sets. A named set can
be defined with an expression such as `others = (selected Screening.MovieID) except current(Screening.MovieID)`.

| Form | Result |
|---|---|
| `selected Screening.MovieID where fill > 50%` | Selected movies with more than half their seats sold |
| `top 1 Screening.MovieID by sold with ties` | All movies tied for the highest sales count |
| `a union b` | Members in either set |
| `a intersect b` | Members common to both sets |
| `a except b` | Members of `a` outside `b` |
| `Screening.NightID cross Screening.MovieID` | Pairs of members from two distinct roles |
| `count(a)` | Number of members |
| `one(a)` | Key of the only member, missing unless there is exactly one |
| `sum(sold by Screening.MovieID in a)` | Sum of the sales totals for selected movies that also belong to `a` |
| `mean(fill by selected Screening.MovieID)` | Mean of the known occupancy rates, one per movie |

For `cross`, give two distinct role names. Operations that combine two
sets of pairs require the same roles in the same order. Reports that
read a set of pairs require a summary without member axes.
Compare `fill[Screening.MovieID: selected]` with `mean(fill by selected Screening.MovieID)`.
The first divides once for the selected group. The second divides for
each movie before averaging the results. See [lesson 2](Totals.md).

You can name a series and use it in more than one calculation.
With `sales = sold by selected Screening.MovieID`, both `sum(sales)` and
`mean(sales)` read the same movie totals.

### What changes during a visit?

Suppose both movies are selected. Look at the Tuesday cell for
*A Wedding in June*. Here `sold` is 30. Let `a` be `selected Screening.MovieID`.
Read `for m in a` as “give each movie in `a` the temporary name `m`
in turn.” Only the expression to the left of `for` can use that name.

| Expression | What changes on each visit | Values in movie key order |
|---|---|---|
| `sold for m in a` | Only `m` changes. The expression `sold` never uses it. | 30, 30 |
| `sold[Screening.MovieID: m] for m in a` | The brackets choose `m` as the movie for this reading of `sold`. | 18, 30 |
| `sold by Screening.MovieID in a` | Read `sold` at each selected movie that also belongs to `a`. | 18, 30 |

Tuesday stays in effect in all three expressions. The last two agree
here because `a` contains exactly the selected movies. If `a` also
includes a movie outside that selection, the brackets can choose it.
`by Screening.MovieID in a` can only narrow the selection.

This distinction also matters when you save a calculation for use
outside the report. `sum(sold for m in a)` needs the original cell's
value on every visit. By can generate that report, but rejects a
request to publish that calculation alone as a model measure.

An expression can also return the movie itself. See
[three ways to return the same movies](Tables.md#keep-the-reference).

## Brackets

`expression[role: choice]` evaluates the expression with a new choice
for the named role. Other roles retain their current choices.

| Expression | Effect |
|---|---|
| `sold[Screening.MovieID: selected]` | Restore the movie selection for the request. |
| `sold[Screening.MovieID: all]` | Use every movie available to the query. |
| `sold[Screening.MovieID: others]` | Use the named set `others` defined above. |
| `sold[Screening.NightID: previous(Screening.NightID)]` | Move to the preceding night key. |

### One change or two

**Whose Monday sales do we want, Monday's leader or Tuesday's?**
Changing the order of two brackets changes the answer.

| Tickets sold | Monday | Tuesday |
|---|---:|---:|
| The Last Train to Kiruna | 80 | 18 |
| A Wedding in June | 4 | 30 |

```mas
leader = top 1 Screening.MovieID by sold with ties
thenForWinner = sold[Screening.NightID: previous(Screening.NightID)][Screening.MovieID: leader]
winnerThen = sold[Screening.MovieID: leader][Screening.NightID: previous(Screening.NightID)]
show thenForWinner, winnerThen by Screening.NightID
```

With successive brackets, apply the **rightmost** first. Start on Tuesday.

| Measure | First change | Second change | Result |
|---|---|---|---:|
| `thenForWinner` | Choose Tuesday's leader, *A Wedding in June* | Move to Monday | 4 |
| `winnerThen` | Move to Monday | Choose Monday's leader, *The Last Train to Kiruna* | 80 |

With several choices in **one bracket**, each choice sees the same
starting context. Keep the definition of `leader` and add these lines.

```mas
peak = top 1 Screening.NightID by sold with ties
together = sold[Screening.NightID: peak, Screening.MovieID: leader]
show together by Screening.NightID, Screening.MovieID
```

Start at Tuesday's screening of *The Last Train to Kiruna*. Its best
night was Monday. Tuesday's best-selling movie was *A Wedding in June*.
Their intersection gives Monday's sales of that movie, **4** tickets.

Swapping the choices within the bracket leaves the result unchanged.
For a ranked set combined with `previous(Screening.NightID)`, the report writer
requires separate brackets as in the first example.

## Functions

```mas
change(measure x) = x - x[Screening.NightID: previous(Screening.NightID)]
```

Write `change(sold)` or `change(x: sold)`. Supply each parameter once.
A positional argument binds by position. Choose the parameter
kind by what the function should be able to do.

| Parameter | Inside the function |
|---|---|
| `measure x` | Evaluate the argument wherever you read it. |
| `value x` | Keep the number, predicate result or member identities from the call. |
| `set group` | Choose the members again where the set is used. |
| `record r` | Read fields such as `r.full` in the record below. |
| `window w` | Apply a compatible time window with `x[w]`. |

A function sees its parameters and the names in scope at its definition.
A caller can supply a threshold as a value and a calculation to test
against it as a measure. See [Keep a number while visiting other movies](Examples.md#keep-a-number-while-visiting-other-movies).

### Records

A record groups several named results. This report gives the remaining
seats and a sold-out flag for each combination of night and movie.

```mas
room = {
    spare: seats - sold
    full: spare = 0
}
show room by Screening.NightID, Screening.MovieID
```

Later fields can use the names of earlier fields. In `full: spare = 0`,
`=` tests equality. The outer `room =` defines a name. Outside the
record, write `room.spare` and `room.full`. A report expands `room`
into those two columns. Here the guide writes the logical values as
`true` and `false`.

| Screening.NightID | Screening.MovieID | room.spare | room.full |
|---:|---:|---:|---|
| 1 | 1 | 20 | false |
| 1 | 2 | 16 | false |
| 2 | 1 | 2 | false |
| 2 | 2 | 70 | false |

## Order and time

A named order lets a calculation compare movies. The report can still
display them in key order. Try this example with the declarations above.

```mas
order queue = Screening.MovieID by sold desc within Screening.NightID
rankBySales = place(queue)
show sold, rankBySales by Screening.NightID, Screening.MovieID
```

| Screening.NightID | Screening.MovieID | sold | rankBySales |
|---:|---:|---:|---:|
| 1 | 1 | 80 | 1 |
| 1 | 2 | 4 | 2 |
| 2 | 1 | 18 | 2 |
| 2 | 2 | 30 | 1 |

On Tuesday the last row has first place. `within Screening.NightID` restarts the
ranking for each night, so the report must supply a night axis.

| Question | Form |
|---|---|
| Which movies have the lowest sales? | `bottom 2 Screening.MovieID by sold with ties` |
| How do I name an order? | `order queue = Screening.MovieID by sold desc within Screening.NightID` |
| Which slot does this movie occupy? | `position(queue)` |
| Where does it rank, allowing shared places? | `place(queue)` |
| Which movie's sales are immediately ahead? | `sold[queue - 1]` |
| Which movies occupy the first two slots? | `queue[1..2]` |
| Which movies are at most one slot away? | `queue[-1..+1 relative]` |

`place(queue)` uses only the declared sort keys. A position, a neighbour,
a slice or an exact cutoff also requires an **input order** supplied by
the application. It assigns a separate slot to each tied movie. The
binding is required even if today's scores are all different.
`with ties` keeps the whole group at the cutoff.

Positions start at 1. In a relative range, 0 is the current position.
Ranges include both ends. Missing scores follow numeric scores.

`previous(Screening.NightID)` selects the greatest integer key below the current one.
The order of the rows on screen has no effect. Calendar calculations
such as `period(calendar.Month, -1)` require a calendar binding.
See [the bicycle computer](Practice.md#change-the-domain) for the effect of
adding a day with no observation.

## Missing values

`missing x` asks whether a value is absent. `empty group` asks whether
a collection contains no items. Zero is a known value. A movie with no
ticket sales still has a key.

| Situation | Result |
|---|---|
| `sold` is zero and `seats` is positive | `fill` is 0% |
| Either input is missing, or `seats` is zero | `fill` is missing |
| The current night is the first key | `sold[Screening.NightID: previous(Screening.NightID)]` is missing |

For supported operations, [`observe`](Operations.md#diagnostics)
distinguishes a missing input from a failed calculation.

[Function index](Operations.md) · [Syntax and precedence](Grammar.md) · [Worked examples](Examples.md)
