namespace MetaAnalytics.Script;

internal sealed partial class ScriptModelBuilder
{
    private readonly Dictionary<Measure, Measure> distinctCounts = [];

    internal static bool SupportsAggregate(string function, Attribute field) =>
        function is "count" or "distinct" ||
        field.DataTypeId is "meta:type:Decimal" or "meta:type:Int32" or "meta:type:Int64" or "meta:type:Double";

    // Both an empty aggregate and an actual zero count denote zero occurrences in a script.
    // Give that rule an explicit home in the existing model, before target projection.
    private void AddCount(Measure measure, Aggregate aggregate, Attribute field)
    {
        measure.Table = field.Table;
        int sequence = 0;
        Measure Operand()
        {
            var name = GeneratedName(measure.Name + " count", ref sequence);
            return Add(model.MeasureList, new Measure
            {
                Id = owner.Id + ":measure:" + Escape(name), Name = name, Table = field.Table, IsHidden = "true"
            }, x => x.Id);
        }
        var raw = Operand();
        AddAggregate(raw, aggregate, field);
        var zero = Operand();
        Add(model.MeasureConstantList, new MeasureConstant
            { Id = zero.Id + ":constant", Measure = zero, IntegerValue = "0" }, x => x.Id);
        AddArithmetic(measure, "+", raw, zero, missingAsZero: true);
        if (aggregate.Function.Text == "distinct") distinctCounts.Add(measure, raw);
    }

    private void AddAggregate(Measure measure, Aggregate aggregate, Attribute field)
    {
        var function = aggregate.Function;
        if (aggregate.Known && function.Text == "count")
            throw function.Error("Counting known values requires a separate count policy.");
        if (string.Equals(field.IsNullable, "true", StringComparison.OrdinalIgnoreCase) && !aggregate.Known)
            throw aggregate.Column.Error($"'{field.Name}' is nullable. Use known(...) for an aggregate over present values.");
        if (!SupportsAggregate(function.Text, field))
            throw function.Error($"'{function.Text}' requires a numeric column.");

        measure.SourceAttribute = field;
        measure.Table = field.Table;
        var f = Add(model.AggregateFunctionList, new AggregateFunction { Id = measure.Id + ":aggregate" }, x => x.Id);
        measure.AggregateFunction = f;
        var id = f.Id + ":type";
        switch (function.Text)
        {
            case "sum":
                Add(model.SumAggregateFunctionList, new SumAggregateFunction { Id = id, AggregateFunction = f }, x => x.Id);
                sums.Add(f);
                break;
            case "mean": Add(model.AverageAggregateFunctionList, new AverageAggregateFunction { Id = id, AggregateFunction = f }, x => x.Id); break;
            case "count": Add(model.CountAggregateFunctionList, new CountAggregateFunction { Id = id, AggregateFunction = f }, x => x.Id); break;
            case "distinct": Add(model.DistinctCountAggregateFunctionList, new DistinctCountAggregateFunction { Id = id, AggregateFunction = f }, x => x.Id); break;
            case "min": Add(model.MinimumAggregateFunctionList, new MinimumAggregateFunction { Id = id, AggregateFunction = f }, x => x.Id); break;
            case "max": Add(model.MaximumAggregateFunctionList, new MaximumAggregateFunction { Id = id, AggregateFunction = f }, x => x.Id); break;
            default: throw function.Error($"Unknown aggregate '{function.Text}'.");
        }
    }

    private void AddArithmetic(Measure measure, string symbol, Measure left, Measure right, bool missingAsZero = false)
    {
        if (symbol == "/")
        {
            Add(model.RatioMeasureList, new RatioMeasure
            {
                Id = measure.Id + ":ratio", Measure = measure,
                NumeratorMeasure = left, DenominatorMeasure = right
            }, x => x.Id);
            return;
        }

        var op = Add(model.ArithmeticOperationList, new ArithmeticOperation { Id = measure.Id + ":operation" }, x => x.Id);
        var id = op.Id + ":type";
        switch (symbol)
        {
            case "+": Add(model.AdditionList, new Addition { Id = id, ArithmeticOperation = op }, x => x.Id); break;
            case "-": Add(model.SubtractionList, new Subtraction { Id = id, ArithmeticOperation = op }, x => x.Id); break;
            case "*": Add(model.MultiplicationList, new Multiplication { Id = id, ArithmeticOperation = op }, x => x.Id); break;
            default: throw new InvalidOperationException($"Unknown arithmetic operation '{symbol}'.");
        }

        var policy = Add(model.MissingOperandPolicyList, new MissingOperandPolicy { Id = measure.Id + ":missing" }, x => x.Id);
        if (missingAsZero)
            Add(model.TreatMissingOperandsAsZeroList, new TreatMissingOperandsAsZero
                { Id = policy.Id + ":type", MissingOperandPolicy = policy }, x => x.Id);
        else
            Add(model.PropagateMissingOperandsList, new PropagateMissingOperands
                { Id = policy.Id + ":type", MissingOperandPolicy = policy }, x => x.Id);
        Add(model.MeasureArithmeticList, new MeasureArithmetic
        {
            Id = measure.Id + ":arithmetic", Measure = measure, ArithmeticOperation = op,
            LeftMeasure = left, RightMeasure = right, MissingOperandPolicy = policy
        }, x => x.Id);
    }

    private void AddChoice(Measure measure, string symbol, Measure left, Measure right, Measure yes, Measure? no)
    {
        var op = Add(model.ComparisonOperatorList, new ComparisonOperator { Id = measure.Id + ":operator" }, x => x.Id);
        var id = op.Id + ":type";
        switch (symbol)
        {
            case "=": Add(model.NumericEqualityList, new NumericEquality { Id = id, ComparisonOperator = op }, x => x.Id); break;
            case "!=": Add(model.NumericInequalityList, new NumericInequality { Id = id, ComparisonOperator = op }, x => x.Id); break;
            case ">": Add(model.NumericGreaterThanList, new NumericGreaterThan { Id = id, ComparisonOperator = op }, x => x.Id); break;
            case ">=": Add(model.NumericGreaterOrEqualList, new NumericGreaterOrEqual { Id = id, ComparisonOperator = op }, x => x.Id); break;
            case "<": Add(model.NumericLessThanList, new NumericLessThan { Id = id, ComparisonOperator = op }, x => x.Id); break;
            case "<=": Add(model.NumericLessOrEqualList, new NumericLessOrEqual { Id = id, ComparisonOperator = op }, x => x.Id); break;
            default: throw new InvalidOperationException($"Unknown numeric comparison '{symbol}'.");
        }
        var comparison = Add(model.MeasureComparisonList, new MeasureComparison
        {
            Id = measure.Id + ":comparison", LeftMeasure = left, RightMeasure = right, ComparisonOperator = op
        }, x => x.Id);
        Add(model.ConditionalMeasureList, new ConditionalMeasure
        {
            Id = measure.Id + ":conditional", Measure = measure, MeasureComparison = comparison,
            WhenTrue = yes, WhenFalse = no
        }, x => x.Id);
    }
}
