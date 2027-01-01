# Syntax and precedence

[By](README.md) · [Reference](Language.md) · [Functions](Operations.md) · **Syntax** · [Model and files](Local.md)

[Names and literals](#names-and-literals) · [Declarations](#declarations) · [Expressions](#expressions) · [Precedence](#precedence)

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

Grouping the screenings by movie gives these inputs to the analysis.

| Movie | sold | seats |
|---|---:|---:|
| The Last Train to Kiruna | 80 + 18 = 98 | 100 + 20 = 120 |
| A Wedding in June | 4 + 30 = 34 | 20 + 100 = 120 |

Subtracting the ticket count from the capacity gives 22 empty seats
for *The Last Train to Kiruna* and 86 for *A Wedding in June*.

```mas
analysis Festival

input sold: Number
input seats: Number
role movie: Movie

-- Report empty seats for each movie.
vacant = seats - sold
show vacant by movie
```

A [self-contained model](Tables.md) begins with `model` and a name, followed
by its tables and analytical declarations. A separate analysis begins with
`analysis` and a name. Start each declaration on a
new line. A declaration can continue onto further lines. Indentation helps
readers see the parts of a calculation.

## Names and literals

| Write | Meaning |
|---|---|
| `secondShow`, `room_2` | A name starts with a letter or underscore and continues with letters, digits or underscores. |
| `` `Seats left` `` | Backticks quote a name. Double an interior backtick. |
| `"Screen ""B"""` | A text value containing quotation marks. Double an interior quote. |
| `12`, `0.75`, `75%` | Decimal fractions have digits on both sides of the point. Postfix `%` divides by 100. |
| `true`, `false`, `missing` | Logical values and absence. |
| `-- afternoon only` | Comment to the end of the line. Leave a space between two minus signs in a subtraction of a negative number. |

A quoted name or text value fits on one line. The separate `module`
language uses double quotes for identifiers. The rules below describe
the `analysis` portion of a file.

## Declarations

Read the forms below as a guide to assembling expressions. Quoted tokens
appear literally in the script. `?` means optional, `*` means zero or more
and `|` separates alternatives. A `name` can be a quoted identifier.

The table form uses the same names and expressions throughout the file.

```text
modelFile  = "model" name (newline tableDecl)+ (newline declaration)*
tableDecl  = "table" name "(" column ("," column)* ")"
column     = "key" name ":" scalar | name ":" scalar "?"? | name ":" tableName
scalar     = "Int32" | "Int64" | "Decimal" | "Double" | "Date" | "Boolean" | "String"
reference  = tableName "." columnName
```

`+` means one or more. A key cannot be nullable. `Int` and `Text` are
accepted as aliases for `Int64` and `String`. A column typed with a table
name supplies a reference that can be used as an axis or inside brackets.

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

Use a report clause at most once. Begin the report's clauses with
`by` for the target writers. A sort key defaults to ascending order.
Place a calculation containing its own `by` inside a function or
parentheses to distinguish it from the report's `by`.

## Expressions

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

Here `count` is a positive integer, `role` is a declared role, `offset` is
a signed integer and `level` is a calendar property. Use a single kind of
field throughout a record. Each field name or argument label occurs at
most once per list. In a bracket, the label names the role being changed.

One expression between parentheses is a group. Two or more form a tuple.
An ordered slice can take `relative` after its range. In an iteration
`expr for name in source`, the name is available inside `expr`. The source
is read in the surrounding scope.

## Precedence

Stronger operators appear first. Binary operators at the same strength
group from the left except for `^`, which groups from the right.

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

`not` includes a comparison but stops before `and` or `or`. For example,
`not sold = 0 and seats > 0` means `(not (sold = 0)) and (seats > 0)`.
Unary signs bind before exponentiation. Write `-(x ^ 2)` to negate a square.

The grammar tells you how to write an expression. A model supplies its
inputs and orderings, and the target must support that combination.
See [how the files fit together](Local.md).
