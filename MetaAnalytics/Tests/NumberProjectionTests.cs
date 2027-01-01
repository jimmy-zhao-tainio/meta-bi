using MetaAnalytics.Core;
using MetaAnalytics.Script;

namespace MetaAnalytics.Tests;

public sealed class NumberProjectionTests
{
    private static MemberExpression Project(string definitions)
    {
        var model = MetaAnalyticsModel.CreateEmpty();
        new AnalyticsScriptService().ImportCode(model, $$"""
            model Trial
            stored {
                domain Reading(key ReadingKey: Int32, flags: Int32, day: Date)
                role sensor: Reading
                source LogEntry(key id: Int32, reading: Reading) by sensor = reading
                entries = count(LogEntry.id)
            }
            role sensor: Reading
            {{definitions}}
            show result by sensor
            """);
        var source = new MetaAnalyticsWorkspaceBinding().Write(model, AnalyticsModels.LoadContract());
        var report = Assert.Single(AnalysisConversion.Project(source, new ReportBindings([], [])).Reports);
        return Assert.IsType<ExpressionColumn>(Assert.Single(report.Columns)).Expression;
    }

    [Fact]
    public void IntegerResultsComposeWithMoreOperationsAndWithText()
    {
        var result = Project("""
            masked = bitAnd(sensor.flags, 63)
            shiftedBits = shift(masked, -1)
            result = radix(shiftedBits, 16) & text(choose(shiftedBits, 2))
            """);
        var join = Assert.IsType<MemberFunction>(result);
        Assert.Equal(ScalarFunction.Concat, join.Function);
        var digits = Assert.IsType<MemberFunction>(join.Operand);
        Assert.Equal(ScalarFunction.Radix, digits.Function);
        var shifted = Assert.IsType<MemberFunction>(digits.Operand);
        Assert.Equal(ScalarFunction.Shift, shifted.Function);
        Assert.Equal(new MemberInteger(-1), shifted.Other);
        Assert.Equal(ScalarFunction.BitAnd, Assert.IsType<MemberFunction>(shifted.Operand).Function);
        var text = Assert.IsType<MemberFunction>(join.Other);
        Assert.Equal(ScalarFunction.Text, text.Function);
        Assert.Equal(new MemberFunction(ScalarFunction.Choose, shifted, new MemberInteger(2)), text.Operand);
    }

    [Fact]
    public void TheConstantIsAnOrdinaryOperandAndAnAuthoredFunctionCanOverrideAName()
    {
        var result = Project("""
            sin(measure x) = x / 2
            result = sin(pi())
            """);
        var half = Assert.IsType<MemberRatio>(result);
        Assert.Equal(Math.PI, (double)Assert.IsType<MemberDecimal>(half.Numerator).Value, 14);
        Assert.Equal(new MemberInteger(2), half.Denominator);
    }

    [Theory]
    [InlineData("sin(\"90\")")]
    [InlineData("choose(sensor.day, 2)")]
    [InlineData("bitAnd(sensor.flags, sensor.flags = 1)")]
    [InlineData("shift(sensor.flags, radix(sensor.flags, 2))")]
    [InlineData("radix(sensor.flags, 16) + 1")]
    public void NeitherDatesNorTextNorPredicatesAreImplicitNumbers(string expression)
    {
        Assert.Throws<InvalidOperationException>(() => Project($"result = {expression}"));
    }
}
