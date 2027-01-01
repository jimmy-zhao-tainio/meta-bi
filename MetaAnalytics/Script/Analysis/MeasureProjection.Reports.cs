namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private static Attribute Key(MetaAnalyticsModel m, Table table) =>
        m.AttributeList.Single(a => a.Table == table && a.IsKey == "true");

    private static Table DomainTable(MetaAnalyticsModel m, string role) =>
        m.AnalysisRoleDomainList.SingleOrDefault(r => r.AnalysisRole.AnalysisSymbol.Name == role)?.Table
        ?? throw new InvalidOperationException($"Missing dimension binding for '{role}'.");

    // A disconnected role is a second coordinate over the same keys. Its
    // supplier must provide the same domain, independently of fact filters.
    internal static Dictionary<string, Attribute> BindReports(MetaAnalyticsModel m, ReportBindings? bindings)
    {
        Dictionary<string, Attribute> result = [];
        if (bindings == null) return result;
        HashSet<string> mapped = [];
        foreach (var binding in bindings.RelatedRoles)
        {
            var role = m.AnalysisRoleDomainList.Single(r => r.AnalysisRole.AnalysisSymbol.Name == binding.Role);
            var table = m.TableList.Single(t => t.Name == binding.Table);
            if (!mapped.Add(binding.Role) || !m.DimensionTableList.Any(d => d.TableKind == table.TableKind) ||
                !m.RelationshipList.Any(r => r.ToTable == table && ScriptRelationships.IsDirect(m, r)) ||
                Key(m, table).DataTypeId != Key(m, role.Table).DataTypeId)
                throw new InvalidOperationException($"Expected a related dimension with compatible keys for '{binding.Role}'.");
            role.Table = table;
        }
        foreach (var f in bindings.Facts)
        {
            var input = m.AnalysisInputList.Single(i => i.AnalysisSymbol.Name == f.Input);
            if (bindings.Facts.Count(b => b.Input == f.Input) != 1 ||
                bindings.Properties.Any(p => p.Input == f.Input) ||
                m.AnalysisMeasureList.Any(r => r.AnalysisSymbol == input.AnalysisSymbol) ||
                !m.TableList.Any(t => t.Name == f.Table && m.FactTableList.Any(k => k.TableKind == t.TableKind)))
                throw new InvalidOperationException($"Expected a single fact binding for '{f.Input}'.");
        }
        foreach (var binding in bindings.IndependentRoles)
        {
            var role = m.AnalysisRoleDomainList.Single(r => r.AnalysisRole.AnalysisSymbol.Name == binding.Role);
            if (!mapped.Add(binding.Role) || string.IsNullOrWhiteSpace(binding.Table) ||
                m.TableList.Any(t => string.Equals(t.Name, binding.Table, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Expected a separate key source for '{binding.Role}'.");
            var source = Key(m, role.Table);
            var independent = new Table
            {
                Id = role.Table.AnalyticsModel.Id + ":table:" + Uri.EscapeDataString(binding.Table),
                Name = binding.Table, AnalyticsModel = role.Table.AnalyticsModel, TableKind = role.Table.TableKind
            };
            m.TableList.Add(independent);
            m.AttributeList.Add(new Attribute
            {
                Id = independent.Id + ":attribute:" + Uri.EscapeDataString(source.Name),
                Name = source.Name, Table = independent, DataTypeId = source.DataTypeId,
                IsNullable = "false", IsKey = "true", Ordinal = "10"
            });
            role.Table = independent;
        }
        HashSet<string> ordered = [];
        foreach (var order in bindings.InputOrders)
        {
            var table = bindings.Members.SingleOrDefault(b => b.Input == order.Role) is { } member
                ? m.TableList.Single(t => t.Name == member.Dimension) : DomainTable(m, order.Role);
            if (!ordered.Add(order.Role) || !m.AttributeList.Any(a => a.Table == table && a.Name == order.Attribute &&
                    a.IsNullable == "false" && a.DataTypeId is "meta:type:Int32" or "meta:type:Int64"))
                throw new InvalidOperationException($"Expected one non-null integer input order attribute on '{order.Role}'.");
        }
        foreach (var date in bindings.Dates)
            if (bindings.Dates.Count(b => b.Input == date.Input) != 1 ||
                !m.AnalysisInputList.Any(i => i.AnalysisSymbol.Name == date.Input && i.AnalysisType.Name == "Date") ||
                bindings.Properties.Any(p => p.Input == date.Input) || bindings.Facts.Any(f => f.Input == date.Input))
                throw new InvalidOperationException($"Expected a single date input for '{date.Input}'.");
        foreach (var binding in bindings.Properties)
        {
            var input = m.AnalysisInputList.Single(i => i.AnalysisSymbol.Name == binding.Input);
            var table = bindings.Members.SingleOrDefault(b => b.Input == binding.Role) is { } rows
                ? m.TableList.Single(t => t.Name == rows.Dimension) : DomainTable(m, binding.Role);
            var field = m.AttributeList.Single(a => a.Table == table && a.Name == binding.Attribute);
            if (m.AnalysisMeasureList.Any(r => r.AnalysisSymbol == input.AnalysisSymbol) ||
                (input.AnalysisType.Name == "Number" && !ScriptModelBuilder.SupportsAggregate("sum",field)) ||
                (input.AnalysisType.Name == "Date" && field.DataTypeId != "meta:type:Date") ||
                (input.AnalysisType.Name == "Boolean" && field.DataTypeId != "meta:type:Boolean") ||
                (input.AnalysisType.Name == "Text" && field.DataTypeId != "meta:type:String") ||
                !result.TryAdd(binding.Input, field))
                throw new InvalidOperationException($"Incompatible report property '{binding.Input}'.");
        }
        return result;
    }

    // Resolve helper identities only after ScriptModelBuilder publishes the
    // measure dependencies. No generated name is part of the authored script.
    internal sealed record PendingReport(Func<MetaAnalyticsModel, MeasureReport> Build, params string[] Details)
    {
        internal bool MemberRequest { get; init; }
        // A definition can be reused by several reports. Each consumer has
        // to provide the coordinates its expressions read, even inside a record.
        internal MeasureReport Resolve(MetaAnalyticsModel model, ReportBindings? bindings)
        {
            var report = Build(model);
            var axes = report.Axes.Select(a => a.KeyAttributeId).ToHashSet();
            // These axes can supply a reference or a local member, but do not
            // filter observations. A missing path by itself grants no exemption.
            var independent = (bindings?.IndependentRoles ?? [])
                .Select(r => Key(model, DomainTable(model, r.Role)).Id).ToHashSet();
            void Require(string key)
            {
                if (!axes.Contains(key))
                    throw new InvalidOperationException($"Report '{report.Name}' needs the '{model.AttributeList.Single(a => a.Id == key).Table.Name}' axis.");
            }
            void CheckScores(MemberSet rows)
            {
                switch (rows)
                {
                    case TransferredMembers transfer:
                        CheckScores(transfer.Source);
                        return;
                    case DatedMembers timeline:
                        if (timeline.Start != null) Check(timeline.Start);
                        Check(timeline.End);
                        return;
                    case MatchingMembers match:
                        CheckScores(match.Source);
                        var supplied = axes.Add(match.KeyId);
                        Check(match.Predicate);
                        if (supplied) axes.Remove(match.KeyId);
                        return;
                    case MemberCombination pair:
                        CheckScores(pair.Left);
                        CheckScores(pair.Right);
                        return;
                }
                var axis = axes.Add(rows.KeyId);
                foreach (var rank in BoundReadings.Rankings(rows)) Check(rank.Score);
                if (axis) axes.Remove(rows.KeyId);
            }
            static bool RoleKeys(MemberSet set) => set switch
            {
                CurrentMembers or SelectedMembers or AllMembers => true,
                TransferredMembers transfer => RoleKeys(transfer.Source),
                MemberCombination pair => RoleKeys(pair.Left) && RoleKeys(pair.Right),
                _ => false
            };
            void Check(MemberExpression e)
            {
                if (report.Matrix != null && e is not (GroupedRole or RoleFilter or MemberChoice or MemberFunction
                    or LocalValue or LetValue or LetMembers
                    or MemberInteger or MemberDecimal or MemberDate or MemberText or MemberArithmetic or MemberEmpty
                    or MemberRatio or MemberReading { Scope: MemberScope.Current }) &&
                    !(e is SetReading { Operand: null, Operation: SetOperation.One or SetOperation.Count } keys &&
                        RoleKeys(keys.Source)))
                    throw new InvalidOperationException("A matrix calculation needs a value defined at every displayed level.");
                switch (e)
                {
                    case PairCount or PairReading when axes.Count != 0:
                        throw new InvalidOperationException("Pair sets require a summary without member axes.");
                    case MemberReading scalar:
                        var input = model.MeasureList.Single(m => m.Id == scalar.MeasureId);
                        if (model.MeasureConstantList.Any(c => c.Measure == input)) break;
                        foreach (var candidate in axes)
                            if (!independent.Contains(candidate) && model.RelationshipList.Count(r => r.FromTable == input.Table &&
                                r.ToAttribute.Id == candidate && ScriptRelationships.IsDirect(model, r)) != 1)
                                throw new InvalidOperationException($"Reading '{input.Name}' needs a direct path to '{candidate}'.");
                        break;
                    case LetValue v:
                        Check(v.Argument);
                        Check(v.Body);
                        break;
                    case LetMembers v:
                        CheckScores(v.Argument);
                        Check(v.Body);
                        break;
                    case HeldReading held:
                        foreach (var choice in held.Choices) CheckScores(choice.Rows);
                        Check(held.Operand);
                        break;
                    case BoundReading read:
                        var measure = model.MeasureList.Single(m => m.Id == read.MeasureId);
                        foreach (var binding in read.Coordinates)
                        {
                            if (binding is ReferenceKey reference) Require(reference.Source);
                            if (binding is ResetKey reset && MemberRequest) Require(reset.Key);
                            if (binding is ChooseKeys choice) CheckScores(choice.Rows);
                        }
                        foreach (var key in axes)
                            if (!independent.Contains(key) && !BoundReadings.UsesReference(read, key) &&
                                model.RelationshipList.Count(r => r.FromTable == measure.Table &&
                                    r.ToAttribute.Id == key && ScriptRelationships.IsDirect(model, r)) != 1)
                                throw new InvalidOperationException($"'{measure.Name}' cannot read the report coordinate '{key}'.");
                        break;
                    case MemberAttribute a:
                        Require(Key(model, model.AttributeList.Single(x => x.Id == a.AttributeId).Table).Id);
                        break;
                    case MemberInKeys k: Require(k.KeyId); break;
                    case FamilyReading f: Require(f.KeyId); break;
                    case ToDateReading t: Require(t.KeyId); break;
                    case SetReading s:
                        // The iterator supplies its key even on a report with no displayed axes.
                        CheckScores(s.Source);
                        var supplied = axes.Add(s.Source.KeyId);
                        if (s.Operand != null) Check(s.Operand);
                        if (supplied) axes.Remove(s.Source.KeyId);
                        break;
                    case PreviousReading prior: Require(prior.KeyId); Check(prior.Operand); break;
                    case OrderedWindowReading w:
                        if (w.Displayed && (report.Rows?.KeyAttributeId != w.KeyId || axes.Count != 1))
                            throw new InvalidOperationException("A display reading needs its own single row axis.");
                        // Relative offsets and membership need a current member.
                        // An absolute slice binds the member for its own operands.
                        if (w.Relative || w.Reduction == WindowReduction.Member) Require(w.KeyId);
                        if (w.PartitionKeyId != null) Require(w.PartitionKeyId);
                        var suppliedByOrder = axes.Add(w.KeyId);
                        if (axes.Count != (w.PartitionKeyId == null ? 1 : 2))
                            throw new InvalidOperationException("Declare the partition for a two-axis order.");
                        foreach (var sort in w.Sorts) Check(sort.Value);
                        if (w.Operand != null) Check(w.Operand);
                        if (suppliedByOrder) axes.Remove(w.KeyId);
                        break;
                    case MemberFunction f: Check(f.Operand); if (f.Other != null) Check(f.Other); break;
                    case CalendarScalar d: Check(d.Operand); if (d.Other != null) Check(d.Other); break;
                    case MemberChoice c: Check(c.Test); Check(c.Yes); Check(c.No); break;
                    case MemberArithmetic a: Check(a.Left); Check(a.Right); break;
                    case MemberRatio r: Check(r.Numerator); Check(r.Denominator); break;
                    case SampleReading { At: { } at }: Check(at); break;
                    case NormalProbability p: Check(p.Centre); Check(p.Spread); Check(p.Threshold); break;
                    case NormalQuantile q: Check(q.Centre); Check(q.Spread); Check(q.Probability); break;
                }
            }
            // Report axes bind from left to right. Before a role has a member,
            // current(role) is its incoming selection. Parent coordinates stay live.
            MemberSet ForRows(MemberSet set) => BoundReadings.BindSet(set,
                rank => rank with { Score = BoundReadings.Resolve(model, rank.Score) },
                active => axes.Contains(active.KeyId) ? active : new SelectedMembers(active.KeyId),
                (expr, _) => BoundReadings.Resolve(model, expr));
            ReportAxis BindAxis(ReportAxis axis)
            {
                if (axis.Population is { } population)
                {
                    var candidates = ForRows(population);
                    CheckScores(candidates);
                    axis = axis with { Population = candidates };
                }
                axes.Add(axis.KeyAttributeId);
                return axis;
            }
            var displayed = axes;
            axes = [];
            var restriction = report.RestrictRows is { } cut ? ForRows(cut) : null;
            var rowSet = report.RowSet is HierarchyRows { Expanded: { } open } tree
                ? tree with { Expanded = ForRows(open) } : report.RowSet;
            if (report.Rows != null) axes.Add(report.KeyAttributeId);
            List<ReportAxis> nested = [];
            foreach (var row in report.AdditionalRows) nested.Add(BindAxis(row));
            var across = report.Across is { } other ? BindAxis(other) : null;
            axes = displayed;
            report = report with
            {
                RestrictRows = restriction,
                AdditionalRows = nested.ToArray(),
                Across = across,
                RowSet = rowSet,
                Columns = report.Columns.Select(c => c is ExpressionColumn e
                    ? e with { Expression = BoundReadings.Resolve(model, e.Expression) } : c).ToArray()
            };
            if (report.RestrictRows != null) CheckScores(report.RestrictRows);
            if (report.RowSet is HierarchyRows { Expanded: { } branches }) CheckScores(branches);
            if (report.Matrix?.Keep is { } predicate) Check(predicate);
            foreach (var column in report.Columns.OfType<ExpressionColumn>()) Check(column.Expression);
            return report;
        }
    }

    private sealed partial class Projection
    {
        private bool Independent(Table table) => bindings?.IndependentRoles.Any(r => r.Table == table.Name) == true;

        private Attribute InputOrder(string role, Table table, string operation)
        {
            var order = bindings?.InputOrders.SingleOrDefault(b => b.Role == role)
                ?? throw new InvalidOperationException($"{operation} on '{role}' requires a declared input order.");
            return model.AttributeList.Single(a => a.Table == table && a.Name == order.Attribute);
        }

        internal PendingReport Report(Declaration request, Stack<string> pending, HashSet<string> consumed,
            IReadOnlyDictionary<string, Attribute>? properties)
        {
            if (request.Body is not Call { Operation: "show", Arguments: [
                    { Value: Call { Operation: "values" } values }, { Name: "by" } rows, ..] } show)
                throw new InvalidOperationException($"Unsupported axes or clauses in '{request.Name}'.");

            Value? Consume(Symbol symbol)
            {
                var value = Global(symbol.Name, 0);
                if (aliases.Contains(symbol.Name) && consumed.Add(symbol.Name)) pending.Push(symbol.Name);
                return value;
            }

            if (show.Arguments.Skip(2).Any(a => a is not ({ Name: "across", Value: not Call { Operation: "tuple" } } or
                { Name: "drill", Value: Symbol("detail") })))
                return MatrixReport(request.Name, show, rows.Value, values, Consume);

            Value? ConsumeTerm(Term term)
            {
                if (term is Symbol name) return Consume(name);
                var previous = reading;
                reading = new(StringComparer.Ordinal);
                var value = Bind(term, new Frame(), 0);
                foreach (var dependency in reading)
                    if (aliases.Contains(dependency) && consumed.Add(dependency)) pending.Push(dependency);
                reading = previous;
                return value;
            }
            var groups = rows.Value is Call { Operation: "tuple" } tuple ? tuple.Arguments : [rows];
            TreeDisplay? tree = null;
            bool single = groups.Count == 1 && show.Arguments.Count == 2;
            IReadOnlyList<int>? selected = null;
            EntitySet? rowSet = null;
            (string, RolePopulation?) Selection(string role, Term set)
            {
                var bound = ConsumeTerm(set);
                if (RestrictedPopulation(bound,role) is { } population) return (role, population);
                if (single && bound is EntitySet setRows && setRows.Key == Key(model, DomainTable(model, role)))
                {
                    rowSet = setRows;
                    return (role, null);
                }
                if (!single || bound is not KeySet keys || keys.Role != role)
                    throw new InvalidOperationException($"Expected a single row role and compatible selection for '{role}'.");
                selected = keys.Keys;
                return (role, null);
            }
            (string, RolePopulation?) Axis(Term term)
            {
                if (term is Symbol name && IsMemberAxis(name.Name)) return (name.Name, null);
                if (term is Call { Operation: "in", Arguments: [{ Value: Symbol role }, var set] })
                    return Selection(role.Name, set.Value);
                var bound = ConsumeTerm(term);
                // A plain selection already limits the role's candidates. A mixed set
                // has no implicit coordinate, even when both roles share their keys.
                if (PopulationOf(bound) is { } members)
                    return (members.Role, bound is SelectedRole ? null : members);
                if (single && bound is ParentMap or TreeDisplay)
                {
                    tree = bound is ParentMap map ? new TreeDisplay(map, null) : (TreeDisplay)bound;
                    return (tree.Map.Storage.Role, null);
                }
                throw new InvalidOperationException("Expected a role or its member selection. Use 'role in selection' for a mixed set.");
            }
            var (axis, cut) = Axis(groups[0].Value);
            var dimension = DomainTable(model, axis);
            var key = Key(model, dimension);
            var labels = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { axis };
            Dictionary<string, RolePopulation> populations = [];
            ReportAxis NextAxis(Term term)
            {
                var (role, rowsForParent) = Axis(term);
                if (!labels.Add(role) || cut != null)
                    throw new InvalidOperationException("Expected distinct report roles under an unrestricted first role.");
                if (rowsForParent != null) populations.Add(role, rowsForParent);
                return new(role, Key(model, DomainTable(model, role)).Id);
            }
            var nested = groups.Skip(1).Select(group => NextAxis(group.Value)).ToArray();
            var across = show.Arguments.SingleOrDefault(a => a.Name == "across")?.Value is { } second
                ? NextAxis(second) : null;

            string Use(Scalar scalar, params string[] axes)
            {
                foreach (var name in axes)
                {
                    var table = DomainTable(model, name);
                    if (!Independent(table) && model.RelationshipList.Count(r => r.FromTable.Name == scalar.Fact &&
                        r.ToAttribute == Key(model, table) && ScriptRelationships.IsDirect(model, r)) != 1)
                        throw new InvalidOperationException($"Report '{request.Name}' needs one direct path from '{scalar.Fact}' to '{name}'.");
                }
                var operand = Operand(scalar);
                RequireName(operand);
                return operand.Text;
            }

            List<Func<MetaAnalyticsModel, ReportColumn>> fields = [];
            string Id(MetaAnalyticsModel m, string name) => m.MeasureList.Single(v => v.Name == name).Id;

            void Expand(string label, Value? value)
            {
                if (value is Fields record && record.Members.Count > 0)
                {
                    foreach (var f in record.Members) Expand(label + "." + f.Key, f.Value);
                    return;
                }
                if (!labels.Add(label)) throw new InvalidOperationException($"Duplicate report label '{label}'.");
                if (across == null && properties != null && properties.TryGetValue(label, out var property)
                    && property.Table == dimension)
                    fields.Add(_ => new MemberColumn(label, property.Id));
                else if (value is BoundGraph graph && graph.Nodes.Key == key && across == null && nested.Length == 0)
                    fields.Add(_ => new DependencyNames(label, graph.Layout));
                else if (value is AxisCalculation calculation)
                    fields.Add(m => new ExpressionColumn(label, calculation.Resolve(m)));
                else if (value is Scalar { Fact: not null } scalar)
                {
                    var axes = nested.Select(a => a.Name).Prepend(axis);
                    string measure = Use(scalar, (across == null ? axes : axes.Append(across.Name)).ToArray());
                    fields.Add(m => new MeasureColumn(label, Id(m, measure)));
                }
                else if (across == null && value is Routed route && route.Role == axis)
                {
                    var operand = route.ReplaceRow ? Use(route.Amount, axis) : Use(route.Amount);
                    fields.Add(m => new RoutedColumn(label, Id(m, operand), route.TargetKeyId, route.ReplaceRow));
                }
                else if (across != null && value is Conditional condition && condition.Matches(axis, across.Name))
                {
                    var operand = Use(condition.Amount, axis, across.Name);
                    fields.Add(m => new ConditionalColumn(label, Id(m, operand), condition.Test));
                }
                else throw new InvalidOperationException($"Unsupported field '{label}' in '{request.Name}'.");
            }

            foreach (var field in values.Arguments)
            {
                Expand(field.Value is Symbol symbol ? symbol.Name : new PlanWriter().Show(field.Value), ConsumeTerm(field.Value));
            }
            Dictionary<string, Func<MetaAnalyticsModel, ReportDetail>> details = [];
            if (show.Arguments.Any(a => a.Name == "drill"))
            {
                if (cut != null || populations.Count != 0) throw new InvalidOperationException("Detail needs unrestricted role axes.");
                foreach (var field in values.Arguments)
                {
                    if (field.Value is not Symbol { Name: var name }) continue;
                    if (plan.Declarations.SingleOrDefault(d => d.Kind == Kind.Detail && d.Name == name) is { } definition)
                        details.Add(name, Detail(definition, key, nested, across));
                }
                if (details.Count == 0) throw new InvalidOperationException("No displayed measure exposes detail.");
            }
            ReportAxis ResolveAxis(ReportAxis row, MetaAnalyticsModel m) => populations.TryGetValue(row.Name, out var population)
                ? row with { Population = population.Resolve(m) } : row;
            return new(m => new MeasureReport(request.Name, axis, key.Id, fields.Select(field => field(m)).ToArray(),
                cut?.Resolve(m), across == null ? null : ResolveAxis(across, m))
            {
                AdditionalRows = nested.Select(row => ResolveAxis(row, m)).ToArray(),
                SelectedKeys = selected,
                RowSet = tree == null ? rowSet?.Resolve(m) : new HierarchyRows(
                    new(key.Id, tree.Map.Parent.Id, tree.Map.Storage.RootMarker, tree.Map.Storage.MaxDepth),
                    tree.Expanded?.Resolve(m)),
                Details = details.Values.Select(resolve => resolve(m)).ToArray()
            }, details.Keys.ToArray());
        }

        private Func<MetaAnalyticsModel, ReportDetail> Detail(Declaration declaration, Attribute first,
            IReadOnlyList<ReportAxis> nested, ReportAxis? across)
        {
            if (declaration.Body is not Call { Operation: "for", Arguments: [
                    { Value: Symbol variable }, { Value: Symbol input }, { Value: Call { Operation: "record" } fields }] } ||
                globals.GetValueOrDefault(input.Name) is not EntitySet { Fact: { } source } rows ||
                Global(declaration.Name, 0) is not Scalar { Body: Reference reference } amount ||
                source.Name != amount.Fact)
                throw new InvalidOperationException("Detail requires a measured fact with a bound row identity.");
            var axes = nested.Select(a => a.KeyAttributeId).Prepend(first.Id);
            foreach (var id in across == null ? axes : axes.Append(across.KeyAttributeId))
            {
                var axis = model.AttributeList.Single(a => a.Id == id);
                if (axis == rows.Key || axis.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64") ||
                    DirectLink(amount, axis.Table).ToAttribute != axis)
                    throw new InvalidOperationException("Expected a distinct integer coordinate on the detail fact.");
            }
            var count = Occurrences(source);
            List<Func<MetaAnalyticsModel, ReportColumn>> columns = [];
            HashSet<string> labels = new(StringComparer.OrdinalIgnoreCase) { input.Name };
            foreach (var field in fields.Arguments)
            {
                var name = field.Value switch
                {
                    Property { Subject: Symbol owner } member when owner.Name == variable.Name => member.Name,
                    // Legacy detail records used bare names for the row's bound properties and roles.
                    Symbol s when s.Name != variable.Name => s.Name,
                    _ => throw new InvalidOperationException($"Expected a field of '{variable.Name}' in detail.")
                };
                var label = field.Name ?? name;
                if (!labels.Add(label))
                    throw new InvalidOperationException("Expected distinct named detail fields.");
                if (globals.GetValueOrDefault(name) is MemberField property && property.Attribute.Table == rows.Key.Table)
                    columns.Add(_ => new MemberColumn(label, property.Attribute.Id));
                else if (declarations.GetValueOrDefault(name)?.Kind == Kind.Role)
                {
                    var link = DirectLink(amount, DomainTable(model, name));
                    columns.Add(m => new RelatedKeyColumn(label, link.ToAttribute.Id, MeasureId(m, count)));
                }
                else throw new InvalidOperationException($"'{label}' must be an attribute or a related role of the detail row.");
            }
            return m =>
            {
                var measure = m.MeasureList.Single(v => v.Name == reference.Name.Text);
                if (measure.SourceAttribute?.Table != source)
                    throw new InvalidOperationException("Expected a direct base measure for fact detail.");
                return new(declaration.Name, new(input.Name, rows.Key.Id), MeasureId(m, count), columns.Select(c => c(m)).ToArray());
            };
        }
    }
}
