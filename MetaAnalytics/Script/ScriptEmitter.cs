using System.Globalization;
using System.Text;
using Meta.Operations.Domain;
using MetaAnalytics.Core;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptEmitter(MetaAnalyticsModel model)
{
    private const int Atomic = 3;
    private readonly record struct Body(Func<string> Render, int Precedence = Atomic);
    private readonly Dictionary<Measure, Body> bodies = [];
    private readonly HashSet<Measure> inline = [];
    private readonly Dictionary<Measure, List<Measure>> dependencies = [];
    private readonly StringBuilder text = new();
    private readonly HashSet<Measure> active = [];
    private readonly HashSet<Measure> emitted = [];
    private readonly HashSet<Measure> rawCounts = [];
    private readonly ILookup<AggregateFunction, string> aggregates = model.SumAggregateFunctionList
        .Select(x => (x.AggregateFunction, "sum"))
        .Concat(model.CountAggregateFunctionList.Select(x => (x.AggregateFunction, "count")))
        .Concat(model.DistinctCountAggregateFunctionList.Select(x => (x.AggregateFunction, "distinct")))
        .Concat(model.MinimumAggregateFunctionList.Select(x => (x.AggregateFunction, "min")))
        .Concat(model.MaximumAggregateFunctionList.Select(x => (x.AggregateFunction, "max")))
        .Concat(model.AverageAggregateFunctionList.Select(x => (x.AggregateFunction, "mean")))
        .ToLookup(x => x.Item1, x => x.Item2);

    internal string Emit(bool compact = true)
    {
        if (model.AnalyticsModelList.Count != 1 || model.MeasureList.Count == 0 && model.AnalysisProgramList.Count == 0)
            throw new InvalidOperationException("Script export requires one analytics model with measures.");
        var owner = model.AnalyticsModelList[0];
        var facts = model.FactTableList.Select(f => f.TableKind).ToHashSet();
        var tables = model.TableList.Where(t => facts.Contains(t.TableKind)).ToHashSet();
        var attributes = model.AttributeList.ToLookup(a => a.Table);
        WriteSources(owner, tables, attributes);
        DefineCalendars();

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in model.MeasureList)
        {
            if (!names.Add(m.Name) || !tables.Contains(m.Table))
                throw Unsupported(m, "expected a unique measure name on a fact source");
            if (m.DataTypeId != null && m.DataTypeId != m.SourceAttribute?.DataTypeId)
                throw Unsupported(m, $"explicit type override '{m.DataTypeId}'");
            if (m.AggregateFunction != null || m.SourceAttribute != null)
            {
                if (!attributes[m.Table].Contains(m.SourceAttribute))
                    throw Unsupported(m, "expected a column declared on its fact source");
                Define(m, FormatAggregate(m));
            }
        }
        var zeros = new HashSet<Measure>();
        foreach (var constant in model.MeasureConstantList)
        {
            if (!int.TryParse(constant.IntegerValue, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
                throw Unsupported(constant.Measure, "expected a signed 32-bit integer");
            Define(constant.Measure, value.ToString(CultureInfo.InvariantCulture));
            if (value == 0) zeros.Add(constant.Measure);
        }
        foreach (var ratio in model.RatioMeasureList)
            Binary(ratio.Measure, ratio.NumeratorMeasure, "/", ratio.DenominatorMeasure);
        var countOperands = new HashSet<Measure>();
        var counts = new Dictionary<Measure, Measure>();
        var policies = model.PropagateMissingOperandsList.Select(x => (x.MissingOperandPolicy, Zero: false))
            .Concat(model.TreatMissingOperandsAsZeroList.Select(x => (x.MissingOperandPolicy, Zero: true)))
            .ToLookup(x => x.MissingOperandPolicy, x => x.Zero);
        foreach (var a in model.MeasureArithmeticList)
        {
            var op = a.ArithmeticOperation;
            var symbol = One(a.Measure,
                model.AdditionList.Where(x => x.ArithmeticOperation == op).Select(_ => "+"),
                model.SubtractionList.Where(x => x.ArithmeticOperation == op).Select(_ => "-"),
                model.MultiplicationList.Where(x => x.ArithmeticOperation == op).Select(_ => "*"));
            var policy = policies[a.MissingOperandPolicy];
            if (policy.Count() != 1) throw Unsupported(a.Measure, "expected one missing-operand policy");
            if (!policy.Single())
                Binary(a.Measure, a.LeftMeasure, symbol, a.RightMeasure);
            else
            {
                // Fold only the complete count expression. Operand names and IDs carry no meaning.
                var left = a.LeftMeasure;
                var right = a.RightMeasure;
                if (symbol != "+" || !rawCounts.Contains(left) || !zeros.Contains(right) ||
                    !Flag(left.IsHidden) || !Flag(right.IsHidden) ||
                    left.Table != a.Measure.Table || right.Table != a.Measure.Table)
                    throw Unsupported(a.Measure, "substitution of zero for missing operands outside a count");
                countOperands.Add(left);
                countOperands.Add(right);
                if (!counts.TryAdd(left, a.Measure))
                    throw Unsupported(left, "a count operand is shared by multiple count definitions");
                Define(a.Measure, bodies[left]);
            }
        }
        DefinePeers(counts);
        DefinePopulations(countOperands);
        DefineOrders(countOperands);
        foreach (var c in model.ConditionalMeasureList)
        {
            if (c.MeasureComparison is not { } cmp || c.MeasureCondition != null || c.WhenMissing != null)
                throw Unsupported(c.Measure, "expected a single numeric comparison with missing propagation");
            var op = cmp.ComparisonOperator;
            var symbol = One(c.Measure,
                model.NumericEqualityList.Where(x => x.ComparisonOperator == op).Select(_ => "="),
                model.NumericInequalityList.Where(x => x.ComparisonOperator == op).Select(_ => "!="),
                model.NumericGreaterThanList.Where(x => x.ComparisonOperator == op).Select(_ => ">"),
                model.NumericGreaterOrEqualList.Where(x => x.ComparisonOperator == op).Select(_ => ">="),
                model.NumericLessThanList.Where(x => x.ComparisonOperator == op).Select(_ => "<"),
                model.NumericLessOrEqualList.Where(x => x.ComparisonOperator == op).Select(_ => "<="));
            Define(c.Measure, new Body(() =>
                $"if {Operand(cmp.LeftMeasure)} {symbol} {Operand(cmp.RightMeasure)} then {Operand(c.WhenTrue)} " +
                $"else {(c.WhenFalse == null ? "missing" : Operand(c.WhenFalse))}", 0),
                cmp.LeftMeasure, cmp.RightMeasure, c.WhenTrue, c.WhenFalse);
        }
        foreach (var m in rawCounts.Except(countOperands))
            throw Unsupported(m, "a column count needs an explicit zero on empty input");
        foreach (var operand in dependencies.Values.SelectMany(d => d))
            if (countOperands.Contains(operand))
                throw Unsupported(operand, "a count operand is independently referenced");
        if (compact) FindInlineOperands();
        foreach (var m in model.MeasureList.Except(countOperands).OrderBy(m => m.Name, StringComparer.Ordinal))
            Write(m, tables.Count > 1);

        var code = new StringBuilder().Append("model ").AppendLine(Name(owner.Name)).AppendLine()
            .AppendLine("stored {");
        foreach (var line in text.ToString().TrimEnd('\r', '\n').Replace("\r\n", "\n").Split('\n'))
        {
            if (line.Length > 0) code.Append("    ").Append(line);
            code.AppendLine();
        }
        var result = code.AppendLine("}").ToString();
        return inline.Count == 0 || RebuildsExactly(result) ? result : new ScriptEmitter(model).Emit(compact: false);
    }

    private void FindInlineOperands()
    {
        var uses = dependencies.Values.SelectMany(d => d)
            .Concat(model.PopulationList.Select(p => p.Occurrences))
            .Concat(model.PopulationOrderList.Select(o => o.SortMeasure)).ToLookup(m => m);
        foreach (var root in bodies.Keys)
        {
            int sequence = 0;
            void Visit(Measure parent, int depth)
            {
                if (depth >= Expression.MaxDepth || bodies[parent].Precedence == Atomic) return;
                foreach (var m in dependencies[parent])
                {
                    if (!Flag(m.IsHidden) || uses[m].Count() != 1 || scoreRoles.ContainsKey(m) ||
                        m.Name != ScriptModelBuilder.OperandName(root.Name, sequence + 1) || !bodies.ContainsKey(m))
                        continue;
                    sequence++;
                    inline.Add(m);
                    Visit(m, depth + 1);
                }
            }
            Visit(root, 0);
        }
    }

    // Names suggest a candidate spelling. Only an exact rebind can establish
    // that the spelling preserves identities, home tables and all relationships.
    private bool RebuildsExactly(string code)
    {
        var rebuilt = MetaAnalyticsModel.CreateEmpty();
        if (model.AnalysisProgramList.Count != 0)
            code += Environment.NewLine + Analysis.PlanWriter.Body(Analysis.AnalysisReader.Read(model));
        try { new AnalyticsScriptService().ImportCode(rebuilt, code); }
        catch (InvalidOperationException) { return false; }
        var binding = new MetaAnalyticsWorkspaceBinding();
        var contract = AnalyticsModels.LoadContract();
        return InMemoryWorkspaceComparer.FindDifference(
            binding.Write(model, contract), binding.Write(rebuilt, contract)) == null;
    }

    private void Write(Measure m, bool specifyTable)
    {
        if (emitted.Contains(m)) return;
        if (!active.Add(m)) throw Unsupported(m, "dependency cycle");
        if (active.Count > 256) throw Unsupported(m, "dependency chain too deep");
        if (!bodies.TryGetValue(m, out var body)) throw Unsupported(m, "unsupported or absent measure definition");
        foreach (var operand in dependencies[m]) Write(operand, specifyTable);
        active.Remove(m);
        emitted.Add(m);
        if (inline.Contains(m)) return;
        if (Flag(m.IsHidden)) text.Append("hidden ");
        text.Append(Name(m.Name));
        if (scoreRoles.TryGetValue(m, out var role)) text.Append(" by ").Append(role);
        else if (specifyTable && m.SourceAttribute == null) text.Append(" on ").Append(Name(m.Table.Name));
        text.Append(" = ").AppendLine(body.Render());
    }

    private string Operand(Measure m, int minimum = 1)
    {
        if (!inline.Contains(m)) return Name(m.Name);
        var body = bodies[m];
        var value = body.Render();
        return body.Precedence < minimum ? $"({value})" : value;
    }

    private void Binary(Measure m, Measure left, string op, Measure right)
    {
        int rank = Arithmetic.Precedence(op);
        Define(m, new Body(() => $"{Operand(left, rank)} {op} {Operand(right, rank + 1)}", rank), left, right);
    }

    private void Define(Measure m, string body, params Measure?[] operands) =>
        Define(m, new Body(() => body), operands);

    private void Define(Measure m, Body body, params Measure?[] operands)
    {
        if (!bodies.TryAdd(m, body)) throw Unsupported(m, "multiple definitions");
        dependencies[m] = operands.OfType<Measure>().ToList();
    }

    private string FormatAggregate(Measure m)
    {
        if (m.AggregateFunction is not { } f || m.SourceAttribute is not { } field || field.Table != m.Table)
            throw Unsupported(m, "expected a source column on the same table and an aggregate function");
        var function = One(m, aggregates[f]);
        if (function is "count" or "distinct") rawCounts.Add(m);
        if (!ScriptModelBuilder.SupportsAggregate(function, field))
            throw Unsupported(m, $"'{function}' requires a numeric column");
        var arg = $"{Name(m.Table.Name)}.{Name(field.Name)}";
        if (Flag(field.IsNullable))
        {
            if (function == "distinct") throw Unsupported(m, "distinct count over a nullable input");
            arg = $"known({arg})";
        }
        return function == "distinct" ? $"count(distinct({arg}))" : $"{function}({arg})";
    }

    private static string One(Measure m, params IEnumerable<string>[] variants)
    {
        var found = variants.SelectMany(v => v).Take(2).ToArray();
        return found.Length == 1 ? found[0] : throw Unsupported(m, "expected exactly one operation variant");
    }

    internal static string FormatField(Attribute field, string? domain = null, bool tableSyntax = false)
    {
        if (field.SourceName != null && field.SourceName != field.Name)
            throw new InvalidOperationException($"The script cannot express the source binding '{field.SourceName}' on '{field.Name}'.");
        if (Flag(field.IsKey) && Flag(field.IsNullable))
            throw new InvalidOperationException($"Key '{field.Name}' cannot be nullable.");
        string type = domain ?? field.DataTypeId switch
        {
            "meta:type:Int32" or "meta:type:Int64" or "meta:type:Decimal" or "meta:type:String"
                or "meta:type:Double" or "meta:type:Date" or "meta:type:Boolean" => field.DataTypeId["meta:type:".Length..],
            _ => throw new InvalidOperationException($"Unsupported script source type '{field.DataTypeId}' on '{field.Name}'.")
        };
        var name = tableSyntax ? Analysis.PlanWriter.Name(field.Name) : Name(field.Name);
        return (Flag(field.IsKey) ? "key " : "") + name + ": " + type + (Flag(field.IsNullable) ? "?" : "");
    }

    private static bool Flag(string? value) => value == null ? false : bool.Parse(value);

    private static string Name(string name)
    {
        if (!MetaIdentity.TryValidate(name, out var error)) throw new InvalidOperationException(error);
        return (char.IsLetter(name[0]) || name[0] == '_') && name.All(c => char.IsLetterOrDigit(c) || c == '_') &&
            name is not ("source" or "domain" or "role" or "by" or "on" or "key" or "if" or "missing" or "hidden")
            ? name : "`" + name.Replace("`", "``") + "`";
    }

    private static InvalidOperationException Unsupported(Measure m, string message) =>
        new($"Cannot emit a script for measure '{m.Name}': {message}.");
}
