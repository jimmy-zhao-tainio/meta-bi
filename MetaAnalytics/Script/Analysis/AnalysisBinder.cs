using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

// Bind a whole analysis before replacing any rows in the selected workspace.
// Locals have identities even when a nested operation reuses an enclosing spelling.
internal sealed partial class AnalysisBinder(MetaAnalyticsModel source, AnalyticsModel owner, Plan plan)
{
    private readonly MetaAnalyticsModel rows = MetaAnalyticsModel.CreateEmpty();
    private readonly Dictionary<string, AnalysisSymbol> globals = new(StringComparer.Ordinal);
    private readonly Dictionary<AnalysisSymbol, Declaration> declarations = [];
    private readonly Dictionary<AnalysisSymbol, List<AnalysisParameter>> parameters = [];
    private readonly Dictionary<string, AnalysisSymbol> intrinsics = new(StringComparer.Ordinal);
    private readonly Dictionary<AnalysisSymbol, Table> tables = [];
    private readonly Dictionary<string, AnalysisType> types = new(StringComparer.Ordinal);
    private readonly Dictionary<AnalysisSymbol, HashSet<AnalysisSymbol>> dependencies = [];
    private readonly Dictionary<Declaration, AnalysisStatement> statements = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Declaration, AnalysisDefinition> definitions = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<object, AnalysisSymbol> links = new(ReferenceEqualityComparer.Instance);
    private AnalysisSymbol? current;
    private int serial;
    private string section = "model";
    private string Id() => $"analysis:{section}:" + (++serial).ToString(CultureInfo.InvariantCulture);
    private InvalidOperationException Error(string reason) =>
        new($"Analysis '{plan.Name}'{(current == null ? "" : $" in '{current.Name}'")}: {reason}");

    private AnalysisSymbol SymbolFor(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw Error("An empty name cannot identify a subject.");
        var s = new AnalysisSymbol { Id = Id(), Name = name };
        rows.AnalysisSymbolList.Add(s);
        return s;
    }

    private AnalysisSymbol Declare(string name)
    {
        if (globals.ContainsKey(name)) throw Error($"Ambiguous name '{name}'.");
        return globals[name] = SymbolFor(name);
    }

    private AnalysisType TypeFor(string name)
    {
        if (types.TryGetValue(name, out var type)) return type;
        if (string.IsNullOrWhiteSpace(name)) throw Error("An input needs a type.");
        type = new AnalysisType { Id = "analysis:type:" + Uri.EscapeDataString(name), Name = name };
        rows.AnalysisTypeList.Add(type);
        return types[name] = type;
    }

    private AnalysisSymbol Builtin(string name)
    {
        if (intrinsics.TryGetValue(name, out var s)) return s;
        s = SymbolFor(name);
        rows.AnalysisIntrinsicList.Add(new() { Id = Id(), AnalysisSymbol = s });
        return intrinsics[name] = s;
    }

    private void IndexModel()
    {
        foreach (var m in source.MeasureList.Where(m => m.Table.AnalyticsModel == owner).OrderBy(m => m.Name, StringComparer.Ordinal))
            rows.AnalysisMeasureList.Add(new() { Id = Id(), Measure = m, AnalysisSymbol = Declare(m.Name) });
        foreach (var t in source.TableList.Where(t => t.AnalyticsModel == owner).OrderBy(t => t.Name, StringComparer.Ordinal))
        {
            var s = Declare(t.Name);
            tables[s] = t;
            rows.AnalysisSourceList.Add(new() { Id = Id(), Table = t, AnalysisSymbol = s });
        }
        foreach (var h in source.HierarchyList.Where(h => h.Table.AnalyticsModel == owner).OrderBy(h => h.Name, StringComparer.Ordinal))
            rows.AnalysisCalendarList.Add(new() { Id = Id(), Hierarchy = h, AnalysisSymbol = Declare(h.Name) });
        foreach (var p in source.PopulationList.Where(p => p.Occurrences.Table.AnalyticsModel == owner).OrderBy(p => p.Name, StringComparer.Ordinal))
            rows.AnalysisPopulationList.Add(new() { Id = Id(), Population = p, AnalysisSymbol = Declare(p.Name) });
        foreach (var o in source.PopulationOrderList.Where(o => o.SortMeasure.Table.AnalyticsModel == owner).OrderBy(o => o.Name, StringComparer.Ordinal))
            rows.AnalysisSequenceList.Add(new() { Id = Id(), PopulationOrder = o, AnalysisSymbol = Declare(o.Name) });
    }

    internal MetaAnalyticsModel Bind()
    {
        if (owner.Name != plan.Name || plan.Declarations.Count == 0) throw Error("Expected a non-empty matching analysis.");
        var program = new AnalysisProgram { Id = Id(), AnalyticsModel = owner };
        rows.AnalysisProgramList.Add(program);
        IndexModel();
        // Adding a declaration must not renumber the bodies already in the
        // workspace. The two passes allocate disjoint identity sequences.
        section = "declaration";
        serial = 0;
        AnalysisStatement? previous = null;
        foreach (var d in plan.Declarations)
        {
            var statement = new AnalysisStatement { Id = Id(), AnalysisProgram = program, PreviousStatement = previous };
            rows.AnalysisStatementList.Add(statement);
            previous = statements[d] = statement;
            if (d.Kind is Kind.Report or Kind.Detail or Kind.Publication) continue;
            // A numeric input can be supplied by a measure of the same model.
            // The declaration and every reference must share its symbol.
            var measure = d is { Kind: Kind.Input, Body: Symbol("Number") }
                ? rows.AnalysisMeasureList.SingleOrDefault(m => m.Measure.Name == d.Name) : null;
            var symbol = measure?.AnalysisSymbol ?? Declare(d.Name);
            if (declarations.ContainsKey(symbol)) throw Error($"Duplicate input '{d.Name}'.");
            declarations[symbol] = d;
            links[d] = symbol;
            dependencies[symbol] = [];
            if (d.Kind != Kind.Definition) continue;
            if (d.Parameters.Count > 0 && Arity(d.Name).Min >= 0)
                throw Error($"'{d.Name}' already names a built-in function.");
            var definition = new AnalysisDefinition { Id = Id(), AnalysisStatement = statement, AnalysisSymbol = symbol };
            definitions.Add(d, definition);
            rows.AnalysisDefinitionList.Add(definition);
            var formals = parameters[symbol] = [];
            foreach (var formal in d.Parameters)
            {
                if (formals.Any(p => p.AnalysisSymbol.Name == formal.Name))
                    throw Error($"Duplicate parameter '{formal.Name}' of '{d.Name}'.");
                var parameter = new AnalysisParameter
                {
                    Id = Id(), AnalysisDefinition = definition, AnalysisType = TypeFor(formal.Type),
                    AnalysisSymbol = SymbolFor(formal.Name), PreviousParameter = formals.LastOrDefault()
                };
                links[formal] = parameter.AnalysisSymbol;
                rows.AnalysisParameterList.Add(parameter);
                formals.Add(parameter);
            }
        }
        section = "body";
        serial = 0;
        foreach (var d in plan.Declarations) BindStatement(d);
        CheckDependencies();
        RoleApplications.Bind(source, rows, plan.Choices);
        return rows;
    }

    private void BindStatement(Declaration d)
    {
        var statement = statements[d];
        current = links.GetValueOrDefault(d);
        var locals = new Dictionary<string, AnalysisSymbol>(StringComparer.Ordinal);
        switch (d.Kind)
        {
            case Kind.Input:
                rows.AnalysisInputList.Add(new() { Id = Id(), AnalysisStatement = statement, AnalysisSymbol = current!,
                    AnalysisType = TypeFor(((Symbol)d.Body).Name) });
                break;
            case Kind.Role:
                var role = new AnalysisRole { Id = Id(), AnalysisStatement = statement, AnalysisSymbol = current!,
                    Domain = TypeFor(((Symbol)d.Body).Name) };
                rows.AnalysisRoleList.Add(role);
                var domain = rows.AnalysisSourceList.SingleOrDefault(s => s.Table.Name == role.Domain.Name);
                if (domain != null && (source.DimensionTableList.Any(t => t.TableKind == domain.Table.TableKind)
                    || source.InputTableList.Any(t => t.TableKind == domain.Table.TableKind)))
                    rows.AnalysisRoleDomainList.Add(new() { Id = role.Id + ":domain", AnalysisRole = role, Table = domain.Table });
                break;
            case Kind.Definition:
                foreach (var p in parameters[current!]) locals.Add(p.AnalysisSymbol.Name, p.AnalysisSymbol);
                definitions[d].Body = BindTerm(d.Body, locals);
                break;
            case Kind.Ordering:
                if (d.Body is not Call { Operation: "ordered" }) throw Error("Expected a sequence with sort keys.");
                rows.AnalysisOrderingList.Add(new() { Id = Id(), AnalysisStatement = statement, AnalysisSymbol = current!,
                    Sequence = BindTerm(d.Body, locals) });
                break;
            case Kind.Scenario:
                if (d.Body is not Call { Operation: "record" }) throw Error("Expected scenario assignments.");
                rows.AnalysisScenarioList.Add(new() { Id = Id(), AnalysisStatement = statement, AnalysisSymbol = current!,
                    Changes = BindTerm(d.Body, locals) });
                break;
            case Kind.Report:
                if (d.Body is not Call { Operation: "show" }) throw Error("Expected a report layout.");
                rows.AnalysisReportList.Add(new() { Id = Id(), AnalysisStatement = statement, Layout = BindTerm(d.Body, locals) });
                break;
            case Kind.Detail:
                var subject = Resolve(d.Name, locals);
                if (rows.AnalysisDetailList.Any(x => x.Subject == subject)) throw Error($"Duplicate detail for '{d.Name}'.");
                links[d] = subject;
                rows.AnalysisDetailList.Add(new() { Id = Id(), AnalysisStatement = statement, Subject = subject,
                    Rows = BindTerm(d.Body, locals) });
                break;
            case Kind.Publication:
                var scenario = Resolve(d.Name, locals);
                if (declarations.GetValueOrDefault(scenario)?.Kind != Kind.Scenario)
                    throw Error($"'{d.Name}' must name a scenario.");
                links[d] = scenario;
                rows.AnalysisPublicationList.Add(new() { Id = Id(), AnalysisStatement = statement, Scenario = scenario,
                    Destination = BindTerm(d.Body, locals) });
                break;
            default: throw Error("Unknown declaration kind.");
        }
    }

    private void CheckDependencies()
    {
        var complete = new HashSet<AnalysisSymbol>();
        var path = new HashSet<AnalysisSymbol>();
        foreach (var s in dependencies.Keys) Visit(s);

        void Visit(AnalysisSymbol s)
        {
            if (complete.Contains(s)) return;
            if (!path.Add(s)) throw Error($"Circular definition involving '{s.Name}'.");
            if (path.Count > 256) throw Error("Analysis dependency chain too deep.");
            foreach (var next in dependencies[s]) Visit(next);
            path.Remove(s);
            complete.Add(s);
        }
    }

    private AnalysisSymbol Resolve(string name, Dictionary<string, AnalysisSymbol> locals)
    {
        if (locals.TryGetValue(name, out var local)) return local;
        if (globals.TryGetValue(name, out var s))
        {
            if (current != null && declarations.ContainsKey(s)) dependencies[current].Add(s);
            return s;
        }
        if (name is "true" or "false" or "missing" or "selected" or "all" or "actual" or "detail"
            or "ties" or "lastKnown" or "firstKnown" or "sum" or "mean" or "last" or "first" or "min" or "max")
            return Builtin(name);
        throw Error($"Unknown name '{name}'. Declare the input or bind a model object.");
    }
}
