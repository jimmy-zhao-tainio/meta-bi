namespace MetaAnalytics.Script.Analysis;

internal sealed partial class AnalysisBinder
{
    internal static void Attach(MetaAnalyticsModel target, Plan analysis, bool replace = false)
    {
        if (target.AnalyticsModelList.Count > 1)
            throw new InvalidOperationException("An analysis requires exactly one model.");
        var host = target.AnalyticsModelList.SingleOrDefault() ?? new AnalyticsModel
            { Id = "model:" + Uri.EscapeDataString(analysis.Name), Name = analysis.Name };
        var established = analysis.Links;
        if (target.AnalysisProgramList.Count != 0 && !replace)
        {
            var original = AnalysisReader.Read(target);
            established = original.Links;
            int reports = original.Declarations.Count(d => d.Kind == Kind.Report);
            foreach (var d in analysis.Declarations)
                original.Declarations.Add(d.Kind == Kind.Report ? d with { Name = $"show{++reports}" } : d);
            var resolving = analysis.Choices.Select(c => c.Role).ToHashSet(StringComparer.Ordinal);
            analysis = new Plan(analysis.Name, original.Declarations)
            {
                Choices = [..original.Choices.Where(c => !c.Unresolved || !resolving.Contains(c.Role)), ..analysis.Choices]
            };
        }
        var binder = new AnalysisBinder(target, host, analysis);
        var bound = binder.Bind();
        if (established.Count != 0) binder.MatchBindings(established);
        // A successful import must be expressible in canonical script syntax.
        PlanWriter.Write(analysis);
        if (target.AnalyticsModelList.Count == 0) target.AnalyticsModelList.Add(host);
        target.AnalysisProgramList = bound.AnalysisProgramList;
        target.AnalysisStatementList = bound.AnalysisStatementList;
        target.AnalysisSymbolList = bound.AnalysisSymbolList;
        target.AnalysisTypeList = bound.AnalysisTypeList;
        target.AnalysisInputList = bound.AnalysisInputList;
        target.AnalysisRoleList = bound.AnalysisRoleList;
        target.AnalysisRoleDomainList = bound.AnalysisRoleDomainList;
        target.AnalysisRoleMapList = bound.AnalysisRoleMapList;
        target.AnalysisRoleRouteList = bound.AnalysisRoleRouteList;
        target.AnalysisIndependentRoleList = bound.AnalysisIndependentRoleList;
        target.AnalysisUnresolvedRoleList = bound.AnalysisUnresolvedRoleList;
        target.AnalysisStrictReferenceList = bound.AnalysisStrictReferenceList;
        target.AnalysisUnknownIntegerKeyList = bound.AnalysisUnknownIntegerKeyList;
        target.AnalysisUnknownTextKeyList = bound.AnalysisUnknownTextKeyList;
        target.AnalysisDefinitionList = bound.AnalysisDefinitionList;
        target.AnalysisParameterList = bound.AnalysisParameterList;
        target.AnalysisOrderingList = bound.AnalysisOrderingList;
        target.AnalysisScenarioList = bound.AnalysisScenarioList;
        target.AnalysisReportList = bound.AnalysisReportList;
        target.AnalysisDetailList = bound.AnalysisDetailList;
        target.AnalysisPublicationList = bound.AnalysisPublicationList;
        target.AnalysisIntrinsicList = bound.AnalysisIntrinsicList;
        target.AnalysisMeasureList = bound.AnalysisMeasureList;
        target.AnalysisSourceList = bound.AnalysisSourceList;
        target.AnalysisCalendarList = bound.AnalysisCalendarList;
        target.AnalysisPopulationList = bound.AnalysisPopulationList;
        target.AnalysisSequenceList = bound.AnalysisSequenceList;
        target.AnalysisExpressionList = bound.AnalysisExpressionList;
        target.AnalysisNumberList = bound.AnalysisNumberList;
        target.AnalysisTextList = bound.AnalysisTextList;
        target.AnalysisReferenceList = bound.AnalysisReferenceList;
        target.AnalysisPropertyList = bound.AnalysisPropertyList;
        target.AnalysisApplicationList = bound.AnalysisApplicationList;
        target.AnalysisArgumentList = bound.AnalysisArgumentList;
        target.AnalysisVariableList = bound.AnalysisVariableList;
        target.AnalysisFieldList = bound.AnalysisFieldList;
        target.AnalysisAssignmentList = bound.AnalysisAssignmentList;
        target.AnalysisColumnList = bound.AnalysisColumnList;
        target.AnalysisSelectionList = bound.AnalysisSelectionList;
        target.AnalysisParameterBindingList = bound.AnalysisParameterBindingList;
    }

    // Reconstruct lexical bindings from the exported form. An identically named
    // declaration in another scope must not capture an occurrence on reimport.
    internal void Verify(Dictionary<object, AnalysisSymbol> stored)
    {
        var check = Bind();
        if (stored.Count != links.Count || source.AnalysisSymbolList.Count != check.AnalysisSymbolList.Count ||
            source.AnalysisProgramList.Count != check.AnalysisProgramList.Count ||
            source.AnalysisStatementList.Count != check.AnalysisStatementList.Count ||
            source.AnalysisTypeList.Count != check.AnalysisTypeList.Count ||
            source.AnalysisInputList.Count != check.AnalysisInputList.Count ||
            source.AnalysisRoleList.Count != check.AnalysisRoleList.Count ||
            source.AnalysisRoleDomainList.Count != check.AnalysisRoleDomainList.Count ||
            source.AnalysisDefinitionList.Count != check.AnalysisDefinitionList.Count ||
            source.AnalysisParameterList.Count != check.AnalysisParameterList.Count ||
            source.AnalysisOrderingList.Count != check.AnalysisOrderingList.Count ||
            source.AnalysisScenarioList.Count != check.AnalysisScenarioList.Count ||
            source.AnalysisReportList.Count != check.AnalysisReportList.Count ||
            source.AnalysisDetailList.Count != check.AnalysisDetailList.Count ||
            source.AnalysisPublicationList.Count != check.AnalysisPublicationList.Count ||
            source.AnalysisIntrinsicList.Count != check.AnalysisIntrinsicList.Count ||
            source.AnalysisMeasureList.Count != check.AnalysisMeasureList.Count ||
            source.AnalysisSourceList.Count != check.AnalysisSourceList.Count ||
            source.AnalysisCalendarList.Count != check.AnalysisCalendarList.Count ||
            source.AnalysisPopulationList.Count != check.AnalysisPopulationList.Count ||
            source.AnalysisSequenceList.Count != check.AnalysisSequenceList.Count ||
            source.AnalysisExpressionList.Count != check.AnalysisExpressionList.Count ||
            source.AnalysisNumberList.Count != check.AnalysisNumberList.Count ||
            source.AnalysisTextList.Count != check.AnalysisTextList.Count ||
            source.AnalysisReferenceList.Count != check.AnalysisReferenceList.Count ||
            source.AnalysisPropertyList.Count != check.AnalysisPropertyList.Count ||
            source.AnalysisApplicationList.Count != check.AnalysisApplicationList.Count ||
            source.AnalysisArgumentList.Count != check.AnalysisArgumentList.Count ||
            source.AnalysisVariableList.Count != check.AnalysisVariableList.Count ||
            source.AnalysisFieldList.Count != check.AnalysisFieldList.Count ||
            source.AnalysisAssignmentList.Count != check.AnalysisAssignmentList.Count ||
            source.AnalysisColumnList.Count != check.AnalysisColumnList.Count ||
            source.AnalysisSelectionList.Count != check.AnalysisSelectionList.Count ||
            source.AnalysisParameterBindingList.Count != check.AnalysisParameterBindingList.Count)
            throw Error("The stored graph contains missing or unused analytical objects.");
        var pairs = MatchBindings(stored);
        foreach (var binding in check.AnalysisRoleDomainList)
            if (!source.AnalysisRoleDomainList.Any(r => r.AnalysisRole.AnalysisSymbol ==
                    pairs[binding.AnalysisRole.AnalysisSymbol] && r.Table == binding.Table))
                throw Error("Inconsistent role domain binding.");
        foreach (var binding in check.AnalysisMeasureList)
            if (pairs.TryGetValue(binding.AnalysisSymbol, out var symbol) &&
                !source.AnalysisMeasureList.Any(r => r.AnalysisSymbol == symbol && r.Measure == binding.Measure))
                throw Error("Inconsistent input measure binding.");
    }

    // Existing syntax nodes survive an extension. An established binding may
    // neither split into two meanings nor merge with another. A built-in has no
    // declaration node, so its status must also be compared explicitly.
    private Dictionary<AnalysisSymbol, AnalysisSymbol> MatchBindings(IReadOnlyDictionary<object, AnalysisSymbol> stored)
    {
        var established = source.AnalysisIntrinsicList.Select(i => i.AnalysisSymbol).ToHashSet();
        var pairs = new Dictionary<AnalysisSymbol, AnalysisSymbol>();
        var seen = new HashSet<AnalysisSymbol>();
        foreach (var (node, actual) in stored)
        {
            if (!links.TryGetValue(node, out var expected) || actual.Name != expected.Name ||
                (pairs.TryGetValue(expected, out var known) ? actual != known : !seen.Add(actual)))
                throw Error($"Inconsistent reference to '{actual.Name}'.");
            if (established.Contains(actual) != (intrinsics.GetValueOrDefault(expected.Name) == expected))
                throw Error($"The binding of built-in '{actual.Name}' has changed.");
            pairs[expected] = actual;
        }
        return pairs;
    }
}
