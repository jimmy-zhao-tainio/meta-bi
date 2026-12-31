using static MetaAnalytics.Script.Analysis.Query.Expr;

namespace MetaAnalytics.Script.Analysis.Query;

internal sealed partial class QueryBinder
{
    internal AnalysisQuery Drill(string subject, int index)
    {
        var report = (Call)plan.Declarations.Where(d=>d.Kind == Kind.Report).ElementAt(index).Body;
        if (!report.Arguments.Any(a=>a is {Name:"drill", Value:Symbol("detail")}) ||
            !((Call)report.Arguments[0].Value).Arguments.Any(a => a.Value == new Symbol(subject)))
            throw Fail($"The report does not expose detail for '{subject}'.");
        var detail = plan.Declarations.Single(d => d.Kind==Kind.Detail && d.Name==subject);
        // A detail record has always allowed bare column headings. Qualify
        // those at the detail boundary, without granting every for a row scope.
        var projection = detail.Body;
        if (projection is Call {Operation:"for", Arguments:[{ Value: Symbol row },_,{ Value: Call { Operation:"record" } fields }]} loop)
        {
            var columns = fields.Arguments.Select(a => a.Value is Symbol column && column.Name != row.Name
                ? new Argument(new Property(row,column.Name), a.Name ?? column.Name) : a).ToList();
            projection = loop with { Arguments = [loop.Arguments[0],loop.Arguments[1],
                new Argument(fields with { Arguments = columns })] };
        }
        var rows=Many(Eval(projection,root));
        return Results(rows.Rows.Select(r =>
        {
            if (r.Value is not Fields fields) throw Fail("A detail row must name its fields.");
            List<KeyValuePair<string,Expr>> cells=[];
            foreach (var (name,value) in fields.Members) Flatten(cells,name,value);
            return new Result(r.Keep,cells);
        }));
    }

    // Publication is an addressed projection for a host to consume. A query
    // never modifies a database, including the model it was issued against.
    internal (string Destination, AnalysisQuery Query) Publication(int index)
    {
        var request=plan.Declarations.Where(d=>d.Kind==Kind.Publication).ElementAt(index);
        if (request.Body is not Property {Subject:Symbol owner} destination)
            throw Fail("Publication requires a model and a destination name.");
        var changes = (Call)defs[request.Name].Body;
        var cells = changes.Arguments.Select(a=>new KeyValuePair<string,Expr>(a.Name!,Cell(Eval(a.Value,root))));
        return ($"{owner.Name}.{destination.Name}",new AnalysisQuery(cells));
    }

    private Bag Dependencies(Bag roots)
    {
        var (edges,nodes,_) = data.Graph ?? throw Fail("Supply an explicit dependency relation.");
        var links = Table(edges,root,edges);
        var candidates = Table(nodes,root,nodes);
        var dependencies = links.Rows.Select(r => Field(r.Value,"dependency")).ToArray();
        var consumers = links.Rows.Select(r => Field(r.Value,"consumer")).ToArray();
        var reached = consumers.Select(c=>Contains(roots,c)).ToArray();
        // One step per possible intermediate node is sufficient even with
        // cycles. The native Boolean graph shares each preceding generation.
        for(int i=0;i<candidates.Rows.Length;i++)
            reached = consumers.Select((consumer,k)=>reached[k].Or(Any(
                reached.Select((prev,j)=>prev.And(Matches(consumer,dependencies[j])))))).ToArray();
        return Where(candidates,row=>Any(reached.Select((flag,i)=>flag.And(Matches(row.Value,dependencies[i])))));
    }

    private V DirectDependencies(Fields subject)
    {
        var (edges,nodes,label) = data.Graph!.Value;
        var links = Table(edges,root,edges);
        var result = Null;
        foreach (var node in Table(nodes,root,nodes).Rows)
        {
            var linked = Any(links.Rows.Select(e=>Matches(subject,Field(e.Value,"consumer"))
                .And(Matches(node.Value,Field(e.Value,"dependency")))));
            var name = Cell(Field(node.Value,label));
            result = If(linked,If(result.Missing(),name,new Expr(Op.Concat,new Expr(Op.Concat,result,", "),name)),result);
        }
        return S(result);
    }
}
