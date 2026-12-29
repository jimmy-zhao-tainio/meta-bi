# Writing scripts

A script can start with one calculation. As soon as you care about missing values, keys or the spelling of a column, declare the source.

## Start with a file or a string

Save scripts as UTF-8 files with the `.mas` extension. This complete module relies on implicit inputs.

```text
module Sales

revenue = sum(sales.amount)
cost = sum(sales.cost)
profit = revenue - cost
margin = profit / revenue
```

When a new module omits every `source` declaration, the reader creates non-nullable Decimal inputs on first use. A misspelling can therefore introduce an extra column. Explicit declarations and amendments to an existing model check the fields against the available sources.

| Task | Command |
|---|---|
| Create from a file | `meta-analytics from script-file --path Sales.mas --output-xml Model` |
| Create from a PowerShell string | `meta-analytics from script-code --code $text --output-csharp ModelCs` |
| Extend a saved model | `meta-analytics from script-file --path More.mas --workspace Model` |
| Inspect the reconstructed script | `meta-analytics to script-code --workspace Model` |
| Write a new file | `meta-analytics to script-path --workspace Model --out Combined.mas` |

Choose one destination per import. `--workspace` updates an existing workspace and defaults to the current directory. `--output-xml` and `--output-csharp` create new workspaces. For SQL Server, use `--output-sql` with the workspace directory and `--output-connection-env` with the name of the environment variable holding the connection string.

## Declare the inputs you mean

Here is a separate module with an optional amount, a row key and a customer who can appear on several rows.

```text
module Activity

source lines(key id: Int64, customer: Int64, amount: Decimal?)
tickets = count(lines.id)
buyers = count(distinct(lines.customer))
revenue = sum(known(lines.amount))
"Revenue per buyer" = revenue / buyers
```

The count of buyers includes customers whose amount is missing. Only the sum ignores missing amounts. If those customers should be excluded from the denominator, changing the numerator alone cannot achieve that.

Use `Int32`, `Int64`, `Decimal`, `Double`, `String`, `Date` or `Boolean`. `Int` and `Text` are accepted spellings for `Int64` and `String`. A trailing `?` permits missing values. Keys must be non-nullable.

| Form | Meaning |
|---|---|
| `sum`, `mean`, `min`, `max` | Aggregate a numeric column. Enclose a nullable input in `known(...)`. Check the cube limitation on physical means below. |
| `count(lines.id)` | Count a non-nullable column. The result on an empty input is zero. |
| `count(distinct(lines.customer))` | Count distinct non-nullable values. For portable cube calculations use an integer customer key. |
| `profit / revenue` | A missing operand or zero denominator yields missing. |
| `a + b`, `a - b`, `a * b` | Combine numeric measures. Missing operands propagate. Use parentheses to change precedence. |
| `if buyers > 0 then revenue / buyers else missing` | Choose a result using one numeric comparison. A missing comparison operand leaves the result missing. |

Compare with `=`, `!=`, `<`, `<=`, `>` or `>=`. A branch can contain another choice. The literal `missing` belongs in the else branch. Numeric literals are signed 32-bit integers. Write `5 / 100` for a fractional constant.

## Add a calculation later

Save the earlier Sales module first. Supply just this amendment as `More.mas`.

```text
module Sales
hidden threshold on sales = 5
above = if margin * 100 >= threshold then 1 else 0
```

`module Sales` selects the existing model by name. `on sales` assigns the constant to its fact table. A hidden measure remains available as an operand. With several fact tables, specify a home for constants. Choosing a home table adds no relationship between sources.

Names and keywords are case-sensitive. Quote names containing spaces with double quotes and double an embedded quote. A line starting with `--` is a comment. A definition can continue inside parentheses, after `=` or after an arithmetic operator.

Definitions may refer forward within a module. Redeclare a role if an amendment uses it by name. Existing calendars, populations and orders can be read directly by name. Duplicate names, cycles and a standalone alias such as `copy = profit` fail import. An existing measure can also be used as an operand by identity, as in `measure("measure:sales-amount") / Quantity`. Use the actual ID from the selected workspace.

## What survives export

Export reconstructs supported definitions from a single model with measures. It can change declaration order and role aliases, expand implicit inputs and omit comments. `to script-path` refuses to overwrite an existing file. Preserve the workspace for physical bindings, security, presentation and any model features outside the script surface.

A valid script can meet a narrower target contract during conversion or deployment. In particular, the current cube deployment mapper rejects the physical `Average` emitted for a source-column `mean`. A mean of key scores weights keys instead of rows, which can change the answer.

[Calendar, population and order expressions](scope.md) · [CLI definitions](../Cli/meta-analytics.MetaCli/) · [MetaAnalytics model](../Workspaces/MetaAnalytics/MetaAnalytics.meta.cs)

[All five guides](README.md)
