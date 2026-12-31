namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record Predictor(PredictorBinding Binding) : Value;

    private sealed partial class Projection
    {
        private readonly Dictionary<string, PendingReport> predictions = new(StringComparer.Ordinal);

        // A model call has a refresh-time grain independent of the consumer's
        // display. Compile its features as a separate, ordinary native query.
        private AxisCalculation Predict(PredictorBinding binding, Fields fields)
        {
            var key = Key(model, DomainTable(model, binding.Role));
            var output = model.MeasureList.SingleOrDefault(m => m.Name == binding.ResultMeasure);
            if (key.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64") ||
                output?.SourceAttribute is not { } value ||
                !model.SumAggregateFunctionList.Any(a => a.AggregateFunction == output.AggregateFunction) ||
                model.RelationshipList.Where(r => r.FromTable == output.Table && r.ToAttribute == key &&
                    ScriptRelationships.IsDirect(model, r)).ToArray() is not [{ FromAttribute.IsKey: "true" } link])
                throw new InvalidOperationException("Prediction needs a numeric result keyed by the requested role.");
            var names = binding.Features.ToArray();
            if (names.Length == 0 || names.Length != fields.Members.Count ||
                names.Append(binding.Role).Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Length + 1 ||
                names.Any(n => !fields.Members.ContainsKey(n)))
                throw new InvalidOperationException($"Feature record does not match '{binding.Input}'.");
            if (bindings!.Predictors.Count(b => model.MeasureList.Any(m =>
                    m.Name == b.ResultMeasure && m.Table == output.Table)) != 1)
                throw new InvalidOperationException("Each prediction requires a separate result table.");

            var target = new PredictionTarget(binding.Input, output.Table.Name, link.FromAttribute.Name,
                value.Name, Array.AsReadOnly(names));
            var features = names.Select(n => AsReading(fields.Members[n])).ToArray();
            PendingReport request = new(m =>
            {
                var columns = features.Select((v,i) =>
                {
                    var feature = v.Resolve(m);
                    if (!Independent(feature, m))
                        throw new InvalidOperationException($"Feature '{names[i]}' needs an independent numeric input.");
                    return (ReportColumn)new ExpressionColumn(names[i], feature);
                }).ToArray();
                return new MeasureReport(binding.Input, binding.Role, key.Id, columns) { Prediction = target };
            });
            if (!predictions.TryAdd(binding.Input, request))
                throw new InvalidOperationException($"Bind one feature record to '{binding.Input}' and reuse the result.");

            // Require the prediction key where the result is read. A reduction
            // over that key is explicit, never an accidental sum of predictions.
            return new(_ => new MemberChoice(new MemberFunction(ScalarFunction.Missing,
                new MemberAttribute(key.Id)), new MemberEmpty(), new MemberReading(output.Id, MemberScope.Current)));
        }

        // Batch inputs may not read back a prior prediction, even under a
        // different name. Restrict leaves to role properties and raw aggregates.
        private bool Independent(MemberExpression expression, MetaAnalyticsModel m) => expression switch
        {
            MemberInteger or MemberDecimal or MemberAttribute => true,
            MemberArithmetic a => Independent(a.Left, m) && Independent(a.Right, m),
            MemberRatio r => Independent(r.Numerator, m) && Independent(r.Denominator, m),
            MemberReading { Scope: MemberScope.Current } x =>
                IndependentMeasure(m.MeasureList.Single(v => v.Id == x.MeasureId), m, []),
            _ => false
        };

        private bool IndependentMeasure(Measure measure, MetaAnalyticsModel m, Dictionary<Measure, bool> known)
        {
            if (known.TryGetValue(measure, out var answer)) return answer;
            known.Add(measure, false);
            if (m.MeasureConstantList.Any(c => c.Measure == measure)) return known[measure] = true;
            if (m.MeasureArithmeticList.SingleOrDefault(a => a.Measure == measure) is { } arithmetic)
                return known[measure] = IndependentMeasure(arithmetic.LeftMeasure, m, known) &&
                    IndependentMeasure(arithmetic.RightMeasure, m, known);
            if (m.RatioMeasureList.SingleOrDefault(r => r.Measure == measure) is { } ratio)
                return known[measure] = IndependentMeasure(ratio.NumeratorMeasure, m, known) &&
                    IndependentMeasure(ratio.DenominatorMeasure, m, known);
            return known[measure] = measure.AggregateFunction != null && !bindings!.Predictors.Any(p =>
                m.MeasureList.Any(v => v.Name == p.ResultMeasure && v.Table == measure.Table));
        }
    }
}
