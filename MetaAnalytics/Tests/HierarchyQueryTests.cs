using MetaAnalytics.Core;
using MetaAnalytics.Script;
using MetaAnalytics.Script.Analysis.Query;

namespace MetaAnalytics.Tests;

public sealed class HierarchyQueryTests
{
    private static MetaAnalyticsModel Model()
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, """
            analysis Trial
            role employee: Employee
            organisation = hierarchy employee under employee.manager
            managerId = one(ancestors(employee, 1))
            directReports = descendants(employee, 1)
            """);
        return model;
    }

    private static AnalysisData Staff(int current, params object?[][] rows) =>
        new AnalysisData().Table("staff", "id manager", rows).Role("employee", "staff").At("employee", current);

    private static void SameCells(AnalysisQuery expected, AnalysisQuery actual)
    {
        Assert.Equal(expected.Dax(), actual.Dax());
        Assert.Equal(expected.Mdx("Trial"), actual.Mdx("Trial"));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(20)]
    public void OneLinkAndTransitiveNavigationAgreeInAShallowForest(int current)
    {
        var model = Model();
        var data = Staff(current, [10, null], [20, 10], [30, 10], [40, null]);
        SameCells(AnalysisQuery.Select(model, data, "one(ancestors(employee))", "count(descendants(employee))"),
            AnalysisQuery.Select(model, data, "managerId", "count(directReports)"));
    }

    [Theory]
    [InlineData("ancestors", 30)]
    [InlineData("descendants", 10)]
    public void SecondGenerationLowersSeparatelyAndBeyondTheHeightLowersToEmpty(string relation, int current)
    {
        var model = Model();
        var data = Staff(current, [10, null], [20, 10], [30, 20]).Table("nobody", "id");
        AnalysisQuery Read(string suffix) =>
            AnalysisQuery.Select(model, data, $"one({relation}(employee{suffix}))");
        var second = Read(", 2");
        foreach (var other in new[] { Read(", 1"), Read("") })
        {
            Assert.NotEqual(other.Dax(), second.Dax());
            Assert.NotEqual(other.Mdx("Trial"), second.Mdx("Trial"));
        }
        SameCells(AnalysisQuery.Select(model, data, "one(nobody)"), Read(", 2147483647"));
    }

    [Theory]
    [InlineData("ancestors(employee, 0)")]
    [InlineData("descendants(employee, -1)")]
    [InlineData("ancestors(employee, 1.5)")]
    [InlineData("descendants(employee, 1 + 1)")]
    [InlineData("ancestors(employee, distance: 1)")]
    [InlineData("siblings(employee, 1)")]
    public void DirectQueriesAlsoValidateTheDistance(string expression)
    {
        var model = Model();
        var data = Staff(20, [10, null], [20, 10]);
        Assert.Throws<InvalidOperationException>(() => AnalysisQuery.Select(model, data, $"count({expression})"));
    }
}
