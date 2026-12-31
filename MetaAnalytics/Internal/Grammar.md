# Syntax and precedence

[By](README.md) · [Reference](Language.md) · [Functions](Operations.md) · **Syntax** · [Local files](Local.md)

[Names and literals](#names-and-literals) · [Model declarations](#model-declarations) · [Analysis declarations](#declarations) · [Expressions](#expressions) · [Precedence](#precedence)

A UTF-8 `.mas` file can contain a model definition, an analysis, or both.
When both appear, put the model first and use **the same name** in both
headers. Put each header on a line of its own.

| Section | Header in the cinema example | What you declare here |
|---|---|---|
| Model | `module Festival` | Sources, domains, relationships and measures |
| Analysis | `analysis Festival` | Inputs, roles, calculations and reports |

The sections have different syntax. In particular, `"Ticket price"` names an
object in the model and denotes a text value in the analysis.

## Names and literals

Names are case-sensitive. An unquoted name starts with a letter or
underscore and continues with letters, digits or underscores. Keep a quoted
name or text value on one line. Double its delimiter to include it.

| Form | In the model | In the analysis |
|---|---|---|
| `ticket_price` | Name | Name |
| `"Ticket price"` | Quoted name | Text |
| `` `Ticket price` `` | — | Quoted name |
| `"Room ""B"""` | Name containing quotes | Text containing quotes |
| `12`, `-7` | Signed 32-bit integer constants | Number with optional unary sign |
| `0.75`, `75%` | — | Decimal fraction, percentage |
| `-- note` | Comment to end of line | Comment to end of line |

Use a space between adjacent minus signs in a subtraction such as
`3 - -2`. In an analysis, write digits on both sides of a decimal point.
The suffix `%` divides by 100. The built-in names `true`, `false` and
`missing` denote the two logical values and an absent value.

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
declarations. The [cinema model](Lessons/Cinema.mas) shows how they fit
together in a file.

```text
model       = "module" name newline modelItem (newline modelItem)*
modelItem   = "domain" name "(" columns ")"
            | "role" name ":" name
            | "source" name "(" columns ")" ("by" links)?
            | "calendar" name "on" name "(" levelDef ("," levelDef)* ")"
            | "population" name "by" names "=" name
            | "order" name "=" population "by" name ("asc" | "desc")?
            | "hidden"? name ("on" name)? ("by" name)? "=" modelExpr

columns     = column ("," column)*
column      = "key"? name ":" name nullable?
nullable    = "?"
links       = link ("," link)*
link        = name "=" name
levelDef    = name ("=" name)?
names       = name ("," name)*
population  = name | "selected" "(" name ")"
```

- A domain has one non-null key. Connect each new domain to a source.
  Declare a role for the domain, then write `by roleName = columnName`
  on the source. The column holds a non-null domain key. A model supports
  one role per domain. An analysis can use additional roles with
  independent bindings.
- Scalar column types are `Int32`, `Int64`, `Decimal`, `Double`, `String`,
  `Date` and `Boolean`. `Int` means `Int64` and `Text` means `String`.
  A source column can also use its domain name as its type. A trailing
  question mark allows nulls, as in `Decimal?`.
- A standalone model needs a measure, population or order. A model
  followed by an analysis can instead supply just the source definitions.

### Model expressions

For `modelExpr`, use measures, integer constants, aggregates, arithmetic,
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

An analysis requires at least one declaration. Start each on a new line.
Expressions and reports can continue on later lines. Keep prefix words
such as `selected` on the same line as the start of their operand.
Indentation has no effect on grouping.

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

- The analysis can refer directly to a measure of the same model.
  `input sold: Number` makes that dependency explicit and reuses the
  measure's name. A separate analysis needs a declaration for `sold`
  if no model supplies it.
- Declare each role the analysis uses. In `role movie: Movie`, the
  analysis looks up the domain `Movie`. The name `movie` belongs to
  the analysis.
- `measure x` and `x: measure` declare the same parameter. Top-level
  definitions can refer to later definitions. Cycles are invalid.
- Use each report clause at most once. The DAX and MDX report writers
  require `by` as the first clause. A sort key defaults to `asc`.
- At the outer level of a report field, `by` and `where` start report
  clauses. Enclose an expression that uses either word in parentheses
  or put it inside a function call.
- `detail` names an existing subject. `publish` names a declared scenario
  and specifies a destination for its proposed values.

## Expressions

These forms apply inside `analysis`. The [function index](Operations.md)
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
