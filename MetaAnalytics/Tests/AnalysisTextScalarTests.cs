using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class AnalysisTextScalarTests
{
    private static MemberExpression Project(string expression)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $$"""
            model Identifiers
            stored {
                domain Specimen(key id: Int32, printed: Text, point: Int32)
                role entry: Specimen
                source Entries(key id: Int32, item: Specimen) by entry = item
                samples = count(Entries.id)
            }
            role entry: Specimen
            show {{expression}} by entry
            """);
        var source = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        var report = Assert.Single(AnalysisConversion.Project(source, new ReportBindings([], [])).Reports);
        return Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression;
    }

    [Fact]
    public void FallbackAndCoercionBelongToTheNumericOperand()
    {
        var test = Assert.IsType<MemberFunction>(Project("integer(entry.printed, -1) = entry.point"));
        Assert.Equal(ScalarFunction.Equal, test.Function);
        var conversion = Assert.IsType<MemberFunction>(test.Operand);
        Assert.Equal(ScalarFunction.ParseInteger, conversion.Function);
        Assert.Equal(new MemberInteger(-1), conversion.Other);
        Assert.NotEqual(Assert.IsType<MemberAttribute>(conversion.Operand), Assert.IsType<MemberAttribute>(test.Other));
    }

    [Fact]
    public void MatchRulesComposeWithCharacterAndPositionOperations()
    {
        var expression = Assert.IsType<MemberFunction>(Project("find(character(code(entry.printed)), upper(entry.printed))"));
        Assert.Equal(ScalarFunction.FindText, expression.Function);
        var text = Assert.IsType<MemberFunction>(expression.Other);
        Assert.Equal(ScalarFunction.Upper, text.Function);
        Assert.Equal(new MemberFunction(ScalarFunction.Character,
            new MemberFunction(ScalarFunction.CharacterCode, text.Operand)), expression.Operand);
    }

    [Theory]
    [InlineData("integer(entry.point)")]
    [InlineData("integer(entry.printed, entry.printed)")]
    [InlineData("character(entry.printed)")]
    [InlineData("character(3.5)")]
    [InlineData("code(entry.point)")]
    [InlineData("same(entry.printed, entry.point)")]
    [InlineData("find(entry.point, entry.printed)")]
    public void ConversionMustBeExplicit(string expression)
    {
        Assert.Throws<InvalidOperationException>(() => Project(expression));
    }
}
