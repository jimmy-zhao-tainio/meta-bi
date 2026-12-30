using System.Globalization;

namespace MetaAnalytics.Script;

internal enum RoleOperationKind { Selected, Previous, Sum, Mean }
internal sealed record DomainReading(Token Source, Relationship Link, RoleOperationKind Kind,
    Token? Score, int? Count) : Expression(Source);

internal sealed partial class ScriptModelBuilder
{
    private void AddDomainReading(Measure result, DomainReading expression, Measure source, Table? target, Measure? score)
    {
        if (expression.Link.FromTable != source.Table || (target != null && target != source.Table)
            || (score != null && score.Table != source.Table))
            throw expression.At.Error("The source, result and ranking measure must share a fact table.");
        result.Table = source.Table;
        var id = result.Id + ":role";
        var reading = Add(model.RoleReadingList, new RoleReading
            { Id = id, Measure = result, SourceMeasure = source, Relationship = expression.Link }, x => x.Id);
        switch (expression.Kind)
        {
            case RoleOperationKind.Previous:
                Add(model.PreviousRoleMeasureList, new PreviousRoleMeasure
                    { Id = id + ":previous", RoleReading = reading }, x => x.Id);
                break;
            case RoleOperationKind.Selected:
                Add(model.SelectedRoleMeasureList, new SelectedRoleMeasure
                    { Id = id + ":selected", RoleReading = reading }, x => x.Id);
                break;
            case RoleOperationKind.Sum:
            case RoleOperationKind.Mean:
                var function = Add(model.AggregateFunctionList, new AggregateFunction { Id = id + ":function" }, x => x.Id);
                if (expression.Kind == RoleOperationKind.Sum)
                    Add(model.SumAggregateFunctionList, new SumAggregateFunction
                        { Id = function.Id + ":sum", AggregateFunction = function }, x => x.Id);
                else
                    Add(model.AverageAggregateFunctionList, new AverageAggregateFunction
                        { Id = function.Id + ":mean", AggregateFunction = function }, x => x.Id);
                var reduction = Add(model.RoleReductionList, new RoleReduction
                    { Id = id + ":reduce", RoleReading = reading, AggregateFunction = function }, x => x.Id);
                if (score != null)
                    Add(model.TopRoleMembersList, new TopRoleMembers
                    {
                        Id = id + ":top", RoleReduction = reduction, SortMeasure = score,
                        MemberCount = expression.Count!.Value.ToString(CultureInfo.InvariantCulture)
                    }, x => x.Id);
                break;
            default:
                throw expression.At.Error("Unknown role operation.");
        }
    }
}
