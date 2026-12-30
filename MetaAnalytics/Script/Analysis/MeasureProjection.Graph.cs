namespace MetaAnalytics.Script.Analysis;

internal static partial class MeasureProjection
{
    private sealed record BoundGraph(EntitySet Nodes, DependencyGraph Layout) : Value;
    private sealed record GraphRoots(BoundGraph Graph) : Value;

    private sealed partial class Projection
    {
        private void BindGraph(DependencyBinding b)
        {
            if (globals.GetValueOrDefault(b.Nodes) is not EntitySet { Fact: null } rows ||
                globals.GetValueOrDefault(b.LinkCount) is not Scalar { Body: Reference link } count ||
                declarations.GetValueOrDefault(b.Roots)?.Kind != Kind.Input ||
                declarations.GetValueOrDefault(b.Direct)?.Kind != Kind.Input ||
                b.Capacity < 1)
                throw new InvalidOperationException("Bind a node population, roots, outgoing links and a positive graph capacity.");

            var nodes = rows.Key;
            var consumers = Key(model, model.TableList.Single(t => t.Name == b.Consumers));
            var flag = RowAttribute(consumers, b.RootFlag);
            var label = RowAttribute(nodes, b.Label);
            var position = InputOrder(b.Nodes, nodes.Table, "Dependency names");
            var edges = model.MeasureList.Single(m => m.Name == link.Name.Text);
            if (nodes == consumers || nodes.DataTypeId is not ("meta:type:Int32" or "meta:type:Int64") ||
                nodes.DataTypeId != consumers.DataTypeId || flag.DataTypeId != "meta:type:Boolean" ||
                label.DataTypeId != "meta:type:String" ||
                !new OccurrenceCounts(model, []).Accepts(edges))
                throw new InvalidOperationException("Expected compatible node keys, a root flag, a label and an edge count.");
            ReadingOperand(count, nodes, consumers);
            var graph = new BoundGraph(rows, new(nodes.Id, consumers.Id, flag.Id, edges.Id, label.Id, position.Id, b.Capacity));
            globals.Add(b.Roots, new GraphRoots(graph));
            globals.Add(b.Direct, graph);
        }
    }
}
