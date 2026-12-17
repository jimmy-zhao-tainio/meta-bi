namespace MetaDataQuality.Core;

public sealed class MetaDataQualityWorkspaceService
{
    public MetaDataQualityWorkspaceCreationResult CreateFromTransformWorkspace(
        string transformWorkspacePath,
        string? bindingWorkspacePath,
        IReadOnlyList<string>? candidateKinds = null,
        string? outputDirectory = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transformWorkspacePath);
        var families = candidateKinds?.ToHashSet(StringComparer.Ordinal);
        if (families is { Count: > 0 })
            foreach (var family in families)
                if (!MetaDataQualityCandidateKindMap.KnownKinds.Contains(family))
                    throw new ArgumentException($"Unknown check family '{family}'.", nameof(candidateKinds));

        var transformFullPath = Path.GetFullPath(transformWorkspacePath);
        var bindingFullPath = string.IsNullOrWhiteSpace(bindingWorkspacePath)
            ? null
            : Path.GetFullPath(bindingWorkspacePath);
        var discovery = new MetaDataQualityCandidateDiscoveryService()
            .DiscoverFromTransformWorkspace(transformFullPath, bindingFullPath, cancellationToken);
        var model = discovery.Model;
        if (outputDirectory is not null)
            foreach (var source in model.BindingAssessmentSourceList)
                source.Workspace = Path.GetRelativePath(Path.GetFullPath(outputDirectory), source.Workspace);
        // Infer from the complete corpus. Only an explicit family filter limits SQL output.
        if (families is { Count: > 0 })
        {
            var kinds = MetaDataQualityCandidateKindMap.Resolve(model);
            foreach (var check in model.DataQualityCandidateList)
                if (check.NonExecutableReason is null && !families.Contains(kinds[check.Id]))
                    model.GenerationExclusions.Add(new() { Id = check.Id, DataQualityCandidate = check });
        }
        var skipped = model.DataQualityCandidateList.Count(check => check.NonExecutableReason is not null);

        return new MetaDataQualityWorkspaceCreationResult(
            model,
            model.DataQualityCandidateList.Count - skipped - model.GenerationExclusionList.Count,
            skipped,
            model.JoinPatternOccurrenceList.Count,
            discovery.TransformScriptCount,
            discovery.AnalyzedTransformScriptCount,
            discovery.BindingSkippedTransformScriptCount,
            bindingFullPath is not null);
    }
}

public sealed record MetaDataQualityWorkspaceCreationResult(
    MetaDataQualityModel Model,
    int CheckCount,
    int NonExecutableCount,
    int JoinPatternOccurrenceCount,
    int TransformScriptCount,
    int AnalyzedTransformScriptCount,
    int BindingSkippedTransformScriptCount,
    bool BindingWorkspaceProvided);
