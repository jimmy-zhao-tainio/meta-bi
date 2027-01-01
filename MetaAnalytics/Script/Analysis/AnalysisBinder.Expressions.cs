using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

internal sealed partial class AnalysisBinder
{
    private readonly Dictionary<(string Table, string Column), string> references =
        source.InputTableList.Count > 0 ? TableModel.References(plan) : [];

    private AnalysisExpression BindTerm(Term term, Dictionary<string, AnalysisSymbol> locals, int depth = 0,
        bool marker = false)
    {
        if (depth > 256) throw Error("Expression too deep.");
        var expression = new AnalysisExpression { Id = Id() };
        rows.AnalysisExpressionList.Add(expression);
        switch (term)
        {
            case Symbol s:
                var value = marker ? Builtin(s.Name) : Resolve(s.Name, locals);
                if (parameters.TryGetValue(value, out var signature) && signature.Count != 0)
                    throw Error($"'{s.Name}' requires {signature.Count} argument(s).");
                links[s] = value;
                rows.AnalysisReferenceList.Add(new() { Id = Id(), AnalysisExpression = expression, AnalysisSymbol = value });
                break;
            case Number n:
                if (!decimal.TryParse(n.Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out _))
                    throw Error($"Invalid number '{n.Value}'.");
                rows.AnalysisNumberList.Add(new() { Id = Id(), AnalysisExpression = expression, DecimalValue = n.Value });
                break;
            case TextValue t:
                rows.AnalysisTextList.Add(new() { Id = Id(), AnalysisExpression = expression, Value = t.Value });
                break;
            case Property { Subject: Symbol ownerName } p when !locals.ContainsKey(ownerName.Name)
                && references.TryGetValue((ownerName.Name, p.Name), out var coordinate):
                var axis = globals[coordinate];
                links[p] = axis;
                rows.AnalysisReferenceList.Add(new() { Id = Id(), AnalysisExpression = expression, AnalysisSymbol = axis });
                break;
            case Property p:
                var subject = BindTerm(p.Subject, locals, depth + 1);
                var property = new AnalysisProperty { Id = Id(), AnalysisExpression = expression, Subject = subject, Name = p.Name };
                rows.AnalysisPropertyList.Add(property);
                if (p.Subject is Symbol && tables.TryGetValue(links[p.Subject], out var table))
                {
                    var column = source.AttributeList.SingleOrDefault(a => a.Table == table && a.Name == p.Name)
                        ?? throw Error($"Unknown column '{table.Name}.{p.Name}'.");
                    rows.AnalysisColumnList.Add(new() { Id = Id(), AnalysisProperty = property, Attribute = column });
                }
                else ValidateProperty(p);
                break;
            case Call c:
                BindCall(c, expression, locals, depth + 1);
                break;
            default: throw Error("Unknown expression.");
        }
        return expression;
    }

    private readonly Dictionary<Call, AnalysisSymbol> variables = new(ReferenceEqualityComparer.Instance);

    private AnalysisSymbol Variable(Call binder)
    {
        if (variables.TryGetValue(binder, out var variable)) return variable;
        if (binder.Arguments.Count == 0 || binder.Arguments[0].Value is not Symbol id)
            throw Error($"Expected a bound name in '{binder.Operation}'.");
        return variables[binder] = SymbolFor(id.Name);
    }

    // The unknown names a column of the solution set. It remains in scope
    // in a predicate over those solutions, even through a named definition.
    private AnalysisSymbol? SolutionColumn(Term term, Dictionary<string, AnalysisSymbol> outer)
    {
        var seen = new HashSet<AnalysisSymbol>();
        while (true)
        {
            if (term is Call { Operation: "solve" } solve) return Variable(solve);
            if (term is Call { Operation: "where", Arguments.Count: 2 } filter)
                term = filter.Arguments[0].Value;
            else if (term is Symbol name && !outer.ContainsKey(name.Name) &&
                globals.TryGetValue(name.Name, out var symbol) && seen.Add(symbol) &&
                declarations.GetValueOrDefault(symbol) is { Kind: Kind.Definition, Parameters.Count: 0 } d)
                term = d.Body;
            else return null;
        }
    }

    private void BindCall(Call c, AnalysisExpression expression, Dictionary<string, AnalysisSymbol> outer, int depth)
    {
        var op = c.Operation;
        var args = c.Arguments;
        var named = new HashSet<string>(StringComparer.Ordinal);
        foreach (var a in args)
            if (a.Name != null && !named.Add(a.Name)) throw Error($"Duplicate '{a.Name}' in {op}.");

        var function = Callable(c, outer);
        var call = new AnalysisApplication { Id = Id(), AnalysisExpression = expression, Function = function };
        rows.AnalysisApplicationList.Add(call);
        links[c] = function;
        var locals = outer;
        var iterator = (op is "for" or "solve") || (op is "first" or "last" && args.Count == 2);
        if (iterator)
        {
            var variable = Variable(c);
            locals = new(outer, StringComparer.Ordinal) { [variable.Name] = variable };
            rows.AnalysisVariableList.Add(new() { Id = Id(), AnalysisApplication = call, AnalysisSymbol = variable });
        }
        bool changes = op == "record" && current != null && declarations[current] is
            { Kind: Kind.Scenario } scenario && ReferenceEquals(scenario.Body, c);
        bool record = op == "record" && !changes;
        if (record) locals = new(outer, StringComparer.Ordinal);

        AnalysisArgument? prior = null;
        HashSet<AnalysisParameter> assigned = [];
        for (int i = 0; i < args.Count; i++)
        {
            var a = args[i];
            var env = op == "for" && i == 1 ? outer : locals;
            if (op == "where" && i == 1 && SolutionColumn(args[0].Value, outer) is { } unknown)
                env = new(outer, StringComparer.Ordinal) { [unknown.Name] = unknown };
            var arg = new AnalysisArgument { Id = Id(), AnalysisApplication = call, PreviousArgument = prior, Name = a.Name };
            if (parameters.TryGetValue(function, out var formals) && formals.Count > 0)
            {
                var formal = a.Name == null ? formals[i] : formals.Find(p => p.AnalysisSymbol.Name == a.Name);
                if (formal == null || !assigned.Add(formal))
                    throw Error($"Invalid argument '{a.Name ?? formals[i].AnalysisSymbol.Name}' for '{op}'.");
                rows.AnalysisParameterBindingList.Add(new() { Id = Id(), AnalysisArgument = arg, AnalysisParameter = formal });
            }
            if (op == "scope" && a.Name != null)
            {
                var role = Resolve(a.Name, env);
                if (declarations.GetValueOrDefault(role)?.Kind != Kind.Role)
                    throw Error($"'{a.Name}' is not a role.");
                links[a] = role;
                rows.AnalysisSelectionList.Add(new() { Id = Id(), AnalysisArgument = arg, Role = role });
                arg.Name = null;
            }
            if (changes && a.Name != null)
            {
                var target = Resolve(a.Name, outer);
                links[a] = target;
                rows.AnalysisAssignmentList.Add(new() { Id = Id(), AnalysisArgument = arg, Target = target });
                arg.Name = null;
            }
            // These positions encode grammatical choices, never references
            // to a variable (even if a declaration shares their spelling).
            bool marker = op switch
            {
                "top" or "bottom" => i == 3,
                "presentValue" => i == 2 && a.Value is Symbol("periodic"),
                "over" => i == 2,
                "show" => a.Name == "total" && a.Value is Symbol("true"),
                "sample" => a.Name == "replacement" && a.Value is Symbol("true" or "false"),
                _ => false
            };
            arg.Value = BindTerm(a.Value, env, depth, marker);
            if (op is "grouped" or "current" && !declarations.ContainsKey(function) &&
                (!links.TryGetValue(a.Value, out var observed) || declarations.GetValueOrDefault(observed)?.Kind != Kind.Role))
                throw Error($"'{op}' expects a role.");
            if (op == "scope" && a.Name != null && links.TryGetValue(a.Value, out var member) &&
                declarations.GetValueOrDefault(member) is { Kind: Kind.Role } other &&
                declarations[links[a]].Body != other.Body)
                throw Error($"'{member.Name}' and '{a.Name}' have different domains.");
            if (record && a.Name != null)
            {
                var field = locals[a.Name] = SymbolFor(a.Name);
                links[a] = field;
                rows.AnalysisFieldList.Add(new() { Id = Id(), AnalysisArgument = arg, AnalysisSymbol = field });
                arg.Name = null;
            }
            rows.AnalysisArgumentList.Add(arg);
            prior = arg;
        }
    }

    private static (int Min, int Max) Arity(string op) => op switch
        {
            "today" => (0, 0),
            "+" or "-" or "first" or "last" or "deviation" or "ancestors" or "descendants" => (1, 2),
            "if" or "for" or "over" or "regress" or "approximate" => (3, 3),
            "top" or "bottom" => (3, 4),
            "sample" => (2, 5),
            "shifted" => (3, int.MaxValue),
            "values" or "record" => (1, int.MaxValue),
            "scope" or "ordered" or "tuple" or "show" => (op == "show" ? 1 : 2, int.MaxValue),
            "presentValue" or "convert" => (2, 3),
            "percentile" or "normal" or "confidence" or "years" or "date" or "round" or
                "solve" or "hierarchy" or "period" or "corresponding" or "trailing" or "at" => (2, 2),
            "percent" or "asc" or "desc" or "relative" or "distinct" or "count" or "sum" or "mean" or
                "min" or "max" or "known" or "empty" or "any" or "missing" or "not" or "selected" or
                "siblings" or "occurrence" or "toDate" or "previous" or
                "upper" or "trim" or "text" or "median" or "probability" or "one" or "dependencies" or
                "original" or "place" or "position" or "grouped" => (1, 1),
            _ when PlanParser.Precedence(op) > 0 => (2, 2),
            _ => (-1, -1)
        };

    private AnalysisSymbol Callable(Call call, Dictionary<string, AnalysisSymbol> locals)
    {
        string op = call.Operation;
        int n = call.Arguments.Count;
        var (min, max) = Arity(op);
        // New functions can fall back to an intrinsic without reserving
        // names that existing analyses already use for their own functions.
        if (min < 0 && !locals.ContainsKey(op) &&
            (!globals.TryGetValue(op, out var symbol) || declarations.GetValueOrDefault(symbol)?.IsCallable != true))
            (min, max) = op switch
            {
                "current" or "filtered" or "floor" or "ln" or "exp" => (1, 1),
                "year" or "month" or "day" or "monthStart" or "monthEnd" or "through" => (1, 1),
                "shiftMonths" or "daysBetween" or "during" => (2, 2),
                "pi" or "measures" or "functions" => (0, 0),
                "columns" or "observe" or "assignments" => (1, 1),
                "rows" => (1, int.MaxValue),
                "code" or "character" or "sin" or "displayed" => (1, 1),
                "join" => (2, 2),
                "integer" => (1, 2),
                "expand" or "same" or "find" or "bitAnd" or "shift" or "choose" or "radix" or "quantile" or "predict" => (2, 2),
                _ => (-1, -1)
            };
        if (min >= 0)
        {
            if (n < min || n > max) throw Error($"Wrong number of arguments for '{op}'.");
            ValidateArguments(call);
            if (op is "ancestors" or "descendants" or "siblings") _ = call.Generation();
            return Builtin(op);
        }
        var function = Resolve(op, locals);
        if (!declarations.TryGetValue(function, out var definition) || definition.Kind != Kind.Definition)
            throw Error($"'{op}' is not callable.");
        if (definition.Parameters.Count == 0 && definition.Body is Call { Operation: "regress", Arguments.Count: 3 } fit)
        {
            if (n != 1) throw Error($"Expected one predictor for '{op}'.");
            if (call.Arguments[0].Name is { } key && fit.Arguments[1].Value != new Symbol(key))
                throw Error($"Unknown predictor '{key}' for '{op}'.");
            return function;
        }
        if (n == 0 || definition.Parameters.Count != n)
            throw Error($"'{op}' expects {definition.Parameters.Count} argument(s).");
        return function;
    }
}
