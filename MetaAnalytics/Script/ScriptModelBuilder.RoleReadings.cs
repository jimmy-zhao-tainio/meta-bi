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
        if (expression.Kind == RoleOperationKind.Selected && SelectOperands(result, expression, source))
            return;
        BindReading(result, expression, source, score);
    }

    private void BindReading(Measure result, DomainReading expression, Measure source, Measure? score)
    {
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

    // Selection changes the context in which arithmetic is evaluated. Carry
    // that context to each operand, then combine the selected values once.
    // A reduction such as mean(ratio by selected role) must stay outside.
    private bool SelectOperands(Measure result, DomainReading selection, Measure source)
    {
        // A definition in the same import can use measures still staged for
        // publication. They have the same meaning as previously saved ones.
        IEnumerable<T> Defined<T>(List<T> saved) => saved.Concat(additions.Select(a => a.Row).OfType<T>());
        var selected = new Dictionary<Measure, Measure>();
        int sequence = 0;
        Measure AtSelection(Measure input)
        {
            if (input.Table != source.Table)
                throw selection.At.Error("Selection operands must share the source fact.");
            if (Defined(model.MeasureConstantList).Any(c => c.Measure == input)) return input;
            if (selected.TryGetValue(input, out var reused)) return reused;
            var name = GeneratedName(result.Name, ref sequence);
            var child = new Measure { Id = owner.Id + ":measure:" + Escape(name), Name = name,
                Table = input.Table, IsHidden = "true" };
            selected.Add(input, child);
            if (!Compose(child, input)) BindReading(child, selection, input, null);
            return Add(model.MeasureList, child, x => x.Id);
        }
        bool Compose(Measure output, Measure input)
        {
            if (Defined(model.RatioMeasureList).SingleOrDefault(r => r.Measure == input) is { } ratio)
                AddArithmetic(output, "/", AtSelection(ratio.NumeratorMeasure), AtSelection(ratio.DenominatorMeasure));
            else if (Defined(model.MeasureArithmeticList).SingleOrDefault(a => a.Measure == input) is { } arithmetic &&
                Defined(model.PropagateMissingOperandsList).Any(p => p.MissingOperandPolicy == arithmetic.MissingOperandPolicy))
            {
                var op = arithmetic.ArithmeticOperation;
                var symbol = Defined(model.AdditionList).Any(a => a.ArithmeticOperation == op) ? "+"
                    : Defined(model.SubtractionList).Any(a => a.ArithmeticOperation == op) ? "-"
                    : Defined(model.MultiplicationList).Any(a => a.ArithmeticOperation == op) ? "*"
                    : throw selection.At.Error("Unrecognized arithmetic operation.");
                AddArithmetic(output, symbol, AtSelection(arithmetic.LeftMeasure), AtSelection(arithmetic.RightMeasure));
            }
            else return false;
            return true;
        }
        return Compose(result, source);
    }
}
