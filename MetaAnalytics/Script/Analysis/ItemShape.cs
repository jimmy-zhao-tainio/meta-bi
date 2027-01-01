namespace MetaAnalytics.Script.Analysis;

// The domain says which members are comparable. An axis is a shorthand for
// the consumer only if all contributors supply the same coordinate.
internal sealed record ItemShape(string? Axis = null, string? Domain = null,
    IReadOnlyDictionary<string,ItemShape?>? Fields = null, string? SourceTable = null)
{
    internal static Dictionary<string,T> BindArguments<T>(Declaration fn, List<Argument> args,
        Func<Formal,Term,T> bind)
    {
        if (args.Count != fn.Parameters.Count)
            throw new InvalidOperationException($"'{fn.Name}' expects {fn.Parameters.Count} argument(s).");
        var locals = new Dictionary<string,T>();
        for (int i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            var formal = arg.Name == null ? fn.Parameters[i] : fn.Parameters.Find(p => p.Name == arg.Name);
            if (formal == null || locals.ContainsKey(formal.Name))
                throw new InvalidOperationException($"Invalid argument '{arg.Name ?? fn.Parameters[i].Name}' for '{fn.Name}'.");
            locals.Add(formal.Name, bind(formal, arg.Value));
        }
        return locals;
    }

    internal static string FieldName(string op, Argument arg, int index) =>
        arg.Name ?? (op == "record" && arg.Value is Symbol id ? id.Name :
            (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));

    // Trace the member passed through a projection, independently of its keys
    // and of whether there are any occurrences. A record can carry several
    // different members. Only the field actually returned supplies an axis.
    internal static ItemShape? Project(Term body, string variable, ItemShape? input,
        IReadOnlyDictionary<string, Declaration> defs)
    {
        return Visit(body, new() { [variable] = input }, 0);

        ItemShape? Visit(Term term, Dictionary<string,ItemShape?> locals, int level)
        {
            if (level > 256) throw new InvalidOperationException("Cyclic or excessively deep member projection.");
            ItemShape? Read(Term value) => Visit(value, locals, level + 1);

            if (term is Symbol name) return locals.GetValueOrDefault(name.Name);
            if (term is Property field) return Read(field.Subject)?.Fields?.GetValueOrDefault(field.Name);
            if (term is not Call call) return null;
            var (op, args) = call;
            if (defs.TryGetValue(op, out var fn) && fn.Parameters.Count != 0)
            {
                var parameters = BindArguments(fn, args, (_, value) => Read(value));
                return Visit(fn.Body, parameters, level + 1);
            }
            if (op == "+" && args.Count == 1) return Read(args[0].Value);
            if (op is not ("record" or "tuple")) return null;

            var fields = new Dictionary<string,ItemShape?>();
            var scope = op == "record" ? new Dictionary<string,ItemShape?>(locals) : locals;
            for (int i = 0; i < args.Count; i++)
            {
                var key = FieldName(op, args[i], i);
                var shape = Visit(args[i].Value, scope, level + 1);
                if (shape != null) fields.Add(key, shape);
                if (op == "record") scope[key] = shape;
            }
            return fields.Count == 0 ? null : new ItemShape(Fields: fields);
        }
    }
}
