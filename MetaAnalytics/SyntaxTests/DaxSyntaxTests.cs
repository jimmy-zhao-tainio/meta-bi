using Meta.Operations.Domain;
using MetaAnalyticsDax;

namespace MetaAnalytics.SyntaxTests;

public sealed class DaxSyntaxTests
{
    private static void RoundTrip(MetaAnalyticsDaxModel original, bool query = false)
    {
        var text = DaxSyntax.Write(original);
        var fresh = query ? DaxSyntax.ParseQuery(text) : DaxSyntax.ParseExpression(text);
        var binding = new MetaAnalyticsDaxWorkspaceBinding();
        var contract = MetaAnalyticsDaxModels.LoadContract();
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(binding.Write(original,contract),binding.Write(fresh,contract)));
        Assert.Equal(text,DaxSyntax.Write(fresh));
    }

    [Fact]
    public void PowersBindBeforeNegationAndMembershipBeforeNot()
    {
        var syntax = DaxSyntax.ParseExpression("NOT -2 ^ 2 IN { -4, 4 } && [Units] == 0");
        var root = Assert.Single(syntax.ExpressionRootList).Expression;
        var both = Assert.Single(syntax.ConjunctionList).BinaryOperation;
        Assert.Same(root,both.Expression);
        Assert.Same(both.Right,Assert.Single(syntax.StrictEqualityList).BinaryOperation.Expression);
        var not = Assert.Single(syntax.LogicalNotList).UnaryOperation;
        Assert.Same(both.Left,not.Expression);
        var inside = Assert.Single(syntax.MembershipList).BinaryOperation;
        Assert.Same(not.Operand,inside.Expression);
        var sign = syntax.NegativeList.Single(n => n.UnaryOperation.Expression == inside.Left).UnaryOperation;
        Assert.Same(sign.Operand,Assert.Single(syntax.ExponentiationList).BinaryOperation.Expression);
        RoundTrip(syntax);
    }

    [Fact]
    public void OmittedArgumentIsARealSlotAndCanBeDistinguishedFromBlank()
    {
        var syntax = DaxSyntax.ParseExpression("RANKX(ALL('Sales'), [Sales], , DESC, DENSE)");
        var slot = Assert.Single(syntax.ArgumentList, a => a.Value == null);
        var before = Assert.Single(syntax.FieldReferenceList);
        Assert.Same(before.Expression,slot.PreviousArgument!.Value);
        Assert.Same(slot,syntax.ArgumentList.Single(a => a.PreviousArgument == slot).PreviousArgument);
        syntax.ArgumentList.Reverse();
        before.Name = "Net]Sales";
        Assert.Equal("RANKX(ALL('Sales'), [Net]]Sales], , DESC, DENSE)", DaxSyntax.Write(syntax));
        var explicitBlank = DaxSyntax.ParseExpression("RANKX(ALL('Sales'), [Sales], BLANK(), DESC, DENSE)");
        Assert.DoesNotContain(explicitBlank.ArgumentList,a => a.Value == null);
    }

    [Theory]
    [InlineData("(-2)^2 + 3 ^ (4 ^ 5) - (6 - 7)")]
    [InlineData(@"(VAR x = 2 VAR y = x + 3 RETURN x / y) * SUMX('Sales', [Net] * 'Sales'[Quantity])")]
    [InlineData(@"CALCULATE([Units], ('Season'[Year], 'Season'[Month]) IN {(2025,12), (2026,1)})")]
    [InlineData(@"FILTER('A''s table', 'A''s table'[id] < EARLIER('A''s table'[id]))")]
    [InlineData(@"WINDOW(-1, REL, 0, REL, ALLSELECTED(T), ORDERBY(T[Date], DESC BLANKS LAST), , PARTITIONBY(T[Item]))")]
    [InlineData(@"MAXX(T, T[Date].[Year]) + STDEV.P(T[Value])")]
    [InlineData("dt\"2026-01-03T23:59:59\" >= dt\"2026-1-2\" || FALSE")]
    [InlineData("IF(1.25E-2 <> 0, \"A\"\"B\" & \" \\n\", \"\")")]
    [InlineData("DATATABLE(\"Code\", INTEGER, \"Title\", STRING, {{1, \"A\"}, {2, \"B\"}})")]
    public void ExpressionGraphSurvivesWriting(string text) => RoundTrip(DaxSyntax.ParseExpression(text));

    [Fact]
    public void QueryDefinitionsAndSeparateEvaluationsHaveIndependentOrder()
    {
        var query = DaxSyntax.ParseQuery("""
            DEFINE
                FUNCTION Metrics.Part = (n: SCALAR NUMERIC EXPR, d: SCALAR NUMERIC VAL = 1) => DIVIDE(n,d)
                COLUMN 'Lines'[Amount] = 'Lines'[Qty] * 'Lines'[Price]
                MEASURE 'Lines'[Net] = SUM('Lines'[Amount])
                VAR threshold = 10
                TABLE sample = FILTER('Lines', [Amount] > threshold)
            EVALUATE
                SUMMARIZECOLUMNS('Lines'[Item], "Share", Metrics.Part([Net], CALCULATE([Net],ALL('Lines'))))
            ORDER BY [Share] DESC, 'Lines'[Item] ASC
            START AT @Share, "A"
            EVALUATE sample
            """);
        Assert.Equal(5,query.DefinitionList.Count);
        Assert.Equal(2,query.EvaluationList.Count);
        Assert.Single(query.FunctionParameterList,p => p.DefaultValue != null);
        Assert.Single(query.ExpressionParameterList);
        Assert.Single(query.ValueParameterList);
        Assert.Equal("Share",Assert.Single(query.ParameterReferenceList).Name);
        var text = DaxSyntax.Write(query);
        query.DefinitionList.Reverse();
        query.EvaluationList.Reverse();
        query.SortKeyList.Reverse();
        query.StartValueList.Reverse();
        Assert.Equal(text,DaxSyntax.Write(query));
        RoundTrip(query,query: true);
    }

    [Fact]
    public void VisualGroupsHaveTheirOwnKeysAndTotals()
    {
        var syntax = DaxSyntax.ParseQuery("""
            DEFINE TABLE data = SUMMARIZECOLUMNS(
                ROLLUPADDISSUBTOTAL(T[Year], "YT"), ROLLUPADDISSUBTOTAL(T[Item], "IT"), "Value", SUM(T[Sales]))
            WITH VISUAL SHAPE
              AXIS ROWS GROUP [Year] TOTAL [YT] ORDER BY [Year]
              AXIS COLUMNS GROUP [Item] TOTAL [IT] ORDER BY [Item] DESC
              DENSIFY "Inserted"
            EVALUATE data
            """);
        Assert.Equal("Inserted",Assert.Single(syntax.VisualShapeList).DensifyName);
        Assert.Equal(2,syntax.VisualGroupList.Count);
        Assert.Equal(2,syntax.OrderByList.Count);
        RoundTrip(syntax,query: true);
    }

    [Fact]
    public void ReportMatrixUsesTheSameGrammarAsOrdinaryDax()
    {
        // Shape produced by AnalyticsToTabular/TabularReport.Matrix.cs
        RoundTrip(DaxSyntax.ParseQuery("""
            EVALUATE UNION(
                SELECTCOLUMNS(FILTER(CROSSJOIN(VALUES('A'[Id]),VALUES('B'[Id])), ([Eligible]) == 1),
                    "A", 'A'[Id], "B", 'B'[Id], "Units", [Units]),
                SELECTCOLUMNS(VALUES('B'[Id]), "A", BLANK(), "B", 'B'[Id], "Units", [Units]))
            ORDER BY IF(ISBLANK([A]), 1, 0) ASC, [B] ASC, [Units] DESC,
                LOOKUPVALUE('A'[InputOrder], 'A'[Id], [A]) ASC
            """),query: true);
    }

    [Fact]
    public void GraphMutationsCannotHideBehindTheOriginalSpelling()
    {
        var syntax = DaxSyntax.ParseExpression("1 + 2");
        syntax.AdditionList.Clear();
        Assert.Throws<InvalidOperationException>(() => DaxSyntax.Write(syntax));
        syntax.SubtractionList.Add(new() { Id = "minus", BinaryOperation = syntax.BinaryOperationList.Single() });
        Assert.Equal("1 - 2",DaxSyntax.Write(syntax));
        syntax.ExpressionList.Add(new() { Id = "orphan" });
        Assert.Throws<InvalidOperationException>(() => DaxSyntax.Write(syntax));

        var invalid = DaxSyntax.ParseExpression("SUMX(T,[Value])");
        invalid.ArgumentList[0].PreviousArgument = invalid.ArgumentList[1];
        Assert.Throws<InvalidOperationException>(() => DaxSyntax.Write(invalid));
    }

    [Theory]
    [InlineData("DEFINE VAR x = 1")]
    [InlineData("DEFINE EVALUATE T")]
    [InlineData("EVALUATE T START AT 1")]
    [InlineData("EVALUATE T ORDER BY [Id] START AT 1, 2")]
    [InlineData("EVALUATE T ORDER BY [A] DESC,")]
    [InlineData("EVALUATE T garbage")]
    public void InvalidQueriesAreRejected(string text) => Assert.Throws<FormatException>(() => DaxSyntax.ParseQuery(text));

    [Theory]
    [InlineData("VAR amount = 2")]
    [InlineData("[A] +")]
    [InlineData("dt\"2026-02-29\"")]
    [InlineData("{ (1, 2), }")]
    [InlineData("1 /* open")]
    [InlineData("1 )")]
    public void InvalidExpressionsAreRejected(string text) =>
        Assert.Throws<FormatException>(() => DaxSyntax.ParseExpression(text));
}
