namespace MetaAnalytics.Script.Analysis;

internal sealed class AnalysisReader(MetaAnalyticsModel data)
{
    private readonly Dictionary<object, AnalysisSymbol> links = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<AnalysisExpression, Func<Term>> expressions = [];
    private readonly Dictionary<AnalysisStatement, Func<Declaration>> statements = [];
    private readonly ILookup<AnalysisApplication, AnalysisArgument> arguments = data.AnalysisArgumentList.ToLookup(a => a.AnalysisApplication);
    private readonly Dictionary<AnalysisArgument, AnalysisSymbol> labels = [];
    private readonly Dictionary<AnalysisApplication, AnalysisSymbol> variables =
        data.AnalysisVariableList.ToDictionary(v => v.AnalysisApplication, v => v.AnalysisSymbol);
    private readonly Dictionary<AnalysisArgument, AnalysisParameter> parameterBindings =
        data.AnalysisParameterBindingList.ToDictionary(p => p.AnalysisArgument, p => p.AnalysisParameter);
    private readonly Dictionary<AnalysisSymbol, AnalysisParameter[]> signatures =
        data.AnalysisParameterList.GroupBy(p => p.AnalysisDefinition.AnalysisSymbol)
            .ToDictionary(g => g.Key, g => Ordered(g, p => p.PreviousParameter).ToArray());
    private int reports;
    private int depth;

    internal static Plan Read(MetaAnalyticsModel model)
    {
        try { return new AnalysisReader(model).Reconstruct(); }
        catch (ArgumentException e) { throw new InvalidOperationException("Duplicate analytical binding.", e); }
    }

    private Plan Reconstruct()
    {
        var program = data.AnalysisProgramList.Single();
        if (program.AnalyticsModel != data.AnalyticsModelList.Single() ||
            data.AnalysisStatementList.Any(s => s.AnalysisProgram != program))
            throw new InvalidOperationException("An analysis must belong to its containing model.");

        foreach (var f in data.AnalysisFieldList) labels.Add(f.AnalysisArgument, f.AnalysisSymbol);
        foreach (var a in data.AnalysisAssignmentList) labels.Add(a.AnalysisArgument, a.Target);
        foreach (var s in data.AnalysisSelectionList) labels.Add(s.AnalysisArgument, s.Role);
        foreach (var n in data.AnalysisNumberList) expressions.Add(n.AnalysisExpression, () => new Number(n.DecimalValue));
        foreach (var t in data.AnalysisTextList) expressions.Add(t.AnalysisExpression, () => new TextValue(t.Value));
        foreach (var s in data.AnalysisReferenceList)
            expressions.Add(s.AnalysisExpression, () => Link(new Symbol(s.AnalysisSymbol.Name), s.AnalysisSymbol));
        foreach (var p in data.AnalysisPropertyList)
            expressions.Add(p.AnalysisExpression, () => new Property(ReadTerm(p.Subject), p.Name));
        foreach (var a in data.AnalysisApplicationList)
            expressions.Add(a.AnalysisExpression, () => ReadCall(a));

        foreach (var r in data.AnalysisRoleList)
            statements.Add(r.AnalysisStatement, () => Named(Kind.Role, r.AnalysisSymbol, new Symbol(r.Domain.Name)));
        foreach (var i in data.AnalysisInputList)
            statements.Add(i.AnalysisStatement, () => Named(Kind.Input, i.AnalysisSymbol, new Symbol(i.AnalysisType.Name)));
        var formals = data.AnalysisParameterList.ToLookup(p => p.AnalysisDefinition);
        foreach (var d in data.AnalysisDefinitionList)
            statements.Add(d.AnalysisStatement, () => Named(Kind.Definition, d.AnalysisSymbol, ReadTerm(d.Body),
                Ordered(formals[d], p => p.PreviousParameter)
                    .Select(p => Link(new Formal(p.AnalysisSymbol.Name, p.AnalysisType.Name), p.AnalysisSymbol)).ToList()));
        foreach (var o in data.AnalysisOrderingList)
            statements.Add(o.AnalysisStatement, () => Named(Kind.Ordering, o.AnalysisSymbol, ReadTerm(o.Sequence)));
        foreach (var s in data.AnalysisScenarioList)
            statements.Add(s.AnalysisStatement, () => Named(Kind.Scenario, s.AnalysisSymbol, ReadTerm(s.Changes)));
        foreach (var p in data.AnalysisPublicationList)
            statements.Add(p.AnalysisStatement, () => Named(Kind.Publication, p.Scenario, ReadTerm(p.Destination)));
        foreach (var d in data.AnalysisDetailList)
            statements.Add(d.AnalysisStatement, () => Named(Kind.Detail, d.Subject, ReadTerm(d.Rows)));
        foreach (var r in data.AnalysisReportList)
            statements.Add(r.AnalysisStatement, () => new Declaration(Kind.Report, $"show{++reports}", [], ReadTerm(r.Layout)));

        var result = new Plan(program.AnalyticsModel.Name, [])
        {
            Links = links,
            Choices = [..RoleApplications.Read(data)],
            Intrinsics = data.AnalysisIntrinsicList.Select(i => i.AnalysisSymbol).ToHashSet()
        };
        foreach (var s in Ordered(data.AnalysisStatementList, s => s.PreviousStatement))
            result.Declarations.Add(statements.TryGetValue(s, out var make) ? make()
                : throw new InvalidOperationException($"Missing statement body '{s.Id}'."));
        if (expressions.Count != 0) throw new InvalidOperationException("Unreachable analysis expressions.");
        VerifySourceBindings(program.AnalyticsModel);
        new AnalysisBinder(data, program.AnalyticsModel, result).Verify(links);
        return result;
    }

    private void VerifySourceBindings(AnalyticsModel owner)
    {
        if (data.AnalysisMeasureList.Any(r => r.Measure.Table.AnalyticsModel != owner || r.AnalysisSymbol.Name != r.Measure.Name)
            || data.AnalysisSourceList.Any(r => r.Table.AnalyticsModel != owner || r.AnalysisSymbol.Name != r.Table.Name)
            || data.AnalysisCalendarList.Any(r => r.Hierarchy.Table.AnalyticsModel != owner || r.AnalysisSymbol.Name != r.Hierarchy.Name)
            || data.AnalysisPopulationList.Any(r => r.Population.Occurrences.Table.AnalyticsModel != owner || r.AnalysisSymbol.Name != r.Population.Name)
            || data.AnalysisSequenceList.Any(r => r.PopulationOrder.SortMeasure.Table.AnalyticsModel != owner || r.AnalysisSymbol.Name != r.PopulationOrder.Name))
            throw new InvalidOperationException("Analysis refers to a renamed or foreign model object.");
        var references = data.AnalysisReferenceList.ToDictionary(r => r.AnalysisExpression, r => r.AnalysisSymbol);
        var sources = data.AnalysisSourceList.ToDictionary(r => r.AnalysisSymbol, r => r.Table);
        foreach (var c in data.AnalysisColumnList)
            if (!references.TryGetValue(c.AnalysisProperty.Subject, out var s)
                || sources.GetValueOrDefault(s) != c.Attribute.Table || c.AnalysisProperty.Name != c.Attribute.Name)
                throw new InvalidOperationException("Analysis column no longer belongs to the referenced table.");
    }

    private T Link<T>(T node, AnalysisSymbol symbol) where T : class
    {
        links.Add(node, symbol);
        return node;
    }

    private Declaration Named(Kind kind, AnalysisSymbol symbol, Term term, List<Formal>? parameters = null) =>
        Link(new Declaration(kind, symbol.Name, parameters ?? [], term), symbol);

    private Term ReadTerm(AnalysisExpression expression)
    {
        if (++depth > 256 || !expressions.Remove(expression, out var make))
            throw new InvalidOperationException($"Invalid, shared or cyclic analysis expression '{expression.Id}'.");
        var term = make();
        depth--;
        return term;
    }

    private Call ReadCall(AnalysisApplication application)
    {
        var list = new List<Argument>();
        foreach (var arg in Ordered(arguments[application], a => a.PreviousArgument))
        {
            var value = ReadTerm(arg.Value);
            if (labels.TryGetValue(arg, out var label))
            {
                if (arg.Name != null) throw new InvalidOperationException("Two names on one argument.");
                list.Add(Link(new Argument(value, label.Name), label));
            }
            else list.Add(new Argument(value, arg.Name));
            parameterBindings.TryGetValue(arg, out var formal);
            signatures.TryGetValue(application.Function, out var signature);
            var expected = arg.Name == null ? signature?.ElementAtOrDefault(list.Count - 1)
                : signature?.FirstOrDefault(p => p.AnalysisSymbol.Name == arg.Name);
            if (formal != expected)
                throw new InvalidOperationException("Argument is bound to the wrong parameter.");
        }
        if (variables.TryGetValue(application, out var v) &&
            (list.Count == 0 || links.GetValueOrDefault(list[0].Value) != v))
            throw new InvalidOperationException("Iteration variable has the wrong binding.");
        return Link(new Call(application.Function.Name, list), application.Function);
    }

    private static IEnumerable<T> Ordered<T>(IEnumerable<T> rows, Func<T,T?> previous) where T : class
    {
        var next = new Dictionary<T,T>();
        T? head = null;
        int remaining = 0;
        foreach (var row in rows)
        {
            remaining++;
            if (previous(row) is T before) next.Add(before, row);
            else if (head != null) throw new InvalidOperationException("Several first elements in one sequence.");
            else head = row;
        }
        while (head != null && remaining > 0)
        {
            yield return head;
            head = next.GetValueOrDefault(head);
            remaining--;
        }
        if (head != null || remaining != 0) throw new InvalidOperationException("Broken analytical sequence.");
    }
}
