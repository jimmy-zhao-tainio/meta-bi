using Meta.Integration;
using Meta.Operations.Domain;
using MetaLineage.Core;

namespace MetaLineage.Transform;

public sealed record PartitionSource(string ConnectionReference, string SchemaWorkspace);

public sealed record LineageInputs
{
    public IReadOnlyList<string> Bindings { get; init; } = [];
    public IReadOnlyList<PartitionSource> PartitionSources { get; init; } = [];
    public string? Analytics { get; init; }
    public IReadOnlyList<string> Tabular { get; init; } = [];
    public IReadOnlyList<string> MultiDimensional { get; init; } = [];
}

public sealed record LineageDerivationResult(MetaLineageModel Model, IReadOnlyList<string> Warnings);

public static class LineageDerivationService
{
    /// <summary>Derive a validated snapshot with absolute revision locations, without writing a workspace.</summary>
    public static async Task<LineageDerivationResult> DeriveAsync(
        LineageInputs inputs, CancellationToken cancellationToken = default)
    {
        var (builder, _) = await BuildAsync(inputs, null, cancellationToken).ConfigureAwait(false);
        return new(builder.Model, builder.Limitations);
    }

    /// <summary>Prepare a validated workspace for publication. Supply the output directory for XML or C#, or null for SQL.</summary>
    public static async Task<(InMemoryWorkspace Workspace, IReadOnlyList<string> Warnings)> DeriveWorkspaceAsync(
        LineageInputs inputs, string? fileWorkspaceDirectory, CancellationToken cancellationToken = default)
    {
        var (builder, workspace) = await BuildAsync(inputs, fileWorkspaceDirectory, cancellationToken).ConfigureAwait(false);
        return (workspace, builder.Limitations);
    }

    private static async Task<(LineageBuilder Builder, InMemoryWorkspace Workspace)> BuildAsync(
        LineageInputs inputs, string? fileWorkspaceDirectory, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        cancellationToken.ThrowIfCancellationRequested();
        if (inputs.Bindings.Count == 0 && inputs.Analytics is null &&
            inputs.Tabular.Count == 0 && inputs.MultiDimensional.Count == 0)
            throw new ArgumentException("Select at least one binding or analytical workspace.", nameof(inputs));

        var builder = new LineageBuilder();
        foreach (var path in inputs.Bindings)
        {
            var state = await ReadAsync(path).ConfigureAwait(false);
            await builder.AddBindingAsync(path, state, cancellationToken).ConfigureAwait(false);
        }

        // Native models resolve partitions and analytical realizations against these inputs.
        foreach (var source in inputs.PartitionSources)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(source.ConnectionReference);
            builder.AddPartitionSource(source.ConnectionReference, source.SchemaWorkspace,
                await ReadAsync(source.SchemaWorkspace).ConfigureAwait(false));
        }
        if (inputs.Analytics is { } analytics)
            builder.AddSpecification(analytics, await ReadAsync(analytics).ConfigureAwait(false));
        foreach (var path in inputs.Tabular)
            builder.AddTabular(path, await ReadAsync(path).ConfigureAwait(false));
        foreach (var path in inputs.MultiDimensional)
            builder.AddMultiDimensional(path, await ReadAsync(path).ConfigureAwait(false));

        if (fileWorkspaceDirectory is not null)
            foreach (var revision in builder.Model.WorkspaceRevisions)
                revision.Location = Path.GetRelativePath(fileWorkspaceDirectory, revision.Location)
                    .Replace(Path.DirectorySeparatorChar, '/');

        // The binding checks both the modeled references and lineage-specific invariants.
        var contract = await LineageWorkspace.LoadContractAsync(cancellationToken).ConfigureAwait(false);
        var workspace = LineageWorkspace.Binding.Write(builder.Model, contract);
        cancellationToken.ThrowIfCancellationRequested();
        return (builder, workspace);

        async Task<InMemoryWorkspace> ReadAsync(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            var location = Path.GetFullPath(path);
            try
            {
                return await TypedWorkspaceModelMapper.LoadStateAsync(location, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                throw new InvalidOperationException($"Workspace '{location}' could not be opened. {exception.Message}", exception);
            }
        }
    }
}
