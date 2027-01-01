# MDX and DAX as editable Meta workspaces

One workspace holds one expression, query or cube script. The file is needed only for import. Export reads the records and their relationships.

## Import a calculation script

In this script the calculation engine first evaluates the cube, then doubles the value of one measure. The order of the two statements matters.

```mdx
CALCULATE;
SCOPE([Measures].[Sold]);
    THIS = THIS * 2;
END SCOPE;
```

From the repository root in PowerShell, create a temporary directory and save the script there.

```powershell
$work = New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid()))
$mdx = 'MetaAnalytics/MdxCli/MetaAnalytics.Mdx.Cli.csproj'
$source = Join-Path $work 'script.mdx'
$workspace = Join-Path $work 'script'
@'
CALCULATE;
SCOPE([Measures].[Sold]);
    THIS = THIS * 2;
END SCOPE;
'@ | Set-Content -Encoding UTF8 $source

dotnet run --project $mdx -- from script --path $source --xml $workspace
dotnet run --project $mdx -- to code --workspace $workspace
```

The outer block contains two `Statement` records. The scope has its own `StatementBlock` with one assignment. `PreviousStatement` orders siblings within their block. Reordering the records in storage leaves the script unchanged.

The same operation in C# can change the multiplier before export. The right operand identifies the literal to edit, even if other calculations contain the same number.

```csharp
using MetaAnalyticsMdx;

var model = MdxSyntax.ParseScript(File.ReadAllText(source));
var assignment = model.AssignmentList.Single();
var product = model.MultiplyOperationList.Single(
    item => item.BinaryOperation.Expression == assignment.Value);
var multiplier = model.NumericLiteralList.Single(
    item => item.Expression == product.BinaryOperation.Right);
multiplier.NumberText = "3";
Console.WriteLine(MdxSyntax.Write(model));
```

Legacy `AS '[Measures].[Gross] - [Measures].[Tax]'` formulas have the same editable expression structure. A `QuotedFormula` record preserves the enclosing quotes.

## Import a DAX query

The input table here has one column named `Value` and four rows containing 80, 4, 18 and 30. The query adds the rows. The commands convert the query without executing it.

```powershell
$dax = 'MetaAnalytics/DaxCli/MetaAnalytics.Dax.Cli.csproj'
$source = Join-Path $work 'sold.dax'
$workspace = Join-Path $work 'sold'
'EVALUATE ROW("Sold", SUMX({80, 4, 18, 30}, [Value]))' | Set-Content -Encoding UTF8 $source

dotnet run --project $dax -- from query --path $source --csharp $workspace
dotnet run --project $dax -- to file --workspace $workspace --out (Join-Path $work 'export.dax')
```

`Query` owns the evaluations. Each function call owns its argument sequence. An omitted argument occupies a position without a value. An explicit `BLANK()` occupies that position with a function call.

## Entry points

| Input | Command | MDX | DAX |
| --- | --- | --- | --- |
| Single expression | `from expression` | `MdxSyntax.ParseExpression` | `DaxSyntax.ParseExpression` |
| Query | `from query` | `MdxSyntax.ParseQuery` | `DaxSyntax.ParseQuery` |
| Calculation script | `from script` | `MdxSyntax.ParseScript` | — |
| Workspace | `to code` or `to file` | `MdxSyntax.Write` | `DaxSyntax.Write` |

For imports supply `--path` and one new workspace location with `--xml`, `--csharp` or `--sql`. SQL workspaces use the standard Meta connection settings. `to code` writes to standard output. `to file` requires a new file.

- [MDX contract](../Workspaces/MetaAnalyticsMdx/MetaAnalyticsMdx.meta.cs) and [reader and writer](../Mdx) cover calculated members and sets, named and numbered axes, subselects, slicers, properties, composite keys, hints, scoped assignments and freezing.
- [DAX contract](../Workspaces/MetaAnalyticsDax/MetaAnalyticsDax.meta.cs) and [reader and writer](../Dax) cover definitions, local variables, table and row constructors, function declarations, visual shapes, multiple evaluations, ordering and start values.

## Interpretation

An MDX `+` between two expressions can represent addition or set union. A DAX `[Sold]` can refer to a measure or a column. The models preserve the operands, names and enclosing structure. Resolving their meaning requires the relevant catalogue and evaluation context. Both tools operate independently of By.

Formatting and comments are discarded. Export reconstructs grouping from the tree. For example, `2 ^ 3 ^ 2` has the second power on the right. Moving it to the left requires `(2 ^ 3) ^ 2`. The two expressions give 512 and 64 respectively on the local Analysis Services fixtures.

The readers cover a bounded grammar. Mixed MDX queries with inline DAX `WITH MEASURE` definitions and `$SYSTEM` rowset queries are outside it. A successful parse does not establish that references resolve or that the engine accepts a particular function or execution hint.

## From an analytical measure to native syntax

The two `meta-convert` commands first run the corresponding Weave's `bind`
direction. It validates the projected measures and binds deployment metadata.
Tabular carries measure IDs into the target. For a cube, the `CalculatedMember`
and `DynamicSet` relations also identify the extra members and sets a formula
needs.

Given a projected `MetaAnalyticsModel` named `model` with a single ratio,
both syntax trees can be inspected before either target receives text.

```csharp
var ratio = model.RatioMeasureList.Single();
var dax = new MetaConvert.AnalyticsToTabular.MeasureDax(model).Expression(ratio.Measure);
var mdx = new MetaConvert.AnalyticsToMultiDimensional.MeasureMdx(model).Calculation(ratio.Measure.Id);
Console.WriteLine(MetaAnalyticsDax.DaxSyntax.Write(dax));
Console.WriteLine(MetaAnalyticsMdx.MdxSyntax.Write(mdx));
```

Each call builds a fresh, editable syntax model. The deployment writers preserve
the historical grouping and keyword casing used by lineage comparisons.
The cube script supplies its own statement terminators. Report queries have
separate writers. Importing an existing cube script yields MDX syntax and
requires further interpretation to recover an analytical definition.

## Verification

```powershell
dotnet test MetaAnalytics/SyntaxTests/MetaAnalytics.SyntaxTests.csproj
```

The [tests](../SyntaxTests) exercise structural edits, invalid graphs, ordering, literal contents, XML and C# persistence and both command-line programs. They run without a server.
