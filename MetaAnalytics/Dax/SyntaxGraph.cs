using Meta.Operations.Domain;
using MetaAnalyticsDax;

namespace MetaAnalytics.Syntax;

internal static partial class SyntaxGraph
{
    private static readonly Lazy<GenericModel> Contract = new(MetaAnalyticsDaxModels.LoadContract);

    internal static int Validate(MetaAnalyticsDaxModel model)
    {
        var state = new MetaAnalyticsDaxWorkspaceBinding().Write(model, Contract.Value);
        return state.Instance.RecordsByEntity.Values.Sum(rows => rows.Count);
    }
}
