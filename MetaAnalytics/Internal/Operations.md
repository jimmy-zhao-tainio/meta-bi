# Function index

[By](README.md) · [Reference](Language.md) · **Functions** · [Syntax](Grammar.md)

[Collections](#collections) · [Roles and order](#roles-and-order) · [Numbers](#numbers) · [Text](#text) · [Dates](#dates) · [Statistics](#statistics) · [Model information](#model-information) · [Diagnostics](#diagnostics)

These are forms you can use in an **analysis**. The names inside
parentheses stand for arguments you supply. A **series** holds one value
per observation. A **member** is one entry in a domain, identified by
its key. A **binding** supplies something the analysis needs from its
model or the application running it, such as a calendar or a sort order.

For aggregates on source columns in a model definition, see
[model expressions](Grammar.md#model-expressions). For operators such as
`by`, `where` and `for`, see [expressions](Grammar.md#expressions).

## Collections

| Form | Result |
|---|---|
| `count(items)` | Number of items. Use `count(known(items))` to count only values that are present. |
| `first(items)`, `last(items)` | First or last item in order. Apply `known` first to skip missing values. |
| `join(items, separator)` | Text joined in order. Supply the separator as a text literal. |
| `known(items)` | Series with missing values removed. Zeros remain. |
| `max(items)`, `min(items)` | Largest or smallest known value. |
| `mean(items)` | Arithmetic mean of the known values. |
| `one(members)` | Key of the only member. Returns missing for zero or multiple members. |
| `rows(record, …)` | Ordered collection of records with matching fields. Preserves repetitions. The number of records is fixed when the analysis is bound. |
| `sum(items)` | Sum of known values. A series with no known values gives missing. |

These related forms place a word before its operand.

| Form | Meaning |
|---|---|
| `any missing items` | Does the series contain a missing value? |
| `distinct items` | Remove repetitions. |
| `empty items` | Are there no items? |
| `missing x` | Is the value absent? |

## Roles and order

| Form | Result |
|---|---|
| `current(role)` | Set of members in the current evaluation context. |
| `filtered(role)` | Whether the role is restricted. For a bound fact input, checks the roles directly related to it. |
| `grouped(role)` | Whether the report groups the current cell by this role. A filter can select one member even when this is false. |
| `previous(role)` | From a single current member, choose the greatest smaller integer key in the domain. At the first key the shifted value is missing. |

`selected role` returns the members selected for the request. In a bracket,
`[role: selected]` restores that selection and `[role: all]` uses the full
available domain. The [language reference](Language.md) explains how
brackets affect other roles.

### Positions and ranks

| Form | Result |
|---|---|
| `at(sequence, n)` | Item at positive position `n`, starting at 1. In a date interval, a position beyond the end gives missing. |
| `displayed(role)` | Surviving members in the display order supplied by the caller for a single unrestricted row axis. |
| `occurrence(field)` | Number of appearances of the current field value up to and including this item. In an ordered sequence, `where occurrence(field) > 1` keeps repeat visits. |
| `place(orderName)` | One plus the number of members strictly ahead. Equal scores share a place. |
| `position(orderName)` | One-based slot. Requires the role's input order even if every score is different. |

A [named order](Language.md#order-and-time) can give the last row first
place. The order used in a calculation and the display order are independent.

### Hierarchies

These functions require a hierarchy with a parent for each non-root
member. The optional distance is a positive integer literal. At distance
1 the results are parents or children. At distance 2 they are grandparents
or grandchildren.

| Form | Result |
|---|---|
| `ancestors(role)`, `ancestors(role, distance)` | All ancestors of the current member, or only those at the given distance. |
| `descendants(role)`, `descendants(role, distance)` | All descendants of the current member, or only those at the given distance. |
| `expand(tree, members)` | A report axis with the roots and each member whose ancestors are all expanded. |
| `siblings(role)` | Other members with the same parent. A root has no siblings. |

## Numbers

| Form | Result |
|---|---|
| `bitAnd(n, mask)` | Bitwise intersection of two unsigned bytes. |
| `choose(n, k)` | Number of unordered choices for integers 0 ≤ k ≤ n ≤ 32. |
| `convert(amount, currency, at: role)` | Amount at the supplied period multiplied by the bound exchange rate for that period and currency. |
| `exp(x)` | Exponential with base e. |
| `floor(x)` | Greatest integer no larger than the input. |
| `ln(x)` | Natural logarithm for positive input. Otherwise missing. |
| `pi()` | The circle constant π. |
| `presentValue(flows, rate)` | Discounted cash flows. The default `basis: actual/365` uses elapsed days. With `basis: periodic` the first payment is at time zero and each following payment advances one period in input order. |
| `radix(n, base)` | Text representation of an unsigned byte in base 2 through 16. |
| `round(x, digits)` | Number rounded to the given number of decimal places. |
| `shift(n, places)` | Shift an unsigned byte left for positive places and right for negative places, by at most eight positions. Discard overflow and fill with zeros. |
| `sin(angle)` | Sine of an angle in radians. |

## Text

| Form | Result |
|---|---|
| `character(n)`, `code(s)` | Character from a code or code of the first character, for printable ASCII 32–126. |
| `find(pattern, s)` | One-based position of a literal match, ignoring case. No match gives missing. |
| `integer(s)`, `integer(s, fallback)` | Parse an optional sign and one to fifteen ASCII digits. Malformed input gives missing or the integer fallback. Absent input stays absent. |
| `same(a, b)` | Exact text equality, including case. |
| `text(n)` | Integer rendered as text. |
| `trim(s)` | Text with surrounding spaces removed. |
| `upper(s)` | Uppercase text. |

Use `&` to concatenate two text values. For a series of text values,
use `join` with a separator.

## Dates

| Form | Result |
|---|---|
| `date(instant, offset)` | Local date at the supplied offset. |
| `daysBetween(a, b)` | Signed number of days from date `a` to date `b`. |
| `monthStart(d)`, `monthEnd(d)` | First or last calendar day of the month. |
| `shiftMonths(d, n)` | Date moved by whole months, capped at the destination month's last day. |
| `today()` | Date supplied for this request. |
| `year(d)`, `month(d)`, `day(d)` | Year, month or day component. |
| `years(a, b)` | Completed years between the dates. |

A date interval `start..end` includes both endpoints. Reversed bounds give
an empty interval. To select members by an observed date, use a date
property of the role. To shift or accumulate calendar periods, use a
level of a bound calendar.

| Form | Selection |
|---|---|
| `during(property, interval)` | Members whose date property falls within the interval. |
| `through(property)` | Members dated on or before the current date. |
| `corresponding(level, offset)` | Corresponding day in the shifted period. |
| `period(level, offset)` | Entire shifted period. |
| `toDate(level)` | Current period through the last visible day. |
| `trailing(dayLevel, n)` | Window of `n` calendar days ending on the last visible day. |

## Statistics

| Form | Result |
|---|---|
| `confidence(mean(items), level)` | Two-sided normal interval with fields `lower` and `upper`. Supply a literal confidence level strictly between 0 and 1, such as `95%`. |
| `deviation(items)` | Sample standard deviation. Fewer than two known observations give missing. |
| `median(items)` | 50th percentile of the observations. |
| `normal(centre, spread)` | Normal distribution for a probability or quantile calculation. |
| `percentile(items, p)` | Percentile at a literal fraction from 0 through 1, inclusive. |
| `predict(model, features)` | Numeric estimate from a bound external predictor. The feature record supplies named inputs for each key. |
| `probability(distribution > threshold)` | Upper-tail probability for a normal distribution. Use `<` for the lower tail. |
| `quantile(distribution, p)` | Lower-tail quantile of a normal distribution with positive spread and 0 < p < 1. |

The expression `regress y on x in observations` fits a line to paired
observations of `x` and `y`. Name the fit to read its `slope`, `intercept`
and `r2` fields or call it with one predictor value. See the [syntax for
regression, sampling and estimation](Grammar.md#expressions).

## Model information

| Form | Result |
|---|---|
| `assignments(scenario)` | Records with `name`, `original` and `value` in assignment order. |
| `columns(role)` | Records with `name`, `isKey` and `nullable` in the domain table's column order. |
| `dependencies(roots)` | Dependencies reachable from the supplied roots through the bound dependency graph. |
| `functions()` | User-defined functions with explicit parameters, ordered by name. Each record has `name` and `parameters`. Each parameter has `name` and `type` in declaration order. |
| `measures()` | Visible fact measures in the model, ordered by name. Each record has `name`, `source`, `calculated` and `value`. |
| `original(x)` | Value before scenario overrides. |

## Diagnostics

`observe(expr)` returns a record describing the **outermost** operation
in `expr`. An earlier failure reaches that operation as a missing input.

| Outcome | `value` | `absent` | `failed` |
|---|---|---|---|
| Successful calculation | Result | `false` | `false` |
| A required input is missing | Missing | `true` | `false` |
| Inputs are present but the operation has no defined result | Missing | `false` | `true` |

Supported operations include division, powers, `ln`, `quantile`, strict
`integer` conversion, `character`, `code`, `bitAnd`, `shift`, `choose` and
`radix`. An ordinary absence, such as an unsuccessful text search, has
no failure flag of its own. Engine exceptions still interrupt the request.
