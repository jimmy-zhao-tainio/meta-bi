using A = MetaAnalytics;

namespace MetaConvert.AnalyticsToMultiDimensional;

public sealed partial class MeasureMdx
{
    private void DefineKeyedMeasures()
    {
        foreach (var keyed in source.KeyedMeasureList)
        {
            var key = keyed.Relationship;
            var current = Current(key);
            var level = KeyLevel(key);
            sets.Add(keyed.Id + ":peers", new("__MetaKeyedPeers_" + keyed.Id, Existing(Property(level, "MEMBERS"))));

            // A real key with no matching facts scores zero. A missing measure
            // on matching facts remains empty, as does a non-key coordinate.
            var matching = Call("Exists", Set(current), null, Text(key.FromTable.Name));
            var score = If(Equal(Count(matching), Number(0)), Number(0), Read(keyed.SourceMeasure));
            Publish(keyed.Measure, If(Is(Property(current, "Level"), level), score, Empty));
        }
        foreach (var row in source.KeyedMeasureAverageList)
            Publish(row.Measure, Call("Avg", Peers(row.KeyedMeasure), Read(row.KeyedMeasure.Measure)));
        foreach (var row in source.KeyedMeasureSumList)
            Publish(row.Measure, Call("Sum", Peers(row.KeyedMeasure), Read(row.KeyedMeasure.Measure)));
        foreach (var row in source.KeyedMeasureRankList)
        {
            var score = Read(row.KeyedMeasure.Measure);
            var peers = Peers(row.KeyedMeasure);
            var current = Current(row.KeyedMeasure.Relationship);
            var outside = Equal(Count(Call("Intersect", Set(current), peers)), Number(0));
            Publish(row.Measure, If(Or(IsEmpty(score), outside), Empty,
                Call("Rank", current, NonEmpty(peers, score), score)));
        }

        Expr Peers(A.KeyedMeasure keyed) => Identifier(sets[keyed.Id + ":peers"].Name);
    }

    private void DefineRoles()
    {
        foreach (var reading in source.RoleReadingList)
        {
            var current = Current(reading.Relationship);
            var members = Property(KeyLevel(reading.Relationship), "Members");
            var operand = Read(reading.SourceMeasure);
            if (source.PreviousRoleMeasureList.Any(p => p.RoleReading == reading))
            {
                var hasPrior = Greater(Call("Rank", current, members), Number(1));
                Publish(reading.Measure, If(hasPrior, Tuple(operand, Property(current, "PrevMember")), Empty));
                continue;
            }

            var selection = new SetDefinition("__MetaRole_" + reading.Id, Existing(members));
            sets.Add(reading.Measure.Id + ":selection", selection);
            var scope = Identifier(selection.Name);
            var reduction = source.RoleReductionList.SingleOrDefault(r => r.RoleReading == reading);
            bool average = reduction != null &&
                source.AverageAggregateFunctionList.Any(a => a.AggregateFunction == reduction.AggregateFunction);
            var top = reduction == null ? null : source.TopRoleMembersList.SingleOrDefault(t => t.RoleReduction == reduction);
            if (top != null)
            {
                var score = Read(top.SortMeasure);
                var scored = NonEmpty(scope, score);
                var limit = Integer(top.MemberCount);
                var admitted = If(IsEmpty(score), Less(Count(scored), limit),
                    AtMost(Call("Rank", current, scored, score), limit));
                scope = Call("Filter", scope, admitted);
            }
            Publish(reading.Measure, Call(average ? "Avg" : "Sum", scope, operand));
        }
    }
}
