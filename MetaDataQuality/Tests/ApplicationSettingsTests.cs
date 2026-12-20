using Meta.Integration;
using Meta.Operations;
using Meta.Operations.Domain;
using Meta.Surfaces;
using MetaBi.Tests.Common;
using MetaDataQuality.Core.Application;
using MetaDataQuality.SqlServer;
using Microsoft.Data.SqlClient;

namespace MetaDataQuality.Tests;

public sealed class ApplicationSettingsTests
{
    private static string Template => Path.Combine(CliTestRunner.FindRepositoryRoot(),
        "MetaDataQuality", "Workspaces", "MetaDataQualityApplication");

    [Fact]
    public void TemplateSeparatesSchemaImportTransformImportAndCheckGeneration()
    {
        var settings = ApplicationSettings.Load(Template);
        Assert.Equal(4, settings.DqParallelism);
        Assert.Equal(1800, settings.DqCheckTimeoutSeconds);
        Assert.Equal(120, settings.DqDeployTimeoutSeconds);
        Assert.Equal(new[] { "Reference", "Sales" }, settings.Systems.Select(s => s.Key));
        Assert.False(settings.Systems[0].ImportTransforms);
        Assert.False(settings.Systems[0].GenerateDataQuality);
        var sales = settings.Systems[1];
        Assert.True(sales.ImportTransforms);
        Assert.True(sales.GenerateDataQuality);
        Assert.Equal(new[] { "Sales", "Reference" }, sales.SourceSystems);
        Assert.Equal("DQ_SALES_SQL", sales.ConnectionEnv);
        Assert.Equal(new TargetMapping(@"^(dbo\.Summary.+)_LoadView$", "$1"), sales.TargetMappings[0]);
        Assert.Equal(new TargetMapping(@"^(.+)_LoadView$", "${1}_Live"), sales.TargetMappings[1]);
    }

    [Fact]
    public void DatabaseSelectionAndMappingEditsRoundTripThroughTheApplicationWorkspace()
    {
        var root = Directory.CreateTempSubdirectory("quality-settings-");
        try
        {
            var settings = ApplicationSettings.Load(Template).ForDatabases(["Sales feed", "System1"], ["Lookup"]);
            var path = DataQualityApplication.Create(Path.Combine(AppContext.BaseDirectory, "DataQuality"),
                Path.Combine(root.FullName, "Site"), settings);
            var sales = settings.FindImportSystem("Sales feed");
            Assert.Equal("System2", sales.Key);
            Assert.Equal(new[] { "System2", "System1", "Lookup" }, sales.SourceSystems);
            Assert.Throws<InvalidOperationException>(() => settings.FindImportSystem("Lookup"));
            var mapping = TargetMapping.ForSuffix("_Load", "_Current");
            ApplicationSettings Edit(ApplicationSettings current) => current.WithMappings(sales.Key, [mapping], ["ProcessedAt"]);
            using (DataQualityApplication.Lock(path))
                Assert.Throws<InvalidOperationException>(() => DataQualityApplication.UpdateMappings(path, Edit));
            Assert.Equal(MappingUpdate.Cancelled, DataQualityApplication.UpdateMappings(path, _ => null));
            Assert.Equal(MappingUpdate.Saved, DataQualityApplication.UpdateMappings(path, s => Edit(s) with { DqParallelism = 1 }));
            Assert.Equal(MappingUpdate.Unchanged, DataQualityApplication.UpdateMappings(path, Edit));
            Assert.Single(Directory.GetDirectories(Path.Combine(path, "TestRuns"), "*_mapping"));
            Assert.Empty(sales.TargetMappings);

            var saved = DataQualityApplication.LoadSettings(path);
            Assert.Equal(settings.DqParallelism, saved.DqParallelism);
            Assert.Same(saved, saved.WithMappings(sales.Key, [mapping], ["ProcessedAt"]));
            Assert.Equal("ProcessedAt", Assert.Single(saved.FindImportSystem(sales.Key).IgnoreTargetColumnsIfPresent));
            var catalog = new DestinationCatalog(["dbo.Orders_Load"], ["dbo.Orders_Current"]);
            var preview = catalog.Preview(saved.FindImportSystem("Sales feed").TargetMappings);
            Assert.Equal(new DestinationMatch("dbo.Orders_Load", "dbo.Orders_Current", true, 0), Assert.Single(preview.Matches));
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public async Task MappingEditPreservesUnrelatedRecordsAndAuthoredIdentities()
    {
        var root = Directory.CreateTempSubdirectory("quality-settings-");
        try
        {
            var path = Path.Combine(root.FullName, DataQualityApplication.Configuration);
            var expected = InMemoryOperations.ApplyBatch(await TypedWorkspaceModelMapper.LoadStateAsync(Template),
            [
                new Operation.RenameRecord("TransformImport", "Sales", "orders-import"),
                new Operation.RenameRecord("TargetMapping", "Sales:1", "summary"),
            ]);
            await WorkspaceSurface.CreateAsync(expected, path, "xml");

            var changed = new TargetMapping(@"^(.+)_Load$", " $1_Å ");
            Assert.Equal(MappingUpdate.Saved, DataQualityApplication.UpdateMappings(root.FullName, current =>
                current.WithMappings("Sales", [changed, current.FindImportSystem("Sales").TargetMappings[1]], [])));

            var row = expected.Instance.RecordsByEntity["TargetMapping"].Single(r => r.Id == "summary");
            row.Values["Pattern"] = changed.Pattern;
            row.Values["Replacement"] = changed.Replacement;
            var reloaded = await TypedWorkspaceModelMapper.LoadStateAsync(path);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, reloaded));
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public async Task MappingEditorRejectsAConcurrentWorkspaceEdit()
    {
        var root = Directory.CreateTempSubdirectory("quality-settings-");
        try
        {
            var path = Path.Combine(root.FullName, DataQualityApplication.Configuration);
            var original = await TypedWorkspaceModelMapper.LoadStateAsync(Template);
            await WorkspaceSurface.CreateAsync(original, path, "xml");
            await using var other = await WorkspaceSurface.OpenAsync(path);
            Assert.Throws<WorkspaceConflictException>(() => DataQualityApplication.UpdateMappings(root.FullName, current =>
            {
                other.ExecuteAsync([new Operation.SetProperty("Application", "default", "Parallelism", "7")])
                    .GetAwaiter().GetResult();
                return current.WithMappings("Sales", [TargetMapping.ForSuffix("_Import")], []);
            }));

            original.Instance.RecordsByEntity["Application"].Single().Values["Parallelism"] = "7";
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, await TypedWorkspaceModelMapper.LoadStateAsync(path)));
            Assert.Empty(Directory.GetDirectories(Path.Combine(root.FullName, "TestRuns"), "*_mapping"));
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public void LocalWindowsAuthenticationRoundTripsWithoutAnEnvironmentVariable()
    {
        var root = Directory.CreateTempSubdirectory("quality-settings-");
        try
        {
            const string name = "Månad's report;Server=other";
            var destination = Path.Combine(root.FullName, "Settings");
            var template = ApplicationSettings.Load(Template);
            var local = template.Systems[0] with
            {
                SystemName = name, ExpectedDatabase = name, ConnectionEnv = null, LocalWindowsAuthentication = true
            };
            (template with { Systems = [local, template.Systems[1]] }).Save(Template, destination);
            var loaded = ApplicationSettings.Load(destination);
            var system = Assert.Single(loaded.Systems, s => s.LocalWindowsAuthentication);
            Assert.False(system.ImportTransforms);
            Assert.Null(system.ConnectionEnv);
            Assert.Equal(name, system.ExpectedDatabase);
            var connection = new SqlConnectionStringBuilder(SqlCheckSource.FromSystem(system).GetConnectionString());
            Assert.Equal(".", connection.DataSource);
            Assert.Equal(name, connection.InitialCatalog);
            Assert.True(connection.IntegratedSecurity);
            Assert.Empty(connection.UserID);
            Assert.Empty(connection.Password);
            Assert.Equal("DQ_SALES_SQL", loaded.Systems[1].ConnectionEnv);
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public async Task ConfigurationRoundTripsOrderedMappingsAndSourceReferencesWithoutCredentials()
    {
        var root = Directory.CreateTempSubdirectory("quality-settings-");
        try
        {
            var destination = Path.Combine(root.FullName, "DataQuality.MetaDataQualityApplication");
            var mappings = Enumerable.Range(1, 12).Select(i => new TargetMapping($"^(.*)_Load{i}$", i == 1 ? "" : $" $1 {i} ")).ToArray();
            var settings = new ApplicationSettings(3, 42, 0,
            [
                new QualitySystem("Z", "Månad's report", "Månad's report", "DQ_SAMPLE_SQL", "Lön", true, false, true,
                    ["Z", "Source", "Archive"], mappings, ["Översikt", "A & B"]),
                new QualitySystem("Source", "Source", null, null, "dbo", true, true, false, ["Source"], [], []),
                new QualitySystem("Archive", "Archive", null, null, "dbo", false, false, false, ["Archive"], [], [])
            ]);
            settings.Save(Template, destination);
            var loaded = ApplicationSettings.Load(destination);
            Assert.Equal(3, loaded.DqParallelism);
            Assert.Equal(42, loaded.DqCheckTimeoutSeconds);
            Assert.Equal(0, loaded.DqDeployTimeoutSeconds);
            Assert.Equal(new[] { "Z", "Source", "Archive" }, loaded.Systems.Select(s => s.Key));
            Assert.Equal(new[] { "Z", "Source" }, loaded.Systems.Where(s => s.ImportTransforms).Select(s => s.Key));
            var system = Assert.Single(loaded.Systems, s => s.GenerateDataQuality);
            Assert.Equal("Z", system.Key);
            Assert.Equal("Månad's report", system.SystemName);
            Assert.Equal("Månad's report", system.ExpectedDatabase);
            Assert.Equal("DQ_SAMPLE_SQL", system.ConnectionEnv);
            Assert.Equal("Lön", system.DefaultSchema);
            Assert.Equal(new[] { "Z", "Source", "Archive" }, system.SourceSystems);
            Assert.Equal(mappings, system.TargetMappings);
            Assert.Equal(new[] { "Översikt", "A & B" }, system.IgnoreTargetColumnsIfPresent);
            Assert.True(loaded.Systems[1].AllowEmptyTransforms);
            Assert.Null(loaded.Systems[1].ConnectionEnv);
            Assert.Null(loaded.Systems[1].ExpectedDatabase);
            var workspace = await TypedWorkspaceModelMapper.LoadStateAsync(destination);
            Assert.Equal("MetaDataQualityApplication", workspace.Model.Name);
            Assert.DoesNotContain(workspace.Model.Entities.SelectMany(e => e.Properties), p => p.Name == "ConnectionString");
            Assert.Equal(2, workspace.Instance.RecordsByEntity["SourceSystem"].Count);
            Assert.Equal(11, workspace.Instance.RecordsByEntity["TargetMapping"].Count(m => m.RelationshipIds.ContainsKey("PreviousMappingId")));
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public async Task MappingOrderCannotBeAmbiguous()
    {
        var root = Directory.CreateTempSubdirectory("quality-settings-");
        try
        {
            var state = await TypedWorkspaceModelMapper.LoadStateAsync(Template);
            foreach (var mapping in state.Instance.RecordsByEntity["TargetMapping"])
                mapping.RelationshipIds.Remove("PreviousMappingId");
            var path = Path.Combine(root.FullName, "Ambiguous");
            await WorkspaceSurface.CreateAsync(state, path, "xml");
            var error = Assert.Throws<InvalidOperationException>(() => ApplicationSettings.Load(path));
            Assert.Contains("PreviousMappingId", error.Message);
        }
        finally { root.Delete(recursive: true); }
    }

    [Fact]
    public void InvalidConfigurationFailsBeforeWriting()
    {
        var settings = ApplicationSettings.Load(Template);
        Assert.Throws<InvalidOperationException>(() => settings.ForDatabases(["Sales", "Other"], [], connectionEnv: "SALES_SQL"));
        Assert.Throws<InvalidOperationException>(() => settings.WithMappings("Sales", [], ["ProcessedAt"]));
        var sales = settings.Systems[1] with { SourceSystems = ["Sales"] };
        void Reject(QualitySystem system) =>
            Assert.Throws<InvalidOperationException>(() => (settings with { Systems = [system] }).Validate());
        Reject(sales with { Key = "Corpus", SourceSystems = [] });
        Reject(sales with { Key = "../outside", SourceSystems = [] });
        Reject(sales with { ConnectionEnv = "Server=example;Database=sales" });
        Reject(sales with { ConnectionEnv = "META_DQ_SQL_SALES" });
        Reject(sales with { LocalWindowsAuthentication = true, ExpectedDatabase = "SalesDb" });
        Reject(sales with { LocalWindowsAuthentication = true, ExpectedDatabase = null, ConnectionEnv = null });
        Assert.Throws<InvalidOperationException>(() => SqlCheckSource.FromSystem(sales with { ConnectionEnv = null }));
        Reject(sales with { SourceSystems = ["Missing"] });
        Reject(sales with { TargetMappings = [new TargetMapping("[", "$1")] });
        Reject(sales with { ExpectedDatabase = new string('x', 129) });
        Reject(sales with { ImportTransforms = false, TargetMappings = [] });
        Assert.Throws<InvalidOperationException>(() => (settings with { DqParallelism = 0 }).Validate());
        Assert.Throws<InvalidOperationException>(() => (settings with { DqCheckTimeoutSeconds = 0 }).Validate());
        Assert.Throws<InvalidOperationException>(() => (settings with { DqDeployTimeoutSeconds = -1 }).Validate());
    }
}
