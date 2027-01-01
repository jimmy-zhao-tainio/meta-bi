using Meta.Operations.Domain;
using Meta.Surfaces.CSharp;
using Meta.Surfaces.Xml;
using Meta.TypedModels;
using MetaAnalyticsDax;
using MetaAnalyticsMdx;

namespace MetaAnalytics.SyntaxTests;

public sealed class WorkspaceTests
{
    // Both SSAS engines returned 512, 64, -4 and 4 for these four expressions.
    // Matching the original spelling alone misses a wrongly associated tree.
    [Fact]
    public void DaxPowerKeepsTheBaseAndExponentDistinct()
    {
        var graph = DaxSyntax.ParseExpression("2 ^ 3 ^ 2");
        var root = Assert.Single(graph.ExpressionRootList).Expression;
        var power = graph.BinaryOperationList.Single(b => b.Expression == root);
        Assert.Single(graph.BinaryOperationList, b => b.Expression == power.Right);
        Assert.Equal("2 ^ 3 ^ 2", DaxSyntax.Write(graph));
        Assert.Equal("(2 ^ 3) ^ 2", DaxSyntax.Write(DaxSyntax.ParseExpression("(2 ^ 3) ^ 2")));
        Assert.Equal("-2 ^ 2", DaxSyntax.Write(DaxSyntax.ParseExpression("-2 ^ 2")));
        Assert.Equal("(-2) ^ 2", DaxSyntax.Write(DaxSyntax.ParseExpression("(-2) ^ 2")));
    }

    [Fact]
    public void MdxPowerKeepsTheBaseAndExponentDistinct()
    {
        var graph = MdxSyntax.ParseExpression("2 ^ 3 ^ 2");
        var root = Assert.Single(graph.ExpressionDocumentList).Expression;
        var power = graph.BinaryOperationList.Single(b => b.Expression == root);
        Assert.Single(graph.BinaryOperationList, b => b.Expression == power.Right);
        Assert.Equal("2 ^ 3 ^ 2", MdxSyntax.Write(graph));
        var signed = MdxSyntax.ParseExpression("-2 ^ 2");
        Assert.Same(Assert.Single(signed.UnaryOperationList).Operand, Assert.Single(signed.BinaryOperationList).Expression);
        Assert.Equal("-2 ^ 2", MdxSyntax.Write(signed));
        Assert.Equal("(-2) ^ 2", MdxSyntax.Write(MdxSyntax.ParseExpression("(-2) ^ 2")));
    }

    [Fact]
    public void MdxScriptRetainsQuotedFormulaAndNestedStatementOrder()
    {
        const string input = """
            CALCULATE;
            CREATE MEMBER CURRENTCUBE.[Measures].[Net] AS '[Measures].[Gross] - [Measures].[Tax]',
              FORMAT_STRING = "0.00", SOLVE_ORDER = 12;
            SCOPE([Measures].[Net]);
                THIS = THIS * 1.05;
                SCOPE([Region].[Name].&[Å]]s]);
                    THIS = IIF(IsEmpty(THIS), 0, THIS HINT STRICT);
                END SCOPE;
            END SCOPE;
            """;
        var saved = RoundTrip(input, MdxSyntax.ParseScript, MdxSyntax.Write,
            MetaAnalyticsMdxModels.LoadContract(), new MetaAnalyticsMdxWorkspaceBinding());
        var formula = Assert.Single(saved.QuotedFormulaList).Calculation.Formula;
        Assert.Same(formula, Assert.Single(saved.MinusOperationList).BinaryOperation.Expression);
        Assert.Equal(2, saved.ScopeStatementList.Count);
        Assert.Equal("Å]s", Assert.Single(saved.KeyComponentList).KeyValue);
        Assert.Single(saved.StrictHintList);
        saved.StatementList.Reverse();
        saved.IdentifierList.Single(x => x.Name == "Gross").Name = "Gross €";
        var edited = MdxSyntax.Write(saved);
        Assert.Contains("'[Measures].[Gross €] - [Measures].[Tax]'", edited);
        Assert.True(edited.IndexOf("1.05", StringComparison.Ordinal) < edited.IndexOf("IIF", StringComparison.Ordinal));
    }

    [Fact]
    public void DaxWorkspaceKeepsEmptyArgumentsDistinctFromEmptyStrings()
    {
        const string input = """
            DEFINE MEASURE 'Director''s cut'[Rate] = DIVIDE(SUM('Sales'[Sold]), SUM('Sales'[Seats]))
            EVALUATE ROW("Å", IF([Rate] == 0, , [Rate]), "Empty", "", "Quoted", "  ""x"" & <y>  ")
            EVALUATE { (1, 2), (1, 2) }
            """;
        var saved = RoundTrip(input, DaxSyntax.ParseQuery, DaxSyntax.Write,
            MetaAnalyticsDaxModels.LoadContract(), new MetaAnalyticsDaxWorkspaceBinding());
        Assert.Single(saved.ArgumentList, a => a.Value == null);
        Assert.Single(saved.TextLiteralList, t => t.Value == "");
        Assert.Single(saved.TextLiteralList, t => t.Value == "  \"x\" & <y>  ");
        Assert.Single(saved.StrictEqualityList);
        Assert.Equal(2, saved.RowConstructorList.Count);
        Assert.Single(saved.IdentifierList, x => x.Name == "Director's cut");
    }

    [Fact]
    public void IdenticalPrintedNamesDoNotImplySharedReferences()
    {
        var dax = RoundTrip("[a] + [a]", DaxSyntax.ParseExpression, DaxSyntax.Write,
            MetaAnalyticsDaxModels.LoadContract(), new MetaAnalyticsDaxWorkspaceBinding());
        var op = Assert.Single(dax.AdditionList).BinaryOperation;
        Assert.NotSame(op.Left, op.Right);
        op.Left = new MetaAnalyticsDax.Expression { Id = op.Left.Id };
        Assert.Throws<InvalidOperationException>(() => DaxSyntax.Write(dax));
    }

    [Fact]
    public void MdxQueryRetainsOrderedAxesAndMemberKeys()
    {
        var mdx = RoundTrip("""
            WITH SET [Stops] AS {[Port].[Key].&[UK]&[1], [Port].[Key].&[UK]&[1]}
            SELECT {[Measures].[Count]} ON 0, [Stops] ON 1
            FROM [Traffic] WHERE ([Calendar].[Year].&[2000])
            """, MdxSyntax.ParseQuery, MdxSyntax.Write,
            MetaAnalyticsMdxModels.LoadContract(), new MetaAnalyticsMdxWorkspaceBinding());
        Assert.Equal(2, mdx.QueryAxisList.Count);
        Assert.Equal(2, mdx.KeyComponentList.Count(k => k.KeyValue == "UK"));
    }

    [Fact]
    public void QuotedTextSurvivesEverySurfaceIncludingLineBreaks()
    {
        const string input = "\"  first\r\nsecond\nthird\r \t\"\"α\"\"  \"";
        var saved = RoundTrip(input, DaxSyntax.ParseExpression, DaxSyntax.Write,
            MetaAnalyticsDaxModels.LoadContract(), new MetaAnalyticsDaxWorkspaceBinding());
        Assert.Equal(input, DaxSyntax.Write(saved));
    }

    [Fact]
    public void AVariableReferenceCannotBecomeALiteralByRenamingIt()
    {
        var dax = DaxSyntax.ParseExpression("visible");
        Assert.Single(dax.NameReferenceList).Identifier.Name = "TRUE";
        Assert.Throws<InvalidOperationException>(() => DaxSyntax.Write(dax));
        var mdx = MdxSyntax.ParseExpression("visible");
        Assert.Single(mdx.NameReferenceList).Identifier.Name = "TRUE";
        Assert.Throws<InvalidOperationException>(() => MdxSyntax.Write(mdx));
    }

    [Fact]
    public void AColumnListOverASystemRowsetIsClassifiedAsMetadata()
    {
        var error = Assert.Throws<FormatException>(() =>
            MdxSyntax.ParseQuery("SELECT SET_NAME, EXPRESSION FROM $SYSTEM.MDSCHEMA_SETS"));
        Assert.Contains("DMV", error.Message);
        Assert.Single(MdxSyntax.ParseQuery("SELECT {[FROM], [$SYSTEM]} ON 0 FROM [x]").QueryAxisList);
    }

    [Fact]
    public void CommentsAndQuotesPreservePhysicalSourceLocations()
    {
        var error = Assert.Throws<FormatException>(() =>
            DaxSyntax.ParseExpression("/*outer\r\ncomment*/ \"A\nB\" // x\r\n + /* unfinished"));
        Assert.Contains("Line 4, column 4", error.Message);
        var literal = MdxSyntax.ParseExpression("-- ignored\n\"/*not a comment*/\r\n\n\"\"\"");
        Assert.Equal("/*not a comment*/\r\n\n\"", Assert.Single(literal.StringLiteralList).Value);
    }

    private static T RoundTrip<T>(string text, Func<string, T> parse, Func<T, string> write,
        GenericModel contract, ITypedWorkspaceBinding<T> binding) where T : class
    {
        var original = parse(text);
        var expected = binding.Write(original, contract);
        var path = Path.Combine(Path.GetTempPath(), "syntax-" + Guid.NewGuid().ToString("N"));
        try
        {
            TypedWorkspaceXmlSerializer.Save(original, path, contract, binding);
            var xml = TypedWorkspaceXmlSerializer.Load<T>(path, binding);
            var restored = binding.Write(xml, contract);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, restored));
            var cs = MetaCSharpReader.Read(MetaCSharpWriter.Write(restored));
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, cs));
            var reloaded = binding.Read(cs);
            var emitted = write(reloaded);
            Assert.Equal(write(original), emitted);
            Assert.Null(InMemoryWorkspaceComparer.FindDifference(expected, binding.Write(parse(emitted), contract)));
            return reloaded;
        }
        finally
        {
            if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
        }
    }
}
