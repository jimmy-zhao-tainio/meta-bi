# Two uses of the same table

[By](README.md) · [Lessons](README.md#continue) · [Complete script](Lessons/Trailers.mas) · [Reference](Language.md) · [Files](Local.md)

A cinema shows one trailer before each feature. How many tickets did
each movie sell as the feature? How many tickets were sold at screenings
where that movie appeared in the trailer?

## The data

**Movie** lists every movie in the programme, including those advertised
for a future release.

| MovieID | Title |
|---:|---|
| 1 | The Last Train to Paris |
| 2 | A Thief in the Orchestra |
| 3 | The Midnight Premiere |

**Screening** lists each performance. `Feature` and `Trailer` both
contain movie IDs. `Tickets` counts the tickets sold for that screening.

| ScreeningID | Feature | Trailer | Tickets |
|---:|---:|---:|---:|
| 1 | 1 | 2 | 80 |
| 2 | 2 | 3 | 4 |
| 3 | 1 | 3 | 18 |
| 4 | 2 | 1 | 30 |

Screening 1 illustrates the difference. Its 80 tickets count towards
sales for *The Last Train to Paris* and towards the trailer audience
for *A Thief in the Orchestra*. We can answer both questions with one
ticket count.

## Describe the two tables

Start a new file called `Trailers.mas`. Append the code blocks on this
page in order. This example uses a different dataset from the first
three lessons.

```mas
model Festival

table Movie(key MovieID: Int32, Title: String)
table Screening(key ScreeningID: Int32, Feature: Movie, Trailer: Movie, Tickets: Int64)
```

`model Festival` names the model. In this form the tables, calculations
and reports live in the same section. You can write a report immediately
after its calculation. There is no separate `analysis` header.

Each `table` describes the columns By expects the application to supply.
The data above shows the values for this lesson. The application chooses
where to read them.

| Declaration | What it tells By |
|---|---|
| `key MovieID: Int32` | A 32-bit integer identifies each movie. Two movies can share a title and still have different IDs. |
| `Title: String` | A movie title is text. It can be read from the movie identified by the key. |
| `key ScreeningID: Int32` | The key of a screening identifies one performance. The same movie can have several performances. |
| `Feature: Movie` | Look up the value of `Feature` in the key column of `Movie`, which is `MovieID`. |
| `Trailer: Movie` | Look up `Trailer` in that same key column, independently of `Feature`. |
| `Tickets: Int64` | The number of tickets is a 64-bit integer that we can sum. |

A column whose type is a table name is a **reference**. Its type tells
By where to look up a key. Its name tells us which use of the movie
we mean. If we wrote `Feature: Int32`, By would know it held an integer.
It would have no instruction to look that integer up in `Movie`.

## Choose a reference

```mas
sold = sum(Screening.Tickets)

show sold by Screening.Feature
show sold by Screening.Trailer
```

`Screening.Tickets` names a column. `sum` adds its values for the
screenings that contribute to the current result. The name `sold`
lets us use that calculation twice.

Each `show` asks for a separate report. The expression after `by`
determines how to group screenings. For the row with movie ID 1,
the first report uses `Feature = 1` and the second uses `Trailer = 1`.

Here are the two reports side by side. The titles are included to make
the keys easy to read.

| MovieID | Title | As feature | As trailer |
|---:|---|---:|---:|
| 1 | The Last Train to Paris | 98 | 30 |
| 2 | A Thief in the Orchestra | 34 | 80 |
| 3 | The Midnight Premiere | — | 22 |

The row for *The Midnight Premiere* comes from `Movie`. No screening
has feature 3, so its sales are **missing**, shown here as a dash.
If a screening existed and sold zero tickets, the result would be zero.

The movies form one **domain**, the possible choices in either report.
Each movie is a **member**. The two references give those movies different
**roles**. Each role determines which screenings a choice includes.

## Use both references together

How many tickets were sold for each combination of feature and trailer?

```mas
show sold by Screening.Feature across Screening.Trailer
```

`by` chooses the rows. `across` chooses the columns. Each cell now
requires a match on **both** references. This is the report arranged
as a grid, with movie IDs on both axes.

| Feature | Trailer 1 | Trailer 2 | Trailer 3 |
|---:|---:|---:|---:|
| 1 | — | 80 | 18 |
| 2 | 30 | — | 4 |
| 3 | — | — | — |

A feature and its trailer can have different IDs because the two
choices are independent. If we had only the instruction “group by
movie”, we could not say which choice belonged on each axis.

## Change one choice in a calculation

What fraction of each feature's audience saw each trailer?

```mas
share = sold / sold[Screening.Trailer: all]
show share by Screening.Feature across Screening.Trailer
```

Read the cell for feature 1 and trailer 3.

| Part of `share` | Screenings included | Value |
|---|---|---:|
| `sold` | Feature 1 with trailer 3 | 18 |
| `sold[Screening.Trailer: all]` | Feature 1 with any trailer | 98 |
| `sold / sold[Screening.Trailer: all]` | The first count divided by the second | 18.4% |

The brackets apply only to the `sold` immediately before them. Inside
the brackets, the name before `:` identifies the choice to change.
`all` admits every trailer. The feature stays fixed. That is why the
denominator is the feature's audience for that row.

| Feature | Trailer 1 | Trailer 2 | Trailer 3 |
|---:|---:|---:|---:|
| 1 | — | 81.6% | 18.4% |
| 2 | 88.2% | — | 11.8% |
| 3 | — | — | — |

`/` returns a fraction. The table displays it as a percentage rounded
to one decimal place.

## Keep the reference

Suppose you want to name the movies selected as features and use them
in several reports.

```mas
films = selected Screening.Feature
show sold by films
```

`selected` reads the choices supplied to the report. With no restriction
it includes all three movies, even the movie with no feature screenings.
`films` remembers that the choice was made through `Screening.Feature`.

What happens if we visit the movies one at a time and return each one?

```mas
direct = m for m in films
show sold by direct
```

Read the right side of `=` from the word `for`. In `for m in films`,
`m` is a temporary name for the movie being visited. The expression
to the left of `for` says what to return. Here it is just `m`, so each
movie comes back unchanged.

Now pass the movie through a function.

```mas
same(Movie film) = film
copy = same(m) for m in films
show sold by copy
```

`same` is a function we define here. `Movie` says what kind of value
it accepts. `film` names that value inside the function. The expression
after `=` returns it. On each visit, `same(m)` therefore returns the
very movie we passed in, including its use as a feature.

| After `by` | Expression that supplied the movies | Movie 1 | Movie 2 | Movie 3 |
|---|---|---:|---:|---:|
| `films` | `selected Screening.Feature` | 98 | 34 | — |
| `direct` | `m for m in films` | 98 | 34 | — |
| `copy` | `same(m) for m in films` | 98 | 34 | — |

Change the return expression to `m.MovieID` and the result is different.
`m.MovieID for m in films` gives the integers 1, 2 and 3. Those integers
alone cannot tell By whether to group screenings by feature or trailer.

## Combine choices from different roles

What if we want a list of the movies selected in **either** role?

```mas
bothLists = films union selected Screening.Trailer
show sold by Screening.Feature in bothLists
show sold by Screening.Trailer in bothLists
```

`union` includes each movie that belongs to either collection once.
The result contains movies from two roles. When we use it in a report,
we have to say which role should group the screenings. In the first
report `Screening.Feature` supplies the role and `in bothLists` limits
its selection to movies in the collection.

With every movie selected, the reports repeat the two columns in
[Choose a reference](#choose-a-reference). To see how `in` behaves
under a restriction, consider just these two reports with movie 1
selected as the feature and movie 3 selected as the trailer.

| Expression | Movie IDs |
|---|---|
| `films` | 1 |
| `selected Screening.Trailer` | 3 |
| `bothLists` | 1, 3 |
| `Screening.Feature in bothLists` | 1 |
| `Screening.Trailer in bothLists` | 3 |

The union grew. Neither report gained a row. A restriction can only
keep or remove existing choices. The two reports still read the same
18 tickets at the intersection of feature 1 and trailer 3.

These two selections can be supplied directly when running the
[lesson with its input rows](../NativeTests/README.md#check-the-table-lesson-and-iteration).
For a deployed model, the [report interface](Language.md#reports)
requires each selected relationship to appear on an axis of the report.

For a calculation that deliberately chooses a different movie, see
[what changes during a visit](Language.md#what-changes-during-a-visit).

## When to name a role separately

Here the model fixes both relationships. `Screening.Feature` always
uses the feature column. A reusable analysis may need its caller to
choose the relationship. For example, the same airport report can
count departing passengers on one occasion and arriving passengers
on another. The [flight example](../DeploymentTests/Applications.md)
shows how to save that decision.

[← Worked examples](Examples.md) · [Next · The bicycle computer →](Practice.md) · [Table syntax](Grammar.md#tables-and-reports)
