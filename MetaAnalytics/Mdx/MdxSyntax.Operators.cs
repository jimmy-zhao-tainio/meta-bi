using MetaAnalytics.Syntax;

namespace MetaAnalyticsMdx;

public static partial class MdxSyntax
{
    // SSAS evaluates -2^2 as -4 and 2^3^2 as 512. The base of a power
    // needs parentheses when it is signed or itself a power.
    private const int AliasPower = 1, NotPower = 5, AccessPower = 13;
    private static int PrefixPower(string op) => op switch
    {
        "NOT" => NotPower, "EXISTING" => 12, _ => Power("^")
    };
    private static int LeftPower(string op) => Power(op) + (op == "^" ? 1 : 0);
    private static int RightPower(string op) => Power(op) + (op == "^" ? 0 : 1);
    private static int Power(string op) => op switch
    {
        "IS" => 11,
        ":" => 10,
        "^" => 9,
        "/" or "*" => 8,
        "+" or "-" => 7,
        "<>" or ">=" or "=" or "<=" or ">" or "<" => 6,
        "AND" => 4,
        "XOR" => 3,
        "OR" => 2,
        "AS" => AliasPower,
        _ => 0
    };

    private static bool IsAxisName(string name) =>
        name is "COLUMNS" or "ROWS" or "PAGES" or "SECTIONS" or "CHAPTERS";

    private static bool IsAxisNumber(string number) =>
        number.Length > 0 && number.All(char.IsAsciiDigit);

    private sealed partial class Parser
    {
        private Expression Binary(string symbol, Expression left, Expression right)
        {
            var op = Add(model.BinaryOperationList, new()
            {
                Id = Id(), Expression = NewExpression(), Left = left, Right = right
            });
            switch (symbol)
            {
                case "OR": model.OrOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "XOR": model.XorOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "AND": model.AndOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "=": model.EqualToList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "<>": model.NotEqualToList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "<": model.LessThanList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case ">": model.GreaterThanList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "<=": model.LessOrEqualList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case ">=": model.GreaterOrEqualList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "+": model.PlusOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "-": model.MinusOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "*": model.MultiplyOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "/": model.DivideOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "^": model.PowerOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case ":": model.RangeOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                case "IS": model.IsOperationList.Add(new() { Id = Id(), BinaryOperation = op }); break;
                default: throw input.Error("Unsupported MDX operator.");
            }
            return op.Expression;
        }

        private Expression Unary(string symbol)
        {
            var op = Add(model.UnaryOperationList, new()
            {
                Id = Id(), Expression = NewExpression(),
                Operand = ReadExpression(PrefixPower(symbol))
            });
            switch (symbol)
            {
                case "NOT": model.NotOperationList.Add(new() { Id = Id(), UnaryOperation = op }); break;
                case "-": model.UnaryMinusList.Add(new() { Id = Id(), UnaryOperation = op }); break;
                case "+": model.UnaryPlusList.Add(new() { Id = Id(), UnaryOperation = op }); break;
                case "EXISTING": model.ExistingOperationList.Add(new() { Id = Id(), UnaryOperation = op }); break;
                default: throw input.Error("Unsupported MDX prefix.");
            }
            return op.Expression;
        }
    }

    private sealed partial class Writer
    {
        private readonly Dictionary<BinaryOperation, string> binary = new();
        private readonly Dictionary<UnaryOperation, string> unary = new();

        private void RegisterOperators()
        {
            foreach (var row in model.OrOperationList) binary.Add(Visit(row).BinaryOperation, "OR");
            foreach (var row in model.XorOperationList) binary.Add(Visit(row).BinaryOperation, "XOR");
            foreach (var row in model.AndOperationList) binary.Add(Visit(row).BinaryOperation, "AND");
            foreach (var row in model.EqualToList) binary.Add(Visit(row).BinaryOperation, "=");
            foreach (var row in model.NotEqualToList) binary.Add(Visit(row).BinaryOperation, "<>");
            foreach (var row in model.LessThanList) binary.Add(Visit(row).BinaryOperation, "<");
            foreach (var row in model.GreaterThanList) binary.Add(Visit(row).BinaryOperation, ">");
            foreach (var row in model.LessOrEqualList) binary.Add(Visit(row).BinaryOperation, "<=");
            foreach (var row in model.GreaterOrEqualList) binary.Add(Visit(row).BinaryOperation, ">=");
            foreach (var row in model.PlusOperationList) binary.Add(Visit(row).BinaryOperation, "+");
            foreach (var row in model.MinusOperationList) binary.Add(Visit(row).BinaryOperation, "-");
            foreach (var row in model.MultiplyOperationList) binary.Add(Visit(row).BinaryOperation, "*");
            foreach (var row in model.DivideOperationList) binary.Add(Visit(row).BinaryOperation, "/");
            foreach (var row in model.PowerOperationList) binary.Add(Visit(row).BinaryOperation, "^");
            foreach (var row in model.RangeOperationList) binary.Add(Visit(row).BinaryOperation, ":");
            foreach (var row in model.IsOperationList) binary.Add(Visit(row).BinaryOperation, "IS");
            foreach (var row in model.NotOperationList) unary.Add(Visit(row).UnaryOperation, "NOT");
            foreach (var row in model.UnaryMinusList) unary.Add(Visit(row).UnaryOperation, "-");
            foreach (var row in model.UnaryPlusList) unary.Add(Visit(row).UnaryOperation, "+");
            foreach (var row in model.ExistingOperationList) unary.Add(Visit(row).UnaryOperation, "EXISTING");
        }
    }
}
