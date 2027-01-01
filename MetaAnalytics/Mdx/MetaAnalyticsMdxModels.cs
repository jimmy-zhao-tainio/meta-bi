using Meta.Integration;
using Meta.Operations.Domain;

namespace MetaAnalyticsMdx;

public static class MetaAnalyticsMdxModels
{
    public static GenericModel LoadContract() => TypedWorkspaceModelMapper.LoadStateAsync(
        Path.Combine(AppContext.BaseDirectory, "Workspaces", "MetaAnalyticsMdx"))
        .GetAwaiter().GetResult().Model;
}
