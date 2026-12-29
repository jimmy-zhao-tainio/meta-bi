namespace MetaAnalytics.Script;

internal static class ScriptRelationships
{
    // The association does not cast either field. The Commerce calendar, for example,
    // uses two different integer widths for the same key.
    internal static bool CompatibleKeys(string field, string key) =>
        field == key || (field is "meta:type:Int32" or "meta:type:Int64") && (key is "meta:type:Int32" or "meta:type:Int64");

    internal static bool IsDirect(MetaAnalyticsModel model, Relationship r) =>
        r.FromTable != r.ToTable && r.FromTable.AnalyticsModel == r.ToTable.AnalyticsModel &&
        model.FactTableList.Any(f => f.TableKind == r.FromTable.TableKind) &&
        model.DimensionTableList.Any(d => d.TableKind == r.ToTable.TableKind) &&
        r.ExplicitFilterPath == null && r.IntermediateTable == null &&
        (r.GranularityAttribute == null || r.GranularityAttribute == r.ToAttribute) &&
        r.FromAttribute.Table == r.FromTable && r.ToAttribute.Table == r.ToTable &&
        r.ToAttribute.IsKey == "true" && !string.Equals(r.ToAttribute.IsNullable, "true", StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(r.FromAttribute.IsNullable, "true", StringComparison.OrdinalIgnoreCase) &&
        CompatibleKeys(r.FromAttribute.DataTypeId, r.ToAttribute.DataTypeId) &&
        model.RegularRelationshipList.Any(v => v.RelationshipKind == r.RelationshipKind) &&
        model.ManyToOneCardinalityList.Any(v => v.RelationshipCardinality == r.RelationshipCardinality) &&
        (r.CrossFilterDirection == null ||
            model.UnidirectionalCrossFilteringList.Any(v => v.CrossFilterDirection == r.CrossFilterDirection));

    // Both the public count and its keyed use return zero on empty input.
    // The keyed measure can therefore share the physical count underneath it.
    internal static Measure? DistinctSource(MetaAnalyticsModel model, Measure count)
    {
        var definitions = model.MeasureArithmeticList.Where(a => a.Measure == count).Take(2).ToArray();
        if (definitions.Length != 1) return null;
        var a = definitions[0];
        var raw = a.LeftMeasure;
        var zero = a.RightMeasure;
        if (raw.Table != count.Table || zero.Table != count.Table || raw.IsHidden != "true" || zero.IsHidden != "true" ||
            raw.SourceAttribute?.Table != count.Table || raw.SourceAttribute.IsNullable == "true" ||
            !model.DistinctCountAggregateFunctionList.Any(d => d.AggregateFunction == raw.AggregateFunction) ||
            !model.AdditionList.Any(op => op.ArithmeticOperation == a.ArithmeticOperation) ||
            !model.TreatMissingOperandsAsZeroList.Any(p => p.MissingOperandPolicy == a.MissingOperandPolicy) ||
            !model.MeasureConstantList.Any(c => c.Measure == zero && c.IntegerValue == "0")) return null;
        return raw;
    }

    internal static bool IsScore(MetaAnalyticsModel model, KeyedMeasure score)
    {
        var link = score.Relationship;
        var source = score.SourceMeasure;
        return IsDirect(model, link) && source.Table == link.FromTable && score.Measure.Table == source.Table &&
            source.SourceAttribute?.Table == source.Table &&
            (model.SumAggregateFunctionList.Any(s => s.AggregateFunction == source.AggregateFunction) ||
             model.DistinctCountAggregateFunctionList.Any(d => d.AggregateFunction == source.AggregateFunction) &&
             !string.Equals(source.SourceAttribute.IsNullable, "true", StringComparison.OrdinalIgnoreCase)) &&
            model.RelationshipList.Count(r => r.FromTable == link.FromTable && r.ToTable == link.ToTable &&
                r.ExplicitFilterPath == null) == 1;
    }
}
