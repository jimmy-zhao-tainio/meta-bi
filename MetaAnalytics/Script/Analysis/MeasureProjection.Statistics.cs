using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    // Keep the labels of each observation until the fit chooses its arguments.
    // Two differently named columns can read the same underlying measure.
    private sealed record Sample(Attribute Key, IReadOnlyList<(Term Label, Token Measure)> Columns) : Value
    {
        internal Token Column(Term label)
        {
            var matches = Columns.Where(c => c.Label == label).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException("Each regression variable must identify one observation column.");
            return matches[0].Measure;
        }
    }

    private sealed record Fit(Sample Rows, Term Predictor, Token X, Token Y) : Value
    {
        internal AxisCalculation Read(SampleStatistic statistic, AxisCalculation? at = null) =>
            new(m => new SampleReading(Rows.Key.Id, Projection.MeasureId(m, Y), statistic,
                Projection.MeasureId(m, X), At: at?.Resolve(m)));

        internal AxisCalculation? Property(string name) => name switch
        {
            "slope" => Read(SampleStatistic.Slope),
            "intercept" => Read(SampleStatistic.Intercept),
            "r2" => Read(SampleStatistic.RSquared),
            _ => null
        };
    }

    private sealed record SampleValue(Sample Rows, SampleStatistic Statistic, double? Parameter = null, AxisCalculation? At = null)
        : AxisCalculation(m => new SampleReading(Rows.Key.Id, Projection.MeasureId(m, Rows.Columns.Single().Measure),
            Statistic, Parameter: Parameter, At: At?.Resolve(m)));

    private sealed record NormalSample(AxisCalculation Centre, AxisCalculation Spread) : Value;

    private sealed partial class Projection
    {
        private Value? StatisticalOperation(Call call, Frame frame, int depth)
        {
            Value? Read(Term v) => Bind(v, frame, depth + 1);
            if (call is { Operation: "by", Arguments: [var value, { Value: Symbol axis }] } &&
                !frame.ContainsKey(axis.Name) && declarations.GetValueOrDefault(axis.Name)?.Kind == Kind.Role &&
                model.AnalysisRoleDomainList.Any(r => r.AnalysisRole.AnalysisSymbol.Name == axis.Name))
            {
                var key = Key(model, DomainTable(model, axis.Name));
                List<(Term, Token)> columns = [];
                var args = value.Value is Call { Operation: "tuple" } tuple ? tuple.Arguments : [value];
                foreach (var column in args)
                {
                    var item = Read(column.Value);
                    if (args.Count == 1 && item is AxisCalculation expression)
                        return DomainSeries(key, expression);
                    if (item is not Scalar { Fact: not null } amount) return null;
                    columns.Add((column.Value, ReadingOperand(amount, key)));
                }
                return new Sample(key, columns);
            }
            if (call is { Operation: "regress", Arguments: [var response, var predictor, var source] }
                && Read(source.Value) is Sample sample)
                return new Fit(sample, predictor.Value, sample.Column(predictor.Value), sample.Column(response.Value));

            if (call.Arguments is [var input] && declarations.GetValueOrDefault(call.Operation) is
                { Kind: Kind.Definition, Body: Call { Operation: "regress" } } &&
                Global(call.Operation, depth + 1) is Fit fit)
            {
                if (input.Name != null && fit.Predictor != new Symbol(input.Name))
                    throw new InvalidOperationException($"Expected the predictor of '{call.Operation}'.");
                return fit.Read(SampleStatistic.Prediction, AsReading(Read(input.Value)));
            }

            // Leave ordinary role reductions on the existing measure path.
            if (call is { Operation: "mean" or "median" or "deviation", Arguments: [var observations] }
                && (call.Operation != "mean" || observations.Value is Symbol) &&
                Read(observations.Value) is Sample { Columns.Count: 1 } series)
                return call.Operation switch
                {
                    "median" => new SampleValue(series, SampleStatistic.Percentile, .5),
                    "deviation" => new SampleValue(series, SampleStatistic.Deviation),
                    _ => new SampleValue(series, SampleStatistic.Mean)
                };

            if (call is { Operation: "percentile" or "confidence", Arguments: [var a, var b] })
            {
                var literal = b.Value is Call { Operation: "percent", Arguments: [var raw] } ? raw.Value : b.Value;
                if (literal is not Number n) return null;
                var fraction = double.Parse(n.Value, CultureInfo.InvariantCulture) / (literal == b.Value ? 1 : 100);
                if (call.Operation == "percentile" && Read(a.Value) is Sample { Columns.Count: 1 } values)
                    return new SampleValue(values, SampleStatistic.Percentile, fraction);
                if (call.Operation == "confidence" &&
                    Read(a.Value) is SampleValue { Statistic: SampleStatistic.Mean } centre)
                    return new Fields(new()
                    {
                        ["lower"] = new SampleValue(centre.Rows, SampleStatistic.LowerBound, fraction),
                        ["upper"] = new SampleValue(centre.Rows, SampleStatistic.UpperBound, fraction)
                    });
            }
            if (call is { Operation: "normal", Arguments: [var mean, var spread] })
                return new NormalSample(AsReading(Read(mean.Value)), AsReading(Read(spread.Value)));
            if (call is { Operation: "quantile", Arguments: [var distribution, var probability] })
            {
                if (Read(distribution.Value) is not NormalSample curve)
                    throw new InvalidOperationException("Expected a normal distribution for the quantile.");
                var p = probability.Value is Call { Operation: "percent", Arguments: [var amount] }
                    ? MemberArithmeticValue("/", Read(amount.Value), new AxisCalculation(_ => new MemberInteger(100)))
                    : AsReading(Read(probability.Value));
                return new AxisCalculation(m => new NormalQuantile(curve.Centre.Resolve(m),
                    curve.Spread.Resolve(m), p.Resolve(m)));
            }
            if (call is { Operation: "probability", Arguments: [
                    { Value: Call { Operation: ">" or ">=" or "<" or "<=", Arguments: [var left, var right] } test }] })
            {
                var (high, low) = (Read(left.Value), Read(right.Value));
                if (test.Operation is "<" or "<=") (high, low) = (low, high);
                var normal = high as NormalSample ?? low as NormalSample;
                if (normal == null) return null;
                var above = high is NormalSample;
                var threshold = AsReading(above ? low : high);
                return new AxisCalculation(m => new NormalProbability(normal.Centre.Resolve(m),
                    normal.Spread.Resolve(m), threshold.Resolve(m), above));
            }
            return null;
        }
    }
}
