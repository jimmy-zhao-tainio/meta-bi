# By language reference

[By](README.md) · **Reference** · [Function index](Operations.md) · [Syntax and precedence](Grammar.md) · [DAX and MDX](Translation.md)

[Definitions](#definitions) · [Roles](#roles-and-members) · [Reports](#reports) · [Sets and series](#sets-and-series) · [Brackets](#brackets) · [Functions](#functions) · [Order](#order-and-time) · [Missing values](#missing-values)

## Definitions

A **model** describes sources, their relationships and the calculations
they supply. A **measure** is a calculation. A **value** is the result
of evaluating it in a particular context.

The [table form](Tables.md) puts data definitions and reports under
one `model` header. The examples on this page separate the model
(`module`) and the questions asked of it (`analysis`). When both appear
in a file, `module` comes first and the two names must match exactly.
An application can also supply the inputs to a separate analysis.

**Screening**

| id | MovieID | Movie | NightID | Night | Tickets | Capacity |
|---:|---:|---|---:|---|---:|---:|
| 1 | 1 | The Last Train to Kiruna | 1 | Monday | 80 | 100 |
| 2 | 2 | A Wedding in June | 1 | Monday | 4 | 20 |
| 3 | 1 | The Last Train to Kiruna | 2 | Tuesday | 18 | 20 |
| 4 | 2 | A Wedding in June | 2 | Tuesday | 30 | 100 |

<details>
<summary>Model definition for these four screenings</summary>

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

</details>

The following analysis supplies the names for the examples on this
page. `sold` sums `Screening.Tickets` and `seats` sums `Screening.Capacity`.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night

fill = sold / seats
```

| Declaration | Meaning |
|---|---|
| `module Festival` | Begin the model definition named `Festival`. |
| `analysis Festival` | Begin an analysis for `Festival`. |
| `input sold: Number` | Declare a numeric input. Here its name matches a model measure. |
| `role movie: Movie` | Give the analysis a role named `movie` for the domain `Movie`. |
| `fill = sold / seats` | Define a measure in the analysis. |
| `double(measure x) = x * 2` | Define a function with one parameter. |
| `show fill by night` | Request a report. |

Names are case-sensitive. An analysis can refer to a definition that
appears later. Circular references are invalid. A local name hides
an outer name for the duration of its scope.

## Roles and members

A **domain** determines which keys identify the same thing. Two
screenings with `MovieID` 2 share one **member** of `Movie`, *A Wedding
in June*. A **role** determines how choosing that movie affects the
screenings in a calculation. Choosing it as the feature and choosing it
as the trailer answer [different questions](Tables.md#choose-a-reference).

In `role movie: Movie` the lower-case name belongs to the section that
declares it. The upper-case name identifies the domain. This naming
convention makes the two easy to distinguish.

In the model, `by movie = MovieID` links the role to a source column.
In a report, `by movie` asks for a row per movie. A `module` allows one
role per domain. An `analysis` can use several roles for the same domain.
The application can supply their relationships or the analysis can
save them with [`apply`](Grammar.md#applying-a-role). In a `model`,
each column typed with another table's name already supplies a role.

A measure such as `sold` is available by name when the analysis and
model are together. Writing `input sold: Number` also makes the
dependency visible when you read the analysis on its own. Model roles
have a different scope. Declare the roles you use in the analysis even
if the model uses exactly the same names.

A cell's **context** determines which members contribute to its value.
The report selection sets the starting scope. Rows and columns narrow it
for each cell. A calculation can change it again.

Suppose both movies are selected. On the Tuesday row for *A Wedding in
June* in a report grouped by `night, movie`, the following expressions
have different scopes.

| Expression | Result |
|---|---|
| `current(movie)` | A set containing *A Wedding in June* |
| `one(current(movie))` | Its key, 2 |
| `selected movie` | The two selected movies |
| `count(selected movie)` | 2 |
| `sold` | 30 |
| `sold[movie: selected]` | 48 |
| `sold[night: previous(night)]` | 4 |

## Reports

```mas
show sold, seats, fill by movie across night total
```

Each `show` requests a separate report. The list before the first
clause controls the values to display. In this example the three measures
are evaluated for every combination of movie and night, then again for
each night's total.

| Clause | Effect |
|---|---|
| `by movie` | One row per movie. |
| `by night, movie` | One row per combination of keys. |
| `across night` | Use night as a column axis. The result carries the night key on each row. |
| `where night in 1..2` | Limit the column axis to an inclusive range of integer keys. |
| `keep sold > 20` | Show a detail cell only if its sales exceed 20. Totals retain the full group. |
| `order movie by sold desc` | Sort the innermost row role by a displayed measure. Supply an input order to break ties. |
| `subtotal night` | With `by night, movie`, keep the night key and evaluate again across movies. |
| `total` | Drop all row keys and evaluate again at each column key. |

The examples in the table are alternatives. For a matrix, use distinct
role names with integer keys and give each displayed calculation a name.
With several row roles, specify the immediate parent when sorting, as in
`order movie by sold desc within night` for `by night, movie`.

The [matrix in lesson 2](Totals.md#put-nights-in-columns) shows the
query rows and their layout on the page. `grouped(movie)` asks whether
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
member visited. For Tuesday, `selected movie` is a set of movies.
`sold by selected movie` is a series containing 18 and 30.

In the forms below, `a` and `b` stand for compatible sets. A named set can
be defined with an expression such as `others = (selected movie) except current(movie)`.

| Form | Result |
|---|---|
| `selected movie where fill > 50%` | Selected movies with more than half their seats sold |
| `top 1 movie by sold with ties` | All movies tied for the highest sales count |
| `a union b` | Members in either set |
| `a intersect b` | Members common to both sets |
| `a except b` | Members of `a` outside `b` |
| `night cross movie` | Pairs of members from two distinct roles |
| `count(a)` | Number of members |
| `one(a)` | Key of the only member, missing unless there is exactly one |
| `sum(sold by movie in a)` | Sum of the sales totals for selected movies that also belong to `a` |
| `mean(fill by selected movie)` | Mean of the known occupancy rates, one per movie |

For `cross`, give two distinct role names. Operations that combine two
sets of pairs require the same roles in the same order. Reports that
read a set of pairs require a summary without member axes.
Compare `fill[movie: selected]` with `mean(fill by selected movie)`.
The first divides once for the selected group. The second divides for
each movie before averaging the results. See [lesson 2](Totals.md).

You can name a series and use it in more than one calculation.
With `sales = sold by selected movie`, both `sum(sales)` and
`mean(sales)` read the same movie totals.

### What changes during a visit?

Suppose both movies are selected. Look at the Tuesday cell for
*A Wedding in June*. Here `sold` is 30. Let `a` be `selected movie`.
Read `for m in a` as “give each movie in `a` the temporary name `m`
in turn.” Only the expression to the left of `for` can use that name.

| Expression | What changes on each visit | Values in movie key order |
|---|---|---|
| `sold for m in a` | Only `m` changes. The expression `sold` never uses it. | 30, 30 |
| `sold[movie: m] for m in a` | The brackets choose `m` as the movie for this reading of `sold`. | 18, 30 |
| `sold by movie in a` | Read `sold` at each selected movie that also belongs to `a`. | 18, 30 |

Tuesday stays in effect in all three expressions. The last two agree
here because `a` contains exactly the selected movies. If `a` also
includes a movie outside that selection, the brackets can choose it.
`by movie in a` can only narrow the selection.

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
| `sold[movie: selected]` | Restore the movie selection for the request. |
| `sold[movie: all]` | Use every movie available to the query. |
| `sold[movie: others]` | Use the named set `others` defined above. |
| `sold[night: previous(night)]` | Move to the preceding night key. |

### One change or two

**Whose Monday sales do we want, Monday's leader or Tuesday's?**
Changing the order of two brackets changes the answer.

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

| Measure | First change | Second change | Result |
|---|---|---|---:|
| `thenForWinner` | Choose Tuesday's leader, *A Wedding in June* | Move to Monday | 4 |
| `winnerThen` | Move to Monday | Choose Monday's leader, *The Last Train to Kiruna* | 80 |

With several choices in **one bracket**, each choice sees the same
starting context. Keep the definition of `leader` and add these lines.

```mas
peak = top 1 night by sold with ties
together = sold[night: peak, movie: leader]
show together by night, movie
```

Start at Tuesday's screening of *The Last Train to Kiruna*. Its best
night was Monday. Tuesday's best-selling movie was *A Wedding in June*.
Their intersection gives Monday's sales of that movie, **4** tickets.

Swapping the choices within the bracket leaves the result unchanged.
For a ranked set combined with `previous(night)`, the report writer
requires separate brackets as in the first example.

## Functions

```mas
change(measure x) = x - x[night: previous(night)]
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
show room by night, movie
```

Later fields can use the names of earlier fields. In `full: spare = 0`,
`=` tests equality. The outer `room =` defines a name. Outside the
record, write `room.spare` and `room.full`. A report expands `room`
into those two columns. Here the guide writes the logical values as
`true` and `false`.

| night | movie | room.spare | room.full |
|---:|---:|---:|---|
| 1 | 1 | 20 | false |
| 1 | 2 | 16 | false |
| 2 | 1 | 2 | false |
| 2 | 2 | 70 | false |

## Order and time

A named order lets a calculation compare movies. The report can still
display them in key order. Try this example with the declarations above.

```mas
order queue = movie by sold desc within night
rankBySales = place(queue)
show sold, rankBySales by night, movie
```

| night | movie | sold | rankBySales |
|---:|---:|---:|---:|
| 1 | 1 | 80 | 1 |
| 1 | 2 | 4 | 2 |
| 2 | 1 | 18 | 2 |
| 2 | 2 | 30 | 1 |

On Tuesday the last row has first place. `within night` restarts the
ranking for each night, so the report must supply a night axis.

| Question | Form |
|---|---|
| Which movies have the lowest sales? | `bottom 2 movie by sold with ties` |
| How do I name an order? | `order queue = movie by sold desc within night` |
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

`previous(night)` selects the greatest integer key below the current one.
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
| The current night is the first key | `sold[night: previous(night)]` is missing |

For supported operations, [`observe`](Operations.md#diagnostics)
distinguishes a missing input from a failed calculation.

[Function index](Operations.md) · [Syntax and precedence](Grammar.md) · [Worked examples](Examples.md)
