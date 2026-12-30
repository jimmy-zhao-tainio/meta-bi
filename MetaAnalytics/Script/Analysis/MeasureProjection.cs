using System.Globalization;

namespace MetaAnalytics.Script.Analysis;

// A projection is a set of ordinary module definitions. The host can inspect which
// names were representable before it asks the standard builder to publish anything.
internal static partial class MeasureProjection
{
    internal static Module Project(Plan plan, MetaAnalyticsModel model, out IReadOnlySet<string> projected) =>
        Project(plan, model, out projected, out _);

    internal static Module Project(Plan plan, MetaAnalyticsModel model, out IReadOnlySet<string> projected,
        out IReadOnlySet<string> intermediates, List<PendingReport>? reports = null,
        IReadOnlyDictionary<string, Attribute>? properties = null, ReportBindings? bindings = null,
        IReadOnlyList<SummaryItem>? summary = null, MemberRequest? members = null, IReadOnlyList<string>? publicationAxes = null)
    {
        var result = new Module(Name(plan.Name));
        var names = new HashSet<string>(StringComparer.Ordinal);
        projected = names;
        var consumed = new HashSet<string>(StringComparer.Ordinal);
        intermediates = consumed;
        if (model.AnalyticsModelList.Count > 1 ||
            model.AnalyticsModelList.Count == 1 && model.AnalyticsModelList[0].Name != plan.Name)
            return result;

        var builder = new Projection(plan, model, result, names, bindings, members);
        builder.Build(consumed, reports, properties, summary, publicationAxes);
        return result;
    }

    private static Token Name(string text) => new(text, 1, 1);

    // Keep an unevaluated calculation until a concrete measure actually uses it.
    // A named record can have fields outside the scope of the measure language.
    private abstract record Value;
    private sealed record Scalar(Expression Body, string? Fact) : Value;
    private sealed record Fields(Dictionary<string, Value?> Members) : Value;
    private sealed record Window(Hierarchy Hierarchy, string Level, string Operation, int Argument) : Value;
    private sealed record RankedDomain(string Role, Scalar Score, int Count, bool WithTies) : Value;
    private sealed record Captured(RankedDomain Population, string Role, string At) : Value;
    private sealed record ReadingAt(Scalar ValueAtMember, Captured Selection) : Value;
    private sealed class Frame : Dictionary<string, Value?>
    {
        internal HashSet<Attribute> Present { get; } = [];
        public Frame() : base(StringComparer.Ordinal) { }
        public Frame(Frame parent) : base(parent, StringComparer.Ordinal) => Present.UnionWith(parent.Present);
    }

    private sealed partial class Projection(Plan plan, MetaAnalyticsModel model, Module result, HashSet<string> names,
        ReportBindings? bindings, MemberRequest? members)
    {
        private readonly Dictionary<string, Declaration> declarations = plan.Declarations
            .Where(d => d.Kind is Kind.Definition or Kind.Input or Kind.Role or Kind.Ordering or Kind.Scenario)
            .ToDictionary(d => d.Name, StringComparer.Ordinal);
        private readonly Dictionary<string, Value?> globals = new(StringComparer.Ordinal);
        private readonly HashSet<string> active = new(StringComparer.Ordinal);
        private readonly Dictionary<string, HashSet<string>> dependencies = new(StringComparer.Ordinal);
        private readonly HashSet<string> aliases = new(StringComparer.Ordinal);
        private HashSet<string>? reading;
        private readonly Dictionary<string, Scalar> helpers = new(StringComparer.Ordinal);
        private readonly HashSet<string> usedHelpers = new(StringComparer.Ordinal);
        private readonly HashSet<string> reserved = model.MeasureList.Select(m => m.Name)
            .Concat(plan.Declarations.Select(d => d.Name)).ToHashSet(StringComparer.Ordinal);
        private readonly Dictionary<string, Table> facts = model.FactTableList
            .SelectMany(f => model.TableList.Where(t => t.TableKind == f.TableKind))
            .ToDictionary(t => t.Name, StringComparer.Ordinal);
        private int sequence;

        internal void Build(HashSet<string> consumed, List<PendingReport>? reports, IReadOnlyDictionary<string, Attribute>? properties,
            IReadOnlyList<SummaryItem>? summary, IReadOnlyList<string>? publicationAxes)
        {
            foreach (var m in model.MeasureList)
                if (facts.ContainsKey(m.Table.Name))
                    globals.Add(m.Name, new Scalar(new Reference(Name(m.Name)), m.Table.Name));
            BindMembers(properties);
            BindContexts();

            foreach (var d in declarations.Values)
                if (d.Kind == Kind.Ordering && Order(d.Name, 0) == null) Global(d.Name, 0);
                else if (d is { Kind: Kind.Definition, Parameters.Count: 0 })
                    Global(d.Name, 0);

            var pending = new Stack<string>(names);
            if (reports != null)
                foreach (var request in plan.Declarations.Where(d => d.Kind == Kind.Report))
                    reports.Add(Report(request, pending, consumed, properties));
            if (reports != null && summary is { Count: > 0 })
                reports.Add(Summary(summary, pending, consumed));
            if (members != null && reports != null)
                reports.Add(MemberReport(members, pending, consumed));
            if (reports != null)
                foreach (var request in plan.Declarations.Where(d => d.Kind == Kind.Publication))
                    reports.Add(Publication(request, publicationAxes ?? [], pending, consumed));
            while (pending.TryPop(out var name))
                if (dependencies.TryGetValue(name, out var references))
                    foreach (var refName in references)
                        if (aliases.Contains(refName) && consumed.Add(refName)) pending.Push(refName);
        }

        private Value? Global(string name, int depth)
        {
            reading?.Add(name);
            if (globals.TryGetValue(name, out var saved))
                return declarations.TryGetValue(name, out var local) && local.Kind is not (Kind.Definition or Kind.Input or Kind.Ordering) ? null : saved;
            if (!declarations.TryGetValue(name, out var d) ||
                d is not { Kind: Kind.Definition or Kind.Ordering, Parameters.Count: 0 } || !active.Add(name))
                return null;
            var value = BindGlobal(name, d.Body, depth + 1);
            active.Remove(name);

            // The measure model requires a real definition. A reference can be
            // reused as an operand, but creating a new measure alias is unsupported.
            if (value is Scalar { Body: Reference r } && helpers.TryGetValue(r.Name.Text, out var body))
                value = body;
            if (value is Scalar { Body: not Reference, Fact: not null } scalar)
            {
                Publish(name, scalar, hidden: false);
                names.Add(name);
                value = new Scalar(new Reference(Name(name)), scalar.Fact);
            }
            else if (value is Fields or Window or RankedDomain or Captured or ReadingAt or Scalar { Body: Reference }
                or Pairs or Restricted or Routed or Conditional or EntitySet or AxisCalculation or OrderedReading
                or Sequence or AtPosition or MemberSeries or RoleSequence or RoleSlice or PeriodSelection
                or Sample or NormalSample or Fit or KeySet or Instant or Offset or ParentMap or Family
                or CashSeries or Roots)
                aliases.Add(name);
            return globals[name] = value;
        }

        private Value? BindGlobal(string name, Term body, int depth)
        {
            var previous = reading;
            reading = dependencies[name] = new HashSet<string>(StringComparer.Ordinal);
            var value = Bind(body, new Frame(), depth);
            reading = previous;
            return value;
        }

        // A scope requires a named operand. A compound argument supplied once to
        // a function must stay the same operand in every evaluation context.
        private Scalar Named(Scalar scalar)
        {
            if (scalar.Body is Reference) return scalar;
            string name;
            do name = "__analysis_" + (++sequence).ToString(CultureInfo.InvariantCulture);
            while (!reserved.Add(name));
            helpers.Add(name, scalar);
            return new Scalar(new Reference(Name(name)), scalar.Fact);
        }

        private void Publish(string name, Scalar scalar, bool hidden)
        {
            Require(scalar.Body);
            result.Definitions.Add(new Definition(Name(name), scalar.Fact is { } fact ? Name(fact) : null,
                null, hidden, scalar.Body));
        }

        // Publish only helpers reachable from a projected declaration. Unused
        // fields and unsuccessful expansions must never introduce physical inputs.
        private void Require(Expression body)
        {
            switch (body)
            {
                case Arithmetic a: Require(a.Left); Require(a.Right); break;
                case Choice c:
                    Require(c.Left); Require(c.Right); Require(c.Yes);
                    if (c.No != null) Require(c.No);
                    break;
                case Reference r: RequireName(r.Name); break;
                case Aggregate a when model.TableList.Count == 0:
                    var source = result.Sources.Find(s => s.Name.Text == a.Table.Text);
                    if (source == null)
                    {
                        source = new Source(a.Table, [], []);
                        result.Sources.Add(source);
                    }
                    if (!source.Fields.Any(f => f.Name.Text == a.Column.Text))
                        source.Fields.Add(new Field(a.Column, Name("Decimal"), false, false));
                    break;
                case CalendarReading c: RequireName(c.Source); break;
                case DomainReading reading:
                    RequireName(reading.Source);
                    if (reading.Score is Token score) RequireName(score);
                    break;
                case PopulationReading p: RequireName(p.Source); break;
                case OrderValue o: RequireName(o.Source); break;
            }
        }

        private void RequireName(Token name)
        {
            if (helpers.TryGetValue(name.Text, out var scalar) && usedHelpers.Add(name.Text))
                Publish(name.Text, scalar, hidden: true);
        }

        private Value? Bind(Term term, Frame frame, int depth)
        {
            if (depth > Expression.MaxDepth) return null;
            if (term is Symbol s)
                return frame.TryGetValue(s.Name, out var local) ? local : Global(s.Name, depth);
            if (term is Property { Subject: Symbol axis } property && !frame.ContainsKey(axis.Name) && IsMemberAxis(axis.Name))
                return AttributeValue(RowAttribute(Key(model, DomainTable(model, axis.Name)), property.Name));
            if (term is TextValue text)
                return new TypedReading(CellKind.Text, _ => new MemberText(text.Value));
            if (term is Property p)
                return Bind(p.Subject, frame, depth + 1) switch
                {
                    Fields fields => fields.Members.GetValueOrDefault(p.Name),
                    Fit fit => fit.Property(p.Name),
                    FactRow row => RowField(row.Fact, p.Name),
                    MemberRow row => new MemberField(RowAttribute(row.Key, p.Name)),
                    AtPosition pick => new PickedField(pick, RowAttribute(pick.Source.Rows.Key, p.Name)),
                    _ => null
                };
            if (TryInteger(term, out var n))
                return new Scalar(new Integer(Name(n.ToString(CultureInfo.InvariantCulture))),
                    facts.Count == 1 ? facts.Keys.Single() : null);
            if (term is Number literal && decimal.TryParse(literal.Value, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var number))
                return new AxisCalculation(_ => new MemberDecimal(number));
            if (term is not Call call || frame.ContainsKey(call.Operation)) return null;

            if (declarations.TryGetValue(call.Operation, out var function) && function.Parameters.Count != 0)
                return Apply(function, call.Arguments, frame, depth + 1);
            if (call.Operation == "record")
            {
                // Fields are bound in declaration order. Even an unprojectable
                // field shadows a module name for the remainder of this record.
                var locals = new Frame(frame);
                var values = new Dictionary<string, Value?>(StringComparer.Ordinal);
                foreach (var a in call.Arguments)
                {
                    if (a.Name == null || values.ContainsKey(a.Name)) return null;
                    var member = Bind(a.Value, locals, depth + 1);
                    // A field may be reused by several later fields. Share one
                    // named operand, emitted only if a published measure uses it.
                    values[a.Name] = locals[a.Name] = member is Scalar { Fact: not null } computed
                        ? Named(computed) : member;
                }
                return new Fields(values);
            }
            if (ScenarioOperation(call, frame, depth) is { } changed) return changed;
            if (SamplingOperation(call, frame, depth) is { } draw) return draw;
            if (FamilyOperation(call, frame, depth) is { } relative) return relative;
            if (SeriesOperation(call, frame, depth) is { } series) return series;
            if (StatisticalOperation(call, frame, depth) is { } statistic) return statistic;
            if (ScalarOperation(call, frame, depth) is { } scalarResult) return scalarResult;
            if (ContextOperation(call, frame, depth) is { } context) return context;
            if (MemberOperation(call, frame, depth) is { } memberValue) return memberValue;
            if (SequenceOperation(call, frame, depth) is { } sequenceValue) return sequenceValue;
            if (GrainOperation(call, frame, depth) is { } reduced) return reduced;
            if (RoleOperation(call, frame, depth) is { } roleValue) return roleValue;
            if (CoordinateOperation(call, frame, depth) is { } coordinate) return coordinate;
            if (call.Arguments.Any(a => a.Name != null)) return null;
            var args = call.Arguments;
            if (call.Operation is "+" or "-" or "*" or "/" && args.Count == 2)
            {
                var a = Bind(args[0].Value, frame, depth + 1);
                var b = Bind(args[1].Value, frame, depth + 1);
                if (a is AxisCalculation || b is AxisCalculation)
                    return MemberArithmeticValue(call.Operation, a, b);
                if (a is not Scalar left || b is not Scalar right) return null;
                return new Scalar(new Arithmetic(Name(call.Operation), left.Body, right.Body), left.Fact ?? right.Fact);
            }
            if (call is { Operation: "count", Arguments: [{ Value: Symbol input }] } &&
                BoundFact(input.Name, frame) is { } fact)
                return RowCountOf(fact);
            if (Condition(call, frame, depth) is { } choice) return choice;

            return (Value?)CalendarWindow(call, frame) ?? AggregateColumn(call, frame) ?? Reading(call, frame, depth);
        }

        private Value? Apply(Declaration function, List<Argument> args, Frame caller, int depth)
        {
            if (function.Kind != Kind.Definition || function.Parameters.Count == 0 ||
                function.Parameters.Count != args.Count) return null;
            var locals = new Frame();
            for (int i = 0; i < args.Count; i++)
            {
                var formal = args[i].Name is { } named
                    ? function.Parameters.Find(p => p.Name == named)
                    : function.Parameters[i];
                if (formal == null) return null;
                var argument = BindArgument(formal.Type, Bind(args[i].Value, caller, depth));
                if (argument == null || !locals.TryAdd(formal.Name, argument)) return null;
            }
            // Only formal names enter the callee. Free variables refer to the
            // declaration's module even if the caller has shadowed them.
            if (!active.Add(function.Name)) return null;
            var answer = Bind(function.Body, locals, depth);
            active.Remove(function.Name);
            return answer;
        }

        private Value? BindArgument(string type, Value? value) => (type, value) switch
        {
            ("measure" or "Measure", Scalar scalar) => scalar.Fact == null ? scalar : Named(scalar),
            ("measure" or "Measure", AxisCalculation cell) when IsNumeric(cell) => cell,
            ("record" or "Record", Fields) => value,
            ("set" or "Set", EntitySet or RoleSlice or Family) => value,
            ("window" or "Window", Window or PeriodSelection) => value,
            _ => null
        };

        private static bool TryInteger(Term term, out int n)
        {
            var text = term switch
            {
                Number number => number.Value,
                Call { Operation: "-" or "+", Arguments: [{ Name: null, Value: Number number }] } sign
                    => sign.Operation + number.Value,
                _ => null
            };
            return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out n);
        }
    }
}
