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
        // A definition can be reused by several reports. Each consumer has
        // to provide the coordinates its expressions read, even inside a record.
        internal MeasureReport Resolve(MetaAnalyticsModel model)
        {
            var report = Build(model);
            var axes = report.Axes.Select(a => a.KeyAttributeId).ToHashSet();
            void Require(string key)
            {
                if (!axes.Contains(key))
                    throw new InvalidOperationException($"Report '{report.Name}' needs the '{model.AttributeList.Single(a => a.Id == key).Table.Name}' axis.");
            }
            void Check(MemberExpression e)
            {
                switch (e)
                {
                    case MemberAttribute a:
                        Require(Key(model, model.AttributeList.Single(x => x.Id == a.AttributeId).Table).Id);
                        break;
                    case MemberInKeys k: Require(k.KeyId); break;
                    case FamilyReading f: Require(f.KeyId); break;
                    case ToDateReading t: Require(t.KeyId); break;
                    case SetReading { Operand: { } inner } s:
                        // The iterator supplies its key even on a report with no displayed axes.
                        var supplied = axes.Add(s.Source.KeyId);
                        Check(inner);
                        if (supplied) axes.Remove(s.Source.KeyId);
                        break;
                    case OrderedWindowReading w:
                        Require(w.KeyId);
                        if (w.PartitionKeyId != null) Require(w.PartitionKeyId);
                        if (axes.Count != (w.PartitionKeyId == null ? 1 : 2))
                            throw new InvalidOperationException("Declare the partition for a two-axis order.");
                        if (w.Operand != null) Check(w.Operand);
                        break;
                    case MemberFunction f: Check(f.Operand); if (f.Other != null) Check(f.Other); break;
                    case MemberArithmetic a: Check(a.Left); Check(a.Right); break;
                    case MemberRatio r: Check(r.Numerator); Check(r.Denominator); break;
                    case SampleReading { At: { } at }: Check(at); break;
                    case NormalProbability p: Check(p.Centre); Check(p.Spread); Check(p.Threshold); break;
                }
            }
            foreach (var column in report.Columns.OfType<ExpressionColumn>()) Check(column.Expression);
            return report;
        }
    }

    private sealed partial class Projection
    {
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

            if (show.Arguments.Skip(2).Any(a => a is not ({ Name: "across", Value: Symbol } or
                { Name: "drill", Value: Symbol("detail") })))
                return MatrixReport(request.Name, show, rows.Value, values, Consume);

            var groups = rows.Value is Call { Operation: "tuple" } tuple ? tuple.Arguments : [rows];
            IReadOnlyList<int>? selected = null;
            EntitySet? rowSet = null;
            (string, RankedDomain?) Selection(string role, Term set)
            {
                var bound = set is Symbol symbol ? Consume(symbol) : Bind(set, new Frame(), 0);
                if (bound is RankedDomain rank && rank.Role == role) return (role, rank);
                if (bound is EntitySet setRows && setRows.Key == Key(model, DomainTable(model, role)) &&
                    groups.Count == 1 && show.Arguments.Count == 2)
                {
                    rowSet = setRows;
                    return (role, null);
                }
                if (bound is not KeySet keys || keys.Role != role || groups.Count != 1 || show.Arguments.Count != 2)
                    throw new InvalidOperationException($"Expected a single row role and compatible selection for '{role}'.");
                selected = keys.Keys;
                return (role, null);
            }
            var (axis, cut) = groups[0].Value switch
            {
                Symbol s => (s.Name, (RankedDomain?)null),
                Call {Operation: "in", Arguments: [{Value: Symbol s}, var set]} => Selection(s.Name, set.Value),
                _ => throw new InvalidOperationException("Expected a role or a ranked subset of that role.")
            };
            var dimension = DomainTable(model, axis);
            var key = Key(model, dimension);
            var labels = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { axis };
            List<ReportAxis> nested = [];
            foreach (var group in groups.Skip(1))
            {
                if (group.Value is not Symbol inner || !labels.Add(inner.Name) || cut != null)
                    throw new InvalidOperationException("Expected distinct unranked row roles.");
                nested.Add(new(inner.Name, Key(model, DomainTable(model, inner.Name)).Id));
            }
            ReportAxis? across = null;
            if (show.Arguments.SingleOrDefault(a => a.Name == "across")?.Value is Symbol second)
            {
                var target = DomainTable(model, second.Name);
                if (!labels.Add(second.Name) || cut != null)
                    throw new InvalidOperationException("Expected two distinct, unrestricted report roles.");
                across = new(second.Name, Key(model, target).Id);
            }

            string Use(Scalar scalar, params string[] axes)
            {
                foreach (var name in axes)
                {
                    var table = DomainTable(model, name);
                    if (model.RelationshipList.Count(r => r.FromTable.Name == scalar.Fact &&
                        r.ToAttribute == Key(model, table) && ScriptRelationships.IsDirect(model, r)) != 1)
                        throw new InvalidOperationException($"Report '{request.Name}' needs one direct path from '{scalar.Fact}' to '{name}'.");
                }
                var operand = Operand(scalar);
                RequireName(operand);
                return operand.Text;
            }

            List<Func<MetaAnalyticsModel, ReportColumn>> fields = [];
            string Id(MetaAnalyticsModel m, string name) => m.MeasureList.Single(v => v.Name == name).Id;
            ReportRanking Ranking(RankedDomain rank, string scoreId)
            {
                var table = DomainTable(model, rank.Role);
                var keyId = Key(model, table).Id;
                if (rank.WithTies) return new(keyId, scoreId, rank.Count);
                var position = InputOrder(rank.Role, table, "Exact top");
                return new(keyId, scoreId, rank.Count, position.Id);
            }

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
                else if (value is BoundGraph graph && graph.Nodes.Key == key && across == null && nested.Count == 0)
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
                else if (across != null && value is ReadingAt reading &&
                    reading.Selection.At == axis && reading.Selection.Role == across.Name)
                {
                    var roles = model.AnalysisRoleDomainList.ToDictionary(r => r.AnalysisRole.AnalysisSymbol.Name, r => r.AnalysisRole.Domain);
                    if (roles[axis] != roles[across.Name] || model.RelationshipList.Any(r => r.ToTable == dimension))
                        throw new InvalidOperationException("An independent coordinate is required for the captured selection.");
                    var population = reading.Selection.Population;
                    var score = Use(population.Score, population.Role, across.Name);
                    var measure = Use(reading.ValueAtMember, population.Role, across.Name);
                    fields.Add(m => new MeasureColumn(label, Id(m, measure), Ranking(population, Id(m, score))));
                }
                else throw new InvalidOperationException($"Unsupported field '{label}' in '{request.Name}'.");
            }

            foreach (var field in values.Arguments)
            {
                if (field.Value is Symbol symbol) Expand(symbol.Name, Consume(symbol));
                else
                {
                    var previous = reading;
                    reading = new(StringComparer.Ordinal);
                    var value = Bind(field.Value, new Frame(), 0);
                    foreach (var dependency in reading)
                        if (aliases.Contains(dependency) && consumed.Add(dependency)) pending.Push(dependency);
                    reading = previous;
                    Expand(PlanWriter.Show(field.Value), value);
                }
            }
            Dictionary<string, Func<MetaAnalyticsModel, ReportDetail>> details = [];
            if (show.Arguments.Any(a => a.Name == "drill"))
            {
                if (cut != null) throw new InvalidOperationException("Detail needs unrestricted role axes.");
                foreach (var field in values.Arguments)
                {
                    if (field.Value is not Symbol { Name: var name }) continue;
                    if (plan.Declarations.SingleOrDefault(d => d.Kind == Kind.Detail && d.Name == name) is { } definition)
                        details.Add(name, Detail(definition, key, nested, across));
                }
                if (details.Count == 0) throw new InvalidOperationException("No displayed measure exposes detail.");
            }
            var sort = cut == null ? null : Use(cut.Score, axis);
            return new(m => new MeasureReport(request.Name, axis, key.Id, fields.Select(field => field(m)).ToArray(),
                cut == null ? null : Ranking(cut, Id(m, sort!)), across)
            {
                AdditionalRows = nested.ToArray(),
                SelectedKeys = selected,
                RowSet = rowSet?.Resolve(m),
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
                if (field.Value is not Symbol name || name.Name == variable.Name || !labels.Add(field.Name ?? name.Name))
                    throw new InvalidOperationException("Expected distinct named detail fields.");
                var label = field.Name ?? name.Name;
                if (globals.GetValueOrDefault(name.Name) is MemberField property && property.Attribute.Table == rows.Key.Table)
                    columns.Add(_ => new MemberColumn(label, property.Attribute.Id));
                else if (declarations.GetValueOrDefault(name.Name)?.Kind == Kind.Role)
                {
                    var link = DirectLink(amount, DomainTable(model, name.Name));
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
