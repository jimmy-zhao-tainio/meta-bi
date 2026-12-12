# MetaDataQuality CLI Integration Sample

This demo shows the current end-to-end MetaDataQuality workflow against a real local SQL Server database.

It creates source tables and data, deploys the original transform views and imports the same scripts into `TransformWS`. Discovery generates all supported checks in `DataQualityWS`. The demo deploys and runs the checks, then reads the saved review.

The workflow is modeled in:

```text
MetaDataQualityCliIntegration.MetaMesh
```

Run commands from the mesh folder. `--workspace` is omitted because `meta-mesh`
defaults to the current directory:

```powershell
$env:META_DQ_DEMO_MASTER_SQL = "Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:META_DQ_DEMO_OPERATIONAL_SQL = "Server=.;Database=MetaDQ;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"
$env:META_DQ_DEMO_SOURCE_SQL = "Server=.;Database=MetaDataQualityCliIntegration;Integrated Security=true;TrustServerCertificate=true;Encrypt=false"

cd MetaDataQualityCliIntegration.MetaMesh
meta-mesh show
meta-mesh run --operation cleanup
meta-mesh run --operation build-data-quality
```

Operations:
- `cleanup` removes the demo source database and generated files. The shared MetaDQ review history is retained.
- `build-data-quality` creates source SQL objects, imports transforms, then generates, deploys and runs the review pack.

Workflow:
- `setup.sql` creates `sales.Customer`, `sales.Order`, and `sales.Invoice` with seeded data.
- `SourceViews/*/view.sql` creates the original transform views in the database.
- `meta-transform-script` imports those views into `TransformWS`.
- `meta-data-quality from-transform-workspace` scans the full transform workspace and generates checks ready for SQL conversion. The optional `--binding-workspace <path>` can constrain discovery to validated transforms.
- `meta-data-quality inspect` explains the generated DQ pack.
- `meta-convert data-quality-to-sql` writes `DataQualityViews.sql`.
- `meta-sql execute` registers the generated checks and installs the dashboard in `MetaDQ`.
- `run-review.sql` explicitly runs the checks and fails if a check could not complete. In a SQL editor, use `EXEC MetaDQ.dbo.Dashboard;` to list current findings by transformation or `EXEC MetaDQ.dbo.[Check] @SourceDatabaseName = N'MetaDataQualityCliIntegration';` to run the eligible checks.

What this demo proves:
- registered check queries read the seeded SQL tables
- original transform views are present in the demo source database and referenced by DQ output
- `MetaDQ.dbo.Dashboard` shows findings by transformation. Use **Check SQL** to open the saved result or run one pending check. Choose **Investigate** for live evidence.
- `MetaDQ.dbo.Run` persists each review run and `MetaDQ.dbo.Findings` returns actionable rows
- `MetaDQ.dbo.RunLog`, `MetaDQ.dbo.RunCheck` and `MetaDQ.dbo.FindingLog` keep run history
- join multiplicity checks measure repeated matches even when the transform projects `OrderId` or `InvoiceId`
- missing-reference and outer-join-null checks still return rows from the seeded data
- the saved run and its detailed evidence remain in SQL Server for inspection

Outputs:
- `TransformWS`
- `DataQualityWS`
- `DataQualityViews.sql`
- `MetaDataQualityCliIntegration` local SQL Server database
- `MetaDQ.dbo.Dashboard` dashboard procedure
- `MetaDQ` operational database with plain `dbo` objects

