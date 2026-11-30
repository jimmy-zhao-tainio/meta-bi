# MetaAnalytics CLI Integration

This demo authors a small sanctioned `MetaAnalytics` workspace through CLI commands. It exercises the conceptual analytics slice: data source, tables, attributes, hierarchy, relationship, source-backed base measures, perspective, security intent, and translations.

## Commands

The workflow is modeled in:

```text
MetaAnalyticsCliIntegration.MetaMesh
```

Run commands from the mesh folder. `--workspace` is omitted because `meta-mesh`
defaults to the current directory:

```powershell
cd MetaAnalyticsCliIntegration.MetaMesh
meta-mesh show
meta-mesh run --operation cleanup
meta-mesh run --operation prepare-workspaces
meta-mesh run --operation author-analytics-model
meta-convert analytics-to-tabular --workspace ..\MetaAnalyticsCliIntegrationWorkspace --output-xml ..\TabularWorkspace
```

## Output

`prepare-workspaces` creates an empty Analytics workspace and inserts the
typed records the demo authoring steps reference. The authoring operation
adds the analytical model, and the conversion produces a Tabular workspace.

- `MetaAnalyticsCliIntegrationWorkspace`
- `TabularWorkspace`

The checked-in [Commerce workspace](Commerce) is another authored model
you can convert directly to Tabular. Open it to see the model, its tables
and measures, and the records that describe their relationships.
