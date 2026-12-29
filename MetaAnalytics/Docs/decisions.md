# Design decisions and portability

Two calculations may agree for every row in a report and still disagree at the total. The useful test of a shared definition is what happens when another author changes its context.

## Keep the definition available for a second evaluation

Consider `rate = passed / checked`. A saved number loses the relationship between the numerator and denominator. A later author needs both to ask for a period rate. A `RatioMeasure` therefore retains references to two measures, and a `CalendarMeasure` refers to the ratio, the fact relationship, the window and the reading rule.

This has a cost. On Tabular the Weave can ask the target to evaluate a named measure under a different set of filters. For a cube total the Weave must establish how each contributing measure aggregates. The cube path supports scalar arithmetic, ratios, constants and choices over compatible inputs on one fact table. A nested calendar or keyed dependency in such a total exceeds that path today.

**Consequence.** Rewriting a rejected total as a sum of the inner results changes the question. A conversion failure preserves the distinction and gives the author a chance to choose a different calculation.

## Separate identity from frequency

An order line, a customer and a customer in a particular month have different identities. Summing a distinct count over months counts repeat customers several times. Recomputing it over the period counts them once.

The model can express both. The period reading retains the distinct-count measure. A keyed sum evaluates a separate score at each month. On the cube, `Aggregate` can use the native aggregation rule over contributing facts. `Sum` over the monthly scores adds already calculated values. On Tabular the parallel choice is between a measure in a changed filter context and an iterator over keys. See [MDX Aggregate](https://learn.microsoft.com/en-us/sql/mdx/aggregate-mdx?view=sql-server-ver17) and [DAX DISTINCTCOUNT](https://learn.microsoft.com/en-us/dax/distinctcount-function-dax).

A `Population` extends this idea to a combination of keys. It retains both the relationships and an occurrence measure. A positive count lets one key combination through a restriction. An iteration can also use its count as a weight. The model has no individual identities for repeated visits to that combination, so it cannot identify the second visit or order visits within the pair.

## Give absence a meaning before comparing values

| Situation | Script decision | Why it matters |
|---|---|---|
| A count over an empty input | Zero | A key with no rows can still be counted among the keys under study. |
| A requested period or day does not exist | Missing, even for a count | There was no destination at which to evaluate the count. |
| A ratio has a missing operand or a zero denominator | Missing | An undefined proportion cannot pull down a mean as a measured zero would. |
| A valid key has a missing sort score | Exclude it from the order | An unknown score must not tie with zero or outrank a negative result. |
| A destination has a score but the requested value is missing | Keep the slot and return missing | Changing the measure being read must not move its neighbours. |

These choices have to survive native defaults. For example, [DAX RANKX](https://learn.microsoft.com/en-us/dax/rankx-function-dax) can treat a blank numeric score as zero. The order excludes missing scores before ranking. On the cube the equivalent eligibility test uses [IsEmpty](https://learn.microsoft.com/en-us/sql/mdx/isempty-mdx?view=sql-server-ver17). A comparison uses the underlying values, so identical display rounding alone does not establish a tie.

## Make the population independent of the displayed row

Selecting a set of keys and then displaying a single subject requires two contexts. First capture the subject. Then restore the surrounding selection on the relevant keys and evaluate admission there. Reversing those steps can lose the subject. Applying the admission test too early can lose its peers.

The script places `selected` at the use of a population or in the order declaration. This leaves the same population available for a local calculation. In DAX the Weave restores each role key with [ALLSELECTED](https://learn.microsoft.com/en-us/dax/allselected-function-dax). The cube uses a named set of candidate keys and tests admission in the cell. The selection belongs in the subselect, the displayed subject on the outer axis.

A joint eligibility rule and an outer selection containing only particular pairs are distinct requirements. Preserving a tuple through admission establishes the former. It does not establish arbitrary correlated outer selections or selection inside nested iterators.

## Refuse an accidental tie-breaker

Suppose four pairs have the following scores and values. The author sorts by score and asks for a neighbouring value.

| Pair | Score | Value | Descending rank | Unique position |
|---|---:|---:|---:|---:|
| A | 15 | 20 | 1 | missing |
| B | 15 | 30 | 1 | missing |
| C | 15 | 3000 | 1 | missing |
| D | 13 | 13 | 4 | 4 |

The previous value from D could be 20, 30 or 3000. The order gives no reason to choose one. `place` can answer the rank question. `position` and a relative step require a unique subject. Every lookup requires a unique destination.

**Tabular.** [OFFSET](https://learn.microsoft.com/en-us/dax/offset-function-dax) can extend an order with identifying columns when needed. That would give a definite answer to a question the author left unresolved. Instead the Weave uses the boundary behaviour of [TOPN](https://learn.microsoft.com/en-us/dax/topn-function-dax). A prefix through slot three contains all tied scores at that boundary. Taking the leading group in reverse order isolates the boundary group. Only a singleton yields a value. An explicit range check also prevents an oversized prefix from returning the last row.

**Multidimensional.** [Order](https://learn.microsoft.com/en-us/sql/mdx/order-mdx?view=sql-server-ver17) with `BASC` or `BDESC` orders the whole tuple population across the hierarchy. [Rank](https://learn.microsoft.com/en-us/sql/mdx/rank-mdx?view=sql-server-ver17) with a score gives equal scores equal rank. With `N` tuples and a tie group of size `t`, there are `N − t` strictly better or worse tuples. Adding the two one-based ranks gives `N + 2 − t`. A sum of `N + 1` therefore proves uniqueness at the subject or the chosen slot. In the table, D scores 4 + 1 = 5. Each tied pair scores 1 + 2 = 3.

## What to check before relying on a port

1. **Aggregation.** Change the denominators and repeat a key across two periods. Check the total as well as the detail rows. The current cube mapper rejects a physical source-column mean. A mean over keys gives different weights.
2. **Context.** Keep two keys selected and show one. Then restrict the outer selection to that one key. Only the second change should remove its peer.
3. **Order.** Give tied keys different values. Check the rank, the next unique position and the value reached by stepping into the tie.
4. **Target.** Inspect the generated models, then deploy, process and query with representative data before claiming matching results. The two-role order control was checked in query scope on both engines. That leaves deployment of the dynamic cube set and more complex selections to verify.

The current script expresses one numeric ordering measure, individual slots and relative offsets. Secondary ordering keys, arbitrary frames, cube calculation passes and report-axis construction remain outside these definitions. See [the generated expressions](comparison.md) and [the target evidence](../MeasureSupport/README.md#order-position-and-navigation).

[All five guides](README.md)
