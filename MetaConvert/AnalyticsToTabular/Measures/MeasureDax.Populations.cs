using MetaAnalytics;

namespace MetaConvert.AnalyticsToTabular;

public sealed partial class MeasureDax
{
    private enum Navigation { Rank, Position, Offset, Item }

    private Term[] Keys(Population population)
    {
        var keys = source.PopulationRoleList.Where(x => x.Population.Id == population.Id)
            .OrderBy(x => x.Relationship.ToTable.Id, StringComparer.OrdinalIgnoreCase)
            .Select(x => Key(x.Relationship)).ToArray();
        return keys.Length > 0 ? keys : throw new InvalidOperationException($"Population '{population.Id}' has no roles.");
    }

    private static Term Tuples(Term[] keys) => keys.Length == 1
        ? Call("VALUES", keys[0])
        : Call("CROSSJOIN", keys.Select(key => Call("VALUES", key)).ToArray());

    private static Term Restore(string function, Term value, Term[] keys) =>
        Call(function, [value, .. keys.Select(key => Call("ALLSELECTED", key))]);

    private static Term Admitted(Term tuples, Term occurrences) =>
        Call("KEEPFILTERS", Call("FILTER", tuples, Greater(occurrences, Number(0))));

    private Term PopulationValue(Measure result, Population population, Measure operand, bool weighted)
    {
        var keys = Keys(population);
        var occurrences = Read(population.Occurrences);
        var admitted = Admitted(Tuples(keys), occurrences);
        var visit = Name("__VisitValue");
        var value = weighted
            ? Call("SUMX", admitted, Let([("__VisitValue", Read(operand))],
                Call("IF", Blank(visit), Call("BLANK"), Times(occurrences, visit))))
            : Call("CALCULATE", Read(operand), admitted);
        // Restore the selection around both admission and evaluation.
        return source.SelectedPopulationReadingList.Any(x => x.Measure.Id == result.Id)
            ? Restore("CALCULATE", value, keys)
            : value;
    }

    private Term Ordered(PopulationOrder order, Navigation operation, Measure? operand = null, int argument = 0)
    {
        var keys = Keys(order.Population);
        var tuples = Tuples(keys);
        var descending = source.DescendingPopulationOrderList.Any(x => x.PopulationOrder.Id == order.Id);
        var admitted = Admitted(tuples, Read(order.Population.Occurrences));
        var score = Field("@MetaScore");
        var scored = operand == null
            ? Call("ADDCOLUMNS", admitted, Text("@MetaScore"), Read(order.SortMeasure))
            : Call("ADDCOLUMNS", admitted, Text("@MetaScore"), Read(order.SortMeasure), Text("@MetaValue"), Read(operand));
        var present = Call("FILTER", scored, Present(score));
        if (source.SelectedPopulationOrderList.Any(x => x.PopulationOrder.Id == order.Id))
            present = Restore("CALCULATETABLE", present, keys);

        var bindings = new List<(string, Term)>();
        if (operation != Navigation.Item) bindings.Add(("__Subject", tuples));
        bindings.Add(("__Rows", present));
        var rows = Name("__Rows");
        var place = Name("__Place");
        if (operation != Navigation.Item)
        {
            var subject = Name("__Subject");
            var member = Name("__Member");
            var mark = Name("__Mark");
            bindings.Add(("__Member", Call("FILTER", rows, In(Tuple(keys), subject))));
            bindings.Add(("__Mark", Call("MAXX", member, score)));
            var unique = And(SingleRow(subject), SingleRow(member));
            if (operation != Navigation.Rank)
                unique = And(unique, SingleRow(Call("FILTER", rows, StrictEqual(score, mark))));
            var better = descending ? Greater(score, mark) : Less(score, mark);
            bindings.Add(("__Place", Call("IF", unique,
                Plus(Number(1), Call("COUNTROWS", Call("FILTER", rows, better))))));
        }

        var result = place;
        if (operation is Navigation.Item or Navigation.Offset)
        {
            bindings.Add(("__Target", operation == Navigation.Item
                ? Number(argument)
                : Call("IF", Present(place), Plus(place, Group(Number(argument))))));
            result = ItemAt(rows, score, Name("__Target"), descending);
        }
        var value = Let(bindings, result);
        if (operation == Navigation.Item) return value;
        var inScope = keys.Select(key => Call("ISINSCOPE", key)).Aggregate(And);
        return Call("IF", inScope, value);
    }

    private static Term SingleRow(Term table) => StrictEqual(Call("COUNTROWS", table), Number(1));

    private static Term ItemAt(Term rows, Term score, Term target, bool descending)
    {
        // TOPN includes ties. Looking backwards isolates the entire boundary
        // group, so an ambiguous ordinal never picks an arbitrary member.
        var inBounds = And(AtLeast(target, Number(1)), AtMost(target, Call("COUNTROWS", rows)));
        var last = Name("__Last");
        return Call("IF", inBounds, Let([
            ("__Prefix", Call("TOPN", target, rows, score, Direction(descending))),
            ("__Last", Call("TOPN", Number(1), Name("__Prefix"), score, Direction(!descending)))
        ], Call("IF", SingleRow(last), Call("MAXX", last, Field("@MetaValue")))));
    }
}
