# MetaLineage

For the AdventureWorks stack, open the [saved lineage workspace](../Demos/AdventureWorksBiStackDemo/Runs/lineage/Lineage). The [demo walkthrough](../Demos/AdventureWorksBiStackDemo/Lineage/README.md) shows how to draw table dependencies and trace a sales measure.

Start at the result and choose a **derivation**. Each load, query or measure definition has its own inputs. Two loads can both write `T.x` without sharing a calculation.

| Question | Follow | Example |
|---|---|---|
| Where do the rows of T come from? | Choose a `RowsetDerivation`. Follow its `Derivation` to the direct `RowsetInput` occurrences and the populations of any measures it uses. | One load reads M and K. The other reads M twice, as child and parent. |
| Where does x come from in that load? | `Value` ← `ValueDerivation` ← `ValueContribution` → `ValueInput` → `Value` | The first load uses M.y and K.z. Each input names its occurrence in the chosen derivation. |
| How is it produced? | Follow the method attached to that `ValueDerivation`. | Both loads use a `Calculation`. Their example names describe the arithmetic. The owning definition supplies the exact expression when referenced. |
| What influences the result? | Follow `KeyMatch`, `FilterInput`, `GroupingKey` and `SelectionCondition` to their value inputs. | M.k and K.k match rows. IsActive filters children. Those fields supply no part of x. |

A rowset can be a file, table, analytical query result or other collection of rows. A value belongs to a column, analytical attribute or measure. A measure can be evaluated without a rowset occurrence. A `RowCount` uses the population of its `Aggregation` without inventing a source column.

The model describes direct copies, conversions, calculations, lookups, conditional selections, generated values, runtime inputs, aggregations and measure evaluations. For a conditional sum, `Aggregation` records the population and `ConditionalSelection` identifies the condition on that output. Other outputs can sum the same rows unconditionally. A known contribution can stand on its own if the method is unknown. Use `ValueDerivationLimitation` for a gap affecting one output and `DerivationLimitation` for a gap affecting the whole writer.

## Crossing workspaces

The [worked instance](Examples/OrderReporting) traces a SQL column through an analytical query.

1. `OrderSummary.Amount` copies the query's Amount column. The query evaluates **Average Order Value** grouped by customer.
2. `MeasureRealization` connects the Tabular measure to its MetaAnalytics specification. Its aggregation uses **Total Due Value**.
3. Follow `RowsetRealization` for the table and `AttributeRealization` for the column within the **same AnalyticalImplementation** as the measure. Each path stops at a missing mapping, even if another deployment implements the same definition.
4. The Tabular column reads `dw.Fact_SalesOrder.TotalDue`. `DerivationEvidence` identifies the partition. `ValueDerivationEvidence` identifies the specific column mapping.

`RowsetDefinition`, `ValueDefinition` and the evidence links point to a `DefinitionReference` with an entity and record in a specific `WorkspaceRevision`. Each lineage snapshot selects one revision per referenced workspace. The example references AdventureWorks workspaces at repository revision `216796f`. The downstream query and SQL write are illustrative.

In **Orders by ship month**, `SourceRowsets` returns **Date** and **Orders**. Date supplies the grouping axis. `MeasuredRowsets` follows the evaluated measure to the Orders population. `CubeMeasure` identifies its measure group, and `DimensionInput` selects Ship Date for this evaluation. That usage has day granularity and can link to the original cube definition. The source of the Orders partition is explicitly unknown.

## Using meta-lineage

From the repository root, explore the [worked example](Examples/OrderReporting).

```powershell
$lineage = '.\MetaLineage\Examples\OrderReporting'
meta-lineage inspect --workspace $lineage --ids
meta-lineage inspect --workspace $lineage --in relational --rowset T
meta-lineage sources --workspace $lineage --rowset T
meta-lineage sources --workspace $lineage --rowset T --value x --derivation load-t
meta-lineage targets --workspace $lineage --value orders/TotalDue --depth 4
meta-lineage explain --workspace $lineage --in tabular --value 'Average Order Value' --evidence
```

Omit `--workspace` when working inside the lineage workspace. Use `--in` to select a workspace represented in the snapshot. Select by exact name or ID. Use `--ids` to see the IDs. A rowset and value together select a field. A value alone can also select a measure.

`sources` and `targets` follow contributions one step by default. Increase `--depth` to follow more steps. The compact tree shows workspace names and input aliases only when needed to distinguish items or roles. It combines repeated paths through the same input and alias. Each item expands once, even when a load reads its own target.

Add `--ids` to see full workspace names, aliases, separate writers and record IDs. Use `--derivation` to narrow the first step to one writer. `explain` shows how the result was produced, including join keys, filters, grouping and selection conditions. Add `--evidence` to see the original records and revisions.

## Deriving a snapshot

Choose any combination of transform bindings and analytical workspaces. For SQL writes, run `meta-transform-binding bind` first. Supply one fresh binding per layer. Each analysis identifies the transform and schema workspaces it used. Keep those inputs accessible at their recorded paths. If an input has changed, bind it again.

```powershell
meta-lineage derive --binding-workspace .\Stage\Binding --binding-workspace .\Publish\Binding --xml .\Lineage
meta-lineage inspect --workspace .\Lineage --ids
```

The same schema workspace connects writes across layers. The command records validated INSERT, UPDATE and MERGE writes, including separate actions, source occurrences and expression evidence. Scripts without a validated write produce warnings.

For `SESSION_CONTEXT` with a literal key, follow `SessionContextInput` to the exact key and function call. The snapshot stores no runtime values. A dynamic key leaves a limitation on the affected output. Date calculations such as `DATENAME(month, OrderDate)` trace the date input and retain the unit in the original expression.

Each `RowCondition` identifies a join, filter, MERGE target match, action condition or DISTINCT operation. Follow `RowConditionInput` to the source fields and `TargetConditionInput` to the existing target fields used by UPDATE or MERGE. This keeps target matching separate from upstream reads. A `KeyMatch` records a direct equality across inputs. Follow the condition's definition reference for the full predicate.

### Analytics, Tabular and MultiDimensional

```powershell
meta-lineage derive --analytics-workspace .\Analytics `
    --tabular-workspace .\Tabular --multidimensional-workspace .\Cube `
    --source-schema "SalesDb=.\Warehouse\Schema" --xml .\SalesLineage
meta-lineage inspect --workspace .\SalesLineage --ids
```

Each input also works alone. Select one MetaAnalytics specification and repeat either native option for additional deployments. MetaAnalytics supplies the modeled aggregate, calculation and condition inputs. The command checks native records against the existing Analytics conversions before linking them to that specification. A changed DAX expression or unverified MDX member cannot supply a verified link. Inspect a measure group with `inspect --in <workspace-id> --rowset <group>` to see its measures, available dimension roles and granularity.

Use `--source-schema "REFERENCE=path"` for each partition connection reference. Point it at the same MetaSchema workspace used by the transform binding. SQL partitions support direct column projections, aliases and stars from one schema-qualified table or view. Ambiguous columns, computed expressions, unsupported queries and missing mappings leave gaps. No partition SQL executes. See the [AdventureWorks commands](../Demos/AdventureWorksBiStackDemo/Lineage/README.md#deriving-a-fresh-snapshot).

Use `meta-lineage create --xml .\EmptyLineage` for an empty workspace. Both commands also accept `--csharp <path>` or `--sql <path> --connection-env <name>`. SQL creation requires a connection string targeting a new database named `MetaLineage`.

### Derive in C#

Reference `MetaLineage.Transform` to derive and query a validated snapshot in memory.

```csharp
using MetaLineage.Core;
using MetaLineage.Transform;

var inputs = new LineageInputs
{
    Bindings = [@"Warehouse\Binding"],
    PartitionSources = [new("SalesDb", @"Warehouse\Schema")],
    Analytics = "Analytics",
    Tabular = ["Tabular"]
};
var result = await LineageDerivationService.DeriveAsync(inputs);
var index = new LineageIndex(result.Model);
```

`result.Warnings` reports gaps such as unresolved partition sources. To create a workspace, use `LineageDerivationService.DeriveWorkspaceAsync(inputs, outputDirectory)` and pass its `Workspace` to `WorkspaceSurface.CreateAsync`. Supply the XML or C# output directory for relative references, or `null` for SQL. Keep C# output outside the consuming project so the SDK doesn't compile the workspace model twice.

Generic Meta commands check workspace structure. Use `MetaLineage.Core.LineageWorkspace.LoadAsync` and `SaveAsync` for lineage integrity checks, or pass `LineageWorkspace.Binding` to `TypedWorkspaceModelMapper.CreateAsync` when creating a workspace. The generated projection lives under `Core/Bindings`. Tests load the example as a separate workspace.

Run the focused checks with `dotnet test MetaLineage.sln`. The [independent examples](Tests/IndependentWorkspaceTests.cs) cover two deployments with the same names and a file import with filtering, conditional selection, conversion, lookup and a generated timestamp.
