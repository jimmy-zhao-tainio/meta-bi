# By, DAX and MDX

[By](README.md) · [Tutorial](Tutorial.md) · [Examples](Examples.md) · [Reference](Language.md) · **DAX and MDX**

If you already use DAX or MDX, start with the question you recognise.
Each section follows one definition from [Festival.mas](Lessons/Festival.mas)
through the [cinema model](Lessons/Cinema.mas).

[Report rows](#one-row-per-night) · [Division](#a-fraction-at-any-level) · [Averages](#an-average-over-movies) · [Previous night](#one-night-earlier)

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

All four By excerpts belong to the same analysis. It starts with
these declarations.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie
role night: Night
```

The first pair below shows whole queries. The other pairs show
generated model expressions, laid out for reading.

## One row per night

We want one ticket total per night.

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

`VALUES` supplies the night keys. `SELECTCOLUMNS` asks for the key and
the measure on each row. Reading the measure there applies that row's
night to the ticket count.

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

The members on axis 1 give the rows. The measures on axis 0 give the
two columns. The first measure returns the key of the current member.
The second gives the ticket count.

| night | sold |
|---:|---:|
| 1 | 84 |
| 2 | 48 |

## A fraction at any level

What fraction of all available seats did the cinema sell on Monday?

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

The two inputs are sums in the model. At Monday's total they have the
values 84 and 120. The division takes place at that total, giving 70%.
This explains why the rows of percentages in [lesson 2](Totals.md)
can have a total above their arithmetic mean.

## An average over movies

On Monday, *The Last Train to Kiruna* filled 80% of its room and *A Wedding in June* filled 20%.
What if each movie contributes equally?

**By**

```mas
typical = mean(fill by selected movie)
```

**DAX**

```dax
typical = AVERAGEX(ALLSELECTED('Movie'[MovieID]), [fill])
```

**MDX**

The generated named set has this expression.

```mdx
EXISTING [Movie].[MovieID].[MovieID].Members
```

The calculated member refers to that set.

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[typical] AS
  Avg([__MetaRole_model:Festival:measure:typical:role], [Measures].[fill])
```

Look for the two parts of `fill by selected movie`. The set supplies the
movies. The other argument tells the engine what to calculate for each.
On Monday we get **50%** from 80% and 20%.

A report can also carry its own selection. The query writer can express
that selection directly in the request, including the treatment of empty
sets. These model expressions show the calculation in the festival model.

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

The movie never changes. Find *A Wedding in June* on Tuesday. Its current
reading is 30%. Its earlier reading is Monday's **20%**.

[Return to the tutorial](Tutorial.md) · [Look up the bracket rules](Language.md#brackets)
