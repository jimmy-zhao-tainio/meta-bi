using MetaDataQuality.Core.Application;

namespace MetaDataQuality.Tests;

public sealed class DestinationSuggestionTests
{
    [Fact]
    public void RanksSuffixConventionsByHowManyTablesTheyResolveInTheSameSchema()
    {
        var catalog = new DestinationCatalog(
            ["sales.Orders_Load", "sales.Items_Load", "sales.Price Lists_load", "sales.Warehouses_Load", "sales.Missing_Load"],
            ["sales.Orders_Active", "sales.Items_Active", "sales.[Price Lists_Active]", "sales.Items", "sales.Warehouses",
             "sales.[Price Lists_History]", "other.Missing", "other.Missing_Active"]);

        Assert.Equal(new[]
        {
            new SuffixSuggestion("_Load", "_Active", 3),
            new SuffixSuggestion("_Load", "", 2)
        }, DestinationSuggestions.Propose(catalog));
    }

    [Fact]
    public void RecognizesWordBoundariesWithoutPairingUnrelatedNamesOrSuggestingOneOffMatches()
    {
        var catalog = new DestinationCatalog(
            ["dbo.Sales_OrderView", "dbo.Sales_TaxView", "dbo.Client_Import", "dbo.Plants", "dbo.Carts"],
            ["dbo.Sales_Order", "dbo.Sales_Tax", "dbo.Client", "dbo.Plant", "dbo.Cart"]);

        Assert.Equal(new SuffixSuggestion("View", "", 2), Assert.Single(DestinationSuggestions.Propose(catalog)));
    }
}
