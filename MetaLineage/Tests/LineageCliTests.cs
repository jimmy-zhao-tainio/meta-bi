using Meta.Integration;
using MetaBi.Tests.Common;
using MetaLineage.Core;
using Xunit;

namespace MetaLineage.Tests;

public sealed class LineageCliTests
{
    private static readonly string Orders = Path.Combine(AppContext.BaseDirectory, "OrderReporting");
    private static readonly string Stack = Path.Combine(AppContext.BaseDirectory, "AdventureWorks");

    [Fact]
    public async Task CreateProducesAnEmptyReadableLineageWorkspace()
    {
        var path = Path.Combine(Path.GetTempPath(), "MetaLineage.Tests", Guid.NewGuid().ToString("N"));
        try
        {
            Run($"create --xml \"{path}\"");
            var model = await LineageWorkspace.LoadAsync(path);
            Assert.Empty(model.Workspaces);
            Assert.Empty(model.Derivations);
        }
        finally
        {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        }
    }

    [Fact]
    public void InspectDisambiguatesSameNamedRowsetsByWorkspace()
    {
        var result = CliTestRunner.RunStandardCli("meta-lineage", $"inspect --workspace \"{Orders}\" --rowset \"Sales Orders\"");
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains("Ambiguous", result.Output);

        var selected = Run($"inspect --workspace \"{Orders}\" --in tabular --rowset \"Sales Orders\" --ids");
        Assert.Contains("[tabular-sales/TotalDue]", selected);
        Assert.DoesNotContain("[sales/TotalDue]", selected);
    }

    [Fact]
    public void SourcesAndTargetsFollowTheSameValueContributions()
    {
        var sources = Run($"sources --workspace \"{Orders}\" --rowset T --value x --derivation load-t");
        Assert.Equal("T.x\n├── M.y\n└── K.z", sources.ReplaceLineEndings("\n").TrimEnd());

        var targets = Run($"targets --workspace \"{Orders}\" --value K.z");
        Assert.Equal("K.z\n└── T.x", targets.ReplaceLineEndings("\n").TrimEnd());
        var detailed = Run($"targets --workspace \"{Orders}\" --value K.z --ids");
        Assert.Contains("Relational example [relational] / T.x [T.x] (input as k)", detailed);
        Assert.Contains("[load-t]", detailed);
    }

    [Fact]
    public async Task SameNamedItemsAreQualifiedEvenAtTheDepthLimit()
    {
        var path = Path.Combine(Path.GetTempPath(), "MetaLineage.Tests", Guid.NewGuid().ToString("N"));
        try
        {
            var state = await TypedWorkspaceModelMapper.LoadStateAsync(Orders);
            var model = LineageWorkspace.Binding.Read(state);
            model.Rowsets["orders"].Name = "Sales Orders";
            await TypedWorkspaceModelMapper.CreateAsync(model, state.Model, LineageWorkspace.Binding, path, "xml");
            var sources = Run($"sources --workspace \"{path}\" --rowset tabular-sales");
            Assert.Equal("AdventureWorks Tabular / Sales Orders\n└── AdventureWorks warehouse / Sales Orders",
                sources.ReplaceLineEndings("\n").TrimEnd());
        }
        finally
        {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        }
    }

    [Fact]
    public void SelfJoinPreservesBothRolesAndSeparatesControlsFromContributors()
    {
        var selection = $"--workspace \"{Orders}\" --value T.x --derivation load-parent-ratio";
        var sources = Run($"sources {selection}");
        Assert.Contains("as child", sources);
        Assert.Contains("as parent", sources);
        var targets = Run($"targets --workspace \"{Orders}\" --value M.y --derivation load-parent-ratio");
        Assert.Contains("T.x (input as child)", targets);
        Assert.Contains("T.x (input as parent)", targets);
        Assert.DoesNotContain("K.z", sources);
        Assert.DoesNotContain("ParentKey", sources);
        Assert.DoesNotContain("IsActive", sources);

        var explanation = Run($"explain {selection}");
        Assert.Contains("Calculation", explanation);
        Assert.Contains("Match", explanation);
        Assert.Contains("M.ParentKey", explanation);
        Assert.Contains("Filter", explanation);
        Assert.Contains("M.IsActive", explanation);
    }

    [Fact]
    public void EvidenceIsScopedToTheSelectedAttribute()
    {
        var explanation = Run($"explain --workspace \"{Orders}\" --value tabular-sales/TotalDue --evidence");
        Assert.Contains("SalesOrders_TotalDue", explanation);
        Assert.DoesNotContain("SalesOrders_CustomerKey", explanation);
    }

    [Fact]
    public void RowsetsIncludeMeasurePopulationsAndKeepTheDateRoleSeparate()
    {
        var sources = Run($"sources --workspace \"{Orders}\" --rowset cube/by-ship-month --ids");
        Assert.Contains("[cube/dates]", sources);
        Assert.Contains("[cube/orders]", sources);

        var evaluation = Run($"explain --workspace \"{Orders}\" --value cube/result");
        Assert.Contains("Date as Ship Date at Day", evaluation);
        Assert.DoesNotContain("Order Date", evaluation);

        var count = Run($"explain --workspace \"{Orders}\" --value cube/count");
        Assert.Contains("Row count", count);
        Assert.Contains("Population  Role-playing dates example / Orders", count);
        Assert.Contains("underlying partition source is unknown", count);
        Assert.DoesNotContain("Date", count);
    }

    [Fact]
    public void ReverseTraceFollowsTheRealizedMeasureAndAppliesTheWriterOnlyAtTheFirstStep()
    {
        var trace = Run($"targets --workspace \"{Orders}\" --value orders/TotalDue --derivation partition --depth 4 --ids");
        Assert.Contains("[tabular-average]", trace);
        Assert.DoesNotContain("[average-order]", trace);
        Assert.Contains("[query-amount]", trace);
        Assert.Contains("[OrderSummary.Amount]", trace);
    }

    [Theory]
    [InlineData("sources", "selection")]
    [InlineData("targets --rowset M --depth 0", "depth")]
    [InlineData("explain --rowset T --value K.z", "K.z")]
    [InlineData("sources --value T.x --derivation partition", "partition")]
    public void RejectsIncompleteOrConflictingRequests(string command, string reason)
    {
        var result = CliTestRunner.RunStandardCli("meta-lineage", $"{command} --workspace \"{Orders}\"");
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(reason, result.Output);
    }

    [Fact]
    public void SelfReadIsShownWithoutExpandingTheSameRowsetAgain()
    {
        const string rowset = "dbo.HS_SalesOrderHeader_SalesOrderHeader";
        var trace = Run($"sources --workspace \"{Stack}\" --rowset {rowset} --depth 8");
        Assert.Contains("Sales.SalesOrderHeader", trace);
        Assert.Single(trace.Split('\n'), line => line.Contains($"{rowset} as existing"));
        Assert.Single(trace.Split('\n'), line => line.Contains("dbo.H_SalesOrderHeader as existing"));
        Assert.Equal(6, trace.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        var detailed = Run($"sources --workspace \"{Stack}\" --rowset {rowset} --depth 8 --ids");
        Assert.Contains("as existing", detailed);
        Assert.Contains("AdventureWorks2022 [", detailed);
    }

    [Fact]
    public void DepthControlsHowFarTheTabularMeasureTracesThroughTheWarehouse()
    {
        var command = $"sources --workspace \"{Stack}\" --in \"AdventureWorks Sales (Tabular)\" --value \"Average Order Value\"";
        Assert.DoesNotContain("Sales.SalesOrderHeader.TotalDue", Run(command));
        var trace = Run($"{command} --depth 8");
        Assert.Equal("""
            Average Order Value
            └── Sales Orders.Total Due Value
                └── dw.Fact_SalesOrder.TotalDue
                    └── dbo.BHS_SalesOrder_SalesOrderHeader.TotalDue
                        └── dbo.HS_SalesOrderHeader_SalesOrderHeader.TotalDue
                            └── Sales.SalesOrderHeader.TotalDue
            """.ReplaceLineEndings("\n"), trace.ReplaceLineEndings("\n").TrimEnd());
        var detailed = Run($"{command} --depth 3 --ids");
        Assert.Contains("AdventureWorks Sales (Tabular) [", detailed);
        Assert.Contains("as source", detailed);
        Assert.Contains("Fact_SalesOrder (MERGE UPDATE)", detailed);
        Assert.Contains("Fact_SalesOrder (MERGE INSERT)", detailed);
    }

    [Fact]
    public void RuntimeValuesAndLiteralLabelsExplainTheirActualInputs()
    {
        var audit = Run($"sources --workspace \"{Stack}\" --rowset dw.Fact_SalesOrder --value AuditId");
        Assert.Contains("Session context  [MetaPipeline.AuditId]", audit);
        Assert.DoesNotContain("Generated value", audit);
        var label = Run($"sources --workspace \"{Stack}\" --rowset dw.Dim_Date --value MonthName");
        Assert.Contains("Selected by", label);
        Assert.Contains("SalesOrderHeader.OrderDate", label);
        Assert.Contains("SalesPersonQuota.QuotaDate", label);
        Assert.DoesNotContain("No contributing inputs", label);

        var detail = Run($"explain --workspace \"{Stack}\" --rowset dw.Fact_SalesOrder --value InsertDateTime2 --evidence");
        Assert.Contains("MetaPipeline.TaskStartedAtUtc", detail);
        Assert.Contains("Evidence  FunctionCall", detail);
        Assert.Contains("Target match  target.SalesOrderID", detail);
    }

    private static string Run(string arguments)
    {
        var result = CliTestRunner.RunStandardCli("meta-lineage", arguments,
            standardOutputEncoding: System.Text.Encoding.UTF8);
        Assert.True(result.ExitCode == 0, result.Output);
        return result.Output;
    }
}
