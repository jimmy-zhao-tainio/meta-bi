using Meta.Integration;
using Meta.Operations.Domain;

namespace MetaAnalyticsDax;

public static class MetaAnalyticsDaxModels
{
    public static GenericModel LoadContract() => TypedWorkspaceModelMapper.LoadStateAsync(
        Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaAnalyticsDax"))
        .GetAwaiter().GetResult().Model;
}
