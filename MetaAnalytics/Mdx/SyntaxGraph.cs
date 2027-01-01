using Meta.Operations.Domain;
using MetaAnalyticsMdx;

namespace MetaAnalytics.Syntax;

internal static partial class SyntaxGraph
{
    private static readonly Lazy<GenericModel> Contract = new(MetaAnalyticsMdxModels.LoadContract);

    internal static int Validate(MetaAnalyticsMdxModel model)
    {
        var state = new MetaAnalyticsMdxWorkspaceBinding().Write(model, Contract.Value);
        return state.Instance.RecordsByEntity.Values.Sum(rows => rows.Count);
    }
}
