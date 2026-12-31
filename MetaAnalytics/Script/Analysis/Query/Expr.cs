namespace MetaAnalytics.Script.Analysis.Query;

internal enum Op
{
    Literal, Add, Subtract, Multiply, Divide, Power, Negate, Abs, Sqrt, Exp, Log, Round,
    Equal, Less, Greater, And, Or, Not, If, Missing, Upper, Trim, Text, Concat, Floor
}

// A query expression is a recipe for a native cell. Values stay in the target,
// including comparisons, tuple membership and the decisions that select rows.
internal sealed class Expr
{
    internal Op Op { get; }
    internal object? Literal { get; }
    internal Expr[] Args { get; }
    internal bool MayBeText { get; }
    private Expr(object? literal) => (Op, Literal, Args, MayBeText) = (Op.Literal, literal, [], literal is string);
    internal static Expr Input(SeriesCell cell) => new((object)cell);
    internal Expr(Op op, params Expr[] args)
    {
        (Op, Args) = (op, args);
        MayBeText = op is Op.Upper or Op.Trim or Op.Text or Op.Concat ||
            op == Op.If && (args[1].MayBeText || args[2].MayBeText);
    }
    internal static readonly Expr Null = new((object?)null);
    internal static readonly Expr True = new((object)1d), False = new((object)0d);
    public static implicit operator Expr(double v) => new((object)v);
    public static implicit operator Expr(string v) => new((object)v);
    public static Expr operator +(Expr a, Expr b) => new(Op.Add, a, b);
    public static Expr operator -(Expr a, Expr b) => new(Op.Subtract, a, b);
    public static Expr operator -(Expr a) => new(Op.Negate, a);
    public static Expr operator *(Expr a, Expr b) => new(Op.Multiply, a, b);
    public static Expr operator /(Expr a, Expr b) => new(Op.Divide, a, b);
    internal Expr Eq(Expr b) => new(Op.Equal, this, b);
    internal Expr Lt(Expr b) => new(Op.Less, this, b);
    internal Expr Gt(Expr b) => new(Op.Greater, this, b);
    internal Expr Missing() => new(Op.Missing, this);
    internal Expr Not() => new(Op.Not, this);
    internal Expr Pow(Expr b) => new(Op.Power, this, b);
    internal Expr And(Expr b) => this == True ? b : b == True ? this : new(Op.And, this, b);
    internal Expr Or(Expr b) => this == False ? b : b == False ? this : new(Op.Or, this, b);
    internal static Expr If(Expr condition, Expr yes, Expr no) =>
        condition == True ? yes : condition == False ? no : new(Op.If, condition, yes, no);
}
