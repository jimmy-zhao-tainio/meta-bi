# Language and documentation findings

[By manual](../README.md) · [Verification](README.md) · [Syntax](../Grammar.md)

These notes distinguish proposed language changes from behaviour the
manual needs to explain. The examples describe the current implementation.
An open question carries no commitment to change the language.

## Open design questions

### 1. The model keyword

**Use model as the noun.** The [parser](../../Script/ScriptParser.cs)
requires the keyword `module`. The [builder](../../Script/ScriptModelBuilder.cs)
creates an `AnalyticsModel`, and the [exporter](../../Script/ScriptEmitter.cs)
writes `module` again. The [opening example](../README.md#the-model)
therefore contains `module Festival`.

Using `model` as the keyword would align the two. A change would need a
decision about existing `.mas` files, including whether older spellings
remain readable and which spelling an export produces. Test the same
model through import, export and re-import before changing examples.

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

When closing a design question, link the decision and the smallest
example that demonstrates the new behaviour. Keep the teaching pages
consistent with the accepted syntax.
