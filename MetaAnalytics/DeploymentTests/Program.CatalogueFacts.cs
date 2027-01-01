using MetaAnalytics.Script;

namespace MetaAnalytics.DeploymentTests;

internal static partial class Program
{
    private static async Task PrepareCatalogueFacts()
    {
        if (Directory.Exists(root)) throw new IOException("Choose a fresh output directory.");
        var parent = root;
        root = Path.Combine(parent, "CatalogueFacts");
        await Prepare("CatalogueFacts", """
            model CatalogueFacts
            stored {
                domain CatalogueAsset(key AssetKey: Int32, title: Text, partitionRows: Int64, compression: Text)
                domain CatalogueRole(key RoleKey: Int32, title: Text)
                domain PermissionKind(key KindKey: Int32, operation: Text, decision: Text)
                role asset: CatalogueAsset
                role grantee: CatalogueRole
                role privilege: PermissionKind
                source PermissionEntry(key id: Int32, resource: CatalogueAsset, recipient: CatalogueRole, kind: PermissionKind)
                    by asset = resource, grantee = recipient, privilege = kind
                entries = count(PermissionEntry.id)
            }
            """, new ReportBindings([], []));
        root = parent;
    }

    private static Task RunCatalogueFacts() =>
        RunReports(["CatalogueFacts"], CatalogueFactsData.InitialSql, CatalogueFactsData.ChangeSql,
            new InitialVariant("CatalogueFacts", CatalogueFactsData.Uncompressed, CatalogueFactsData.RebuildSql,
                "original-storage", "rebuild"));
}
