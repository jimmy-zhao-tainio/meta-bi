# A rate, a period and a closing value

On Monday one of two units passes inspection. On Tuesday one of eight passes. What rate should the month show?

The average of the two daily rates is 31.25%. The fraction of inspections that passed is 2 out of 10, or **20%**. To get the latter, define the ratio once and change the days over which it is evaluated.

## Write the definition

Save the following as `Rates.mas` in a new directory. Run the commands from that directory in PowerShell with `meta-analytics` and `meta-convert` on the path. This exercise creates local workspaces. It needs no database server.

```text
module Operations

domain Dates(key Day: Date, Month: Int32)
role day: Dates
calendar fiscal on day (Month, Day)

source readings(Day: Dates, accepted: Int64, inspected: Int64)
    by day = Day

passed = sum(readings.accepted)
checked = sum(readings.inspected)
rate = passed / checked
monthRate = rate[toDate(fiscal.Month)]
```

`Dates` supplies the day key. The role `day` tells the calendar and the fact source which date they share. Use a month key such as `202601` that keeps different years distinct. The declaration describes the data a model expects. The two days above are a way to reason about the definition.

The last line asks for the rate from the start of the month through the last visible day. Both sums see the same period. Neither day receives an extra vote for having fewer inspections.

## Save and inspect the model

```powershell
meta-analytics from script-file --path Rates.mas --output-xml Model
meta-analytics to script-code --workspace Model
```

The first command creates an XML workspace. The second reconstructs a script from the saved model. Look for `monthRate = rate[toDate(fiscal.Month)]`. You may also see the role rendered as `dates` and the two sums in a different order. The binding from `readings.Day` to the key of `Dates` survives both changes.

## Add a second question

Suppose the calendar includes a third day with no inspections. A report asks for the closing rate. Does that mean the rate on the last day or the latest rate anyone observed? Keep both definitions and let the report choose.

```powershell
$extra = @'
module Operations
closing = last(rate[toDate(fiscal.Month)])
lastKnown = last(known(rate[toDate(fiscal.Month)]))
'@
meta-analytics from script-code --code $extra --workspace Model
```

This time `--workspace` amends the existing model. The second author needs only the module, measure and calendar names. Run the amendment once. Repeating it would define the same names twice.

| At the end of day three | With no reading on day three | With 0 passes out of 4 on day three |
|---|---|---|
| `monthRate` | 2 / 10 = 20% | 2 / 14 ≈ 14.29% |
| `closing` | missing | 0% |
| `lastKnown` | 1 / 8 = 12.5% | 0% |

These are expected readings for the stated inputs. A day without a value and a measured zero lead to different answers. `known` skips only the former.

## Change workspace surface and generate both targets

```powershell
meta-analytics to script-path --workspace Model --out Complete.mas
meta-analytics from script-file --path Complete.mas --output-csharp Reopened

meta-convert analytics-to-tabular --workspace Reopened --output-xml Tabular
meta-convert analytics-to-multi-dimensional --workspace Reopened --output-xml Cube
```

Inspect `Complete.mas`. It now contains all six measures. Conversion reads the reopened workspace, so the two original pieces of script can be put away.

| In this generated workspace | Where to find the six definitions |
|---|---|
| `Tabular` | `instances/TabularMeasure.xml` contains six DAX measures. |
| `Cube` | `instances/Measure.xml` contains the two physical sums. `instances/MdxCalculation.xml` contains the four calculated members. |

The cube summary counts physical measures. The other four definitions are visible in the calculation list. These commands create metadata. Evaluating it requires a target with data and physical bindings.

Continue with [Writing scripts](usage.md) or follow [the same rate through DAX and MDX](comparison.md).

[All five guides](README.md)
