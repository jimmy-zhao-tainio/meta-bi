using System.Data.Common;
using MetaAnalytics.Script.Analysis.Query;
using Microsoft.AnalysisServices.AdomdClient;

namespace MetaAnalytics.NativeTests;

internal sealed class Engine : IDisposable
{
    private readonly AdomdConnection connection;
    private readonly bool mdx;

    public Engine(bool mdx)
    {
        this.mdx = mdx;
        var prefix = mdx ? "META_ANALYTICS_MDX_" : "META_ANALYTICS_DAX_";
        string Setting(string name, string fallback) => Environment.GetEnvironmentVariable(prefix + name) ?? fallback;
        Catalog = Setting("DATABASE", "MetaBiCalendarMeasuresFixture");
        var settings = new DbConnectionStringBuilder
        {
            ["Data Source"] = Setting("SERVER", mdx ? @"localhost\MULTI" : @"localhost\TABULAR"),
            ["Initial Catalog"] = Catalog,
            ["Integrated Security"] = "SSPI"
        };
        connection = new AdomdConnection(settings.ConnectionString);
        try { connection.Open(); }
        catch { connection.Dispose(); throw; }
    }

    public static string Cube => Environment.GetEnvironmentVariable("META_ANALYTICS_MDX_CUBE") ?? "Calendar Measures Fixture";
    public string Catalog { get; }
    public string Version => connection.ServerVersion;

    public object?[] Results(AnalysisQuery query) =>
        query.Results(Read(mdx ? query.Mdx(Cube) : query.Dax())).ToArray();

    public object?[] Read(string query)
    {
        var keyword = query.TrimStart().Split((char[]?)null, 2)[0].ToUpperInvariant();
        if (mdx ? keyword is not ("WITH" or "SELECT") : keyword is not ("EVALUATE" or "DEFINE"))
            throw new ArgumentException("Expected a query against the existing fixture.", nameof(query));
        using var command = new AdomdCommand(query, connection) { CommandTimeout = 35 };
        if (mdx)
        {
            var set = command.ExecuteCellSet();
            if (set.Axes.Count != 1 || set.Cells.Count == 0)
                throw new InvalidOperationException("Expected one MDX axis of scalar values.");
            return Enumerable.Range(0, set.Cells.Count).Select(i => Scalar(set.Cells[i].Value)).ToArray();
        }

        using var reader = command.ExecuteReader();
        if (!reader.Read() || reader.FieldCount == 0)
            throw new InvalidOperationException("Expected a DAX row of scalar values.");
        var row = Enumerable.Range(0, reader.FieldCount).Select(i => Scalar(reader.GetValue(i))).ToArray();
        if (reader.Read() || reader.NextResult())
            throw new InvalidOperationException("Expected exactly one DAX row.");
        return row;
    }

    private static object? Scalar(object? value) => value is DBNull ? null : value;

    public void Dispose() => connection.Dispose();
}
