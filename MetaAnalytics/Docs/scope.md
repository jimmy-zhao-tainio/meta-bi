# Calendars, populations and orders

Which observations contribute? How often does each count? Where should the calculation be read? Each decision can be reused by several measures.

## Choose a window, then a reading

Using the `fiscal` calendar from the [first script](tutorial.md), the last visible calendar day anchors the window. It can be a day with no facts. Supply one row per day and sortable period keys that distinguish different years.

| Expression | Days available to the measure |
|---|---|
| `rate[toDate(fiscal.Month)]` | From the beginning of the anchor month through the anchor |
| `rate[trailing(fiscal.Day, 7)]` | Up to seven calendar days ending at the anchor |
| `rate[period(fiscal.Month, -1)]` | The whole preceding month |
| `rate[period(fiscal.Month, 0)]` | The whole current month, including later days |
| `rate[corresponding(fiscal.Month, -1)]` | The same ordinal day of the preceding month |

At 31 March, a shift to the corresponding day of February has no destination. The result is missing. To name a period that crosses a year boundary, use keys such as `202512` and `202601`. The offset counts periods in order.

A plain reading evaluates the definition over the window. `first` and `last` instead evaluate it on a single day. Wrap the reading in `known` inside either function to search for a present value.

```text
opening = first(rate[toDate(fiscal.Month)])
firstReading = first(known(rate[toDate(fiscal.Month)]))
```

Write levels from the broadest period down to the Date key. `trailing` takes the day level and a positive count. The other three forms take a period level. Name an intermediate measure before applying square brackets.

## Choose the unit of a comparison

In [Reach.mas](../Script/Examples/Reach.mas), one customer can buy in several months.

```text
customers = count(distinct(Purchases.CustomerKey))
monthly by month = customers
customerMonths = sum(known(monthly by selected month))
averageMonth = mean(known(monthly by selected month))
```

If the same person buys twice in January and once in February, the two-month selection has one customer, two customer-months and a mean of one customer per month. `monthly` supplies a score at each month key. The outer calculation decides what to do with those scores.

There is a second score form for a named source sum. [Peers.mas](../Script/Examples/Peers.mas) gives a key without rows a score of zero while keeping an unreported amount missing.

```text
sales = sum(known(lines.amount))
score by shop = if count(lines) = 0 then 0 else sales
market = mean(known(score by selected shop))
standing = place(score by selected shop)
```

`count(lines)` is the row test in this specific score form. Use `count(lines.id)` for a standalone count of a non-nullable column. A zero score participates in the mean and the descending rank. A missing score participates in neither.

## Keep a combination of keys intact

This module admits an origin and destination together. It can use the same pairs for a total, a sum over visits and a ranking.

```text
module Routes

domain Origins(key start: Int64)
domain Destinations(key finish: Int64)
role origin: Origins
role destination: Destinations
source observations(key id: Int64, start: Origins, finish: Destinations, a: Decimal, b: Decimal)
    by origin = start, destination = finish

x = sum(observations.a)
y = sum(observations.b)
ratio = x / y
visits = count(observations.id)
admit = if y > 0 then visits else missing
population eligible by origin, destination = admit

overall = ratio[eligible]
weighted = sum(known(ratio by eligible))
reference = ratio[selected(eligible)]
```

A domain declares a dimension with one non-null key. A role names its use in this script. `by` binds a fact field to that key. Within a script each domain has one independent role. Use separate domains for independent roles and a direct active relationship for each. For cube population expressions, match the fact field name to its dimension key name.

The occurrence rule runs at the complete pair. A positive integer admits it. Zero or missing excludes it. The reader accepts counts, non-negative integer constants, their sums and products, and choices with valid results. An arbitrary decimal measure cannot supply the visit count.

| Admitted pair | x | y | Visits | Ratio |
|---|---:|---:|---:|---:|
| A to X | 1 | 2 | 2 | 0.5 |
| B to Y | 1 | 8 | 1 | 0.125 |

For these inputs, `overall` divides the two totals and gives 0.2. `weighted` gives 2 × 0.5 + 1 × 0.125 = 1.125. Each pair enters the restriction once. Its visit count weights the second calculation. A to Y and B to X still have to qualify independently.

`overall` respects the current row. `reference` restores the surrounding selection on the declared role keys before deciding which pairs qualify. Other filters, such as a date on a different dimension, still apply. The selected visit form is `sum(known(ratio by selected(eligible)))`.

## Look up a different measure

A later author can add this script to the saved Routes workspace. The population already carries its role bindings.

```text
module Routes

order route = selected(eligible) by ratio desc
rank = place(route)
ordinal = position(route)
prior = x[route - 1]
following = x[route + 1]
leader = x[at(route, 1)]
change = x - prior
```

The order scores each admitted pair once. A missing score removes the pair from the order. The default direction is ascending. `desc` puts the largest score first. Use `eligible` instead of `selected(eligible)` for an order local to the current context.

`place` counts strictly better scores and adds one. `position` returns a one-based slot only when the score is unique. Three pairs tied at the top all have rank 1. The next pair has position 4 and its previous slot is ambiguous.

Relative navigation requires a unique starting pair and destination. Absolute lookup needs only the destination. An ambiguous slot, a step past either end or a missing value at the destination yields missing. A step never searches for a substitute.

[How the two targets implement these choices](comparison.md) · [Design decisions](decisions.md)

[All five guides](README.md)
