# Function index

[By](README.md) · [Reference](Language.md) · **Functions** · [Syntax](Grammar.md)

[Collections](#collections) · [Roles and order](#roles-and-order) · [Numbers](#numbers) · [Text](#text) · [Dates](#dates) · [Statistics](#statistics) · [Model information](#model-information)

Start with the kind of input you have. Within each group, names are
alphabetical. The letters in a signature stand for arguments you supply.
Functions that refer to calendars, hierarchies, models or input order
require those definitions in the model.

## Collections

| Form | Result |
|---|---|
| `count(items)` | Number of items. Apply `known` first to count just the present readings. |
| `first(items)`, `last(items)` | The corresponding end of an ordered collection. |
| `join(items, separator)` | Text joined in order using a literal separator. |
| `known(items)` | The readings with missing values removed. |
| `max(items)` | Largest known reading. |
| `mean(items)` | Arithmetic mean of the known readings. |
| `min(items)` | Smallest known reading. |
| `one(members)` | The key of a single member. Zero or several members give missing. |
| `sum(items)` | Sum of the known readings. An entirely missing series stays missing. |

Use `empty items` to test for no items and `missing x` to test a value.
Use `distinct items` to remove repeats. See [giving each movie equal weight](Totals.md#give-each-movie-equal-weight).

## Roles and order

| Form | Result |
|---|---|
| `ancestors(member)`, `descendants(member)` | Members above or below a node in a bound hierarchy. |
| `at(orderName, n)` | The member in slot `n`, starting at 1. |
| `current(role)` | The member set in scope at this point in the calculation. |
| `filtered(role)` | Whether the role is restricted. |
| `grouped(role)` | Whether the displayed cell groups by the role. |
| `occurrence(item)` | Number of appearances of the item through the current visit. |
| `place(orderName)` | One plus the number strictly ahead. Equal scores share a place. |
| `position(orderName)` | One-based slot. The bound input order separates ties. |
| `previous(role)` | Preceding key in the ordered domain, used in a bracket. |
| `siblings(member)` | Other members with the same parent. A root has no siblings. |

See [order and time](Language.md#order-and-time) for the distinction
between selecting winners and assigning slots.

## Numbers

| Form | Result |
|---|---|
| `bitAnd(n, mask)` | Bitwise intersection of two unsigned bytes. |
| `choose(n, k)` | Number of unordered choices, for whole numbers with 0 ≤ k ≤ n ≤ 32. |
| `exp(x)` | Exponential with base e. |
| `floor(x)` | Greatest integer no larger than the input. |
| `ln(x)` | Natural logarithm for positive input. |
| `pi()` | The circle constant π. |
| `presentValue(flows, rate)` | Discounted value of a cash-flow series. The default uses actual days over 365. Use `basis: periodic` for equally spaced payments starting at time zero. |
| `radix(n, base)` | Text representation of a byte in base 2 through 16. |
| `round(x, digits)` | Value rounded to the given precision. |
| `shift(n, places)` | Shift a byte left for positive places and right for negative places, up to eight places. |
| `sin(angle)` | Sine of an angle in radians. |

## Text

| Form | Result |
|---|---|
| `character(n)`, `code(s)` | Character from a code or code of the first character, for printable ASCII 32–126. |
| `find(pattern, s)` | One-based position of a literal match ignoring case. No match gives missing. |
| `integer(s)` | Parse an optional sign and one to fifteen decimal digits. A second argument supplies a fallback for malformed input. Missing input stays missing. |
| `same(a, b)` | Exact text equality. |
| `text(x)` | Text representation of a supported value. |
| `trim(s)` | Text with surrounding spaces removed. |
| `upper(s)` | Uppercase text. |

## Dates

| Form | Result |
|---|---|
| `corresponding(level, offset)` | Corresponding day in the shifted period. |
| `date(instant, offset)` | Local date at the supplied offset. |
| `daysBetween(a, b)` | Elapsed days between dates. |
| `during(dates, span)` | Members whose dates fall in the span. |
| `monthStart(d)`, `monthEnd(d)` | First or last calendar day of the month. |
| `period(level, offset)` | Whole shifted period in a calendar. |
| `shiftMonths(d, n)` | Date moved by whole months, capped at the destination month's last day. |
| `today()` | Date supplied for this analysis. |
| `toDate(level)` | Elapsed part of the current period. |
| `year(d)`, `month(d)`, `day(d)` | Year, month or day component. |
| `years(a, b)` | Completed years between the dates. |

## Statistics

| Form | Result |
|---|---|
| `confidence(mean(items), level)` | Two-sided normal interval at the specified confidence level. |
| `deviation(items)` | Sample standard deviation. Fewer than two known readings give missing. |
| `median(items)` | Middle of the distribution. |
| `normal(centre, spread)` | A normal distribution for a probability or quantile calculation. |
| `percentile(items, p)` | Percentile of the observations for a fraction from 0 through 1. |
| `predict(model, features)` | A value from a bound external predictor. The named feature record is evaluated for each key before the results are loaded. |
| `probability(condition)` | Probability of a condition on a distribution. |
| `quantile(distribution, p)` | Lower-tail quantile of a normal distribution with positive spread, for 0 < p < 1. |

## Model information

| Form | Contents |
|---|---|
| `assignments(scenario)` | Names, original readings and proposed values in assignment order. |
| `columns(table)` | Column names, key flags and nullability in model order. |
| `functions()` | Authored functions with explicit parameters and their parameter lists. |
| `measures()` | Visible fact measures in the input module, with their sources and values. |

[Language reference](Language.md) · [Syntax and precedence](Grammar.md)
