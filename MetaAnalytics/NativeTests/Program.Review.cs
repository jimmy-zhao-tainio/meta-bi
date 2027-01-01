using System.Globalization;
using System.Text;
using MetaAnalytics.Script.Analysis.Query;
using D = MetaAnalytics.Script.Analysis.Query.AnalysisData;

namespace MetaAnalytics.NativeTests;

internal static partial class Program
{
    private sealed record Probe(string Id, string Path, AnalysisQuery Query, object?[] Expected);
    private static readonly List<Probe> Probes = [];
    private static string output = "", folder = "";
    private static int checkNumber;

    private static void Expect(Engine engine, string name, AnalysisQuery query, params object?[] expected)
    {
        var actual = engine.Results(query);
        if (actual.Length != expected.Length || !expected.Zip(actual, Same).All(x => x))
            throw new InvalidDataException($"{name} expected [{Format(expected)}], got [{Format(actual)}].");
    }

    private static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        try { return Run(args); }
        catch (Exception ex)
        {
            Console.Error.WriteLine(args.Contains("--trace") ? ex.ToString() : ex.Message);
            return 1;
        }
    }

    private static int Run(string[] args)
    {
        if (args is ["--iteration"]) return CheckIteration();
        if (args is ["--application"]) return CheckApplication();
        if (args is ["--tables"]) return CheckTables();
        var cases = Cases().ToArray();
        var names = cases.Select(x => x.Item1).ToArray();
        var examples = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Examples"), "*.mas")
            .Select(Path.GetFileNameWithoutExtension);
        if (names.Length != 30 || names.Distinct().Count() != 30 || !examples.ToHashSet().SetEquals(names))
            throw new InvalidOperationException("The 30 examples and the review inventory disagree. Start from a clean build.");

        HashSet<string> selected = [];
        string? destination = null;
        for (int i = 0; i < args.Length; i++)
        {
            var a = args[i];
            if (a == "--out" && i + 1 < args.Length && destination == null) destination = args[++i];
            else if (a is "--dax" or "--mdx" or "--trace" or "--translate-only") continue;
            else if (names.Contains(a)) selected.Add(a);
            else throw new ArgumentException($"Unknown argument '{a}'. Use exact sketch names, --out DIR, --trace, --translate-only, --dax or --mdx.");
        }
        if (args.Contains("--dax") && args.Contains("--mdx")) throw new ArgumentException("Omit both target switches to run both.");
        output = Path.GetFullPath(destination ?? Path.Combine(AppContext.BaseDirectory, "generated",
            DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff")));
        if (Directory.Exists(output)) throw new IOException("Choose a fresh output directory to avoid mixing runs.");
        Directory.CreateDirectory(output);
        Console.WriteLine(output);
        var index = new StringBuilder("# By analytical queries\n\n");
        var environment = Path.Combine(output, "environment.tsv");
        File.WriteAllText(environment, $"utc\t{DateTimeOffset.UtcNow:O}\ndotnet\t{Environment.Version}\nmdx_cube\t{Engine.Cube}\n");
        // Finish the whole set, freeze expectations and emit both queries
        // before opening either server. No database answers enter translation.
        for (int i = 0; i < cases.Length; i++)
        {
            var (name, check) = cases[i];
            if (selected.Count > 0 && !selected.Contains(name)) continue;
            current = name;
            folder = $"{i + 1:00}-{name}";
            var dir = Directory.CreateDirectory(Path.Combine(output, folder)).FullName;
            checkNumber = 0;
            File.Copy(SourceFile(), Path.Combine(dir, name + ".mas"));
            try { check(); }
            catch (Exception ex) { throw new Exception($"Preparing {name}: {ex.Message}", ex); }
            if (checkNumber == 0) throw new InvalidOperationException($"No probes for {name}.");
            index.AppendLine($"{i + 1}. [{name}]({folder}/README.md) ({checkNumber})");
            WriteGuide(dir, name, checkNumber);
        }

        string log = Path.Combine(output, "checks.tsv");
        File.WriteAllText(log, "probe\ttarget\tstatus\tcells\tvalues\n");
        int failures = 0;
        var translated = args.Contains("--translate-only");
        foreach (var target in new[] { "dax", "mdx" })
        {
            if (args.Contains(target == "mdx" ? "--dax" : "--mdx")) continue;
            using var server = translated ? null : new Engine(target == "mdx");
            if (server != null)
                File.AppendAllText(environment, $"{target}_version\t{server.Version}\n{target}_catalog\t{server.Catalog}\n");
            int passed = 0;
            foreach (var p in Probes)
            {
                if (server == null)
                {
                    File.AppendAllText(log, $"{p.Id}\t{target}\tTRANSLATED\t\t\n");
                    continue;
                }
                try
                {
                    var path = Path.Combine(p.Path, target);
                    var cells = server.Read(File.ReadAllText(Path.Combine(p.Path, "query." + target)));
                    File.WriteAllText(path + ".raw.tsv", Values(cells));
                    var actual = p.Query.Results(cells).ToArray();
                    File.WriteAllText(path + ".actual.tsv", Values(actual));
                    if (actual.Length != p.Expected.Length || !p.Expected.Zip(actual).All(pair => Same(pair.First,pair.Second)))
                        throw new Exception($"Expected [{Format(p.Expected)}] received [{Format(actual)}].");
                    File.AppendAllText(log, $"{p.Id}\t{target}\tPASS\t{cells.Length}\t{actual.Length}\n");
                    passed++;
                }
                catch (Exception ex)
                {
                    failures++;
                    File.AppendAllText(log, $"{p.Id}\t{target}\tFAIL\t\t\n");
                    File.WriteAllText(Path.Combine(p.Path, target + ".error.txt"), ex.Message);
                    Console.Error.WriteLine($"{target} {p.Id} FAIL {ex.Message}");
                    if (args.Contains("--trace")) Console.Error.WriteLine(ex.StackTrace);
                }
            }
            Console.WriteLine(translated ? $"{target} translated only" : $"{target} {passed}/{Probes.Count} native probes passed");
        }
        foreach (var group in Probes.GroupBy(p => p.Id.Split('/')[0]))
        {
            var dir = Path.Combine(output, group.Key);
            WriteGuide(dir, group.Key[3..], group.Count());
        }
        index.AppendLine("\n[Run status for each query](checks.tsv) · [Environment](environment.tsv)");
        File.WriteAllText(Path.Combine(output,"README.md"),index.ToString());
        return failures == 0 ? 0 : 1;
    }

    private static void Prepare(D data, string request, AnalysisQuery query, object?[] expected)
    {
        var id = $"{folder}/{++checkNumber:00}";
        var dir = Directory.CreateDirectory(Path.Combine(output, id)).FullName;
        Probes.Add(new(id, dir, query, expected));
        void Save(string file, string body) => File.WriteAllText(Path.Combine(dir,file),body);
        Save("request.txt",request + "\n");
        Save("inputs.tsv", Inputs(data));
        Save("expected.tsv", Values(expected));
        Save("layout.tsv", "slot\trow\tfield\n" + string.Concat(query.Columns.Select((name,i) =>
            $"{i}\t{(query.ReportWidth == 0 ? 0 : i / query.ReportWidth)}\t{Escape(name)}\n")));
        Save("query.dax",query.Dax());
        Save("query.mdx",query.Mdx(Engine.Cube));
    }

    private static string Escape(string s) => s.Replace("\\","\\\\").Replace("\t","\\t").Replace("\r","\\r").Replace("\n","\\n");
    private static string Cell(object? v) => v switch
    {
        null => "missing",
        string s => "text:" + Escape(s),
        DateOnly d => $"date:{d:yyyy-MM-dd}",
        bool b => b ? "bool:true" : "bool:false",
        double number => "double:" + number.ToString("R",CultureInfo.InvariantCulture),
        float number => "single:" + number.ToString("R",CultureInfo.InvariantCulture),
        decimal n => "decimal:" + n.ToString(CultureInfo.InvariantCulture),
        byte or short or int or long => "integer:" + v,
        _ => throw new ArgumentException("Unrecognised evidence value.")
    };
    private static string Values(object?[] row) =>
        "index\tvalue\n" + string.Concat(row.Select((v,i) => $"{i}\t{Cell(v)}\n"));

    // Snapshot the actual bindings before the fixture can reuse the object
    // with a different coordinate or selection.
    private static string Inputs(D d)
    {
        var s = new StringBuilder();
        void Line(string kind,string name,params object?[] fields)
        {
            s.Append(kind).Append('\t').Append(Escape(name));
            foreach (var value in fields) s.Append('\t').Append(Cell(value));
            s.Append('\n');
        }
        foreach (var (name,t) in d.Relations)
        {
            if (t.Domain != null)
            {
                Line("members",name,t.Rows.Select(r=>r[0]).Prepend(t.Domain).ToArray());
                continue;
            }
            Line("table",name,t.Columns);
            foreach (var r in t.Rows) Line("row",name,r);
        }
        foreach (var (name,r) in d.Roles)
            Line(r.Independent ? "independent" : "role",name,r.Table);
        foreach (var (k,v) in d.Paths) Line("link",k.Table,k.Role,v);
        foreach (var (k,v) in d.UnknownMembers) Line("unknown",k.Table,k.Role,k.Column,v);
        foreach (var (name,v) in d.Sums) Line("sum",name,v.Table,v.Column);
        foreach (var (name,v) in d.Properties) Line("property",name,v.Role,v.Column);
        foreach (var (name,v) in d.Constants) Line("constant",name,v);
        foreach (var (name,v) in d.Expressions) Line("formula",name,v);
        foreach (var (name,v) in d.Coordinates) Line("at",name,v);
        foreach (var (name,v) in d.Selections) Line("selected",name,v);
        foreach (var (name,v) in d.Calendars) Line("calendar",name,v);
        if (d.Graph is { } g) Line("dependencies",g.Edges,g.NodeRole,g.Label);
        return s.ToString();
    }
}
