using Meta.Operations.Domain;
using MetaAnalytics.Script;
using MetaAnalytics.Core;

namespace MetaAnalytics.Tests;

public sealed class ScriptPeerTests
{
    private readonly AnalyticsScriptService script = new();

    private const string Peers = """
        model Peers
        stored {
            domain Shop(key code: Int64, name: Text)
            role shop: Shop
            source lines(key id: Int64, code: Shop, amount: Decimal?)
                by shop = code
            sales = sum(known(lines.amount))
            score by shop = if count(lines) = 0 then 0 else sales
            market = mean(known(score by shop))[shop: selected]
            standing = place(score, shop, selected(shop))
        }
        """;

    [Fact]
    public void LaterRole_ReusesAnExistingCountOnlyWhileItsZeroPolicyIsIntact()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, """
            model Retail
            stored {
                domain Shop(key id: Int64)
                role shop: Shop
                source Orders(id: Shop, buyer: Int64) by shop = id
                customers = count(distinct(Orders.buyer))
            }
            """);
        const string amendment = """
            model Retail
            stored {
                role outlet: Shop
                reach by outlet = customers
                total = sum(known(reach by outlet))[outlet: selected]
            }
            """;

        var zero = Assert.Single(model.MeasureConstantList);
        zero.IntegerValue = "5";
        var before = State(model);
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, amendment));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(before, State(model)));
        zero.IntegerValue = "0";
        script.ImportCode(model, amendment);
        var raw = Assert.Single(model.MeasureArithmeticList).LeftMeasure;
        Assert.Same(raw, Assert.Single(model.KeyedMeasureSumList).KeyedMeasure.SourceMeasure);
        Assert.Contains("reach by shop = customers", script.ExportCode(model));
    }

    [Fact]
    public void UsingAnOrdinaryMeasureInARankingMustNotRestrictItToASingleShop()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var ordinary = Peers.Replace("score by shop =", "score =");
        var ex = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, ordinary));
        Assert.Contains("score by", ex.Message);
        Assert.Empty(model.AnalyticsModelList);
    }

    [Fact]
    public void SelectedPeers_ShareOneKeyedScoreAcrossBothConsumersAndRoundTrip()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Peers);

        var lines = Assert.Single(model.TableList, t => t.Name == "lines");
        var shop = Assert.Single(model.TableList, t => t.Name == "Shop");
        Assert.Same(Assert.Single(model.FactTableList).TableKind, lines.TableKind);
        Assert.Same(Assert.Single(model.DimensionTableList).TableKind, shop.TableKind);
        var binding = Assert.Single(model.RelationshipList);
        Assert.Same(lines, binding.FromTable);
        Assert.Same(shop, binding.ToTable);
        Assert.Same(Field(lines, "code"), binding.FromAttribute);
        Assert.Same(Field(shop, "code"), binding.ToAttribute);
        Assert.Equal("true", Field(lines, "id").IsKey);
        Assert.Equal("true", binding.ToAttribute.IsKey);
        Assert.Equal("meta:type:Int64", binding.FromAttribute.DataTypeId);
        Assert.Equal("meta:type:Int64", binding.ToAttribute.DataTypeId);
        Assert.Equal("meta:type:String", Field(shop, "name").DataTypeId);
        Assert.Null(binding.ExplicitFilterPath);
        Assert.Same(Assert.Single(model.RegularRelationshipList).RelationshipKind, binding.RelationshipKind);
        Assert.Same(Assert.Single(model.ManyToOneCardinalityList).RelationshipCardinality, binding.RelationshipCardinality);
        Assert.Same(Assert.Single(model.UnidirectionalCrossFilteringList).CrossFilterDirection, binding.CrossFilterDirection);

        Assert.Equal(4, model.MeasureList.Count);
        Assert.All(model.MeasureList, m => Assert.Same(lines, m.Table));
        var score = Assert.Single(model.KeyedMeasureList);
        Assert.Same(binding, score.Relationship);
        Assert.Same(Named("score"), score.Measure);
        Assert.Same(Named("sales"), score.SourceMeasure);
        Assert.Same(Field(lines, "amount"), score.SourceMeasure.SourceAttribute);
        Assert.Equal("meta:type:Decimal", Field(lines, "amount").DataTypeId);
        Assert.Equal("true", Field(lines, "amount").IsNullable);
        Assert.Same(Assert.Single(model.SumAggregateFunctionList).AggregateFunction, score.SourceMeasure.AggregateFunction);
        var mean = Assert.Single(model.KeyedMeasureAverageList);
        var rank = Assert.Single(model.KeyedMeasureRankList);
        Assert.Same(score, mean.KeyedMeasure);
        Assert.Same(score, rank.KeyedMeasure);
        Assert.Same(Named("market"), mean.Measure);
        Assert.Same(Named("standing"), rank.Measure);

        var text = script.ExportCode(model);
        var rebuilt = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(rebuilt, text);
        Assert.Equal(text, script.ExportCode(rebuilt));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(model), State(rebuilt)));

        Attribute Field(Table table, string name) => Assert.Single(model.AttributeList, a => a.Table == table && a.Name == name);
        Measure Named(string name) => Assert.Single(model.MeasureList, m => m.Name == name);
    }

    [Theory]
    [InlineData("shop")]
    [InlineData("selected")]
    [InlineData("`retail shop`")]
    public void SelectedFamily_UsesTheSameScoreAndPopulationAsTheExpandedForms(string role)
    {
        var source = Peers[..Peers.IndexOf("market =", StringComparison.Ordinal)].Replace("shop", role);
        var expanded = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(expanded, source + $"""
            total = sum(known(score by {role}))[{role}: selected]
            market = mean(known(score by {role}))[{role}: selected]
            standing = place(score, {role}, selected({role}))
            """ + "\n}");
        var compact = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(compact, source + $"""
            total = sum(known(score by selected {role}))
            market = mean(known(score by selected {role}))
            standing = place(score by selected {role})
            """ + "\n}");
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(State(expanded), State(compact)));
        var canonical = script.ExportCode(expanded);
        Assert.Equal(canonical, script.ExportCode(compact));
        Assert.Contains("total = sum(known(score by selected shop))", canonical);
        Assert.Contains("market = mean(known(score by selected shop))", canonical);
        Assert.Contains("standing = place(score by selected shop)", canonical);
    }

    [Fact]
    public void LaterRoleAlias_UsesTheSameRelationshipAndScore()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        script.ImportCode(model, Peers[..Peers.IndexOf("market =", StringComparison.Ordinal)] + "}");
        var original = Assert.Single(model.KeyedMeasureList);
        script.ImportCode(model, """
            model Peers
            stored {
                role outlet: Shop
                market = mean(known(score by outlet))[outlet: selected]
                standing = place(score, outlet, selected(outlet))
            }
            """);
        Assert.Same(original, Assert.Single(model.KeyedMeasureAverageList).KeyedMeasure);
        Assert.Same(original, Assert.Single(model.KeyedMeasureRankList).KeyedMeasure);
        Assert.Same(original.Relationship, Assert.Single(model.RelationshipList));

        var path = new ExplicitFilterPath { Id = "manual" };
        model.ExplicitFilterPathList.Add(path);
        original.Relationship.ExplicitFilterPath = path;
        var error = Assert.Throws<InvalidOperationException>(() => script.ExportCode(model));
        Assert.Contains("score", error.Message);
        Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, """
            model Peers
            stored {
                role outlet: Shop
                other = place(score, outlet, selected(outlet))
            }
            """));
        Assert.DoesNotContain(model.MeasureList, m => m.Name == "other");
    }

    [Theory]
    [InlineData("key code: Int64", "key code: Int64?")]
    [InlineData("key code: Int64", "code: Int64")]
    [InlineData("by shop = code", "by shop = id")]
    [InlineData("by shop = code", "by shop = unknown")]
    [InlineData("by shop = code", "")]
    [InlineData("code: Shop", "code: Shop?")]
    [InlineData("code: Shop", "code: String")]
    [InlineData("role shop: Shop", "role shop: Other")]
    [InlineData("sum(known(lines.amount))", "max(known(lines.amount))")]
    public void UnsupportedKeyOrSource_LeavesNoPartialGraph(string from, string to)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        var error = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, Peers.Replace(from, to)));
        Assert.Contains("Script line", error.Message);
        Assert.Empty(model.TableList);
        Assert.Empty(model.RelationshipList);
        Assert.Empty(model.MeasureList);
    }

    [Fact]
    public void Export_RejectsAnUnrepresentableActivePathEvenWithoutAPeerMeasure()
    {
        var source = TestModels.LoadSampleCommerce();
        var link = source.Relationships["relationship:sales:product"];
        link.FromAttribute.IsNullable = "true";
        var ex = Assert.Throws<InvalidOperationException>(() => script.ExportCode(source));
        Assert.Contains(link.Id, ex.Message);
    }

    [Fact]
    public void Commerce_ExportsEveryRegularKeyWithoutChangingEitherColumnType()
    {
        var source = TestModels.LoadSampleCommerce();
        var rebuilt = MetaAnalyticsModel.CreateEmpty();
        var text = script.ExportCode(source);
        script.ImportCode(rebuilt, text);
        Assert.Equal(source.RelationshipList.Count, rebuilt.RelationshipList.Count);
        foreach (var original in source.RelationshipList)
        {
            var link = Assert.Single(rebuilt.RelationshipList, r =>
                r.FromTable.Name == original.FromTable.Name && r.ToTable.Name == original.ToTable.Name);
            Assert.Equal(original.FromAttribute.Name, link.FromAttribute.Name);
            Assert.Equal(original.FromAttribute.DataTypeId, link.FromAttribute.DataTypeId);
            Assert.Equal(original.ToAttribute.Name, link.ToAttribute.Name);
            Assert.Equal(original.ToAttribute.DataTypeId, link.ToAttribute.DataTypeId);
            Assert.Equal("true", link.ToAttribute.IsKey);
        }
        Assert.Equal(text, script.ExportCode(rebuilt));
    }

    [Fact]
    public void ForwardReferences_ResolveAnExplicitScoreAgainstExistingCommerceObjects()
    {
        var model = TestModels.LoadSampleCommerce();
        var sales = Assert.Single(model.MeasureList, m => m.Name == "Sales Amount");
        var product = Assert.Single(model.RelationshipList, r => r.FromTable == sales.Table && r.ToTable.Name == "Product");
        script.ImportCode(model, """
            model `Commerce Analytics`
            stored {
                role product: Product
                standing = place(score, product, selected(product))
                market = mean(known(score by product))[product: selected]
                score by product = if count(Sales) = 0 then 0 else `Sales Amount`
            }
            """);

        var score = Assert.Single(model.KeyedMeasureList);
        Assert.Same(sales, score.SourceMeasure);
        Assert.Same(product, score.Relationship);
        Assert.Same(score, Assert.Single(model.KeyedMeasureRankList).KeyedMeasure);
        Assert.Same(score, Assert.Single(model.KeyedMeasureAverageList).KeyedMeasure);
    }

    [Theory]
    [InlineData("bad = mean(score by product)[product: selected]")]
    [InlineData("bad = mean(known(score by product))[customer: selected]")]
    [InlineData("bad = sum(known(score by product))[customer: selected]")]
    [InlineData("bad = sum(known(score by customer))[customer: selected]")]
    [InlineData("bad by product = Quantity")]
    [InlineData("bad = place(score, product, selected(customer))")]
    [InlineData("bad = place(score, customer, selected(customer))")]
    [InlineData("bad = place(score, product, invitees)")]
    [InlineData("bad = place(Quantity, product, selected(product))")]
    [InlineData("bad = mean(score by selected product)")]
    [InlineData("bad = sum(known(score by selected customer))")]
    [InlineData("bad = mean(known(score by selected product))[customer: selected]")]
    [InlineData("bad = place(score by product)")]
    [InlineData("bad = place(score by selected customer)")]
    [InlineData("bad = place(Quantity by selected product)")]
    [InlineData("bad by product = if count(Sales) = 0 then 1 else Quantity")]
    public void InvalidPeerDefinition_ReportsItsLocationWithoutAddingTheScore(string invalid)
    {
        var model = TestModels.LoadSampleCommerce();
        var original = State(model);
        var ex = Assert.Throws<InvalidOperationException>(() => script.ImportCode(model, $$"""
            model `Commerce Analytics`
            stored {
                role product: Product
                role customer: Customer
                score by product = if count(Sales) = 0 then 0 else `Sales Amount`
                {{invalid}}
            }
            """));
        Assert.Contains("line 6, column", ex.Message);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(original, State(model)));
    }

    private static InMemoryWorkspace State(MetaAnalyticsModel model) =>
        new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
}
