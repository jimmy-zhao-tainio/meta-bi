namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed partial class Projection
    {
        private readonly Dictionary<string, string> orderTables = model.PopulationOrderList
            .ToDictionary(o => o.Name, o => o.Population.Occurrences.Table.Name, StringComparer.Ordinal);
        private readonly Dictionary<string, Population> populations = model.PopulationList
            .ToDictionary(p => p.Name, StringComparer.Ordinal);

        private Scalar? AggregateColumn(Call call, Frame frame)
        {
            if (call.Operation is not ("sum" or "count" or "mean" or "min" or "max") ||
                call.Arguments is not [var subject]) return null;

            string op = call.Operation;
            Term operand = subject.Value;
            bool known = false;
            if (operand is Call { Arguments: [{ Name: null } wrapped] } unary)
            {
                if (op == "count" && unary.Operation == "distinct") op = "distinct";
                else if (unary.Operation == "known") known = true;
                else return null;
                operand = wrapped.Value;
            }
            if (operand is not Property { Subject: Symbol table } column || frame.ContainsKey(table.Name)) return null;
            var bound = bindings?.Facts.SingleOrDefault(f => f.Input == table.Name);
            if (bound != null) table = new Symbol(bound.Table);
            else if (declarations.ContainsKey(table.Name)) return null;

            // Match the module shorthand only before the workspace has a schema.
            // Unknown fields on an existing source must never create new inputs.
            if (model.TableList.Count != 0)
            {
                if (!facts.TryGetValue(table.Name, out var fact)) return null;
                var field = model.AttributeList.SingleOrDefault(a => a.Table == fact && a.Name == column.Name);
                if (field != null && op != "distinct" && frame.Present.Contains(field)) known = true;
                if (field == null || !ScriptModelBuilder.SupportsAggregate(op, field) ||
                    (!known && string.Equals(field.IsNullable, "true", StringComparison.OrdinalIgnoreCase)))
                    return null;
            }
            return new Scalar(new Aggregate(Name(op), Name(table.Name), Name(column.Name), known), table.Name);
        }

        private string? PopulationTable(Term term, Frame frame, out bool selected)
        {
            selected = false;
            if (term is Call { Operation: "selected", Arguments: [{ Name: null } a] })
            {
                selected = true;
                term = a.Value;
            }
            return term is Symbol p && !frame.ContainsKey(p.Name) && !declarations.ContainsKey(p.Name) &&
                populations.TryGetValue(p.Name, out var population) ? population.Name : null;
        }

        private string? Order(string name, int depth)
        {
            if (orderTables.TryGetValue(name, out var existing))
                return !declarations.ContainsKey(name) || names.Contains(name) ? existing : null;
            if (!declarations.TryGetValue(name, out var d) || d.Kind != Kind.Ordering ||
                d.Body is not Call { Operation: "ordered", Arguments: [
                    { Name: null } group, { Name: null, Value: Call { Operation: "asc" or "desc",
                        Arguments: [{ Name: null } key] } direction }] } ||
                PopulationTable(group.Value, new Frame(), out var selected) is not { } population ||
                !active.Add(name)) return null;
            var score = BindGlobal(name, key.Value, depth + 1) as Scalar;
            active.Remove(name);
            if (score?.Fact == null || score.Fact != populations[population].Occurrences.Table.Name) return null;
            var sort = Operand(score);
            RequireName(sort);
            result.Orders.Add(new OrderDeclaration(Name(name), Name(population), sort, selected, direction.Operation == "desc"));
            names.Add(name);
            return orderTables[name] = score.Fact;
        }

        private Token Operand(Scalar scalar) => ((Reference)Named(scalar).Body).Name;

        private Scalar? Reading(Call call, Frame frame, int depth)
        {
            if (call is { Operation: "place" or "position", Arguments: [{ Value: Symbol key }] } &&
                !frame.ContainsKey(key.Name) && Order(key.Name, depth) is { } fact)
                return new Scalar(new OrderLocation(Name(key.Name), call.Operation == "place"), fact);

            var observation = Observation.Total;
            if (call is { Operation: "first" or "last" or "sum", Arguments: [var a] })
            {
                var known = a.Value is Call { Operation: "known", Arguments: [{ Name: null }] };
                var subject = known ? ((Call)a.Value).Arguments[0].Value : a.Value;
                if (call.Operation == "sum")
                {
                    if (known && subject is Call { Operation: "by",
                        Arguments: [{ Name: null } m, { Name: null } population] })
                        return PopulationValue(m.Value, population.Value, frame, depth, perOccurrence: true);
                    return null;
                }
                if (subject is not Call nested) return null;
                observation = call.Operation == "first"
                    ? known ? Observation.FirstPresent : Observation.FirstDay
                    : known ? Observation.LastPresent : Observation.LastDay;
                call = nested;
            }
            if (call is not { Operation: "scope", Arguments: [{ Name: null } source, { Name: null } at] })
                return null;
            if (observation == Observation.Total && PopulationTable(at.Value, frame, out _) != null)
                return PopulationValue(source.Value, at.Value, frame, depth, perOccurrence: false);

            if (Bind(source.Value, frame, depth + 1) is not Scalar { Fact: not null } measure)
                return null;

            if (observation == Observation.Total && at.Value is Call { Operation: "at" or "+" or "-",
                Arguments: [{ Name: null, Value: Symbol order }, { Name: null } amount] } context &&
                !frame.ContainsKey(order.Name) && Order(order.Name, depth) == measure.Fact)
            {
                if (context.Operation == "-" && amount.Value is Number n)
                {
                    if (!TryInteger(new Call("-", [new Argument(n)]), out var delta)) return null;
                    return new Scalar(new OrderValue(Operand(measure), Name(order.Name), delta, false), measure.Fact);
                }
                if (context.Operation == "-" || !TryInteger(amount.Value, out int index) ||
                    context.Operation == "at" && index < 1) return null;
                return new Scalar(new OrderValue(Operand(measure), Name(order.Name), index,
                    context.Operation == "at"), measure.Fact);
            }
            return Bind(at.Value, frame, depth + 1) is Window window
                ? Calendar(measure, window, observation) : null;
        }

        private Scalar? PopulationValue(Term source, Term context, Frame frame, int depth, bool perOccurrence)
        {
            if (PopulationTable(context, frame, out var selected) is not { } name ||
                Bind(source, frame, depth + 1) is not Scalar measure ||
                measure.Fact != populations[name].Occurrences.Table.Name) return null;
            return new Scalar(new PopulationReading(Operand(measure), Name(name), perOccurrence, selected), measure.Fact);
        }

        private Window? CalendarWindow(Call window, Frame frame)
        {
            // A member reference such as previous(year) cannot determine whether
            // the caller wants a whole period or a corresponding day.
            if (window.Operation is not ("toDate" or "trailing" or "period" or "corresponding") ||
                window.Arguments.Count != (window.Operation == "toDate" ? 1 : 2) ||
                window.Arguments[0].Value is not Property { Subject: Symbol calendar } cursor ||
                frame.ContainsKey(calendar.Name) || declarations.ContainsKey(calendar.Name)) return null;
            int argument = 0;
            if (window.Arguments.Count == 2 && (!TryInteger(window.Arguments[1].Value, out argument) ||
                argument == int.MinValue)) return null;
            var hierarchy = model.HierarchyList.SingleOrDefault(h => h.Name == calendar.Name);
            if (hierarchy == null) return null;
            var levels = ScriptCalendar.Levels(model, hierarchy);
            var level = levels.SingleOrDefault(l => l.Name == cursor.Name);
            var day = levels[^1];
            if (level == null || (window.Operation == "trailing" ? level != day || argument <= 0 : level == day))
                return null;
            return new Window(hierarchy, level.Name, window.Operation, argument);
        }

        private Scalar? Calendar(Scalar source, Window window, Observation observation)
        {
            if (!facts.TryGetValue(source.Fact!, out var fact)) return null;
            var hierarchy = window.Hierarchy;
            var day = ScriptCalendar.Levels(model, hierarchy)[^1];
            var links = model.RelationshipList.Where(r => r.FromTable == fact && r.ToTable == hierarchy.Table &&
                r.ExplicitFilterPath == null).ToArray();
            if (links.Length != 1 || links[0].ToAttribute != day.Attribute || !ScriptRelationships.IsDirect(model, links[0]))
                return null;
            return new Scalar(new CalendarReading(Operand(source), Name(hierarchy.Name), Name(window.Level),
                window.Operation, window.Argument, observation), source.Fact);
        }
    }
}
