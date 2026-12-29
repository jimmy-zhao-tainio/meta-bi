# One definition in DAX and MDX

A total can ask the engine to evaluate a calculation again or to add the answers already obtained at each key. The difference is visible in the generated DAX and MDX.

The formulas below come from the [rate tutorial](tutorial.md) and the [Routes module](scope.md). Line breaks and indentation have been added for reading. Each expression belongs to its generated target model.

## Start with the same division

In the script, `rate = passed / checked` refers to two sums. Tabular stores the following measure expression.

```dax
DIVIDE([passed], [checked])
```

The cube stores a calculated member. It explicitly checks both operands before division.

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[rate] AS
    IIF(
        IsEmpty([Measures].[passed]) OR IsEmpty([Measures].[checked]),
        NULL,
        Divide([Measures].[passed], [Measures].[checked])
    )
```

Both definitions return a missing reading for a zero denominator. The script fixes that choice even though the native functions also accept a fallback. See [DAX DIVIDE](https://learn.microsoft.com/en-us/dax/divide-function-dax) and [MDX Divide](https://learn.microsoft.com/en-us/sql/mdx/divide-mdx?view=sql-server-ver17).

## Change the period

For `monthRate = rate[toDate(fiscal.Month)]`, the Tabular Weave captures the anchor before clearing the calendar. It constructs the date set and evaluates `[rate]` under those dates. This is the final part of the generated DAX expression, where `__ResultDays` already holds the chosen rows.

```dax
RETURN IF(
    NOT ISBLANK(__Anchor) && NOT ISEMPTY(__ResultDays),
    CALCULATE(
        [rate],
        REMOVEFILTERS('Dates'),
        TREATAS(SELECTCOLUMNS(__ResultDays, "CalendarDate", 'Dates'[Day]), 'Dates'[Day])
    )
)
```

The cube starts from the day at the end of the current member's period. The following set expression appears in the MDX for both sums.

```mdx
PeriodsToDate(
    [Dates].[fiscal].[Month],
    ClosingPeriod([Dates].[fiscal].[Day], [Dates].[fiscal].CurrentMember)
)
```

The cube totals `passed` and `checked` separately over that set and divides the results. Adding the daily values of `rate` would produce 0.625 for the tutorial's first two days. The requested answer is 0.2.

The DAX mechanism changes the filter context of a named measure. The MDX mechanism here follows the calculated member's dependencies down to measures with a defined aggregation rule. See [CALCULATE](https://learn.microsoft.com/en-us/dax/calculate-function-dax), [CurrentMember](https://learn.microsoft.com/en-us/sql/mdx/currentmember-mdx?view=sql-server-ver17) and [PeriodsToDate](https://learn.microsoft.com/en-us/sql/mdx/periodstodate-mdx?view=sql-server-ver17).

## Keep a pair together

In Routes, `overall = ratio[eligible]` evaluates the ratio once over all admitted pairs. Here is the full DAX expression.

```dax
CALCULATE(
    [ratio],
    KEEPFILTERS(
        FILTER(
            CROSSJOIN(VALUES('Destinations'[finish]), VALUES('Origins'[start])),
            [admit] > 0
        )
    )
)
```

The table passed to [KEEPFILTERS](https://learn.microsoft.com/en-us/dax/keepfilters-function-dax) has both key columns. On the cube, the corresponding input to each sum is one set of tuples.

```mdx
Filter(
    Existing (
        [Destinations].[finish].[finish].Members *
        [Origins].[start].[start].Members
    ),
    [Measures].[admit] > 0
)
```

In both cases the destination and origin remain together through admission. Splitting the result into two independent lists could let a rejected combination back into the total.

## Count repeated visits

Changing the script to `weighted = sum(known(ratio by eligible))` changes where division happens. Now the calculation reads `ratio` inside the iteration and multiplies each present value by its visit count.

**DAX**

```dax
SUMX(
    KEEPFILTERS(
        FILTER(
            CROSSJOIN(VALUES('Destinations'[finish]), VALUES('Origins'[start])),
            [admit] > 0
        )
    ),
    VAR __VisitValue = [ratio]
    RETURN IF(ISBLANK(__VisitValue), BLANK(), [admit] * __VisitValue)
)
```

**MDX**

```mdx
CREATE MEMBER CURRENTCUBE.[Measures].[weighted] AS
    Sum(
        Filter(
            Existing (
                [Destinations].[finish].[finish].Members *
                [Origins].[start].[start].Members
            ),
            [Measures].[admit] > 0
        ),
        [Measures].[admit] * [Measures].[ratio]
    )
```

Read the second argument of [SUMX](https://learn.microsoft.com/en-us/dax/sumx-function-dax) or [Sum](https://learn.microsoft.com/en-us/sql/mdx/sum-mdx?view=sql-server-ver17) to identify what contributes once per row or tuple. The same test exposes an accidental sum of percentages or a repeated distinct count.

## Where the report enters the calculation

| Decision | Tabular | Multidimensional |
|---|---|---|
| Identify the subject | Check key scope and one matching row using the full key | Assemble the current tuple from the role hierarchies |
| Hold the selection | Restore the selected role keys with `ALLSELECTED` | Bind the key set in the subcube and show individual subjects on the outer axis |
| Compare scores | Count strictly better rows | Rank the tuple by its numeric score |
| Read an absolute slot | Isolate the last score group in an ordered prefix | Index an ordered set and evaluate a one-tuple subset |

For comparisons, expose the declared keys in the query and keep the peer selection separate from the displayed subject. Filtering a report to one key can legitimately leave only one competitor. See [ALLSELECTED](https://learn.microsoft.com/en-us/dax/allselected-function-dax) and [the design decisions](decisions.md) for the assumptions behind these translations.

[All five guides](README.md)
