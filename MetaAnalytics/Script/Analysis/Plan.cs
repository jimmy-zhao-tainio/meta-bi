namespace MetaAnalytics.Script.Analysis;

// Source locations belong to the authoring surface. Names are bound before persistence.
internal sealed record Plan(string Name, List<Declaration> Declarations)
{
    internal List<RoleChoice> Choices { get; init; } = [];
    // Occurrences with the same spelling can refer to different declarations.
    // Retain the reader's verified links through projection and query binding.
    internal IReadOnlyDictionary<object, AnalysisSymbol> Links { get; init; }
        = new Dictionary<object, AnalysisSymbol>(ReferenceEqualityComparer.Instance);
    internal IReadOnlySet<AnalysisSymbol> Intrinsics { get; init; } = new HashSet<AnalysisSymbol>();

    internal bool IsIntrinsic(Symbol symbol) =>
        Links.TryGetValue(symbol, out var target) && Intrinsics.Contains(target);

    internal MemberScope? Reset(Argument selector)
    {
        if (selector.Value is not Symbol name || name.Name is not ("all" or "selected")) return null;
        // Expressions supplied directly to AnalysisQuery have no stored occurrences.
        // They are parsed at global scope, outside any declaration's parameters.
        if (Links.ContainsKey(name) ? !IsIntrinsic(name) :
            Declarations.Any(d => d.Name == name.Name && d.Kind is not (Kind.Detail or Kind.Report or Kind.Publication)))
            return null;
        return name.Name == "all" ? MemberScope.EntireDomain : MemberScope.Selection;
    }
}
internal enum Kind { Input, Role, Definition, Report, Scenario, Detail, Publication, Ordering }
internal sealed record Declaration(Kind Kind, string Name, List<Formal> Parameters, Term Body)
{
    internal bool IsCallable => Kind == Kind.Definition &&
        (Parameters.Count > 0 || Body is Call { Operation: "regress", Arguments.Count: 3 });
}
internal sealed record Formal(string Name, string Type);
internal abstract record Term
{
    internal int AbsolutePosition() => PositiveInteger("An absolute position");

    internal int PositiveInteger(string label)
    {
        var index = this is Call { Operation: "+", Arguments: [{ Name: null } arg] } ? arg.Value : this;
        if (index is Number number && int.TryParse(number.Value, System.Globalization.NumberStyles.None,
            System.Globalization.CultureInfo.InvariantCulture, out var value) && value > 0) return value;
        throw new InvalidOperationException($"{label} requires a positive integer.");
    }
}
internal sealed record Symbol(string Name) : Term;
internal sealed record Number(string Value) : Term;
internal sealed record TextValue(string Value) : Term;
internal sealed record Property(Term Subject, string Name) : Term;
internal sealed record Argument(Term Value, string? Name = null);
internal sealed record Call(string Operation, List<Argument> Arguments) : Term
{
    internal int? Generation() => Arguments switch
    {
        [{ Name: null }] => null,
        [{ Name: null }, { Name: null } distance] when Operation is "ancestors" or "descendants" =>
            distance.Value.PositiveInteger("A generation distance"),
        _ => throw new InvalidOperationException($"Invalid arguments for '{Operation}'.")
    };
}
