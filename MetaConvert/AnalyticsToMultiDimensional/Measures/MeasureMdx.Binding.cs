using MetaAnalyticsMdx;
using MetaMultiDimensional;
using MetaWeaveScript.Execution;

namespace MetaConvert.AnalyticsToMultiDimensional;

public sealed partial class MeasureMdx
{
    // Match by identity, never by display name or by the order of query rows.
    // The binding and the syntax graph must agree in both directions.
    internal void Bind(MetaMultiDimensionalModel target, MetaWeaveScriptQueryOutput members,
        MetaWeaveScriptQueryOutput dynamicSets)
    {
        var cubes = target.CubeList.ToDictionary(c => c.Id, StringComparer.Ordinal);
        CheckColumns(members, "Id", "CubeId", "Name", "Description", "DisplayFolder");
        CheckColumns(dynamicSets, "Id", "CubeId", "Name");
        var remaining = calculations.Keys.ToHashSet(StringComparer.Ordinal);
        foreach (var row in members.Rows)
        {
            var id = Required(row, 0);
            var name = Required(row, 2);
            if (!remaining.Remove(id) || calculations[id].Name != name)
                throw new InvalidOperationException($"Inconsistent MDX member binding '{id}'.");
            target.MdxCalculationList.Add(new()
            {
                Id = id, Cube = cubes[Required(row, 1)], CalculationKind = "Member",
                Name = MdxSyntax.Write(new Graph().Expression(Member(name))),
                Description = row.Values[3].StringValue, DisplayFolder = row.Values[4].StringValue,
                // The cube script owns statement separators.
                Expression = BuildCalculation(id).Write().TrimEnd(';')
            });
        }
        if (remaining.Count != 0)
            throw new InvalidOperationException($"Missing MDX member binding '{remaining.First()}'.");

        remaining.UnionWith(sets.Keys);
        foreach (var row in dynamicSets.Rows)
        {
            var id = Required(row, 0);
            if (!remaining.Remove(id) || sets[id].Name != Required(row, 2))
                throw new InvalidOperationException($"Inconsistent MDX set binding '{id}'.");
            target.NamedSetList.Add(new()
            {
                Id = id, Cube = cubes[Required(row, 1)], Name = Required(row, 2),
                IsDynamic = "true", Expression = BuildSet(id).Write()
            });
        }
        if (remaining.Count != 0)
            throw new InvalidOperationException($"Missing MDX set binding '{remaining.First()}'.");
    }

    private static string Required(MetaWeaveScriptQueryRow row, int column) =>
        row.Values[column].StringValue ?? throw new InvalidOperationException("Missing MDX binding value.");

    private static void CheckColumns(MetaWeaveScriptQueryOutput relation, params string[] expected)
    {
        if (!relation.Columns.Select(c => c.Name).SequenceEqual(expected))
            throw new InvalidOperationException($"Expected MDX binding columns {string.Join(", ", expected)}.");
    }
}
