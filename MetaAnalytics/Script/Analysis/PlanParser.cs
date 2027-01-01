namespace MetaAnalytics.Script.Analysis;

internal sealed partial class PlanParser
{
    private int reports;
    private PlanParser(string code) => tokens = Scan(code);

    internal sealed record Document(Plan Body, ModelDefinition? Tables = null, ModelDefinition? Stored = null)
    {
        internal bool HasBody => Body.Declarations.Count != 0 || Body.Choices.Count != 0;
    }

    internal static Document ParseDocument(string code) => new PlanParser(code).ReadModel();

    private Document ReadModel()
    {
        Token Identifier()
        {
            var start = Current;
            return new(Name(), start.Line, start.Column, start.Kind == Class.QuotedName);
        }
        Expect("model");
        if (NewLine) throw Current.Error("Write the name on the same line as 'model'.");
        var name = Identifier();
        EndLine();
        var body = new Plan(name.Text, []);
        if (Current.Syntax == "stored" && Peek().Syntax == "{")
        {
            index += 2;
            var stored = new ModelDefinition(name);
            new ScriptParser(tokens, ref index).Parse(stored);
            Expect("}");
            EndLine();
            ReadBody(body);
            return new Document(body, Stored: stored);
        }

        var schema = new ModelDefinition(name);
        while (Current.Syntax == "table" && Peek().IsName)
        {
            index++;
            var table = new Source(Identifier(), [], []);
            Expect("(");
            do
            {
                var key = Current.Syntax == "key" && Peek().IsName && Take("key");
                var column = Identifier();
                Expect(":");
                table.Fields.Add(new Field(column, Identifier(), key, Take("?")));
            } while (Take(","));
            Expect(")");
            EndLine();
            schema.Sources.Add(table);
        }
        ReadBody(body);
        if (schema.Sources.Count != 0) return new Document(body, Tables: schema);
        var document = new Document(body);
        if (!document.HasBody) throw Current.Error("Expected a model declaration.");
        return document;
    }

    private void ReadBody(Plan plan)
    {
        while (!End)
        {
            if (Current.Syntax == "apply" && Peek().IsName)
            {
                index++;
                plan.Choices.Add(ReadChoice());
            }
            else plan.Declarations.Add(ReadDeclaration());
            EndLine();
        }
    }

    private RoleChoice ReadChoice()
    {
        var role = Name();
        if (Take("independent")) return new(role, "", RoleUse.Independent, []);
        if (Take("unresolved")) return new(role, "", RoleUse.Unresolved, []);
        Expect("via");
        var routes = new List<RoleRoute>();
        do
        {
            var table = Name();
            Expect(".");
            var column = Name();
            object? key = null;
            if (Take("unknown"))
            {
                if (Current.Kind == Class.Text) key = tokens[index++].Value;
                else
                {
                    var sign = Take("-") ? "-" : "";
                    if (Current.Kind != Class.Numeric || !long.TryParse(sign + Current.Value,
                        System.Globalization.NumberStyles.AllowLeadingSign,
                        System.Globalization.CultureInfo.InvariantCulture, out var value))
                        throw Current.Error("Expected an integer or text member key.");
                    key = value;
                    index++;
                }
            }
            routes.Add(new(table, column, key));
        } while (Take(","));
        return new(role, "", RoleUse.Associated, routes);
    }

    private Declaration ReadDeclaration()
    {
        // Keywords introduce declarations only in their declared shape. A measure
        // named 'order' or 'input' remains an ordinary reference.
        if (Current.Syntax == "show" && Peek().Syntax != "=")
        {
            index++;
            return ReadReport();
        }
        if (Peek().IsName)
        {
            if (Current.Syntax is "input" or "role")
            {
                var kind = tokens[index++].Value == "input" ? Kind.Input : Kind.Role;
                var name = Name();
                Expect(":");
                return new(kind, name, [], new Symbol(Name()));
            }
            if (Take("order"))
            {
                var name = Name();
                Expect("=");
                var population = Read(0, Stop.By);
                Expect("by");
                return new(Kind.Ordering, name, [], ReadOrder(population));
            }
            if (Take("scenario"))
            {
                var name = Name();
                Expect("{");
                return new(Kind.Scenario, name, [], ReadRecord(scenario: true));
            }
            if (Take("detail"))
            {
                var name = Name();
                Expect("=");
                return new(Kind.Detail, name, [], Read());
            }
            if (Take("publish"))
            {
                var name = Name();
                Expect("as");
                return new(Kind.Publication, name, [], Read());
            }
        }

        string identifier = Name();
        var parameters = new List<Formal>();
        if (Take("("))
        {
            do
            {
                string first = Name();
                parameters.Add(Take(":") ? new(first, Name()) : new(Name(), first));
            } while (Take(","));
            Expect(")");
        }
        Expect("=");
        return new(Kind.Definition, identifier, parameters, Read());
    }

    private Declaration ReadReport()
    {
        var fields = ReadList(Stop.By | Stop.Where);
        var parts = new List<Argument> { new(new Call("values", fields)) };
        var seen = new HashSet<string>(StringComparer.Ordinal);
        while (Current.Syntax is "by" or "across" or "where" or "keep" or "order" or "subtotal" or "total" or "drill")
        {
            if (StartsDefinition) break;
            string key = Current.Value;
            if (!seen.Add(key)) throw Current.Error($"Duplicate '{key}' clause in report.");
            index++;
            Term value;
            if (key == "order")
            {
                var group = Read(0, Stop.By);
                Expect("by");
                value = ReadOrder(group);
            }
            else if (key == "total") value = new Symbol("true");
            else if (key == "drill")
            {
                Expect("through");
                value = new Symbol(Name());
            }
            else if (key is "by" or "across" or "subtotal")
            {
                var axes = ReadList(Stop.By | Stop.Where);
                value = axes.Count == 1 ? axes[0].Value : new Call("tuple", axes);
            }
            else value = Read(0, Stop.Where | Stop.By);
            parts.Add(new(value, key));
        }
        return new(Kind.Report, "show" + ++reports, [], new Call("show", parts));
    }

    private List<Argument> ReadList(Stop stop)
    {
        var list = new List<Argument>();
        do list.Add(new(Read(0, stop))); while (Take(","));
        return list;
    }

    private Call ReadOrder(Term population)
    {
        var parts = new List<Argument> { new(population) };
        do
        {
            var key = Read(0, Stop.Where);
            var direction = Take("desc") ? "desc" : "asc";
            if (direction == "asc") Take("asc");
            parts.Add(new(Apply(direction, key)));
        } while (Take(","));
        if (Take("within")) parts.Add(new(Read(0, Stop.Where), "within"));
        return new("ordered", parts);
    }

    private Call ReadRecord(bool scenario = false)
    {
        List<Argument> fields = [];
        bool named = scenario || Peek().Syntax == ":";
        do
        {
            string? name = null;
            if (named)
            {
                name = Name();
                Expect(scenario ? "=" : ":");
            }
            fields.Add(new(Read(), name));
            if (Take("}")) break;
            if (!Take(",") && !NewLine)
                throw Current.Error("Expected a comma, a new field on the next line, or '}'.");
        } while (true);
        return new("record", fields);
    }
}
