# AdventureWorks lineage

Open [Runs/lineage/Lineage](../Runs/lineage/Lineage) as a Meta workspace. This snapshot covers 12 workspaces. Each `WorkspaceRevision` records a path relative to the snapshot and the fingerprint of the selected workspace. Reading the snapshot requires no running database.

## Tracing Average Order Value

From the repository root, follow the Tabular measure to its source, trace the reverse impact and inspect one warehouse writer.

```powershell
$runs = '.\Demos\AdventureWorksBiStackDemo\Runs'
$ws = "$runs\lineage\Lineage"
meta-lineage sources --workspace $ws --in 'AdventureWorks Sales (Tabular)' --value 'Average Order Value' --depth 5
meta-lineage targets --workspace $ws --rowset Sales.SalesOrderHeader --value TotalDue --depth 5
meta-lineage explain --workspace $ws --rowset dw.Fact_SalesOrder --value TotalDue --derivation 'Fact_SalesOrder (MERGE UPDATE)' --evidence
meta-lineage sources --workspace $ws --rowset dw.Fact_SalesOrder --value AuditId
```

The first `sources` command shows the five steps to the original sales order column.

```text
Average Order Value
└── Sales Orders.Total Due Value
    └── dw.Fact_SalesOrder.TotalDue
        └── dbo.BHS_SalesOrder_SalesOrderHeader.TotalDue
            └── dbo.HS_SalesOrderHeader_SalesOrderHeader.TotalDue
                └── Sales.SalesOrderHeader.TotalDue
```

1. `MeasureRealization` links the Tabular measure to its MetaAnalytics definition. The aggregation uses the Sales Orders attribute for Total Due.
2. Follow `AttributeRealization` in the same implementation. The Tabular partition reads `dw.Fact_SalesOrder.TotalDue`.
3. Follow `ValueDerivation` → `ValueContribution` → `ValueInput` for each warehouse writer. The insert and update both lead through the business and raw vaults to `Sales.SalesOrderHeader.TotalDue`. The compact tree shows this path once. Add `--ids` to see both writers.

## Drawing the stack

Group `Rowset` nodes by `Workspace`. For each `RowsetDerivation` follow its `Derivation` to the `RowsetInput` occurrences. Draw an arrow from each input rowset to the output. Keep the writer and alias for drill-down. Key records by entity and ID. Guard against cycles when a load reads its own target.

| From | To | Distinct table pairs |
|---|---|---:|
| Source | Raw vault | 53 |
| Raw vault | Business vault | 49 |
| Business vault | Warehouse | 58 |
| Warehouse | Tabular | 11 |

These counts collapse repeated reads and omit same-layer links. All 361 SQL tables are present. The 120 scripts produce 128 separate writes. The 11 Tabular partitions read warehouse tables.

All 913 SQL assignments have an identified derivation. They include 284 copies, 86 conversions, 136 calculations, 41 conditional selections, 126 generated values and 240 session inputs. Each `SessionContextInput` records the key and the original function call. MetaPipeline supplies the audit ID and task start time at execution. The snapshot contains no runtime values.

The 525 row conditions cover joins, filters, target matches, action selection and duplicate elimination. A `RowConditionInput` identifies a field influencing the population. A `TargetConditionInput` identifies a field on the write target. Follow the condition's `DefinitionReference` for its exact syntax. Only `KeyMatch` asserts a direct equality across inputs.

## Deriving a fresh snapshot

The demo run does not refresh the snapshot. If inputs changed, bind the affected layers first. With the saved workspaces, choose an unused output directory and run from the repository root.

```powershell
$runs = '.\Demos\AdventureWorksBiStackDemo\Runs'
$out = '.\artifacts\StackLineage'
meta-lineage derive --binding-workspace "$runs\rdv\Binding" --binding-workspace "$runs\bdv\Binding" `
    --binding-workspace "$runs\dw\Binding" --analytics-workspace "$runs\analytics\Analytics" `
    --tabular-workspace "$runs\analytics\Tabular" --source-schema "AW_DW_SQL=$runs\dw\Schema" --xml $out
meta-lineage inspect --workspace $out --ids
```
