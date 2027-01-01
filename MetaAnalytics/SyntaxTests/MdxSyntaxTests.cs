using Meta.Operations.Domain;
using MetaAnalyticsMdx;

namespace MetaAnalytics.SyntaxTests;

public sealed class MdxSyntaxTests
{
    [Fact]
    public void QueryUsesLinkedOrderAndReadsTheChangedGraph()
    {
        const string query = """
            WITH
            MEMBER [Measures].[airport] AS [Airport].[AirportID].CurrentMember.Properties("KEY0", TYPED)
            SET [Cities] AS {[Airport].[AirportID].&[1]&[SWE], [Airport].[AirportID].&[2]&[N]]O]}
            SELECT {[Measures].[airport], [Measures].[passengers]} ON COLUMNS,
            NON EMPTY Order([Cities], [Measures].[passengers], BASC) DIMENSION PROPERTIES [Airport].[Name], MEMBER_KEY ON AXIS(1)
            FROM (SELECT {[Route].[Domestic]} ON 0
            FROM [Travel])
            WHERE ([Date].[Year].&[2027], [Cabin].[Economy])
            CELL PROPERTIES VALUE, FORMATTED_VALUE
            """;
        var graph = MdxSyntax.ParseQuery(query);
        Assert.Equal(2, graph.QueryList.Count);
        Assert.Single(graph.NonEmptyAxisList);
        Assert.Single(graph.SubselectList);
        Assert.Equal("N]O", graph.KeyComponentList.Single(k => k.KeyValue.Contains(']')).KeyValue);
        graph.WithDefinitionList.Reverse();
        graph.QueryAxisList.Reverse();
        graph.CellPropertyList.Reverse();
        graph.ArgumentList.Reverse();
        graph.SetElementList.Reverse();
        graph.KeyComponentList.Reverse();
        graph.IdentifierList.Single(x => x.Name == "Domestic").Name = "Int]l";
        graph.KeyComponentList.Single(x => x.KeyValue == "N]O").KeyValue = "Ø";
        var changed = query.Replace("AXIS(1)", "1").Replace("[Domestic]", "[Int]]l]").Replace("[N]]O]", "[Ø]");
        string written = MdxSyntax.Write(graph);
        Assert.Equal(changed.ReplaceLineEndings("\n"), written);
        Assert.Equal(written, MdxSyntax.Write(MdxSyntax.ParseQuery(written)));
    }

    [Fact]
    public void LegacyFormulaAndNestedScopesAreEditable()
    {
        const string script = """
            CALCULATE;
            CREATE SESSION DYNAMIC HIDDEN SET CURRENTCUBE.[Recent] AS '{[Calendar].[Year].&[2026]}';
            CREATE MEMBER CURRENTCUBE.[Measures].[Net] AS '[Measures].[Gross] - [Measures].[Tax]', FORMAT_STRING = "0.00", SOLVE_ORDER = 10;
            SCOPE([Recent], [Measures].[Net]);
              SCOPE([Region].[West]);
                THIS = THIS * 0.9;
              END SCOPE;
              FORE_COLOR(THIS) = IIF(THIS < 0, 255, 0);
            END SCOPE;
            FREEZE ([Measures].[Net], [Region].[West]);
            """;
        var model = MdxSyntax.ParseScript(script);
        Assert.Equal(2, model.ScopeStatementList.Count);
        Assert.Equal(2, model.QuotedFormulaList.Count);
        Assert.Single(model.MinusOperationList);
        Assert.Equal(2, model.AssignmentList.Count);
        model.StatementList.Reverse();
        model.CalculationPropertyList.Reverse();
        model.IdentifierList.Single(x => x.Name == "Tax").Name = "Tax's";
        model.NumericLiteralList.Single(x => x.NumberText == "0.9").NumberText = "0.95";
        string text = MdxSyntax.Write(model);
        Assert.Equal(script.ReplaceLineEndings("\n").Replace("[Tax]", "[Tax''s]").Replace("0.9", "0.95"), text);
        Assert.Equal(text, MdxSyntax.Write(MdxSyntax.ParseScript(text)));
    }

    [Fact]
    public void OperatorsHaveMdxPrecedenceAndPowerAssociatesToTheRight()
    {
        var graph = MdxSyntax.ParseExpression("NOT a IS b : c ^ d ^ e * f + g >= h AND i XOR j OR k");
        var root = Assert.Single(graph.ExpressionDocumentList).Expression;
        var or = Assert.Single(graph.OrOperationList).BinaryOperation;
        Assert.Same(root, or.Expression);
        var xor = Assert.Single(graph.XorOperationList).BinaryOperation;
        Assert.Same(or.Left, xor.Expression);
        var and = Assert.Single(graph.AndOperationList).BinaryOperation;
        Assert.Same(xor.Left, and.Expression);
        var negation = Assert.Single(graph.NotOperationList).UnaryOperation;
        Assert.Same(and.Left, negation.Expression);
        var comparison = Assert.Single(graph.GreaterOrEqualList).BinaryOperation;
        Assert.Same(negation.Operand, comparison.Expression);
        var plus = Assert.Single(graph.PlusOperationList).BinaryOperation;
        Assert.Same(comparison.Left, plus.Expression);
        var product = Assert.Single(graph.MultiplyOperationList).BinaryOperation;
        Assert.Same(plus.Left, product.Expression);
        var outer = graph.PowerOperationList.Single(x => x.BinaryOperation.Expression == product.Left).BinaryOperation;
        var inner = graph.PowerOperationList.Single(x => x.BinaryOperation.Expression == outer.Right).BinaryOperation;
        Assert.NotSame(inner.Left, inner.Right);
        var range = Assert.Single(graph.RangeOperationList).BinaryOperation;
        Assert.Same(outer.Left, range.Expression);
        Assert.Same(range.Left, Assert.Single(graph.IsOperationList).BinaryOperation.Expression);
    }

    [Fact]
    public void WriterPreservesTheEditedOperandOrderThroughParentheses()
    {
        var model = MdxSyntax.ParseExpression("a - b - c");
        var operation = model.MinusOperationList.Single(x => x.BinaryOperation.Expression == model.ExpressionDocumentList[0].Expression).BinaryOperation;
        (operation.Left, operation.Right) = (operation.Right, operation.Left);
        Assert.Equal("c - (a - b)", MdxSyntax.Write(model));
    }

    [Theory]
    [InlineData("CASE [Day].CurrentMember.Name WHEN \"Sunday\" THEN 0 WHEN \"Saturday\" THEN 1 ELSE 2 END")]
    [InlineData("CASE WHEN IsEmpty([Measures].[Sales]) THEN NULL ELSE VBA!Round(1.25e-2, 3) END")]
    [InlineData("Filter(EXISTING [Town].[Name].Members AS cities, cities.Current.Name <> 'O''Hare')")]
    [InlineData("Descendants([Date].CurrentMember, , LEAVES).Item(0).Name")]
    [InlineData("(- -1 + 2) * [Measures].[Gross]")]
    [InlineData("IIF(TRUE, {}, {[A], [A], [B]})")]
    public void ExpressionsAreStable(string text)
    {
        Assert.Equal(text, MdxSyntax.Write(MdxSyntax.ParseExpression(text)));
    }

    [Fact]
    public void HintsApplyToTheWholeBranchAndPersistAsPartOfTheGraph()
    {
        const string query = """
            WITH MEMBER [Measures].[Result] AS (IIF(x > 0, VBA!CDbl(x) HINT STRICT, y + z HINT EAGER)) HINT LAZY
            SELECT * FROM [Cube]
            """;
        var graph = MdxSyntax.ParseQuery(query);
        Assert.Same(Assert.Single(graph.EagerHintList).Expression, Assert.Single(graph.PlusOperationList).BinaryOperation.Expression);
        Assert.Same(Assert.Single(graph.LazyHintList).Expression, Assert.Single(graph.CalculationList).Formula);
        Assert.Single(graph.StrictHintList);
        var state = new MetaAnalyticsMdxWorkspaceBinding();
        var schema = MetaAnalyticsMdxModels.LoadContract();
        var recovered = MdxSyntax.ParseQuery(MdxSyntax.Write(graph));
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(state.Write(graph, schema), state.Write(recovered, schema)));
    }

    [Fact]
    public void DepthAndLanguageBoundariesAreExplicit()
    {
        Assert.Throws<FormatException>(() => MdxSyntax.ParseExpression(new string('(', 1000) + "0" + new string(')', 1000)));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseScript(string.Concat(Enumerable.Repeat("SCOPE([x]);", 1000))));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseQuery("WITH MEASURE [x] = 1 SELECT FROM [Cube]"));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseQuery("SELECT * FROM $SYSTEM.MDSCHEMA_CUBES"));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseExpression("a HINT IMPOSSIBLE"));
    }

    [Fact]
    public void InvalidInputCannotHideInAQuotedFormulaOrATrailingFragment()
    {
        Assert.Throws<FormatException>(() => MdxSyntax.ParseQuery("WITH MEMBER [x] AS '1 +' SELECT FROM [Cube]"));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseQuery("SELECT {[x]} ON ROWS FROM [Cube] WHERE"));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseScript("SCOPE([x]); THIS = 2;"));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseExpression("[x] + []"));
        Assert.Throws<FormatException>(() => MdxSyntax.ParseExpression("a; SELECT FROM [Cube]"));
    }

    [Fact]
    public void InvalidGraphsCannotBeWritten()
    {
        var graph = MdxSyntax.ParseExpression("F(1, 2, 3)");
        graph.ArgumentList[2].PreviousArgument = graph.ArgumentList[0];
        Assert.Throws<InvalidOperationException>(() => MdxSyntax.Write(graph));

        graph = MdxSyntax.ParseExpression("1");
        graph.NullLiteralList.Add(new() { Id = "null", Expression = graph.ExpressionList[0] });
        Assert.Throws<InvalidOperationException>(() => MdxSyntax.Write(graph));

        graph = MdxSyntax.ParseExpression("[x]");
        graph.IdentifierList.Add(new() { Id = "orphan", Name = "x" });
        Assert.Throws<InvalidOperationException>(() => MdxSyntax.Write(graph));
    }
}
