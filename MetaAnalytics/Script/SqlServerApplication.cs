using System.Globalization;

namespace MetaAnalytics.Script;

// The same fact partition supplies both targets. SQL sees the current catalogue
// on every refresh. A replacement is a separate relationship key, never a
// rewrite of the authored observation.
public sealed class SqlServerApplication
{
    internal sealed record Route(string Table, string Raw, string Projected, string Domain, string Key, object? Unknown);

    private readonly IReadOnlyList<Route> routes;
    public AnalysisProjection Projection { get; }

    internal SqlServerApplication(AnalysisProjection projection, IReadOnlyList<Route> routes)
    {
        Projection = projection;
        this.routes = routes;
    }

    private static string Quote(string name) => "[" + name.Replace("]", "]]") + "]";

    public string Partition(string schema, string table, IReadOnlyList<string> columns)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(table);
        if (columns.Count == 0) throw new ArgumentException("Expected partition columns.", nameof(columns));
        string Source(string name) => Quote(schema) + "." + Quote(name);
        var assertions = new List<string>();
        // Multidimensional wraps a partition as a derived table. THROW and
        // other statements cannot appear there. Convert the result of CASE
        // (never the key) so a failed assertion aborts the SELECT instead of
        // silently eliminating an observation or creating a blank member.
        void Require(string predicate, string reason) =>
            assertions.Add($"CONVERT(int, CASE WHEN {predicate} THEN N'1' ELSE N'{reason}' END) = 1");
        var expressions = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var route in routes.Where(r => r.Table == table))
        {
            var key = "d." + Quote(route.Key);
            var raw = "f." + Quote(route.Raw);
            var catalogue = Source(route.Domain) + " AS d";
            var found = $"EXISTS (SELECT 1 FROM {catalogue} WHERE {key} = {raw})";
            if (route.Unknown == null)
            {
                Require(found, "Unresolved analytical reference.");
                continue;
            }

            var literal = route.Unknown switch
            {
                long n => n.ToString(CultureInfo.InvariantCulture),
                string s => "N'" + s.Replace("'", "''") + "'",
                _ => throw new InvalidOperationException("Unsupported unknown member type.")
            };
            Require($"EXISTS (SELECT 1 FROM {catalogue} WHERE {key} = {literal})",
                "Unknown member missing from analytical catalogue.");
            // Select the actual catalogue key to preserve its SQL type. A
            // duplicate match is an error, never a multiplication of the fact.
            expressions.Add(route.Projected, $"(SELECT {key} FROM {catalogue} WHERE {key} = " +
                $"CASE WHEN {found} THEN {raw} ELSE {literal} END) AS {Quote(route.Projected)}");
        }
        var values = columns.Select(name => expressions.GetValueOrDefault(name) ?? "f." + Quote(name));
        var guard = assertions.Count == 0 ? "" : " WHERE " + string.Join(" AND ", assertions);
        return $"SELECT {string.Join(", ", values)} FROM {Source(Projection.SourceTable(table))} AS f{guard}";
    }
}
