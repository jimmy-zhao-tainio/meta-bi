# Language and documentation findings

[By manual](../README.md) · [Verification](README.md) · [Syntax](../Grammar.md)

These notes distinguish proposed language changes from behaviour the
manual needs to explain. The regression cases below preserve earlier
failures. An open question carries no commitment to change the language.

[Design questions](#open-design-questions) · [Round-trip risks](#round-trip-risks) · [Current rules](#surprising-rules) · [Manual corrections](#corrections-in-the-manual)

## Open design questions

### 1. The model keyword

**Use model as the noun.** Two forms now exist. The
[opening example](../README.md#the-model) separates `module Festival`
from `analysis Festival`. [Two uses of the same table](../Tables.md)
starts with `model Festival` and defines relationships through table
references. Replacing just the header changes which declarations the
parser expects.

The [table tests](../../Tests/AnalysisTableTests.cs) check that these
references survive storage and reimport. The remaining design question
is when to teach separate roles and applications to someone who has
learned to use a reference directly.

### 2. The analysis name doubles as the model name

[Cinema.mas](../Lessons/Cinema.mas) starts with `module Festival`.
[Festival.mas](../Lessons/Festival.mas) and
[Programme.mas](../Lessons/Programme.mas) contain different reports, yet
both start with `analysis Festival`. The [binder](../../Script/Analysis/AnalysisBinder.cs)
requires the names to match. The [annual fixture](../../DeploymentTests/Program.Reports.cs)
even changes the model header to match each analysis.

Should an analysis have an independent name? A useful test would be to
give two analyses distinct names while keeping one unchanged model
definition. Today's separate files distinguish them only outside the headers.

### 3. Identical role declarations have different jobs

The [portfolio model](../../DeploymentTests/Program.Portfolio.cs) declares
`role store: Shop` and connects it to a source column. The
[Shares analysis](../../Script/Examples/Analysis/Shares.mas) declares
`role shop: Shop`. The common name is `Shop`, the domain. The local
role names can differ.

The [source binding](../../Script/ScriptModelBuilder.Roles.cs) and
[analysis binding](../../Script/Analysis/AnalysisBinder.cs) are separate.
Should the syntax make that difference visible? Any simplification needs
to preserve analyses that use independently supplied roles.

### 4. Quotation marks change meaning halfway through a file

In the [model parser](../../Script/ScriptParser.cs), `"Ticket price"`
names an object. In the [analysis lexer](../../Script/Analysis/PlanParser.Lexing.cs)
the same characters denote text. An analysis uses backticks for quoted
names. Copying an expression across the boundary can change its meaning.

Should both sections share one convention for quoted names? Include
spaces, embedded delimiters and existing text constants in any round-trip
test. The [syntax table](../Grammar.md#names-and-literals) records both
conventions.

### 5. The same word appears in several grammatical positions

The following fragments use the names from the [cinema model](../README.md#the-model)
and [occupancy analysis](../Totals.md). Each use of `by` answers a
different question.

| Fragment | What does `by` specify? |
|---|---|
| `by movie = MovieID` on a source | Which column connects the source to the domain? |
| `show fill by movie` | What identifies a report row? |
| `mean(fill by selected movie)` | Which members supply the values to average? |
| `top 1 movie by sold with ties` | Which expression determines rank? |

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
The cases below describe the original failures.

### R1. A quoted name can absorb the next declaration

```mas
analysis Trial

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

```text
analysis Trial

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
| An analysis can use the model's measures directly. It still has to declare its own roles. | The [binder](../../Script/Analysis/AnalysisBinder.cs) indexes model measures. An explicit `input sold: Number` reuses the measure. The analysis still declares `role night: Night`. See [roles](../Language.md#roles-and-members). |
| A model measure and a domain can collide even if the report mentions neither one. | The same binder enters both into a single list of names before it reads the report. Check for duplicate names such as `Night` if the analysis reports an ambiguity. |
| Adding parentheses around just one operand of `not` can change the grouping. | The [expression parser](../../Script/Analysis/PlanParser.Expressions.cs) takes the call form when the next token is `(`. Compare `not x > 0` with `not (x) > 0` in [precedence](../Grammar.md#precedence). |
| Adding a second role to `by` can invalidate a request that supplied explicit member keys. | The [DAX](../../../MetaConvert/AnalyticsToTabular/TabularReport.cs) and [MDX](../../../MetaConvert/AnalyticsToMultiDimensional/CubeReport.cs) writers reject explicit `SelectedKeys` on multiple axes. |
| A position needs an input order even if the data have no ties. | The [order calculation](../../Script/Analysis/MeasureProjection.Contexts.cs) asks for stable positions before the engine sees the scores. [Place](../Language.md#order-and-time) uses the declared keys alone. |

## Corrections in the manual

| Finding | Where to check the correction |
|---|---|
| The introduction started with a business question before saying what By does. | The [opening](../README.md) now defines By and shows the input rows before the model. |
| Instructions to edit the last line of a completed script could overwrite the final lesson. | [Lesson 1](../Tutorial.md#choose-the-inputs) separates the working copy from the completed seven-report script. |
| An example suggested `change(fill)` without declaring `fill` in its standalone analysis. | [All five examples](../Examples.md) share one starting block. |
| Report labels looked like fields returned by the query. | The [first query](../Translation.md#one-row-per-night) shows keys. [Lesson 2](../Totals.md#put-nights-in-columns) identifies formatting added by the guide. |
| Import and export could be mistaken for query execution. | [Local instructions](../Local.md) state what gets read, written and evaluated. |
| The function index omitted nine calls. | [Functions](../Operations.md) now includes `convert`, `dependencies`, `displayed`, `expand`, `observe`, `original`, `rows`, `through` and `trailing`. |
| A positive amount in the test description was negative in the fixture. The buyer fraction also had the groups reversed. | [Concentration](../../DeploymentTests/README.md#independent-expectations) and [Incidents](../../DeploymentTests/README.md#composing-analytical-definitions) document the corrected expectations. |
| The coverage summary described a separate cube-only group even though Q074 shares its group with the cube settings. | The [ledger](../Ledger.md#coverage) distinguishes 130 analytical questions and five physical settings across 28 groups. |
| A query that succeeds on a deployed model was easy to confuse with support for a reusable model measure. | The [capability groups](../../MeasureSupport/Groups.md) separate those claims. The [cube conversion notes](../../../MetaConvert/Weaves/AnalyticsToMultiDimensional/README.md) also distinguish physical `Average` from calculated `Avg`. |
| The identical spellings of `NightID` hid the difference between a domain key and a source column. | [Write the model](../Practice.md#write-the-model) uses `DayKey` and `Taken` and asks the reader to choose the correct name for the link. |
| The guide implied that `across` returned a separate field for each night. | [Lesson 2](../Totals.md#put-nights-in-columns) shows the six query rows, their matrix layout and a two-row example after `where` and `keep`. |
| The audience example left the selection mechanism unclear. | [Share of the audience](../Examples.md#share-of-the-audience) compares two requests on one axis. [Reports](../Language.md#reports) distinguishes a single list of keys from selections supplied by role. |
| A clause table conflated filtering the column axis, hiding a detail cell and ordering the display. | [Reports](../Language.md#reports) gives a concrete form and its restrictions for each clause. |

When closing a design question, link the decision and the smallest
example that demonstrates the new behaviour. Keep the teaching pages
consistent with the accepted syntax.
