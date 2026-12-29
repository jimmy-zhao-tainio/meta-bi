using System.Globalization;

namespace MetaAnalytics.Script;

internal sealed partial class ScriptEmitter
{
    private void DefineOrders(HashSet<Measure> countOperands)
    {
        var orders = model.PopulationOrderList.ToHashSet();
        var descending = Markers(model.DescendingPopulationOrderList.Select(d => d.PopulationOrder));
        var selected = Markers(model.SelectedPopulationOrderList.Select(s => s.PopulationOrder));
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var order in model.PopulationOrderList.OrderBy(o => o.Name, StringComparer.Ordinal))
        {
            var sort = order.SortMeasure;
            if (!names.Add(order.Name) || !model.PopulationList.Contains(order.Population) ||
                !model.MeasureList.Contains(sort) || countOperands.Contains(sort) || sort.Table != order.Population.Occurrences.Table)
                throw Unsupported(sort, $"expected a unique order '{order.Name}' over a population on the same fact table");
            var population = Name(order.Population.Name);
            if (selected.Contains(order)) population = $"selected({population})";
            text.Append("order ").Append(Name(order.Name)).Append(" = ").Append(population)
                .Append(" by ").Append(Name(sort.Name)).AppendLine(descending.Contains(order) ? " desc" : " asc");
        }
        if (names.Count != 0) text.AppendLine();

        foreach (var p in model.PopulationPositionList)
            Reading(p.Measure, p.PopulationOrder, $"position({Name(p.PopulationOrder.Name)})");
        foreach (var r in model.PopulationRankList)
            Reading(r.Measure, r.PopulationOrder, $"place({Name(r.PopulationOrder.Name)})");
        foreach (var i in model.PopulationItemList)
        {
            if (!int.TryParse(i.Position, NumberStyles.None, CultureInfo.InvariantCulture, out var n) ||
                n < 1 || i.Position != n.ToString(CultureInfo.InvariantCulture))
                throw Unsupported(i.Measure, "expected a positive 32-bit position");
            Reading(i.Measure, i.PopulationOrder, $"{Name(i.SourceMeasure.Name)}[at({Name(i.PopulationOrder.Name)}, {i.Position})]", i.SourceMeasure);
        }
        foreach (var o in model.PopulationOffsetList)
        {
            if (!int.TryParse(o.Offset, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var n) ||
                o.Offset != n.ToString(CultureInfo.InvariantCulture))
                throw Unsupported(o.Measure, "expected a signed 32-bit offset");
            var delta = n < 0 ? "- " + o.Offset[1..] : "+ " + o.Offset;
            Reading(o.Measure, o.PopulationOrder, $"{Name(o.SourceMeasure.Name)}[{Name(o.PopulationOrder.Name)} {delta}]", o.SourceMeasure);
        }

        HashSet<PopulationOrder> Markers(IEnumerable<PopulationOrder> marked)
        {
            var seen = new HashSet<PopulationOrder>();
            foreach (var order in marked)
                if (!orders.Contains(order) || !seen.Add(order))
                    throw new InvalidOperationException($"Unknown or duplicate order option for '{order.Name}'.");
            return seen;
        }

        void Reading(Measure result, PopulationOrder order, string body, Measure? source = null)
        {
            if (!orders.Contains(order) || result.Table != order.SortMeasure.Table ||
                source != null && source.Table != result.Table)
                throw Unsupported(result, "expected an order and measures on the same fact table");
            Define(result, body, order.SortMeasure, order.Population.Occurrences, source);
        }
    }
}
