# Language and documentation findings

[By manual](../README.md) · [Verification](README.md) · [Syntax](../Grammar.md)

The first five findings came from reviewing the cinema lessons. Each
entry records the current rule and any remaining design question. The
regression cases below describe failures in earlier versions.

[Design decisions and questions](#design-decisions-and-questions) · [Round-trip risks](#round-trip-risks) · [Current rules](#surprising-rules) · [Manual corrections](#corrections-in-the-manual)

## Design decisions and questions

### 1. The model keyword

**Resolved.** Every complete script now starts with one `model` header.
The [header tests](../../Tests/ScriptHeaderTests.cs) reject the former
`module` and `analysis` headers.

- [Tickets.mas](../Lessons/Tickets.mas) defines tables and uses their
  references in reports under the same header.
- The [annual case](Language.md#model-bindings) puts domains, roles,
  sources and measures inside `stored { ... }`. In a single script,
  the report declarations follow the closing brace.

The [table tests](../../Tests/AnalysisTableTests.cs) check that table
references survive storage and reimport.

### 2. Naming separately authored reports

**Resolved for one file.** The original design asked authors to name
the model and the analysis separately, then required both names to match.
A single script now names the model once.

**Open for two files.** The [annual fixture](../../DeploymentTests/Program.Reports.cs)
prefixes the same [stored declarations](../../DeploymentTests/Annual.mas.inc)
with `model Comparison` for one report and `model Change` for the other.
[`ImportApplication`](../../Script/AnalyticsScriptService.cs) checks that
the stored file and report file name the same model. Should separately
named reports be able to refer to one shared model by name?

### 3. Identical role declarations have different jobs

**Open.** In the [portfolio fixture](../../DeploymentTests/Program.Portfolio.cs),
`role store: Shop` inside `stored` connects the domain `Shop` to the
`shop` column of `Lines` through `by store = shop`. The [Shares report](../../Script/Examples/Analysis/Shares.mas)
declares `role shop: Shop` to select and group shops. The domain is the
same. Each declaration names the role for its own use.

The [source binding](../../Script/ScriptModelBuilder.Roles.cs) and
[analysis binding](../../Script/Analysis/AnalysisBinder.cs) are separate.
Should their declarations look different? A [table reference](../Tables.md)
already identifies a particular column. A reusable role can instead
let the same calculation work through [either end of a flight](../../DeploymentTests/Applications.md).

### 4. Quoting names and text

**Resolved.** Double quotes once marked a name in a stored model and
text in an analysis. The [stored measure parser](../../Script/ScriptParser.cs)
and [analysis lexer](../../Script/Analysis/PlanParser.Lexing.cs) now use
backticks for quoted names. Write `` `Ticket price` `` for the name and
`"Ticket price"` for a text value where text is accepted.
See [names and literals](../Grammar.md#names-and-literals) for escaping.

### 5. The same word appears in several grammatical positions

**Open.** The [annual case](Language.md#model-bindings) uses `by` to
associate a role with a source column. The [cinema calculations](../Lessons/Festival.mas)
and [rankings](../Lessons/Programme.mas) use it three other ways.

| Fragment | What does `by` specify? |
|---|---|
| `by year = YearKey` on a source | Which column connects the source to the domain? |
| `show fill by Screening.MovieID` | What identifies a report row? |
| `mean(fill by selected Screening.MovieID)` | Which members supply the values to average? |
| `top 1 Screening.MovieID by sold with ties` | Which expression determines rank? |

The immediate risk is an ambiguous report field. The
[report parser](../../Script/Analysis/PlanParser.cs) treats an outer
`by` as the start of a clause. A function call or parentheses can delimit
the inner expression. Check whether diagnostics tell the writer which
`by` the parser interpreted as the report clause.

## Round-trip risks

Both cases reported at `f05b348` are now covered by the
[writer regression tests](../../Tests/AnalysisWriterBoundaryTests.cs).
The tests import each script, save its analytical structure, export
the script and reimport it into a fresh model. They compare the two
workspaces and inspect the resulting references and argument lists.
The examples retain the original failure conditions with today's `model` header.

### R1. A quoted name can absorb the next declaration

```mas
model Trial

input solve: Number
x = `solve`
y = 1
```

The [lexer](../../Script/Analysis/PlanParser.Lexing.cs) distinguishes a
quoted name from a keyword. The [writer](../../Script/Analysis/PlanWriter.cs)
could emit the reference as `x = solve`. The
[expression parser](../../Script/Analysis/PlanParser.Expressions.cs)
then looked one token ahead, saw the name `y` on the next line and could
interpret it as the variable in `solve y where …`. The next token is `=`.

**Pass condition.** The second parse still has an input and two
definitions. The body of `x` refers to the input. Repeat with
`hierarchy`, whose next keyword would be `under`.

### R2. A calendar shift can absorb the next report field

This is a parser test. It makes no claim that a target can display a
shifted set as a report value.

```mas
model Trial

input elapsed: Periods
input fiscal: Calendar
input week: Week
input weekday: Weekday
input x: Number
role day: Day
choosePeriod(set period, value amount) = amount

show (elapsed shifted -1 fiscal.Year matching week, weekday), x by day
```

The inner comma separates matching properties. The outer comma separates
report fields. The [writer](../../Script/Analysis/PlanWriter.cs) grouped a
shift inside a function argument but could drop its parentheses in a report
field. On a second parse the [matching list](../../Script/Analysis/PlanParser.Expressions.cs)
could consume `x` as a third property.

**Pass condition.** Both plans contain two report fields, with exactly
two matching properties in the first field. The second field is `x`.
A test that only checks for a successful parse would miss this change.

## Surprising rules

| Observation | Evidence and consequence |
|---|---|
| A report can use stored measures directly. It still declares the roles it uses. | In [Comparison](Language.md#reading-a-definition), `input revenue: Number` reuses the stored measure. The report declares `role year: Year`. The [binder](../../Script/Analysis/AnalysisBinder.cs) looks up the domain by name. |
| A model measure and a domain can collide even if the report mentions neither one. | The same binder enters both into a single list of names before it reads the report. Check for duplicate names such as `Night` if the analysis reports an ambiguity. |
| Adding parentheses around just one operand of `not` can change the grouping. | The [expression parser](../../Script/Analysis/PlanParser.Expressions.cs) takes the call form when the next token is `(`. Compare `not x > 0` with `not (x) > 0` in [precedence](../Grammar.md#precedence). |
| Adding a second role to `by` can invalidate a request that supplied explicit member keys. | The [DAX](../../../MetaConvert/AnalyticsToTabular/TabularReport.cs) and [MDX](../../../MetaConvert/AnalyticsToMultiDimensional/CubeReport.cs) writers reject a single `SelectedKeys` list on multiple axes. For one row role and one `across` role, see [selections by role](../Language.md#reports). |
| A position needs an input order even if the data have no ties. | The [order calculation](../../Script/Analysis/MeasureProjection.Contexts.cs) asks for stable positions before the engine sees the scores. [Place](../Language.md#order-and-time) uses the declared keys alone. |

## Corrections in the manual

| Finding | Where to check the correction |
|---|---|
| The introduction started with a business question before saying what By does. | The [opening](../README.md) now defines By and shows the input rows before the model. |
| Instructions to edit the last line of a completed script could overwrite the final lesson. | [Lesson 1](../Tutorial.md#choose-the-inputs) starts from [Tickets.mas](../Lessons/Tickets.mas). The [completed version](../Lessons/Festival.mas) retains all seven reports. |
| An example suggested `change(fill)` without declaring `fill` in its standalone analysis. | [All five examples](../Examples.md) share one starting block. |
| Report labels looked like fields returned by the query. | The [first query](../Translation.md#one-row-per-night) shows keys. [Lesson 2](../Totals.md#put-nights-in-columns) identifies formatting added by the guide. |
| Import and export could be mistaken for query execution. | [Local instructions](../Local.md) state what gets read, written and evaluated. |
| The function index omitted nine calls. | [Functions](../Operations.md) now includes `convert`, `dependencies`, `displayed`, `expand`, `observe`, `original`, `rows`, `through` and `trailing`. |
| A positive amount in the test description was negative in the fixture. The buyer fraction also had the groups reversed. | [Concentration](../../DeploymentTests/README.md#independent-expectations) and [Incidents](../../DeploymentTests/README.md#composing-analytical-definitions) document the corrected expectations. |
| The coverage summary described a separate cube-only group even though Q074 shares its group with the cube settings. | The [ledger](../Ledger.md#coverage) distinguishes 130 analytical questions and five physical settings across 28 groups. |
| A query that succeeds on a deployed model was easy to confuse with support for a reusable model measure. | The [capability groups](../../MeasureSupport/Groups.md) separate those claims. The [cube conversion notes](../../../MetaConvert/Weaves/AnalyticsToMultiDimensional/README.md) also distinguish physical `Average` from calculated `Avg`. |
| The identical spellings of `NightID` hid the difference between a key and a reference. | [Write the model](../Practice.md#write-the-model) uses `DayKey` and `Taken` and asks the reader to choose the type of `Taken`. |
| The guide implied that `across` returned a separate field for each night. | [Lesson 2](../Totals.md#put-nights-in-columns) shows the six query rows, their matrix layout and a two-row example after `where` and `keep`. |
| The audience example left the selection mechanism unclear. | [Share of the audience](../Examples.md#share-of-the-audience) compares two requests on one axis. [Reports](../Language.md#reports) distinguishes a single list of keys from selections supplied by role. |
| A clause table conflated filtering the column axis, hiding a detail cell and ordering the display. | [Reports](../Language.md#reports) gives a concrete form and its restrictions for each clause. |

When closing a design question, link the decision and the smallest
example that demonstrates the new behaviour. Keep the teaching pages
consistent with the accepted syntax.
