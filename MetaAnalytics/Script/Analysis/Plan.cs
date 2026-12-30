namespace MetaAnalytics.Script.Analysis;

// Source locations belong to the authoring surface. Names are bound before persistence.
internal sealed record Plan(string Name, List<Declaration> Declarations);
internal enum Kind { Input, Role, Definition, Report, Scenario, Detail, Publication, Ordering }
internal sealed record Declaration(Kind Kind, string Name, List<Formal> Parameters, Term Body);
internal sealed record Formal(string Name, string Type);
internal abstract record Term;
internal sealed record Symbol(string Name) : Term;
internal sealed record Number(string Value) : Term;
internal sealed record TextValue(string Value) : Term;
internal sealed record Property(Term Subject, string Name) : Term;
internal sealed record Argument(Term Value, string? Name = null);
internal sealed record Call(string Operation, List<Argument> Arguments) : Term;
