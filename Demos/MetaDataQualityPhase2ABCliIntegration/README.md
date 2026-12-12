# MetaDataQuality Phase 2A/2B CLI Integration

This demo exercises Phase 2A/2B corpus inference using one generated
`MetaTransformScript` workspace and two `MetaDataQuality` workspaces.

Run from the mesh folder:

```powershell
cd Demos\MetaDataQualityPhase2ABCliIntegration\MetaDataQualityPhase2ABCliIntegration.MetaMesh
meta-mesh run --operation cleanup
meta-mesh run --operation build-phase2ab-data-quality
```

The build operation imports repeated transform examples into `TransformWS` to establish dominant and minority relationship patterns. It generates two SQL packs from that corpus.

| Workspace | SQL pack | Checks |
| --- | --- | --- |
| `DataQualityWS` | `AllChecks.sql` | All supported checks |
| `DataQualityWS_Supported` | `DataQualityViews.sql` | Only `ImpliedForeignKeyMissingReference` and `ImpliedUniqueKeyViolation` |

The second `from-transform-workspace` step repeats `--candidate-kind` once per family to exclude other checks from that pack. The demo writes both packs without deploying or executing them. All generated workspaces and SQL files are ignored.
