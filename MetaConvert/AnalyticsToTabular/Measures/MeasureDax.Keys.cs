using MetaAnalytics;

namespace MetaConvert.AnalyticsToTabular;

public sealed partial class MeasureDax
{
    private static Term KeyScore(KeyedMeasure score)
    {
        var key = Key(score.Relationship);
        var fact = Name(score.Relationship.FromTable.Name, quoted: true);
        var scoped = And(Call("ISINSCOPE", key), Call("HASONEVALUE", key));
        return Call("IF", And(scoped, Present(Call("SELECTEDVALUE", key))),
            Call("IF", Call("ISEMPTY", fact), Number(0), Read(score.SourceMeasure)));
    }

    private static Term KeyScores(KeyedMeasure score) =>
        Call("ADDCOLUMNS", Call("ALLSELECTED", Key(score.Relationship)), Text("@MetaScore"),
            Call("CALCULATE", Read(score.Measure)));

    private static Term KeyReduction(KeyedMeasure score, string reduce)
    {
        var rowScore = Field("@MetaScore");
        var rows = Name("__Present");
        return Let([
            ("__Scores", KeyScores(score)),
            ("__Present", Call("FILTER", Name("__Scores"), Present(rowScore)))
        ], Call("IF", Not(Call("ISEMPTY", rows)), Call(reduce, rows, rowScore)));
    }

    private static Term KeyRank(KeyedMeasure score)
    {
        var key = Key(score.Relationship);
        var subject = Name("__Subject");
        var rows = Name("__Scores");
        var rowScore = Field("@MetaScore");
        var mark = Name("__Score");
        var valid = And(And(Call("ISINSCOPE", key), Present(subject)), Present(mark));
        var better = Call("FILTER", rows, And(Present(rowScore), Greater(rowScore, mark)));
        return Let([
            ("__Subject", Call("SELECTEDVALUE", key)),
            ("__Scores", KeyScores(score)),
            ("__Score", Call("MAXX", Call("FILTER", rows, StrictEqual(key, subject)), rowScore))
        ], Call("IF", valid, Plus(Number(1), Call("COUNTROWS", better))));
    }

    private Term Role(RoleReading reading)
    {
        var key = Key(reading.Relationship);
        var value = Read(reading.SourceMeasure);
        var selected = Call("ALLSELECTED", key);
        var restore = source.SelectedRoleMeasureList.Count(x => x.RoleReading.Id == reading.Id);
        var previous = source.PreviousRoleMeasureList.Count(x => x.RoleReading.Id == reading.Id);
        var reduction = source.RoleReductionList.SingleOrDefault(x => x.RoleReading.Id == reading.Id);
        if (restore + previous + (reduction == null ? 0 : 1) != 1)
            throw new InvalidOperationException($"Expected one operation for role reading '{reading.Id}'.");
        if (restore == 1) return Call("CALCULATE", value, selected);
        if (reduction == null)
        {
            var current = Name("__ByCurrent");
            var prior = Name("__ByPrior");
            var before = Call("FILTER", Call("ALL", key), And(Present(key), Less(key, current)));
            return Let([
                ("__ByCurrent", Call("SELECTEDVALUE", key)),
                ("__ByPrior", Call("MAXX", before, key))
            ], Call("IF", And(Present(current), Present(prior)), Call("CALCULATE", value, Equal(key, prior))));
        }

        var reduce = aggregates[reduction.AggregateFunction.Id].Single().Reduction
            ?? throw new InvalidOperationException($"Unsupported role reduction '{reduction.Id}'.");
        var top = source.TopRoleMembersList.SingleOrDefault(x => x.RoleReduction.Id == reduction.Id);
        if (top == null) return Call(reduce, selected, value);

        // A missing sort measure goes after every present value, including
        // negative scores. Do not break ties with an extra key.
        var rows = Call("ADDCOLUMNS", selected, Text("__ByValue"), value, Text("__ByScore"), Read(top.SortMeasure));
        var score = Field("__ByScore");
        var prefix = Call("TOPN", Number(Integer(top.MemberCount)), Name("__ByRows"),
            Call("IF", Blank(score), Number(1), Number(0)), Direction(false), score, Direction(true));
        return Let([("__ByRows", rows)], Call(reduce, prefix, Field("__ByValue")));
    }
}
