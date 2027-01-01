using System.Globalization;

namespace MetaAnalytics.Script.Analysis.Query;

/// <summary>Explicit finite inputs to a query. The first field of each table identifies an occurrence.</summary>
public sealed class AnalysisData
{
    internal sealed record Relation(string Name, string[] Columns, object?[][] Rows, string? Domain = null);
    internal sealed record Axis(string Table, bool Independent = false);
    internal readonly Dictionary<string, Relation> Relations = new();
    internal readonly Dictionary<string, Axis> Roles = new();
    internal readonly Dictionary<string, (string Table, string Column)> Sums = new();
    internal readonly Dictionary<string, (string Role, string Column)> Properties = new();
    internal readonly Dictionary<string, object?> Constants = new();
    internal readonly Dictionary<string, object[]> Selections = new();
    internal readonly Dictionary<string, object> Coordinates = new();
    internal readonly Dictionary<string, string> Expressions = new();
    internal readonly Dictionary<(string Table, string Role), string> Paths = new();
    internal readonly Dictionary<(string Table, string Role, string Column), object> UnknownMembers = new();
    internal readonly Dictionary<string, string> Calendars = new();
    internal (string Edges,string NodeRole,string Label)? Graph { get; private set; }

    public AnalysisData() { }

    // Copy only the dictionaries that a persisted application can extend.
    // The same finite observations can serve several analyses concurrently.
    internal AnalysisData(AnalysisData source)
    {
        Roles = new(source.Roles);
        Paths = new(source.Paths);
        UnknownMembers = new(source.UnknownMembers);
        Sums = new(source.Sums);
        Relations = source.Relations;
        Properties = source.Properties;
        Constants = source.Constants;
        Selections = source.Selections;
        Coordinates = source.Coordinates;
        Expressions = source.Expressions;
        Calendars = source.Calendars;
        Graph = source.Graph;
    }

    /// <summary>The node role supplies member identity. Edges connect consumer and dependency keys.</summary>
    public AnalysisData Dependencies(string edges,string nodeRole,string label)
    {
        Graph = (edges,nodeRole,label);
        return this;
    }

    public AnalysisData Table(string name, string fields, params object?[][] rows)
    {
        var columns = fields.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (columns.Length == 0 || columns.Distinct().Count() != columns.Length ||
            rows.Any(r => r.Length != columns.Length || r[0] == null) ||
            rows.Select(r => Cell(r[0]).Literal).Distinct().Count() != rows.Length)
            throw new ArgumentException($"'{name}' requires unique field names, complete rows and distinct occurrence keys.");
        Relations.Add(name, new(name, columns, rows.Select(r => r.ToArray()).ToArray()));
        return this;
    }

    /// <summary>Supply a set of member keys without choosing the coordinate that consumes it.</summary>
    public AnalysisData Members(string name, string domain, params object[] keys)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domain);
        Table(name, "key", keys.Select(key => new object?[] { key }).ToArray());
        Relations[name] = Relations[name] with { Domain = domain };
        return this;
    }

    /// <summary>Bind the role's catalogue. Use Link for each source route or via for a single reading.</summary>
    public AnalysisData Role(string name, string table)
    {
        Roles.Add(name, new(table));
        return this;
    }

    /// <summary>Vary a coordinate over a catalogue without filtering observations.</summary>
    public AnalysisData Independent(string name, string table)
    {
        Roles.Add(name, new(table, Independent: true));
        return this;
    }

    /// <summary>Associate the source column with the key of the role's catalogue.</summary>
    public AnalysisData Link(string table, string role, string column)
    {
        Paths.Add((table, role), column);
        return this;
    }

    /// <summary>Route null or unmatched references on this path to an existing catalogue member.
    /// The original source column remains available to expressions.</summary>
    public AnalysisData Link(string table, string role, string column, object unknownMember)
    {
        ArgumentNullException.ThrowIfNull(unknownMember);
        Link(table, role, column);
        UnknownMembers.Add((table, role, column), unknownMember);
        return this;
    }

    public AnalysisData Sum(string name, string table, string? column = null)
    {
        Sums.Add(name, (table, column ?? name));
        return this;
    }

    public AnalysisData Property(string name, string role, string? column = null)
    {
        Properties.Add(name, (role, column ?? name));
        return this;
    }

    public AnalysisData Constant(string name, object? value) { Constants.Add(name, value); return this; }
    public AnalysisData At(string role, object key) { Coordinates.Add(role, key); return this; }
    public AnalysisData Selected(string role, params object[] keys) { Selections.Add(role, keys.ToArray()); return this; }
    public AnalysisData Formula(string name, string expression) { Expressions.Add(name, expression); return this; }
    public AnalysisData Calendar(string name, string dayRole) { Calendars.Add(name, dayRole); return this; }

    internal static Expr Cell(object? value) => value switch
    {
        null => Expr.Null,
        string s => s,
        bool b => b ? Expr.True : Expr.False,
        DateOnly d => (double)d.DayNumber,
        byte or short or int or long or float or double or decimal => Number(value),
        _ => throw new ArgumentException("Expected a text, Boolean, date or numeric value.")
    };

    private static Expr Number(object value)
    {
        var n = Convert.ToDouble(value, CultureInfo.InvariantCulture);
        if (!double.IsFinite(n) || value is long l && (decimal)l != (decimal)n)
            throw new ArgumentOutOfRangeException(nameof(value));
        return n;
    }
}

/// <summary>One native row. Reuse the same projection on either server.</summary>
public sealed class AnalysisQuery
{
    private readonly Expr[] cells;
    private readonly int width;
    internal AnalysisQuery(IEnumerable<KeyValuePair<string, Expr>> values, int width = 0)
    {
        this.width = width;
        var ordered = values.ToArray();
        Columns = Array.AsReadOnly(ordered.Select(p => p.Key).ToArray());
        cells = ordered.Select(p => p.Value).ToArray();
        if (cells.Length == 0) throw new InvalidOperationException("Request at least one result.");
    }

    public IReadOnlyList<string> Columns { get; }
    internal int ReportWidth => width;
    // Each report row begins with a native inclusion cell. Unpack the wire
    // layout without re-evaluating the filter or any reported value.
    public IEnumerable<object?> Results(IReadOnlyList<object?> row)
    {
        if (row.Count != cells.Length) throw new ArgumentException("Unexpected result width.");
        if (width == 0) return row;
        static bool Included(object? flag) => flag == null
            ? throw new ArgumentException("Missing native inclusion flag.")
            : Convert.ToDouble(flag, CultureInfo.InvariantCulture) switch
            {
                1 => true,
                0 => false,
                _ => throw new ArgumentException("Invalid native inclusion flag.")
            };
        return Enumerable.Range(0, row.Count / width)
            .Where(i => Included(row[i * width]))
            .SelectMany(i => Enumerable.Range(i * width + 1, width - 1).Select(j => row[j]));
    }
    public string Dax() => NativeWriter.Write(cells, null);
    public string Mdx(string cube) => NativeWriter.Write(cells, cube ?? throw new ArgumentNullException(nameof(cube)));

    public static AnalysisQuery Select(MetaAnalyticsModel model, AnalysisData data, params string[] expressions) =>
        new QueryBinder(model, data).Select(expressions);
    public static AnalysisQuery Report(MetaAnalyticsModel model, AnalysisData data, int index = 0) =>
        new QueryBinder(model, data).Report(index);
    public static AnalysisQuery Drill(MetaAnalyticsModel model, AnalysisData data, string measure, int index = 0) =>
        new QueryBinder(model, data).Drill(measure,index);
    public static (string Destination, AnalysisQuery Query) Publication(MetaAnalyticsModel model, AnalysisData data, int index = 0) =>
        new QueryBinder(model, data).Publication(index);
}
