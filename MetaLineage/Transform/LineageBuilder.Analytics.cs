using A = global::MetaAnalytics;

namespace MetaLineage.Transform;

public sealed partial class LineageBuilder
{
    private AnalyticalObjects AddAnalytics(WorkspaceRevision revision, A.MetaAnalyticsModel source)
    {
        var objects = new AnalyticalObjects(revision, source);
        foreach (var table in source.TableList)
            AddAnalyticalRowset(objects, nameof(A.Table), table.Id, table.Name);
        foreach (var attribute in source.AttributeList)
            AddAttribute(objects, nameof(A.Attribute), attribute.Id, attribute.Name, objects.Rows[attribute.Table.Id]);
        foreach (var measure in source.MeasureList)
            AddMeasure(objects, nameof(A.Measure), measure.Id, measure.Name);

        // A measure selects one physical aggregate or one calculated definition.
        // Collect the alternatives before adding any inputs to the lineage graph.
        var definitions = new Dictionary<A.Measure, Action?>();
        void Define(A.Measure result, string entity, string id, Action<AnalyticsExpression> describe)
        {
            void Build()
            {
                var output = AddMeasureDerivation(objects.Measures[result.Id], result.Name, Reference(revision, entity, id));
                describe(new AnalyticsExpression(Model, objects, output));
            }
            if (!definitions.TryAdd(result, Build)) definitions[result] = null;
        }

        var aggregates = AggregateFunctions(source).ToLookup(f => f.Function);
        foreach (var m in source.MeasureList)
        {
            if (m.AggregateFunction is null && m.SourceAttribute is null) continue;
            if (m.AggregateFunction is { } function && m.SourceAttribute is { } attribute &&
                aggregates[function].ToArray() is [var variant])
                Define(m, variant.Entity, variant.Id, e => e.Aggregate(attribute));
            else
                Define(m, nameof(A.Measure), m.Id, e =>
                    AddLimitation(e.Output.Derivation, "The measure needs a source attribute and one concrete aggregate function."));
        }

        foreach (var constant in source.MeasureConstantList)
            Define(constant.Measure, nameof(A.MeasureConstant), constant.Id, e =>
                Model.GeneratedValues.Add(new() { Id = e.Output.Id, ValueDerivation = e.Output }));
        foreach (var ratio in source.RatioMeasureList)
            Define(ratio.Measure, nameof(A.RatioMeasure), ratio.Id, e =>
                e.Calculate(ratio.NumeratorMeasure, ratio.DenominatorMeasure));
        foreach (var arithmetic in source.MeasureArithmeticList)
            Define(arithmetic.Measure, nameof(A.MeasureArithmetic), arithmetic.Id, e =>
                e.Calculate(arithmetic.LeftMeasure, arithmetic.RightMeasure));

        var comparisons = source.MeasureConditionComparisonList.ToLookup(c => c.MeasureCondition, c => c.MeasureComparison);
        var presence = source.MeasureConditionPresenceList.ToLookup(c => c.MeasureCondition, c => c.Measure);
        foreach (var branch in source.ConditionalMeasureList)
            Define(branch.Measure, nameof(A.ConditionalMeasure), branch.Id, e =>
            {
                e.Contribute(branch.WhenTrue, branch.WhenFalse, branch.WhenMissing);
                A.Measure[] tested = (branch.MeasureComparison, branch.MeasureCondition) switch
                {
                    ({ } comparison, null) => new[] { comparison.LeftMeasure, comparison.RightMeasure },
                    (null, { } condition) => comparisons[condition]
                        .SelectMany(c => new[] { c.LeftMeasure, c.RightMeasure }).Concat(presence[condition]).ToArray(),
                    _ => []
                };
                if (tested.Length == 0)
                    AddLimitation(e.Output.Derivation, "The conditional measure has no unambiguous comparison or condition.");
                else
                    e.SelectOn(tested);
            });

        var regular = source.RegularRelationshipList.Select(r => r.RelationshipKind).ToHashSet();
        var manyToOne = source.ManyToOneCardinalityList.Select(r => r.RelationshipCardinality).ToHashSet();
        bool HasDimensionKey(AnalyticsExpression e, A.Relationship relationship)
        {
            if (regular.Contains(relationship.RelationshipKind) && manyToOne.Contains(relationship.RelationshipCardinality)
                && relationship.FromTable != relationship.ToTable && relationship.FromAttribute.Table == relationship.FromTable
                && relationship.ToAttribute.Table == relationship.ToTable)
                return true;
            AddLimitation(e.Output.Derivation,
                $"Relationship '{relationship.Id}' does not identify a regular many-to-one dimension key between distinct tables.");
            return false;
        }

        void AggregateScores(AnalyticsExpression e, A.KeyedMeasure score)
        {
            e.Contribute(score.Measure);
            if (!HasDimensionKey(e, score.Relationship)) return;
            var keys = e.Attribute(score.Relationship.ToAttribute);
            e.GroupBy(keys);
            Model.Aggregations.Add(new() { Id = e.Output.Id, ValueDerivation = e.Output, RowsetInput = keys.RowsetInput! });
        }

        foreach (var score in source.KeyedMeasureList)
            Define(score.Measure, nameof(A.KeyedMeasure), score.Id, e =>
            {
                e.Evaluate(score.SourceMeasure);
                if (HasDimensionKey(e, score.Relationship)) e.GroupBy(e.Match(score.Relationship));
            });
        foreach (var average in source.KeyedMeasureAverageList)
            Define(average.Measure, nameof(A.KeyedMeasureAverage), average.Id, e => AggregateScores(e, average.KeyedMeasure));
        foreach (var sum in source.KeyedMeasureSumList)
            Define(sum.Measure, nameof(A.KeyedMeasureSum), sum.Id, e => AggregateScores(e, sum.KeyedMeasure));
        foreach (var rank in source.KeyedMeasureRankList)
            Define(rank.Measure, nameof(A.KeyedMeasureRank), rank.Id, e =>
            {
                e.Calculate(rank.KeyedMeasure.Measure);
                if (HasDimensionKey(e, rank.KeyedMeasure.Relationship))
                    e.GroupBy(e.Attribute(rank.KeyedMeasure.Relationship.ToAttribute));
            });
        foreach (var calendar in source.CalendarMeasureList)
            Define(calendar.Measure, nameof(A.CalendarMeasure), calendar.Id, e =>
            {
                e.Evaluate(calendar.SourceMeasure);
                if (HasDimensionKey(e, calendar.Relationship)) e.Match(calendar.Relationship);
                var window = calendar.CalendarWindow;
                var levels = source.CalendarPeriodList.Where(p => p.CalendarWindow == window).Select(p => p.PeriodLevel)
                    .Concat(source.CalendarToDateList.Where(p => p.CalendarWindow == window).Select(p => p.PeriodLevel))
                    .ToArray();
                if (levels.Length + source.CalendarTrailingWindowList.Count(p => p.CalendarWindow == window) != 1)
                {
                    AddLimitation(e.Output.Derivation, "The calendar window has no unique date selection.");
                    levels = [];
                }
                foreach (var attribute in levels.Append(window.DayLevel).Select(l => l.Attribute).Distinct())
                {
                    var input = e.Attribute(attribute);
                    Model.FilterInputs.Add(new() { Id = input.Id, ValueInput = input });
                }
            });

        foreach (var measure in source.MeasureList)
        {
            if (definitions.TryGetValue(measure, out var build) && build is not null)
                build();
            else
            {
                var output = AddMeasureDerivation(objects.Measures[measure.Id], measure.Name,
                    Reference(revision, nameof(A.Measure), measure.Id));
                AddLimitation(output.Derivation, definitions.ContainsKey(measure)
                    ? "The measure has conflicting definitions."
                    : "The measure has no supported definition.");
            }
        }
        return objects;
    }

    private static IEnumerable<(A.AggregateFunction Function, string Entity, string Id)> AggregateFunctions(A.MetaAnalyticsModel source)
    {
        foreach (var f in source.SumAggregateFunctionList) yield return (f.AggregateFunction, nameof(A.SumAggregateFunction), f.Id);
        foreach (var f in source.AverageAggregateFunctionList) yield return (f.AggregateFunction, nameof(A.AverageAggregateFunction), f.Id);
        foreach (var f in source.CountAggregateFunctionList) yield return (f.AggregateFunction, nameof(A.CountAggregateFunction), f.Id);
        foreach (var f in source.DistinctCountAggregateFunctionList) yield return (f.AggregateFunction, nameof(A.DistinctCountAggregateFunction), f.Id);
        foreach (var f in source.MinimumAggregateFunctionList) yield return (f.AggregateFunction, nameof(A.MinimumAggregateFunction), f.Id);
        foreach (var f in source.MaximumAggregateFunctionList) yield return (f.AggregateFunction, nameof(A.MaximumAggregateFunction), f.Id);
    }

    private sealed class AnalyticsExpression(MetaLineageModel model, AnalyticalObjects objects, ValueDerivation output)
    {
        private readonly Dictionary<Rowset, RowsetInput> rows = [];
        private readonly Dictionary<Value, ValueInput> inputs = [];
        public ValueDerivation Output => output;

        private ValueInput Input(Value value, RowsetInput? occurrence = null)
        {
            if (inputs.TryGetValue(value, out var existing)) return existing;
            var input = new ValueInput
            {
                Id = $"{output.Id}/input/{inputs.Count + 1}", Derivation = output.Derivation,
                RowsetInput = occurrence, Value = value
            };
            model.ValueInputs.Add(input);
            inputs.Add(value, input);
            return input;
        }

        public ValueInput Attribute(A.Attribute attribute)
        {
            var column = objects.Attributes[attribute.Id];
            if (!rows.TryGetValue(column.Rowset, out var occurrence))
            {
                occurrence = new RowsetInput
                {
                    Id = $"{output.Id}/rows/{rows.Count + 1}", Derivation = output.Derivation, Rowset = column.Rowset
                };
                rows.Add(column.Rowset, occurrence);
                model.RowsetInputs.Add(occurrence);
            }
            return Input(column.Value, occurrence);
        }

        public void Aggregate(A.Attribute attribute)
        {
            var source = Attribute(attribute);
            model.ValueContributions.Add(new() { Id = source.Id, ValueDerivation = output, ValueInput = source });
            model.Aggregations.Add(new() { Id = output.Id, ValueDerivation = output, RowsetInput = source.RowsetInput! });
        }

        public void Contribute(params A.Measure?[] measures)
        {
            foreach (var measure in measures.Distinct())
            {
                if (measure is null) continue;
                var input = Input(objects.Measures[measure.Id].Value);
                model.ValueContributions.Add(new() { Id = input.Id, ValueDerivation = output, ValueInput = input });
            }
        }

        public void Calculate(params A.Measure[] operands)
        {
            Contribute(operands);
            model.Calculations.Add(new() { Id = output.Id, ValueDerivation = output });
        }

        public void Evaluate(A.Measure measure)
        {
            Contribute(measure);
            model.MeasureEvaluations.Add(new() { Id = output.Id, ValueDerivation = output });
        }

        public void SelectOn(IEnumerable<A.Measure> measures)
        {
            var selection = new ConditionalSelection { Id = output.Id, ValueDerivation = output };
            model.ConditionalSelections.Add(selection);
            foreach (var measure in measures.Distinct())
            {
                var input = Input(objects.Measures[measure.Id].Value);
                model.SelectionConditions.Add(new() { Id = input.Id, ConditionalSelection = selection, ValueInput = input });
            }
        }

        public ValueInput Match(A.Relationship relationship)
        {
            var fact = Attribute(relationship.FromAttribute);
            var key = Attribute(relationship.ToAttribute);
            model.KeyMatchList.Add(new() { Id = output.Id, Left = fact, Right = key });
            return key;
        }

        public void GroupBy(ValueInput key) => model.GroupingKeys.Add(new() { Id = key.Id, ValueInput = key });
    }
}
