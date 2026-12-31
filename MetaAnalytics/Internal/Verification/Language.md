# By language reference

[First steps](README.md) · [By, DAX and MDX](Translation.md)

A measure answers a question at a particular point in an analysis. The expression
`profit / revenue` means something at a shop, at a market and at the total.
A useful definition keeps working when the point changes.

[Reading a definition](#reading-a-definition) · [Roles and selections](#roles-and-selections) ·
[Collections](#collections) · [Order and time](#order-and-time) ·
[Reports](#reports) · [Grammar](#grammar) · [Operation index](#operation-index) ·
[Model bindings](#model-bindings) · [Example library](Examples.md)

## Reading a definition

Here is the complete [Comparison analysis](../../Script/Examples/Analysis/Comparison.mas).

```mas
analysis Comparison

input revenue: Number
input profit: Number
role year: Year

comparison(measure x) = {
    current: x
    previous: x[year: previous(year)]
    change: current - previous
    growth: change / previous
}
sales = comparison(revenue)
earnings = comparison(profit)
show sales, earnings by year
```

Read the last line first. There is one row per year. Each of the two records
expands into four fields. In the [annual fixture](../../DeploymentTests/Annual.cs),
revenue rises from 100 to 150 while profit rises from 20 to 45. On the 2025 row,
`sales.change` is 50 and `earnings.growth` is 1.25, or 125%. On the first row
both fields are missing. The two current amounts are still available.

The parameter `measure x` lets the body ask for the same calculation at a
different year. The distinction matters when the argument is itself a calculation.

```text
change(measure x) = x - x[year: previous(year)]
margin = profit / revenue
marginChange = change(margin)
incrementalMargin = change(profit) / change(revenue)
```

With those figures, `marginChange` is 0.30 − 0.20, a gain of ten percentage
points. `incrementalMargin` is 25 / 50, or 50%. The placement of the division
expresses the whole difference. See [Change](../../Script/Examples/Analysis/Change.mas).

### Names, parameters and fields

- An `input` names something the analysis expects to receive. A `role` names
  a way of using a domain. A definition gives a name to an expression.
- Names are case-sensitive. Top-level definitions may refer forward. Circular
  dependencies are rejected. A local name takes precedence over an outer name.
- A function sees its parameters and the names in its definition's environment.
  Passing a measure lets it change the coordinates of that measure. A local
  name in the caller cannot change the meaning of an unrelated name in the body.
- A named record binds each field **after** its expression. Later fields can
  use it directly. Outside the record use `sales.previous`. Inside the example,
  `previous` names a field and `previous(year)` invokes an operation.
- Supply each parameter once. Use positional arguments in declaration order or
  named arguments such as `comparison(x: profit)`. A positional argument uses
  its written position even if another argument has a name.

| Parameter | What the body can do | Example |
| --- | --- | --- |
| `measure x` | Read a numeric expression at other coordinates | `x[year: previous(year)]` |
| `value x` | Keep a reading or a set of role members as it was at the call | `sum((if revenue > x then 1 else 0) by selected shop)` |
| `set group` | Restrict iteration to members of the right domain | `x by account in group` |
| `record part` | Read named fields | `part.size` |
| `window w` | Apply a compatible time window | `x[w]` |

These are the parameter kinds recognized by the measure and report projection.
Initial-capital spellings such as `Measure` also work. Equivalently, write
`x: measure` instead of `measure x`. An input type such as `Orders` describes
a requirement on the host.
Spelling a new type name alone supplies no data or operations.

### What travels with a call?

```mas
ahead(measure x, value anchor) = sum((if x > anchor then 1 else 0) by selected shop)
better = ahead(revenue, revenue)
```

In the row for shop 2, this asks how many selected shops earned more
than shop 2. Both arguments name revenue. The first follows the shop
being visited. The second keeps shop 2's revenue. Pass `anchor` through
another function and it still carries that same amount.

The same choice applies to membership. A `set` parameter lets the body
choose members again at each new coordinate. A `value` parameter keeps
the chosen members. Their measures can still change. See
[one choice or several](Examples.md#one-choice-or-several).

The deployed report path supports numbers, predicates and sets of members
of one role as values. Such functions return numeric or Boolean readings,
individually or in records. The binding lives in the report calculation.

## Roles and selections

A **domain** supplies members. A **role** says which question a member answers.
Both `origin` and `destination` can range over `Airport`. Changing the
destination leaves the origin alone. A **coordinate** is the choice for one
role. Every cell inherits the choices from its surroundings.

At a row for one shop, with several shops selected, compare these readings.

| Expression | Which shops contribute? |
| --- | --- |
| `revenue` | The current shop |
| `revenue[shop: selected]` | The request's selection of shops |
| `revenue[shop: all]` | The full shop domain available to the query |
| `revenue[shop: leaders]` | The members chosen by `leaders` |
| `one(current(shop))` | The shop key when exactly one shop is in scope, otherwise missing |
| `count(current(shop) intersect leaders)` | How many of the current shops are leaders |
| `mean(revenue by selected shop)` | Read revenue separately for each selected shop, then average the readings |

The other roles keep their choices. `selected` restores the population supplied
by the request, even if a report only shows its leading member. `all` cannot
grant access to unavailable data. See [Shares](../../Script/Examples/Analysis/Shares.mas).

`current(shop)` returns a set. Read it wherever the calculation runs.
On a shop row it contains that shop. An iterator supplies its own shop on
each visit. A bracket can supply several at once. In `by shop in …`, the
restriction runs before the report visits any shop, so the starting set is
the selection. A shop with no sales still has an identity.

```mas
here = current(shop)
others = (selected shop) except here
peerRevenue = revenue[shop: others]
```

By chooses `others` while the original shop is still current. Only then
does it move to the other shops and read their combined revenue.

### Simultaneous and successive choices

One bracket evaluates all its selectors in the same incoming cell.
With two brackets read **from the outside in**, starting at the right.

```text
leaders = top 1 shop by revenue with ties
strongest = top 1 region by revenue with ties
pair = revenue[region: strongest, shop: leaders]
flipped = revenue[shop: leaders, region: strongest]
shopFirst = revenue[region: strongest][shop: leaders]
regionFirst = revenue[shop: leaders][region: strongest]
```

Take this [regional fixture](../../DeploymentTests/RegionalData.cs) before refresh,
including all years. Start at region 1, shop 3.

| Revenue | Shop 1 | Shop 2 | Shop 3 |
| --- | ---: | ---: | ---: |
| Region 1 | 1,070 | 130 | **100** |
| Region 2 | 80 | 50 | 840 |

- `pair` picks the strongest region for shop 3 and the leading shop for
  region 1. Their intersection is region 2, shop 1, worth **80**. `flipped`
  swaps the selectors inside the bracket and gives the same answer.
- `shopFirst` picks shop 1 in region 1, then compares the regions for shop 1.
  Region 1 wins at **1,070**.
- `regionFirst` picks region 2 for shop 3, then compares shops in region 2.
  Shop 3 wins at **840**.

A choice can also be made at one coordinate and used at another. In
[Defending](../../Script/Examples/Analysis/Defending.mas),
`winners = leaders[season: contest]` identifies riders in the contest season.
`points[rider: winners]` then reads their points in the displayed season.
The two roles share season keys and need independent bindings.

**A choice belongs to the point where it is written.** In
`typical[region: strongest]`, select the regions once, then evaluate
`typical` with that selection. If `typical` iterates shops, every shop
sees the same regions. Put the bracket inside the iteration to let each
shop choose. The [worked comparison](Examples.md#when-does-the-winner-get-chosen)
shows why the difference survives even when every tie is retained.

## Collections

The key question is **what counts once**.

| Form | Meaning |
| --- | --- |
| `x by shop` | A series of readings, one per shop in the population |
| `x by shop in leaders` | A series restricted to the qualifying shops |
| `line.quantity * line.price for line in sales` | One result per occurrence in the source |
| `orders where damage > 0` | Orders satisfying a condition |
| `buyers of late` | Buyers reached through the relationship from late orders |
| `a intersect b`, `a except b`, `a union b` | Common members, members only in the first set, or members in either set |
| `origin cross destination` | Ordered pairs of members |
| `distinct (origin, destination) in flights` | The distinct pairs actually observed |
| `x over warehouse sum over day last known` | Sum warehouses at each day, then take the last day with a value |

Compare two ways of asking for buyers affected by delivery problems.

```text
late = orders where delivered > promised
damaged = orders where damage > 0
joint = buyers of (late intersect damaged)
both = (buyers of late) intersect (buyers of damaged)
separate = both except joint
```

A buyer with one late undamaged order and a second damaged order delivered on
time belongs to `both` and `separate`. No single order qualifies for `joint`.
[Incidents](../../DeploymentTests/Incidents.mas) passes all three groups through
one reusable definition.

### Reading a set or reading each member

`margin[shop: leaders]` asks for the margin of the group. If margin is profit
divided by revenue, that means dividing the group's profit by its revenue.
`mean(margin by shop in leaders)` gives each known shop margin the same weight.
Changing `mean` to `sum` still computes each margin separately.

For pairs, both operands of `union`, `intersect` and `except` must carry the
same roles in the same order. `origin cross destination` and
`destination cross origin` are different even when both use the same
airport codes. A `set` parameter preserves the pair. In a summary,
`count(routes)` counts the pairs once each, while `demand[routes]`
reads all the requests on those routes.

### Empty, missing and zero

`empty orders` asks whether there are rows. `any missing orders.amount`
asks whether an amount is unknown. A known zero counts as a reading.
[Missing](../../Script/Examples/Analysis/Missing.mas) makes the policy explicit.

```text
sales = if empty orders then 0 else if any missing orders.amount then missing else sum(orders.amount)
reported = sum(known(orders.amount))
complete = count(known(orders.amount)) = count(orders)
```

The first calculation refuses a partial sum. The second deliberately accepts
one. The third lets a subsequent calculation decide what to do. Division by
zero leaves a ratio missing in the annual example. Its numerator and denominator
are still usable.

### Rows of your own

Use `rows` when you know which observations belong together and
want their values to follow the current coordinate.

```text
targets = rows(
    {actual: received, goal: site.receivingGoal},
    {actual: shipped, goal: site.shippingGoal}
)
progress(record indicator) = indicator.actual / indicator.goal
attainment = mean(progress(k) for k in targets)
```

Each record supplies the same field names. Order and repetitions
survive. A `for` expression visits each row in that order. Use `count`
for the number of items, `sum` or `mean` for their present numeric
values and `join` with a literal separator for text. An empty numeric
reading stays missing. The number of constructed rows is fixed at
binding. For data-dependent membership use a role population.

The same operations can read definitions. In
[Scorecard](../../DeploymentTests/Scorecard.mas), `m.value` is a measure.
You can pass it to a calculation and change where it is read.

| Collection | Fields in each item | Order |
|---|---|---|
| `columns(site)` | `name`, `isKey`, `nullable` | Bound table column order |
| `measures()` | `name`, `source`, `calculated`, `value` | Visible fact measures in the input module by name |
| `functions()` | `name`, `parameters` | Authored definitions with explicit parameters by name |
| `fn.parameters` | `name`, `type` | Declaration order |
| `assignments(reroute)` | `name`, `original`, `value` | Scenario assignment order |

These inventories describe the bound model and script. New data can
change the values at refresh. A change to the inventory itself requires
binding the revised definitions.

## Order and time

Choosing members, ordering them and reading a neighbour are three separate
decisions. Use a ranked set to decide who qualifies. Use a named order when
another calculation needs the position itself.

```text
order field = rider by time asc, bib asc within race
podium = field[1..3]
ahead = time[field - 1]
gap = time - ahead
neighbours = field[-2..+2 relative]
localPace = mean(time by rider in neighbours)
```

[Race](../../Script/Examples/Analysis/Race.mas) restarts the order for each race.
Absolute positions start at 1. Ranges include both ends. In a relative range,
0 is the current position. At the ends of the order only existing members
contribute. The first rider has no time ahead, so the first gap is missing.

In [Standing](../../DeploymentTests/Standing.mas) the window itself becomes a
parameter. Averaging the neighbours' gaps requires finding **each neighbour's**
predecessor. That rider may be outside the window.

### Place and position

The second report in Standing orders the same riders by time alone.

```text
order clock = rider by time asc within race
clockPlace = place(clock)
clockPosition = position(clock)
rankAhead = clockPlace[clock - 1]
firstTime = time[at(clock, 1)]
```

| Reading | Rule within the current race |
| --- | --- |
| `place(clock)` | One plus the number of riders strictly ahead on the declared keys. Two riders sharing third place leave the next rider fifth. |
| `position(clock)` | One-based slot of this rider. The model's input order breaks ties. |
| `x[at(clock, n)]` | Read `x` at slot `n` using the same tie rule. Supply a positive integer literal. A slot past the end returns missing. |

Both positional readings require a bound input order to resolve ties.
It has no effect on place. Adding bib as an explicit key makes `place(field)`
compare both time and bib. See [who came third](Examples.md#who-came-third).

### Ordering by a calculation

The sort expression can itself choose a population. Compare these readings
from [Regional](../../DeploymentTests/RegionalRankings.mas).

```text
inWinner = revenue[region: strongest]
order bySales = shop by revenue desc within year
order byBest = shop by inWinner desc within year
aheadFixed = revenue[bySales - 1][region: strongest]
aheadLocal = inWinner[byBest - 1]
```

`aheadFixed` uses the displayed shop's winning regions for the whole order
and the value read there. `aheadLocal` lets every candidate choose its
winning regions. In both cases the first shop has no predecessor.

| Need | Write | Effect |
| --- | --- | --- |
| Limit membership | `top 5 shop by margin` | At most five. An exact cutoff needs a defined input order to break ties. |
| Keep peers | `top 5 shop by margin with ties` | All members tied at the cutoff qualify. |
| Reverse the comparison | `bottom 5 shop by margin with ties` | Prefer the lowest scores. Missing scores rank after numbers. |
| Read an ordered occurrence | `journey[2].station` | The station on the second visit, even if it was also the first. |
| Count repeats so far | `occurrence(station)` | Includes the current occurrence in the ordered sequence. |

In the [Performance](../../Script/Examples/Analysis/Performance.mas) fixture,
two shops tie for fifth. The binding supplies a unique input position per
shop. Changing those positions can change membership without changing a
single sale. Specify display order separately when it matters.

### Previous member, whole period or elapsed period?

| Expression | Question |
| --- | --- |
| `x[year: previous(year)]` | What was the value at the preceding year key? In the annual fixture, 2025 precedes 2027. |
| `x[period(fiscal.Month, -1)]` | What was the value over the whole previous month? |
| `x[corresponding(fiscal.Month, -1)]` | What was the value on the corresponding day of that month? |
| `x[toDate(fiscal.Month)]` | What has accumulated in this month through the last visible day? |
| `x[trailing(fiscal.Day, 7)]` | What was the value over the seven-day window ending there? |

`previous(year)` needs one current member. It takes the greatest integer key
below that member in the whole domain. Changing display order, selecting a
single year or omitting sales in a year leaves that order intact. At the
first key the shifted reading is missing, even if its body clears the year
filter. A set of years supplies no single starting point.

The last four forms require a bound [calendar](../../Script/Examples/Calendar.mas).
For comparisons that preserve several properties of a day, specify them
together. In [Comparable](../../Script/Examples/Analysis/Comparable.mas), the
matching unit is the pair `(week, weekday)`. Seeing (1,1) and (2,2) in the
elapsed period gives no reason to include (1,2) or (2,1) in the comparison.

```text
elapsed = toDate(fiscal.Quarter)
comparable = elapsed shifted -1 fiscal.Year matching week, weekday
current = revenue[day: elapsed]
prior = revenue[day: comparable]
growth = current / prior - 1
```

### Calendar days and observed days

A month has an end even when nobody reports on that day. In
[Balances](../../DeploymentTests/Balances.mas), May has 31 civil days and
one trading day. These expressions answer different questions.

```text
calendarMonth = monthStart(day.traded)..monthEnd(day.traded)
civilDays = count(calendarMonth)
review = at(calendarMonth, 30)
listedDays = count(during(day.traded, calendarMonth))
```

Both ends belong to the interval. `first` and `last` read its bounds.
`at` takes a positive, one-based position. The thirtieth day of February
is missing. Reversing the bounds gives an empty interval. These operations
can return a date without creating any rows in the model.

`during` chooses members of the named role whose dates fall in the
interval. `through(day.traded)` chooses all members up to and including
the current date. Both use the full role, ordered by that property.
Use `min(day.traded by selected day)` and `max(day.traded by selected day)`
for the bounds of the selection itself.

```text
closing(measure x, set days) = last(known(x by day in days))
history = through(day.traded)
throughLast = closing(balance, history)
carried = sum(throughLast by selected account)
```

`last` takes the value on the final day. Adding `known` skips missing
readings and retains zero. The same choice applies to `first`. An
ambiguous endpoint with several qualifying members on the same date
returns missing. A role key alone supplies no chronological order.
The final line chooses a closing date independently for each account.

`year`, `month` and `day` extract parts of a date. `daysBetween(a, b)`
counts signed days from a to b. `shiftMonths(d, n)` uses a whole number
of months and clamps to the last valid day in the destination month.
March 31 shifted back one month in 2024 gives February 29.

## Reports

A definition can be consumed by several reports, another definition or a
request from the host. A report names the readings to return and the
coordinates at which to read them.

```text
show revenue, profit, margin
    by region, shop
    across year, quarter
    where year in 2020..2025
    keep margin > 0
    order shop by revenue desc within region
    subtotal region
    total
```

In this [matrix](../../Script/Examples/Analysis/Regional.mas), `where` limits the
column years. `keep` decides which shop rows appear. The subtotal reads the
region again, including loss-making shops. In one quarter no shop qualifies
and the region still reports a loss of 5. Summing the visible rows would give
the wrong answer.

Use `grouped(role)` to ask whether a row or column still identifies a
member of that role in the displayed cell.

```mas
summaryProfit = if grouped(shop) then missing else profit
show revenue, summaryProfit by region, shop subtotal region total
```

In a shop row, the second value is empty. On a region row it shows
the region's profit even if just one shop is visible. The grand total
shows profit for all regions. An `across` role stays grouped at every
row depth. A filter, an iterator or a single selected key cannot add
a role to the display.

Use `filtered(shop)` to ask whether the calculation currently restricts
shop. Use `filtered(salesRows)` to ask whether a restriction reaches the
bound fact input through any of its direct role relationships.

| Cell | `grouped(shop)` | `filtered(shop)` | `filtered(salesRows)` |
|---|---|---|---|
| Shop inside a region | Yes | Yes | Yes |
| Same cell after `[shop: all]` | Yes | No | Yes |
| Region subtotal | No | No | Yes |
| Grand total without a selection | No | No | No |

This table assumes only region and shop supply restrictions. Even if
the region has no sales, it still restricts the sales input. To inspect
the request itself, write `filtered(shop)[shop: selected]`. Explicitly
selecting all shops counts as a selection. Omitting the selection does
not. Both requests can display precisely the same rows.

`keep` takes a Boolean expression evaluated on detail cells. Use
`keep missing profit` to find gaps or `keep profit > hurdle` to compare
two measures. Only a true result admits a cell. Totals retain their
own evaluation context. The [regional reports](../../DeploymentTests/RegionalRankings.mas)
show these choices with the same four axes.

For a simple member list write `show name, team by rider in leaders`. The
report projection accepts a set on a single row role. Rankings, the
selected population and their intersections, unions and differences must
refer to the same role. The row restriction leaves the selection intact.
See [outside shops](README.md#reading-a-calculation). Use
unrestricted axes for a two-role comparison such as
`show performance by contest across season`. The matrix form uses named
readings, integer axis keys, an inclusive column range and a Boolean
expression for `keep`. It can order the last row role by a displayed
measure within its parent.

### Let an earlier role choose the next population

In `show name by ticket, desk in options`, By reads `options` for
each ticket. Each matching desk contributes one row with both keys.
An empty population contributes no pair. Keep the report at ticket
grain and read `count(options)` and `one(options)` to retain every
ticket and distinguish no match from several. See
[Routing](../../DeploymentTests/Routing.mas).

### Read the order on screen

The report consumer supplies a sequence of distinct integer keys via
`WithDisplay` on a single unrestricted row axis. `displayed(point)`
reads the surviving keys in that order. Relative readings require a
current member in the display. A requested key absent from the model
occupies no slot. The sequence can change between requests.

```text
screen = displayed(point)
slot = position(screen)
previousValue = magnitude[screen - 1]
path = join(pair by point in screen, ",")
```

[Trace](../../DeploymentTests/Trace.mas) uses a numeric pair with two
different delimiters. If labels can contain those characters, choose
a representation that handles escaping.

### Following a hierarchy

```mas
organisation = hierarchy employee under employee.manager
depth = count(ancestors(employee))
parent = ancestors(employee, 1)
managerPay = salary[employee: parent]
childCount = count(descendants(employee, 1))

show depth, managerPay, childCount by organisation
```

The second argument counts links. Use a positive integer literal.
`descendants(employee, 2)` returns only grandchildren. Omit the argument
to reach every strict descendant. A missing generation gives an empty set.
At a root, `depth` is zero and `one(parent)` is missing.

Use `by employee` for ordinary key order. Use `by organisation` to visit
the parent first and finish its branch before the next sibling. Roots
and siblings follow ascending numeric key order.

```mas
leaders = top 3 employee by salary with ties
show depth, childCount by expand(organisation, leaders)
```

`expand` takes the hierarchy and the members whose children to show.
Roots always appear. A row is visible exactly when all its ancestors
are open. An empty set shows only roots. Closing a branch leaves the
descendant calculations intact. Use a single row axis for this view.
The [binding](../../DeploymentTests/Program.Organisation.cs) supplies the
root marker and maximum chain length.

### Detail and scenarios

[Invoice](../../Script/Examples/Analysis/Invoice.mas) specifies the rows behind
a reading. The report offers drill-through. The caller chooses a coordinate.
Two lines with identical displayed values retain their separate identities.

```text
detail revenue = { invoice, customer, product, quantity, price, amount } for line in lines
show revenue by region, shop drill through detail
```

[Expansion](../../Script/Examples/Analysis/Expansion.mas) changes two inputs
together and asks how their dependent measure responds. Each assignment
reads the original situation. `original(x)` reads outside scenario overrides.

```text
scenario expansion {
    price = original(price) * 1.05
    volume = original(volume) * 1.12
}
show profit, profit[expansion], profit[expansion] - profit by year across region
publish expansion as Planning.proposal
```

`publish` supplies proposed values and names a destination. Applying them to
a planning system is a separate operation.

## Grammar

This section describes the **analysis** part of a UTF-8 `.mas` file.
It gives the spelling of an expression independently of the model bindings
and target capabilities it may need.

### Names and literals

| Form | Rule |
| --- | --- |
| `sales_2025` | Start with a letter or underscore. Continue with letters, digits or underscores. |
| `` `Net sales` `` | Backticks quote an identifier. Double a backtick inside the name. |
| `"She said ""yes"""` | Double quotes delimit text. Double an interior quote. Quoted tokens stay on one line. |
| `0`, `1.05`, `-7`, `6%` | Use a decimal point with digits on both sides. A sign is an operator. Postfix `%` divides by 100. |
| `true`, `false`, `missing` | Built-in names for logical values and an absent value. |
| `-- note` | A comment runs to the end of the line. Leave a space in `a - -b` to distinguish two minus signs. |

Keywords use the spelling shown here. Their position matters. For example,
`order` can name an input, while `order field = ...` declares a sequence.
A parameter named `all` can supply a set where a bare `all` would usually
reset a role. Prefer a descriptive name. Most built-in function names
are reserved. For `current` and `expand`, an authored function with the
same name takes precedence.

### Declarations

Start with `analysis` and the analysis name on a line of their own. Follow with
one or more declarations, each starting on a new line. An expression or
report may continue on later lines. Indentation is for the reader.

In the grammar below, quoted words and punctuation are literal. A suffix
`?` means optional, `*` means zero or more and `|` separates alternatives.
`name` includes quoted identifiers. `expr` stands for an expression.

```text
analysis     = "analysis" name newline declaration (newline declaration)*
declaration  = "input" name ":" name
             | "role" name ":" name
             | name parameters? "=" expr
             | "order" name "=" expr "by" keys partition?
             | "scenario" name "{" assignments "}"
             | "detail" name "=" expr
             | "publish" name "as" expr
             | "show" expressions clause*

parameters   = "(" formal ("," formal)* ")"
formal       = name name | name ":" name
assignments  = name "=" expr (separator name "=" expr)*
separator    = "," | newline
expressions  = expr ("," expr)*
keys         = key ("," key)*
key          = expr ("asc" | "desc")?
partition    = "within" expr
clause       = "by" expressions | "across" expressions
             | "where" expr | "keep" expr
             | "order" expr "by" keys partition?
             | "subtotal" expressions | "total" | "drill" "through" name
```

Write each report clause at most once. Put `by` first for the deployed report
writer. Its row roles are required. A sort key defaults to `asc`. When a field
itself uses `by` or `where`, enclose that expression in parentheses or pass it
to a function, as in `show mean(time by rider) by race`.

### Expression forms

The forms below describe how to assemble an expression. Use the
[binding strengths](#binding-strength) to decide which operands belong
together. Parentheses always let you group them explicitly.

```text
expr         = atom | prefix expr | expr postfix | expr binary expr
             | conditional | ranking | sequence | pick | iteration
             | reduction | shift | tree | fit | solutions | sample | estimate
atom         = name | number | text | name "(" arguments? ")"
             | "(" expressions ")" | "{" fields "}"
fields       = name ":" expr (separator name ":" expr)*
             | expr (separator expr)*
arguments    = argument ("," argument)*
argument     = (name ":")? expr
prefix       = "+" | "-" | "not" | "empty" | "missing" | "any"
             | "distinct" | "selected"
postfix      = "." name | "[" arguments "]" | "%"
binary       = "^" | "*" | "/" | "+" | "-" | "&" | ".."
             | "=" | "!=" | "<" | "<=" | ">" | ">=" | "in" | "and" | "or"
             | "of" | "via" | "intersect" | "cross" | "union" | "except"
             | "where" | "by"

conditional  = "if" expr "then" expr "else" expr
ranking      = ("top" | "bottom") count expr "by" expr ("with" "ties")?
sequence     = expr "ordered" "by" keys partition?
pick         = ("first" | "last") name "in" expr
iteration    = expr "for" name "in" expr
reduction    = expr "over" role method
method       = "sum" | "mean" | "min" | "max"
             | ("first" | "last") "known"?
shift        = expr "shifted" offset level ("matching" expressions)?
tree         = "hierarchy" name "under" expr
fit          = "regress" expr "on" expr "in" expr
solutions    = "solve" name "where" expr
sample       = "sample" count expr ("stratified" "by" expr)?
               (("with" | "without") "replacement")? ("seed" expr)?
estimate     = "approximate" expr "within" expr "at" expr "confidence"
```

A single expression in parentheses groups it. Two or more make a tuple.
The `..` range operator allows a trailing `relative` inside a sequence slice.
Use named or unnamed fields consistently within a record. In a scope
`[role: selection]` the label must resolve to a declared role. Each named
argument or field can occur once per list. In `x for row in rows`, the name
`row` belongs to the expression `x` and the source `rows` is read in its
surroundings.

For the compact forms above, `count` is a positive whole number, `role` is a
role name, `offset` a signed integer and `level` a calendar property. Use
parentheses around compound operands. Keep a prefix such as `selected` on
the same line as the start of its operand.

### Binding strength

Rows below run from strongest to weakest. Ordinary binary operators at a
given strength group to the left, except `^`, which groups to the right.

| Strength | Operators |
| ---: | --- |
| 17 | `.`  `[...]`  `%` |
| 16 | Unary `+` and `-`, prefix `empty` `missing` `any` `distinct` `selected` |
| 15 | `^` |
| 14 | `*` `/` |
| 13 | `+` `-` |
| 12 | `&` |
| 11 | `..` with optional `relative` |
| 10 | `=` `!=` `<` `<=` `>` `>=` `in` |
| 9 | `and` |
| 8 | `or` |
| 7 | `of` `via` |
| 6 | `intersect` `cross` |
| 5 | `union` `except` |
| 4 | `shifted` `over` |
| 3 | `where` |
| 2 | `by` `ordered by` |
| 1 | `for` |

`not` includes comparisons and stops before `and` or `or`. Thus
`not a = b and c` reads as `(not (a = b)) and c`. Unary signs bind more
tightly than exponentiation. Write `-(x ^ 2)` for the negative of a square.

### Reading a failed calculation

```text
check = observe(integer(symbol))
recovered = if check.failed then -1 else check.value
show check, recovered by entry
```

| `symbol` | `value` | `absent` | `failed` | `recovered` |
|---|---:|---|---|---:|
| `"0"` | 0 | false | false | 0 |
| `"A"` | missing | false | true | −1 |
| missing | missing | true | false | missing |

Observation describes the outermost operation. In this example a
failure in the calculation of `symbol` arrives as a missing input.
Observe each step separately if that distinction matters. Division,
normal quantiles, logarithms, powers, the numeric code operations and
strict integer parsing have a defined failure domain. An unsuccessful
text search is ordinary absence. The diagnostic fields are values in
the report. Engine exceptions still interrupt the request.

## Operation index

Use this index to find a form in context. The linked analyses specify the
required inputs and the shape of the result. Individual operations impose
further requirements on the model.

| Question | Forms and constraints |
| --- | --- |
| What values are present? | `empty rows`, `missing x`, `any missing rows.amount`, `known(rows.amount)`. Use `count` for cardinality and `one` to take a unique result. |
| How do I reduce a series? | `sum`, `mean`, `min`, `max`, `first`, `last`. Use `distinct` to remove repeats. [Visits](../../Script/Examples/Analysis/Visits.mas) distinguishes stops from stations. |
| Which path defines the role? | `revenue[country via order.deliveryAddress]`. [Addresses](../../Script/Examples/Analysis/Addresses.mas) gives billing and delivery different paths on the same axis. |
| Which members are related? | `hierarchy employee under employee.manager`, `ancestors(employee)`, `descendants(employee)`, `siblings(employee)`. In [Organisation](../../Script/Examples/Analysis/Organisation.mas), descendants exclude the employee. The binding supplies a root marker and a depth bound. |
| How should a label read? | `upper`, `trim`, `text`, `&`, `round(value, digits)`, `years(born, today())`. [Labels](../../Script/Examples/Analysis/Labels.mas) uses a supplied date and converts an integer age to text. |
| What depends on the viewer? | `date(session.now, session.timezone)`, `convert(revenue, currency, at: day)`. [Session](../../Script/Examples/Analysis/Session.mas) receives the instant, offset, allowed regions and exchange-rate binding. |
| Where does the distribution lie? | `median(x)`, `percentile(x, 95%)`, `deviation(x)`, `confidence(mean(x), 95%)`. Percentile fractions include 0 and 1. Confidence levels exclude them. [Uncertainty](../../Script/Examples/Analysis/Uncertainty.mas) uses a sample deviation and a two-sided normal interval. |
| How often will a threshold be exceeded? | `distribution = normal(centre, spread)`, then `probability(distribution > promised)`. This is a question about a fitted distribution. Counting observed exceedances asks a different question. |
| What does the fitted line predict? | `fit = regress consumption on temperature in observations`, `fit.slope`, `fit.r2`, `fit(temperature: 25)`. [Regression](../../Script/Examples/Analysis/Regression.mas) pairs complete observations by day. |
| What does another model predict? | `predict(timetable, {length: distance, stops: calls})` requests a numeric estimate for each journey from a [bound predictor](#external-predictions). |
| How do I work with growth factors? | `^` raises a number to a power. `ln` takes a natural logarithm and `exp` reverses it. A nonpositive logarithm argument or a fractional power of a negative base gives missing. [Terms](../../DeploymentTests/Terms.mas) also uses `floor` for the whole part of a quotation. |
| Which rates solve the equation? | `presentValue(flows, rate: 6%, basis: actual/365)`, `solve rate where presentValue(flows, rate) = 0`. Actual days over 365 is the default. With `basis: periodic` the first payment is at time zero and each subsequent payment advances one period in input order. The [cash-flow fixture](../../DeploymentTests/README.md#cash-flows) shows both clocks and the solver bounds. |
| How do I draw a sample? | [Sampling](../../Script/Examples/Analysis/Sampling.mas) uses a declared frame, seed, input order and sampling without replacement. An exact distinct count can satisfy an `approximate` request. |
| What is unused? | `measures except dependencies(reports)`. [Catalogue](../../Script/Examples/Analysis/Catalogue.mas) follows the supplied dependency links with a bound on the number of nodes. |

### Conversions, discrete quantities and probability

| Operation | Domain and result |
|---|---|
| `integer(text)`, `integer(text, fallback)` | Optional sign and one to fifteen decimal ASCII digits. Malformed input gives missing or the integer fallback. Absent input stays absent. |
| `same(a, b)`, `find(pattern, text)` | Exact text equality and a one-based literal search ignoring case. No match gives missing. [Codes](../../DeploymentTests/Codes.mas) includes literal wildcard characters. |
| `code(text)`, `character(n)` | The first character's code and its inverse over printable ASCII, 32 through 126. |
| `bitAnd(n, mask)`, `shift(n, places)` | Unsigned bytes. Shift left for positive and right for negative places, up to eight places. Discard overflow and fill with zeros. |
| `radix(n, base)`, `choose(n, k)` | Write a byte in base 2 through 16. Count unordered choices for integers 0 ≤ k ≤ n ≤ 32. Out-of-domain inputs give missing. |
| `sin(angle)`, `pi()` | Angles use radians. [Numbers](../../DeploymentTests/Numbers.mas) derives cosine, hyperbolic sine and parity. |
| `quantile(normal(centre, spread), p)` | Lower-tail quantile for positive spread and 0 < p < 1. Endpoints give missing. [Quantiles](../../DeploymentTests/Quantiles.mas) supplies uniform observations explicitly so a draw can be replayed. |

## Model bindings

An analysis can travel by itself. To give it a model, put a matching
`module` before the `analysis` header. The annual example uses this prefix
with the complete script at the top of the page.

```text
module Comparison

domain Year(key YearKey: Int32)
role year: Year
source Sales(key id: Int64, YearKey: Year, RevenueAmount: Int64, ProfitAmount: Int64)
    by year = YearKey

revenue = sum(Sales.RevenueAmount)
profit = sum(Sales.ProfitAmount)
```

The [module body](../../DeploymentTests/Annual.mas) specifies which column carries
a year and how to obtain each amount. The analysis defines what it means to
compare them. A numeric input can bind to an existing measure of the same name.
An analytical role can bind to a matching dimension by domain name.
Independent copies of one domain, additional routes and explicit input orders require further
[bindings](../../Script/AnalysisConversion.cs).

The module has its own [grammar](../../Script/ScriptParser.cs). In particular,
double quotes enclose **names** there. In the analysis, double quotes
enclose **text**. When the [importer](../../Script/AnalyticsScriptService.cs)
adds to an existing analysis, earlier references must keep their meaning.
Canonical export may change formatting and parameter spelling.

### External predictions

Declare `input timetable: Predictor` and pass it a record of named
features. In [Transit](../../DeploymentTests/Transit.mas), the binding is
`new PredictorBinding("timetable", "journey", "minutesEstimate", ["length", "stops"])`.
It supplies the role, the measure that will hold the answers and the
provider's input order. Field order in the record is immaterial.

One call defines one batch per predictor. Name its result and reuse it.
Features can include numeric role attributes, constants, raw aggregate
readings, arithmetic and ratios independent of prediction results.
The host supplies complete numeric features. Each integer role key has
one answer, which may be missing. Each predictor needs its own result
table keyed by that role and a sum measure over the result column.

Read the estimate at its key. To compare several keys, specify the
reduction, as in `mean(delay by selected journey)`. A new selection
changes the comparison. A new [scoring run](Translation.md#scoring-a-batch)
changes the estimates.

### How to tell what is supported

| Evidence | What it establishes |
| --- | --- |
| [Import and round trip](../../Tests/AnalysisRoundTripTests.cs) | The declarations, expressions and references can be preserved in the [analytical model](../../Workspaces/MetaAnalytics/MetaAnalytics.meta.cs). |
| [Projection](../../Script/AnalysisConversion.cs) | Given these bindings, By can produce model measures and report requests. A report expression can depend on coordinates supplied only by the request. |
| [Finite queries](../../NativeTests/README.md) | The targets can evaluate queries over the supplied fixture values. The fixture specifies its own inputs and bindings. |
| [Deployed models](../../DeploymentTests/README.md) | For the cases exercised, the generated calculations run against processed relational data. The refresh checks change the data while keeping deployed definitions fixed. |

When adapting an example, first identify the role providing each coordinate,
the population each operation reads and the level at which a ratio or other
calculation must be evaluated. Then check the binding against the example.
The [declaration parser](../../Script/Analysis/PlanParser.cs),
[expression parser](../../Script/Analysis/PlanParser.Expressions.cs) and
[name binder](../../Script/Analysis/AnalysisBinder.cs) are useful when a
particular spelling or scope is in doubt.
