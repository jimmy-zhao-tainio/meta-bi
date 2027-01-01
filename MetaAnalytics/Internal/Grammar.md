# Syntax and precedence

[By](README.md) · [Reference](Language.md) · [Functions](Operations.md) · **Syntax** · [Local files](Local.md)

[Names and literals](#names-and-literals) · [Model declarations](#model-declarations) · [Analysis declarations](#declarations) · [Expressions](#expressions) · [Precedence](#precedence)

Every By file starts with `model` and a name on a line of their own.
Save the file as UTF-8 with the extension `.mas`. The name identifies
the model that the declarations belong to.

In [Tickets.mas](Lessons/Tickets.mas), `model Festival` introduces the
tables, a calculation and two reports. A report that should work with
several datasets can instead say what it needs from each one.

```mas
model Festival
input sold: Number
role movie: Movie
show sold by movie
```

Here the author needs a number called `sold` and a way to group it
by movie. The application supplies the calculation, the movies and
their connection to the sales data. The [flight example](../DeploymentTests/Applications.md)
shows how to save that connection in the file.

## Names and literals

Names are case-sensitive. An unquoted name starts with a letter or
underscore and continues with letters, digits or underscores. Keep a quoted
name or text value on one line. Double its delimiter to include it.

| Form | Meaning |
|---|---|
| `ticket_price` | Name |
| `` `Ticket price` `` | Name containing a space |
| `"Ticket price"` | Text |
| `"Room ""B"""` | Text containing quotes |
| `12`, `-7` | Integers |
| `0.75`, `75%` | Decimal fraction and percentage |
| `-- note` | Comment to end of line |

Use a space between adjacent minus signs in a subtraction such as
`3 - -2`. Write digits on both sides of a decimal point. The suffix `%`
divides by 100. The built-in names `true`, `false` and `missing` denote
the two logical values and an absent value.

Some words have special meaning only in certain positions. For instance,
`input order: Number` names an input, while `order` at the start of an
ordering declaration introduces a sequence. Local names take precedence
over outer names. Some built-in function names are reserved. For others,
including `current` and `expand`, a user-defined function takes precedence.

Use distinct names for the model's measures, tables, calendars,
populations and orders. An analysis looks them up in one list. A
measure called `Night` and a domain called `Night` would clash even
if the report never used the measure.

## Model declarations

In the forms below, quoted tokens are literal. A suffix `?` makes the
preceding part optional, `*` allows zero or more repetitions and `|`
separates alternatives. A `name` can be quoted. These rules describe
declarations. The [cinema model](Lessons/Tickets.mas) shows how they fit
together in a file.

### Tables and reports

When a file defines its own tables, declare them before the first
calculation or report. A reusable report can start directly with its
[declarations](#declarations). To supply stored measures, use a
[stored block](#stored-definitions).

```text
modelFile   = "model" name newline (tables | storedBlock | reports)
tables      = tableDecl (newline tableDecl)* (newline reports)?
storedBlock = "stored" "{" modelItem (newline modelItem)* "}" (newline reports)?
reports     = declaration (newline declaration)*
tableDecl   = "table" name "(" tableColumn ("," tableColumn)* ")"
tableColumn = "key" name ":" scalar | name ":" scalar nullable? | name ":" tableName
scalar      = "Int32" | "Int64" | "Decimal" | "Double" | "Date" | "Boolean" | "String"
            | "Int" | "Text"
nullable    = "?"
```

- `scalar` means that the column holds individual values such as integers
  or text. `Int` and `Text` are aliases for `Int64` and `String`. A trailing
  `?` permits a missing value. A key must always have a value.
- A table can have at most one key. A table used as a column type must
  have one. Its name can appear before or after the table that uses it.
- `Feature: Movie` makes `Feature` a reference to the key of `Movie`.
  The column must contain a matching key and cannot itself be a key.
  Use the full name, such as `Screening.Feature`, to group or filter
  by that reference. Quote each part separately if needed.

### Stored definitions

Use `stored { … }` when defining measures for a workspace that already
distinguishes sources and their related domains. The block holds the
source definitions, relationships, calendars and measures. Close the
block before writing report declarations. In a new workspace, declare
each source and column explicitly. In an existing one, previously
saved objects are available by name.

```text
modelItem   = "domain" name "(" columns ")"
            | "role" name ":" name
            | "source" name "(" columns ")" ("by" links)?
            | "calendar" name "on" name "(" levelDef ("," levelDef)* ")"
            | "population" name "by" names "=" name
            | "order" name "=" population "by" name ("asc" | "desc")?
            | "hidden"? name ("on" name)? ("by" name)? "=" modelExpr

columns     = column ("," column)*
column      = "key"? name ":" name nullable?
links       = link ("," link)*
link        = name "=" name
levelDef    = name ("=" name)?
names       = name ("," name)*
population  = name | "selected" "(" name ")"
```

- A domain has one non-null key. To connect it to a source inside `stored`,
  declare a role for the domain and write `by roleName = columnName` on
  the source. The column holds a non-null domain key. Inside the block,
  each domain supports one role. Outside it, assign roles separately with
  [`apply`](#applying-a-role).
- Scalar column types are `Int32`, `Int64`, `Decimal`, `Double`, `String`,
  `Date` and `Boolean`. `Int` means `Int64` and `Text` means `String`.
  A source column can also use its domain name as its type. A trailing
  question mark allows nulls, as in `Decimal?`.
- When imported alone, a stored block needs a measure, population or
  order. When combined with report declarations, it can supply just
  the source definitions.

### Model expressions

In a stored block, `modelExpr` accepts measures, signed 32-bit integer
constants, aggregates, arithmetic,
numeric conditions or one of the specialised forms below. Parentheses
group expressions. Multiplication and division precede addition and
subtraction. Operators at the same level group from the left.

| Form | Rule |
|---|---|
| `sum(source.column)` | Use `sum`, `mean`, `min` or `max` on a numeric column. |
| `sum(known(source.column))` | Wrap a nullable column in `known` before aggregating. |
| `count(source.column)` | Count values. Use `count(known(source.column))` for a nullable column. |
| `count(distinct(source.column))` | Count distinct values of a non-null column. |
| `if a > b then x else y` | Compare numeric expressions with `=`, `!=`, `<`, `<=`, `>` or `>=`. The last branch can return `missing`. |
| `measure("id")` | Refer to an existing measure by its quoted identity. |

Use `on` to specify which source owns a measure. A measure declared
with `by` defines a score per member. For example, a score based on a
sum must say what happens when the source has no rows for that member.
The links below lead to complete model definitions.

| Subject | Model definition |
|---|---|
| A score per member and the rule for an empty source | [Peers](../Script/Examples/Peers.mas) |
| Calendar levels, period offsets and trailing windows | [Calendar](../Script/Examples/Calendar.mas) |
| Membership and repeated occurrences | [Population](../Script/Examples/Population.mas) |
| Ranking and absolute or relative positions | [Order](../Script/Examples/Order.mas) |

## Declarations

Write one declaration per line after the model name, tables or stored block.
Expressions and reports can continue on later lines. Keep prefix words
such as `selected` on the same line as the start of their operand.
Indentation has no effect on grouping.

```text
declaration  = "input" name ":" name
             | "role" name ":" name
             | "apply" name choice
             | name parameters? "=" expr
             | "order" name "=" expr "by" keys partition?
             | "scenario" name "{" assignments "}"
             | "detail" name "=" expr
             | "publish" name "as" expr
             | "show" expressions clause*

choice       = "independent" | "unresolved" | "via" route ("," route)*
route        = name "." name ("unknown" memberKey)?
memberKey    = signedInteger | textLiteral
parameters   = "(" formal ("," formal)* ")"
formal       = type name | name ":" type
type         = name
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

- Use a stored measure by name. When the application supplies it,
  declare what the report expects, for example `input sold: Number`.
- A table reference such as `Screening.MovieID` already gives the
  report a way to group rows. For a reusable report, `role movie: Movie`
  names the grouping `movie` and identifies `Movie` as the set of members.
- `measure x` and `x: measure` declare the same parameter. Top-level
  definitions can refer to later definitions. Cycles are invalid.
- Use each report clause at most once. The DAX and MDX report writers
  require `by` as the first clause. A sort key defaults to `asc`.
- At the outer level of a report field, `by` and `where` start report
  clauses. Enclose an expression that uses either word in parentheses
  or put it inside a function call.
- `detail` names an existing subject. `publish` names a declared scenario
  and specifies a destination for its proposed values.

### Applying a role

An analysis can ask for results by airport while leaving its caller to
choose whether to count departures or arrivals. To save that choice with
the analysis, use `apply`. The [flight example](../DeploymentTests/Applications.md)
defines `airport` and the columns used below. Choose one line to finish the model.

| Declaration | What happens when the report selects airport A |
|---|---|
| `apply airport via Flight.Origin` | Include passengers on flights that leave A. |
| `apply airport via Flight.Destination` | Include passengers on flights that arrive at A. |
| `apply airport independent` | The choice of airport leaves the flights unchanged. |
| `apply airport unresolved` | The application still needs a decision before it can run. |

Once you supply an application, account for every role. A role can
follow one column per source. Separate multiple sources with commas.
By default a key that has no matching airport fails the lookup.
`via Flight.Origin unknown 0` groups such flights under airport 0,
which must exist. If the missing airport appears on a later refresh,
the original key identifies it again.

## Expressions

Use these forms in calculations and reports outside a stored block. The [function index](Operations.md)
lists arguments and results. The [precedence table](#precedence)
shows how operators group when parentheses are omitted.

```text
expr         = atom | prefix expr | expr postfix | expr binary expr
             | conditional | ranking | sequence | pick | iteration | range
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
binary       = "^" | "*" | "/" | "+" | "-" | "&"
             | "=" | "!=" | "<" | "<=" | ">" | ">=" | "in" | "and" | "or"
             | "of" | "via" | "intersect" | "cross" | "union" | "except"
             | "where" | "by"

conditional  = "if" expr "then" expr "else" expr
ranking      = ("top" | "bottom") count expr "by" expr ("with" "ties")?
sequence     = expr "ordered" "by" keys partition?
pick         = ("first" | "last") name "in" expr
iteration    = expr "for" name "in" expr
range        = expr ".." expr "relative"?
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

Here `count` is a positive integer, `role` is a declared role, `offset` is
a signed integer and `level` is a calendar property. Use parentheses around
compound operands where the boundary would be ambiguous.

| Form | Interpretation |
|---|---|
| `(x)`, `(x, y)` | One expression groups a calculation. Two or more form a tuple. |
| `{x: a, y: b}`, `{a, b}` | Give names to all fields or leave them all unnamed. Later fields can refer to earlier named fields. |
| `f(x: a, y: b)` | Use each argument label at most once. The same rule applies to field names. |
| `x[role: choice]` | The label must name a declared role. |
| `sequence[-1..1 relative]` | Select positions relative to the current member. Both bounds are inclusive. |
| `expr for item in source` | The local name `item` is available in `expr`. The source uses the outer scope. |

## Precedence

These levels apply to analysis expressions, strongest first. Binary
operators at the same level group from the left except for `^`, which
groups from the right.

| Strength | Operators |
|---:|---|
| 17 | `.` `[...]` `%` |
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

With an unparenthesised operand, `not` includes a comparison but stops
before `and` or `or`. If a parenthesis follows `not`, the closing
parenthesis ends its argument. Unary signs bind before exponentiation.

| Written | Parsed as |
|---|---|
| `not a = b and c` | `(not (a = b)) and c` |
| `not x > 0` | `not (x > 0)` |
| `not (x) > 0` | `(not x) > 0` |
| `-x ^ 2` | `(-x) ^ 2` |
| `x ^ y ^ z` | `x ^ (y ^ z)` |

These examples describe grouping. For numeric `x`, write `not (x > 0)`
to negate the comparison. Applying `not` to `x` alone would ask for a
logical operation on a number. Write `-(x ^ 2)` to negate a square.
