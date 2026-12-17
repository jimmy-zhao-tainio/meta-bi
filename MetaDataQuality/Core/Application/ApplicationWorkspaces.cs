using Meta.Integration;

namespace MetaDataQuality.Core.Application;

/// <summary>Workspace locations and check discovery for one configured database.</summary>
public sealed class ApplicationWorkspaces
{
    private readonly string root;
    public QualitySystem Database { get; }
    public string Schema => Path.Combine(root, "SchemaWS", Database.Key);
    public string Transforms => Path.Combine(root, "TransformWS", Database.Key);
    public string Binding => Path.Combine(root, "BindingWS", Database.Key);
    public string Checks => Path.Combine(root, "DataQualityWS", Database.Key);
    public string Rules => Path.Combine(root, "Rules", Database.Key);
    public string DeploymentSql => DeploymentPath(root, Database.Key);

    public static string DeploymentPath(string root, string key) => Path.Combine(root, $"DataQualityViews-{key}.sql");

    public ApplicationWorkspaces(string root, QualitySystem database)
    {
        this.root = Path.GetFullPath(root);
        Database = database;
    }

    public (IReadOnlyList<TransformInput> Inputs, IReadOnlyList<SqlModule> Skipped) PrepareImport()
    {
        var modules = SqlModules.ReadManifest(root, Database);
        var inputs = SqlModules.PrepareTransforms(Database, modules);
        if (inputs.Count == 0)
        {
            if (!Database.AllowEmptyTransforms)
                throw new InvalidOperationException($"No views or inline table-valued functions were found for {Database.Key}.");
            if (!SqlModules.IsSchemaOnly(root, Database, modules))
                throw new InvalidOperationException($"Cannot confirm an empty import for {Database.Key}. Check the split manifest and unmatched SQL batches.");
        }
        return (inputs, modules.Where(m => !m.IsTransform).ToArray());
    }

    // Only a confirmed empty import can omit a transform-dependent workspace.
    public bool RequiresBinding() => HasInput(Transforms);
    public bool RequiresDiscovery() => HasInput(Transforms) && HasInput(Binding);
    public bool RequiresInspection() => HasInput(Checks);

    private bool HasInput(string path)
    {
        if (File.Exists(Path.Combine(path, "workspace.meta")))
            return true;
        if (SqlModules.IsSchemaOnly(root, Database))
            return false;
        throw new InvalidOperationException($"Missing workspace for {Database.Key}. Expected {path}.");
    }

    /// <summary>Create the check workspace from the saved transforms and binding for this database.</summary>
    public async Task<MetaDataQualityWorkspaceCreationResult> DiscoverAsync(CancellationToken cancellationToken = default)
    {
        var result = new MetaDataQualityWorkspaceService().CreateFromTransformWorkspace(
            Transforms, Binding, outputDirectory: Checks, cancellationToken: cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        await TypedWorkspaceModelMapper.CreateAsync(result.Model, MetaDataQualityModels.LoadContract(),
            new MetaDataQualityWorkspaceBinding(), Checks, "xml", cancellationToken: cancellationToken).ConfigureAwait(false);
        return result;
    }
}
