# By, DAX and MDX

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

A By report translates to a query. A named calculation can also become
a measure in the target model. The first comparison shows complete queries.
The remaining three show model expressions, which need their surrounding
model to run.

[Report rows](#one-row-per-night) · [Division](#a-fraction-at-any-level) · [Averages](#an-average-over-movies) · [Previous night](#one-night-earlier)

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

Use these declarations for all four By excerpts. The corresponding
DAX and MDX assume the Festival model, including its dimensions and
measures, already exists on the target.

```mas
analysis Festival

input sold: Number
input seats: Number
role night: Night
role movie: Movie
```

## One row per night

The first report returns the night key and the sales measure. The text
labels in the later lessons are added for display.

**By**

```mas
show sold by night
```

**DAX**

```dax
EVALUATE SELECTCOLUMNS(VALUES('Night'[NightID]),
  "night", 'Night'[NightID],
  "sold", [sold])
ORDER BY [night] ASC
```

`VALUES` supplies the night keys. `SELECTCOLUMNS` evaluates `[sold]`
for each key. The measure reference turns the current row into a filter
on that night.

**MDX**

```mdx
WITH
MEMBER [Measures].[night] AS
  [Night].[NightID].CurrentMember.Properties("KEY0", TYPED)
SELECT {[Measures].[night], [Measures].[sold]} ON 0,
Order(
  [Night].[NightID].[NightID].Members,
  [Night].[NightID].CurrentMember.Properties("KEY0", TYPED), BASC
) ON 1
FROM [Festival]
```

Axis 1 orders the nights by key. Axis 0 requests the key of the
current member and the sales measure. Both queries describe the same
two columns.

| night | sold |
|---:|---:|
| 1 | 84 |
| 2 | 48 |

## A fraction at any level

The position of the division determines what happens at a total.

**By**

```mas
fill = sold / seats
```

**DAX**

```dax
fill = DIVIDE([sold], [seats])
```

**MDX**

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[fill] AS
  IIF(IsEmpty([Measures].[sold]) OR IsEmpty([Measures].[seats]),
      NULL, Divide([Measures].[sold], [Measures].[seats]))
```

Both expressions divide the measures in the current context. At Monday's
total that yields 70%. The MDX guard preserves missing operands before
division. To give each movie equal weight, introduce an iteration.

## An average over movies

Keep the definition of `fill`. Here the unit of iteration is one movie.

**By**

```mas
typical = mean(fill by selected movie)
```

**DAX**

```dax
typical = AVERAGEX(ALLSELECTED('Movie'[MovieID]), [fill])
```

**MDX**

The generated named set `[__MetaRole_model:Festival:measure:typical:role]`
uses this expression.

```mdx
EXISTING [Movie].[MovieID].[MovieID].Members
```

The calculated member refers to that set.

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[typical] AS
  Avg([__MetaRole_model:Festival:measure:typical:role], [Measures].[fill])
```

`ALLSELECTED` and the MDX set supply the movies for this example.
`AVERAGEX` and `Avg` evaluate `fill` for each one. The Monday result
is **50%**. Compare the two columns in [lesson 2](Totals.md).

These are expressions in the example model. A generated report query
can also specify its own selection and how to handle an empty set.
The surrounding query therefore matters when comparing engines.

## One night earlier

*A Wedding in June* sold 4 of 20 seats on Monday and 30 of 100 on Tuesday.
On the Tuesday row, we want to see Monday's rate alongside Tuesday's.

**By**

```mas
earlier = fill[night: previous(night)]
```

**DAX**

```dax
earlier =
  VAR __ByCurrent = SELECTEDVALUE('Night'[NightID])
  VAR __ByPrior =
    MAXX(
      FILTER(ALL('Night'[NightID]),
        NOT ISBLANK('Night'[NightID]) && 'Night'[NightID] < __ByCurrent),
      'Night'[NightID])
  RETURN IF(NOT ISBLANK(__ByCurrent) && NOT ISBLANK(__ByPrior),
    CALCULATE([fill], 'Night'[NightID] = __ByPrior))
```

**MDX**

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[earlier] AS
  IIF(Rank([Night].[NightID].CurrentMember,
           [Night].[NightID].[NightID].Members) > 1,
      ([Measures].[fill], [Night].[NightID].CurrentMember.PrevMember),
      NULL)
```

DAX finds the largest available key below the current one. MDX uses the
order of the members in the hierarchy. The model puts the two nights in
the same order on both targets.

The movie filter stays in effect in both expressions. For *A Wedding
in June* on Tuesday, `fill` is 30% and `earlier` is Monday's 20%.
With no preceding key, the result is missing.

[Return to the tutorial](Tutorial.md) · [Look up the bracket rules](Language.md#brackets) · [Edit DAX and MDX in Meta workspaces](NativeSyntax.md)
