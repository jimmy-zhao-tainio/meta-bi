using A = MetaAnalytics;

namespace MetaConvert.AnalyticsToMultiDimensional;

public sealed partial class MeasureMdx
{
    private sealed record Population(Expr Keys, Expr Subject, Expr Occurrences);
    private sealed record Ordering(Expr Subject, Expr Candidates, Expr Sorted, Expr Forward, Expr Reverse)
    {
        private Expr Rank(Expr tuple) => Call("Rank", tuple, Candidates, Forward);
        private Expr Size => Count(Candidates);
        private Expr Included => Greater(Count(Call("Intersect", Set(Subject), Candidates)), Number(0));

        // The two numeric ranks sum to N + 1 exactly when the score is unique.
        // Ties at the destination are independent of ties at the current cell.
        private Expr Unique(Expr tuple) =>
            Equal(Plus(Rank(tuple), Call("Rank", tuple, Candidates, Reverse)), Plus(Size, Number(1)));

        public Expr Place(bool requireUnique) =>
            If(requireUnique ? And(Included, Unique(Subject)) : Included, Rank(Subject), Empty);

        public Expr Item(A.Measure value, Expr argument, bool relative)
        {
            var index = Group(relative ? Plus(Minus(Rank(Subject), Number(1)), Group(argument))
                : Minus(argument, Number(1)));
            var valid = AtLeast(index, Number(0));
            if (relative) valid = And(And(Included, Unique(Subject)), valid);
            valid = And(valid, Less(index, Size));
            var destination = Method(Sorted, "Item", index);
            var result = Call("Sum", Call("Subset", Sorted, index, Number(1)), Read(value));
            return If(valid, Strict(If(Unique(destination), result, Empty)), Empty);
        }
    }

    private void DefinePopulations()
    {
        var populations = new Dictionary<A.Population, Population>();
        var selections = new HashSet<A.Population>();
        var roles = source.PopulationRoleList.ToLookup(x => x.Population, x => x.Relationship);
        foreach (var population in source.PopulationList)
        {
            // Match the correspondence's STRING_AGG ordering on relationship identity.
            var axes = roles[population].OrderBy(x => x.Id, StringComparer.OrdinalIgnoreCase).ToArray();
            var product = axes.Select(x => Property(KeyLevel(x), "Members")).Aggregate(Times);
            var keys = Existing(Group(product), titleCase: true);
            var subject = Tuple(axes.Select(Current).ToArray());
            populations.Add(population, new(keys, subject, Read(population.Occurrences)));
        }

        Expr Candidates(A.Population population, bool selected)
        {
            if (!selected) return populations[population].Keys;
            var id = population.Id + ":selection";
            if (selections.Add(population))
                sets.Add(id, new("__MetaPopulation_" + population.Id, populations[population].Keys));
            return Identifier(sets[id].Name);
        }

        Expr Admitted(A.Population population, A.Measure output)
        {
            bool selected = source.SelectedPopulationReadingList.Any(r => r.Measure == output);
            return Call("Filter", Candidates(population, selected), Greater(populations[population].Occurrences, Number(0)));
        }

        foreach (var sum in source.PopulationSumList)
            Publish(sum.Measure, Call("Sum", Admitted(sum.Population, sum.Measure),
                Times(populations[sum.Population].Occurrences, Read(sum.SourceMeasure))));
        foreach (var total in source.PopulationTotalList)
            Total(total.Measure, total.SourceMeasure, Admitted(total.Population, total.Measure), guardEmpty: false);

        var orderings = new Dictionary<A.PopulationOrder, Ordering>();
        foreach (var order in source.PopulationOrderList)
        {
            var population = populations[order.Population];
            var score = Read(order.SortMeasure);
            bool selected = source.SelectedPopulationOrderList.Any(r => r.PopulationOrder == order);
            bool descending = source.DescendingPopulationOrderList.Any(d => d.PopulationOrder == order);
            var candidates = Call("Filter", Candidates(order.Population, selected),
                And(Greater(population.Occurrences, Number(0)), Not(IsEmpty(score))));
            var sorted = Call("Order", candidates, score, Word(descending ? "BDESC" : "BASC"));
            orderings.Add(order, new(population.Subject, candidates, sorted,
                descending ? score : Negate(score), descending ? Negate(score) : score));
        }
        foreach (var rank in source.PopulationRankList)
            Publish(rank.Measure, orderings[rank.PopulationOrder].Place(requireUnique: false));
        foreach (var position in source.PopulationPositionList)
            Publish(position.Measure, orderings[position.PopulationOrder].Place(requireUnique: true));
        foreach (var item in source.PopulationItemList)
            Publish(item.Measure, orderings[item.PopulationOrder].Item(item.SourceMeasure, Integer(item.Position), relative: false));
        foreach (var offset in source.PopulationOffsetList)
            Publish(offset.Measure, orderings[offset.PopulationOrder].Item(offset.SourceMeasure, Integer(offset.Offset), relative: true));
    }
}
