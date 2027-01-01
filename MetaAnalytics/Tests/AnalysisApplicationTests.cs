using Meta.Operations.Domain;
using Meta.Surfaces.CSharp;
using Meta.Surfaces.Xml;
using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisApplicationTests
{
    private const string Flights = """
        model Travel
        stored {
            domain Airport(key AirportID: Int32)
            source Flight(key id: Int32, Origin: Int32, Destination: Int32, Passengers: Int64)
            passengers = sum(Flight.Passengers)
        }
        role airport: Airport
        input passengers: Number
        show passengers by airport
        """;

    private readonly AnalyticsScriptService script = new();
    private readonly MetaAnalyticsWorkspaceBinding binding = new();

    private MetaAnalyticsModel Parse(string text)
    {
        var m = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(m, text);
        return m;
    }

    private MetaAnalyticsModel Reload(string text)
    {
        var model = Parse(text);
        var contract = AnalyticsModels.LoadContract();
        var original = binding.Write(model, contract);
        var directory = Path.Combine(Path.GetTempPath(), "role-map-" + Guid.NewGuid().ToString("N"));
        try
        {
            TypedWorkspaceXmlSerializer.Save(model, directory, contract, binding);
            var xml = TypedWorkspaceXmlSerializer.Load<MetaAnalyticsModel>(directory, binding, searchUpward: false);
            var saved = binding.Write(xml, contract);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, saved));
            var cs = MetaCSharpReader.Read(MetaCSharpWriter.Write(saved));
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, cs));
            var exported = script.ExportCode(binding.Read(cs));
            var fresh = Parse(exported);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, binding.Write(fresh, contract)));
            Assert.Equal(exported, script.ExportCode(fresh));
            return fresh;
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [Theory]
    [InlineData("via Flight.Origin", "Origin")]
    [InlineData("via Flight.Destination", "Destination")]
    [InlineData("independent", null)]
    [InlineData("unresolved", null)]
    public void TheApplicationChoosesTheRouteAfterReimport(string clause, string? field)
    {
        var app = "apply airport " + clause;
        var model = Reload(Flights + "\n" + app);
        Assert.Contains(app, script.ExportCode(model));
        var input = binding.Write(model, AnalyticsModels.LoadContract());
        if (clause == "unresolved")
        {
            Assert.Contains("unresolved", Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(input)).Message);
            return;
        }
        var result = AnalysisConversion.Project(input);
        var derived = binding.Read(result.Measures);
        Assert.Single(result.Reports);
        if (field == null) Assert.Empty(derived.RelationshipList);
        else Assert.Equal(field, Assert.Single(derived.RelationshipList).FromAttribute.Name);
        Assert.Empty(model.RelationshipList);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(input, binding.Write(model, input.Model)));
        Assert.Throws<InvalidOperationException>(() =>
            AnalysisConversion.Project(input, new([], [new("airport","Other")])));
    }

    [Theory]
    [InlineData("via Flight.Origin unknown -1")]
    [InlineData("via Flight.Destination unknown 0")]
    public void ADeclaredFallbackSurvivesWithoutData(string clause)
    {
        var app = "apply airport " + clause;
        Assert.Contains(app, script.ExportCode(Reload(Flights + "\n" + app)));
    }

    [Fact]
    public void ResolutionIsExplicitAndSurvivesFurtherDeclarations()
    {
        var saved = Reload(Flights + "\napply airport unresolved");
        script.ImportCode(saved, "model Travel\napply airport via Flight.Destination");
        script.ImportCode(saved, "model Travel\nshow passengers by airport");
        var before = script.ExportCode(saved);
        Assert.Contains("apply airport via Flight.Destination", before);
        Assert.DoesNotContain("unresolved", before);
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(saved, "model Travel\napply airport independent"));
        Assert.Equal(before, script.ExportCode(saved));
        var projection = AnalysisConversion.Project(binding.Write(Reload(before), AnalyticsModels.LoadContract()));
        Assert.Equal(2, projection.Reports.Count);
        Assert.Equal("Destination", Assert.Single(binding.Read(projection.Measures).RelationshipList).FromAttribute.Name);
    }

    [Fact]
    public void MissingOrContradictoryIntentIsNeverFilledInOnRead()
    {
        var model = Parse(Flights + "\napply airport via Flight.Origin");
        model.AnalysisStrictReferenceList.Clear();
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
        model = Parse(Flights + "\napply airport via Flight.Origin unknown 0");
        model.AnalysisStrictReferenceList.Add(new() { Id = "duplicate", AnalysisRoleRoute = model.AnalysisRoleRouteList.Single() });
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
        model = Parse(Flights + "\napply airport independent");
        model.AnalysisIndependentRoleList.Clear();
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
        model = Parse(Flights + "\napply airport unresolved");
        model.AnalysisRoleMapList.Clear();
        Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
    }

    [Theory]
    [InlineData("")]
    [InlineData("A\u2028B\u0085C\u2029D")]
    [InlineData("  Å \"B\" 東京  ")]
    public void TextFallbackIsAnExactMemberKey(string value)
    {
        var quoted = "\"" + value.Replace("\"", "\"\"") + "\"";
        var model = Reload(Flights.Replace("Int32", "Text") + "\napply airport via Flight.Origin unknown " + quoted);
        Assert.Equal(value, Assert.Single(model.AnalysisUnknownTextKeyList).KeyValue);
    }

    [Fact]
    public void EachSourceHasItsOwnPolicyAndOnlyOneRoutePerRole()
    {
        var source = Flights.Replace("passengers =", "source Transfer(key id: Int32, Hub: Int32)\n    passengers =");
        var text = source + "\napply airport via Transfer.Hub unknown 0, Flight.Destination";
        var model = Reload(text);
        Assert.Equal("Hub", model.AnalysisUnknownIntegerKeyList.Single().AnalysisRoleRoute.Attribute.Name);
        Assert.Equal("Destination", model.AnalysisStrictReferenceList.Single().AnalysisRoleRoute.Attribute.Name);
        Assert.Throws<InvalidOperationException>(() => Parse(text.Replace("role airport:", "role other: Airport\nrole airport:")));
    }

    [Fact]
    public void NormalizingAReferenceNeverReplacesTheRawObservation()
    {
        var m = Reload(Flights + "\napply airport via Flight.Origin unknown 0");
        var graph = binding.Write(m, AnalyticsModels.LoadContract());
        Assert.Throws<InvalidOperationException>(() => AnalysisConversion.Project(graph));
        var app = AnalysisConversion.ProjectSqlServer(graph);
        var derived = binding.Read(app.Projection.Measures);
        var normalized = Assert.Single(derived.RelationshipList).FromAttribute;
        Assert.NotEqual("Origin", normalized.Name);
        Assert.Equal("true", normalized.IsHidden);
        Assert.Contains(derived.AttributeList, a => a.Table == normalized.Table && a.Name == "Origin");
        var query = app.Partition("dbo", "Flight", ["Origin", normalized.Name]);
        Assert.Contains("f.[Origin]", query);
        Assert.Contains("AS [" + normalized.Name + "]", query);
        Assert.DoesNotContain(normalized.Name, script.ExportCode(m));
    }

    [Fact]
    public void AnIndependentDomainRetainsItsCalendar()
    {
        var m = Reload("""
            model Diary
            stored {
                domain Dates(key Day: Date, Month: Int32, Year: Int32)
                role d: Dates
                calendar fiscal on d (Year, Month, Day)
                source Sales(key id: Int32, amount: Decimal)
                value = sum(Sales.amount)
            }
            role day: Dates
            show value by day
            apply day independent
            """);
        Assert.Equal("fiscal", m.HierarchyList.Single().Name);
    }

    [Theory]
    [InlineData("independent")]
    [InlineData("via Flight.Origin")]
    public void ExtensionCannotIntroduceAnUnrequestedPath(string choice)
    {
        var model = Parse(Flights + "\napply airport " + choice);
        var before = script.ExportCode(model);
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, """
            model Travel
            stored {
                role a: Airport
                source Extra(key id: Int32, Hub: Airport, n: Int64) by a = Hub
                more = sum(Extra.n)
            }
            """));
        Assert.Equal(before, script.ExportCode(model));
        Assert.Single(AnalysisConversion.Project(binding.Write(model, AnalyticsModels.LoadContract())).Reports);
    }

    [Theory]
    [InlineData("apply airport via Flight.Missing")]
    [InlineData("apply airport via Airport.AirportID")]
    [InlineData("apply airport via Flight.Origin, Flight.Destination")]
    [InlineData("apply airport independent\napply airport unresolved")]
    [InlineData("apply airport via Flight.Origin unknown \"0\"")]
    [InlineData("apply airport via Flight.Origin unknown 2147483648")]
    [InlineData("apply other via Flight.Origin")]
    public void InvalidApplicationLeavesNoPartialModel(string clause)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, Flights + "\n" + clause));
        Assert.Empty(model.TableList);
        Assert.Empty(model.AnalysisProgramList);
    }
}
