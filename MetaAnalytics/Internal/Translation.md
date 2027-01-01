# By, DAX and MDX

[By](README.md) · [Lessons](README.md#continue) · [Examples](Examples.md) · [Reference](Language.md) · [Files](Local.md)

A By report translates to a query. A named calculation can also become
a measure in the target model. The first comparison shows complete queries.
The remaining three show model expressions, which need their surrounding
model to run.

[Report rows](#one-row-per-night) · [Division](#a-fraction-at-any-level) · [Averages](#an-average-over-movies) · [Previous night](#one-night-earlier)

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

Start with these definitions from [Festival.mas](Lessons/Festival.mas).
The By excerpts below use the same tables and measures. The DAX and MDX
queries assume this model is already available on the target.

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
```

## One row per night

The first report returns the night key and the sales measure. The text
labels in the later lessons are added for display.

**By**

```mas
show sold by Screening.NightID
```

**DAX**

```dax
EVALUATE SELECTCOLUMNS(VALUES('Night'[NightID]),
  "Screening.NightID", 'Night'[NightID],
  "sold", [sold])
ORDER BY [Screening.NightID] ASC
```

`VALUES` supplies the night keys. `SELECTCOLUMNS` evaluates `[sold]`
for each key. The measure reference turns the current row into a filter
on that night.

**MDX**

```mdx
WITH
MEMBER [Measures].[Screening.NightID] AS
  [Night].[NightID].CurrentMember.Properties("KEY0", TYPED)
SELECT {[Measures].[Screening.NightID], [Measures].[sold]} ON 0,
Order(
  [Night].[NightID].[NightID].Members,
  [Night].[NightID].CurrentMember.Properties("KEY0", TYPED), BASC
) ON 1
FROM [Festival]
```

Axis 1 orders the nights by key. Axis 0 requests the key of the
current member and the sales measure. Both queries describe the same
two columns.

| Screening.NightID | sold |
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
typical = mean(fill by selected Screening.MovieID)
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
earlier = fill[Screening.NightID: previous(Screening.NightID)]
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
