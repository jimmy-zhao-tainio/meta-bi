namespace MetaLineage.Core;

public enum LineageMethod
{
    Unspecified, DirectCopy, Conversion, Calculation, ConditionalSelection, Lookup, GeneratedValue, MeasureEvaluation, RowCount, Aggregation,
    SessionContext
}

/// <summary>Evidence and controls for one writer, narrowed to the requested result when applicable.</summary>
public sealed class LineageExplanation(MetaLineageModel model, LineageIndex index, LineageBranch branch)
{
    private Derivation Writer => branch.Writer;
    private ValueDerivation? Output => branch.Output;
    private LineageInput Input(ValueInput input) => index.Resolve(input, branch.Deployment);

    public LineageMethod Method
    {
        get
        {
            if (Output == null) return LineageMethod.Unspecified;
            if (model.DirectCopyList.Any(d => d.ValueDerivation == Output)) return LineageMethod.DirectCopy;
            if (model.Conversions.Any(d => d.ValueDerivation == Output)) return LineageMethod.Conversion;
            if (model.Calculations.Any(d => d.ValueDerivation == Output)) return LineageMethod.Calculation;
            if (model.Lookups.Any(d => d.ValueDerivation == Output)) return LineageMethod.Lookup;
            if (model.GeneratedValues.Any(d => d.ValueDerivation == Output)) return LineageMethod.GeneratedValue;
            if (model.MeasureEvaluations.Any(d => d.ValueDerivation == Output)) return LineageMethod.MeasureEvaluation;
            if (model.RowCounts.Any(d => d.Aggregation.ValueDerivation == Output)) return LineageMethod.RowCount;
            if (model.Aggregations.Any(d => d.ValueDerivation == Output)) return LineageMethod.Aggregation;
            if (model.ConditionalSelections.Any(d => d.ValueDerivation == Output)) return LineageMethod.ConditionalSelection;
            if (SessionInputs.Any() && !ValueLimitations.Any()) return LineageMethod.SessionContext;
            return LineageMethod.Unspecified;
        }
    }

    public IEnumerable<SessionContextInput> SessionInputs =>
        model.SessionContextInputs.Where(s => s.ValueDerivation == Output);

    public IEnumerable<ValueDerivationLimitation> ValueLimitations =>
        model.ValueDerivationLimitations.Where(l => l.ValueDerivation == Output);

    public IEnumerable<LineageCondition> RowConditions
    {
        get
        {
            foreach (var row in model.RowConditions.Where(r => r.Derivation == Writer))
            {
                var role = model.JoinConditions.Any(j => j.RowCondition == row) ? ConditionRole.Join :
                    model.RowFilters.Any(f => f.RowCondition == row) ? ConditionRole.Filter :
                    model.TargetMatches.Any(t => t.RowCondition == row) ? ConditionRole.TargetMatch :
                    model.ActionConditions.Any(a => a.RowCondition == row) ? ConditionRole.Action :
                    ConditionRole.Distinct;
                var values = model.RowConditionInputs.Where(i => i.RowCondition == row).Select(i => Input(i.ValueInput));
                var targets = model.TargetConditionInputs.Where(i => i.RowCondition == row).Select(i => i.Column);
                yield return new LineageCondition(role, row.DefinitionReference, values.ToArray(), targets.ToArray());
            }
        }
    }

    public LineageInput? Population => model.Aggregations
        .Where(a => a.ValueDerivation == Output)
        .Select(a => index.Resolve(a.RowsetInput, branch.Deployment)).SingleOrDefault();

    public IEnumerable<(LineageInput Left, LineageInput Right)> Matches => model.KeyMatchList
        .Where(k => k.Left.Derivation == Writer).Select(k => (Input(k.Left), Input(k.Right)));

    public IEnumerable<LineageInput> Filters => model.FilterInputs
        .Where(f => f.ValueInput.Derivation == Writer).Select(f => Input(f.ValueInput));

    public IEnumerable<LineageInput> Grouping => model.GroupingKeys
        .Where(g => g.ValueInput.Derivation == Writer).Select(g => Input(g.ValueInput));

    public IEnumerable<LineageInput> Conditions => model.SelectionConditions
        .Where(c => c.ConditionalSelection.ValueDerivation == Output).Select(c => Input(c.ValueInput));

    public IEnumerable<(DimensionUsage Usage, AnalyticalAttribute? Grain)> Dimensions =>
        model.DimensionInputs.Where(d => d.MeasureEvaluation.ValueDerivation == Output)
            .Select(d => d.DimensionUsage).Select(usage => (usage, model.DimensionGranularityList
                .Where(g => g.DimensionUsage == usage).Select(g => g.AnalyticalAttribute).SingleOrDefault()));

    public IEnumerable<DefinitionReference> Evidence =>
        model.DerivationEvidences.Where(e => e.Derivation == Writer).Select(e => e.DefinitionReference)
            .Concat(model.ValueDerivationEvidences.Where(e => e.ValueDerivation == Output).Select(e => e.DefinitionReference))
            .Concat(SessionInputs.Select(i => i.DefinitionReference))
            .Concat(model.RowConditions.Where(c => c.Derivation == Writer).Select(c => c.DefinitionReference))
            .Concat(Dimensions.Select(d => d.Usage.DefinitionReference).OfType<DefinitionReference>())
            .Distinct();
}

public enum ConditionRole { Join, Filter, TargetMatch, Action, Distinct }

public sealed record LineageCondition(ConditionRole Role, DefinitionReference Evidence,
    IReadOnlyList<LineageInput> Inputs, IReadOnlyList<Column> TargetColumns);
