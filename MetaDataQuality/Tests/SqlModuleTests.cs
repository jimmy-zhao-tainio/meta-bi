using MetaBi.Tests.Common;
using MetaDataQuality.Core.Application;
using MetaDataQuality.SqlServer;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed class SqlModuleTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("data-quality-modules-").FullName;

    private static QualitySystem SystemFor(string key) =>
        new(key, key, null, null, "dbo", true, false, true, [key], [], []);

    private static ApplicationSettings Settings(params QualitySystem[] systems) => new(4, 1800, 120, systems);

    [Fact]
    public void SplitPreservesSetBatchesAndReportsAllKindsIncludingSkippedFunctions()
    {
        var source = SystemFor("Sales");
        var fixture = Path.Combine(CliTestRunner.FindRepositoryRoot(), "scripts", "DataQuality", "Tests", "sample-objects.sql");
        File.Copy(fixture, Path.Combine(root, "Sales-Views.txt"));
        var modules = SqlModules.Split(root, Settings(source));
        Assert.Equal(modules, SqlModules.ReadManifest(root, source));
        Assert.Equal(new[] { "View", "InlineTvf", "ScalarFunction", "MultiStatementTvf" }, modules.Select(m => m.Kind));
        Assert.Equal(new[] { "dbo.Customer View", "dbo.fnInlineOrders", "dbo.fnScalarCode", "dbo.fnMultiStatement" },
            modules.Select(m => m.BaseName));
        var files = modules.Select(m => Path.GetRelativePath(Path.Combine(root, source.Key), m.FilePath).Replace('\\', '/'));
        Assert.Equal(new[] { "Views/dbo.Customer View.sql", "Tvf/dbo.fnInlineOrders.sql",
            "Functions/Scalar/dbo.fnScalarCode.sql", "Functions/MultiStatementTvf/dbo.fnMultiStatement.sql" }, files);
        var view = File.ReadAllText(modules[0].FilePath);
        Assert.StartsWith("SET ANSI_NULLS ON", view);
        Assert.Contains("SET QUOTED_IDENTIFIER ON", view);
        Assert.Contains("SELECT N'104' AS Code;", view);
        Assert.DoesNotContain("SET ANSI_NULLS", File.ReadAllText(modules[1].FilePath));
        var rows = File.ReadAllLines(Path.Combine(root, source.Key, "split-manifest.tsv"));
        Assert.EndsWith("\t1\t3", rows[1]);
        Assert.EndsWith("\t4\t4", rows[2]);
    }

    [Fact]
    public void SplitRetainsIdentifierAndTextWhenFilesCollideAndClearsOptionalStaleFiles()
    {
        var source = SystemFor("Sales") with { DefaultSchema = "Sälj", AllowEmptyTransforms = true };
        var raw = Path.Combine(root, "Sales-Views.txt");
        File.WriteAllText(raw, """
            CREATE OR ALTER VIEW [a:b] AS SELECT N'Blå  Å' AS [företag];
            GO
            ALTER VIEW "Sälj"."a?b" AS SELECT N'Jord' AS [företag];
            GO
            SET ANSI_NULLS OFF
            GO
            PRINT 'Unmatched';
            GO
            CREATE FUNCTION [dbo].[code]]value]() RETURNS INT AS BEGIN RETURN 1; END
            """);
        var settings = Settings(source);
        var modules = SqlModules.Split(root, settings);
        Assert.Equal(modules, SqlModules.ReadManifest(root, source));
        Assert.Equal("Sälj.a:b", modules[0].BaseName);
        Assert.Equal("Sälj.a?b", modules[1].BaseName);
        Assert.Equal("Sälj.a_b-2.sql", Path.GetFileName(modules[1].FilePath));
        Assert.Equal("dbo.code]value", modules[2].BaseName);
        Assert.Equal("ScalarFunction", modules[2].Kind);
        Assert.Contains("N'Blå  Å'", File.ReadAllText(modules[0].FilePath));
        Assert.Equal(2, Directory.GetFiles(Path.Combine(root, source.Key, "_Unmatched")).Length);
        var unrelated = Path.Combine(root, source.Key, "notes.txt");
        File.WriteAllText(unrelated, "Retain me");
        File.Delete(raw);
        Assert.Empty(SqlModules.Split(root, settings));
        Assert.Empty(SqlModules.ReadManifest(root, source));
        Assert.All(modules, m => Assert.False(File.Exists(m.FilePath)));
        Assert.Equal("Retain me", File.ReadAllText(unrelated));
    }

    [Fact]
    public void SplitValidatesEveryDestinationBeforeReplacingAnyModules()
    {
        var settings = Settings(SystemFor("Sales"), SystemFor("Orders"));
        foreach (var source in settings.Systems)
            File.WriteAllText(Path.Combine(root, $"{source.Key}-Views.txt"), "CREATE VIEW dbo.v AS SELECT 1 AS Id;");
        var original = SqlModules.Split(root, settings);
        var sales = original[0].FilePath;
        var bytes = File.ReadAllBytes(sales);
        File.WriteAllText(Path.Combine(root, "Sales-Views.txt"), "CREATE VIEW dbo.v AS SELECT 2 AS Id;");
        File.WriteAllText(Path.Combine(root, "Orders", "split-manifest.tsv"), "unrecognized");

        Assert.Throws<InvalidDataException>(() => SqlModules.Split(root, settings));
        Assert.Equal(bytes, File.ReadAllBytes(sales));
    }

    [Fact]
    public void SplitRefusesToReplaceUnmanagedFoldersAndReadPathsOutsideTheSystem()
    {
        var source = SystemFor("Sales");
        var invalid = Settings(SystemFor(".."));
        Assert.Throws<InvalidOperationException>(() => SqlModules.Split(root, invalid));
        Assert.Empty(Directory.GetFileSystemEntries(root));
        var folder = Directory.CreateDirectory(Path.Combine(root, source.Key, "Views"));
        var path = Path.Combine(folder.FullName, "notes.sql");
        File.WriteAllText(path, "SELECT 1;");
        File.WriteAllText(Path.Combine(root, "Sales-Views.txt"), "CREATE VIEW dbo.v AS SELECT 1 AS Id;");
        Assert.Throws<InvalidOperationException>(() => SqlModules.Split(root, Settings(source)));
        Assert.Equal("SELECT 1;", File.ReadAllText(path));
        var outside = Path.Combine(root, "notes.sql");
        File.Move(path, outside);
        folder.Delete();
        var view = Assert.Single(SqlModules.Split(root, Settings(source)));
        var manifest = Path.Combine(root, source.Key, "split-manifest.tsv");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace(view.FilePath, outside));
        Assert.Throws<InvalidDataException>(() => SqlModules.ReadManifest(root, source));
    }

    [Fact]
    public void CatalogIdentityReplacesOnlyTheHeaderAndAmbiguousDefinitionsFail()
    {
        const string prefix = "/* original */\n-- definition\n";
        const string body = " AS SELECT N'  Förväntat  ' AS Note, NULL AS Missing, N'' AS Empty;\r\n";
        var normalized = SqlModules.NormalizeDefinition(prefix + "ALTER VIEW dbo.Old" + body, "Sälj", "A]B", "V");
        Assert.Equal(prefix + "CREATE VIEW [Sälj].[A]]B]" + body, normalized);
        Assert.Throws<InvalidOperationException>(() => SqlModules.NormalizeDefinition("CREATE PROC dbo.proc AS SELECT 1;", "dbo", "v", "V"));
        Assert.Throws<InvalidOperationException>(() => SqlModules.NormalizeDefinition("CREATE VIEW dbo.v AS SELECT N'\nGO\n' AS note;", "dbo", "v", "V"));
    }

    [Fact, Trait("Category", "Integration")]
    public async Task SyncHonorsCatalogNamesAndOptionsAndValidatesEverySourceBeforeReplacingExports()
    {
        var key = "SqlModules_" + Guid.NewGuid().ToString("N");
        var settings = new SqlConnectionStringBuilder("Server=.;Database=master;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;Pooling=false");
        await using var catalog = new SqlConnection(settings.ConnectionString);
        await catalog.OpenAsync();
        async Task Execute(string sql)
        {
            await using var cmd = new SqlCommand(sql, catalog);
            await cmd.ExecuteNonQueryAsync();
        }
        await Execute($"CREATE DATABASE [{key}]");
        try
        {
            catalog.ChangeDatabase(key);
            settings.InitialCatalog = key;
            Environment.SetEnvironmentVariable(key, settings.ConnectionString);
            var source = SystemFor("Sales") with { ExpectedDatabase = key, ConnectionEnv = key };
            var file = Path.Combine(root, "Sales-Views.txt");
            File.WriteAllText(file, "previous");
            await Assert.ThrowsAsync<InvalidOperationException>(() => SqlModuleExport.SyncAsync(root, Settings(source), default));
            Assert.Equal("previous", File.ReadAllText(file));
            Assert.Equal(0, await SqlModuleExport.SyncAsync(root, Settings(source with { AllowEmptyTransforms = true }), default));
            Assert.True(string.IsNullOrWhiteSpace(File.ReadAllText(file)));

            await Execute("CREATE SCHEMA dq");
            await Execute("CREATE VIEW dq.v AS SELECT 1 AS Number");
            await Execute("CREATE TABLE dbo.[Belopp.År] (Id int)");
            await Execute("SET ANSI_NULLS ON");
            await Execute("SET QUOTED_IDENTIFIER OFF");
            const string original = "CREATE VIEW dbo.Original AS SELECT N'ÅÄÖ  ' AS [note]";
            await Execute(original);
            await Execute("EXEC sys.sp_rename N'dbo.Original',N'Försäljning';");
            var database = SqlCheckSource.FromSystem(source);
            Assert.Contains(key, SqlSourceCatalog.LocalDatabases());
            var definitions = new List<SqlModuleDefinition>();
            await foreach (var module in SqlSourceCatalog.ReadModulesAsync(database))
                definitions.Add(module);
            Assert.Equal(new SqlModuleDefinition("dbo", "Försäljning", "V", original, true, false), Assert.Single(definitions));
            var destinations = SqlSourceCatalog.ReadDestinations(database);
            Assert.Equal("dbo.Försäljning", Assert.Single(destinations.Views));
            Assert.Equal("dbo.[Belopp.År]", Assert.Single(destinations.Tables));

            var wrong = SystemFor("Wrong") with { ExpectedDatabase = "Elsewhere", ConnectionEnv = key };
            var mismatch = await Assert.ThrowsAsync<InvalidOperationException>(() => SqlModuleExport.SyncAsync(root, Settings(source, wrong)));
            Assert.Equal("Check the configured source database for Wrong.", mismatch.Message);
            Assert.True(string.IsNullOrWhiteSpace(File.ReadAllText(file)));
            var reference = SystemFor("Reference") with { ImportTransforms = false, GenerateDataQuality = false };
            Assert.Equal(1, await SqlModuleExport.SyncAsync(root, Settings(source, reference), default));
            Assert.Equal(string.Join(Environment.NewLine, "", "SET ANSI_NULLS ON", "GO", "SET QUOTED_IDENTIFIER OFF", "GO",
                "CREATE VIEW [dbo].[Försäljning] AS SELECT N'ÅÄÖ  ' AS [note]", "GO", "", ""), File.ReadAllText(file));
            var view = Assert.Single(SqlModules.Split(root, Settings(source, reference)));
            var sql = File.ReadAllText(view.FilePath);
            Assert.Contains("SET QUOTED_IDENTIFIER OFF", sql);
            Assert.Contains("CREATE VIEW [dbo].[Försäljning] AS SELECT N'ÅÄÖ  ' AS [note]", sql);
            Assert.False(File.Exists(Path.Combine(root, "Reference-Views.txt")));
            await SqlModuleExport.SyncAsync(root, Settings(source), default, includeDataQualityViews: true);
            Assert.Equal(2, SqlModules.Split(root, Settings(source)).Count);
        }
        finally
        {
            Environment.SetEnvironmentVariable(key, null);
            catalog.ChangeDatabase("master");
            await Execute($"DROP DATABASE [{key}]");
        }
    }

    public void Dispose() => Directory.Delete(root, recursive: true);
}
