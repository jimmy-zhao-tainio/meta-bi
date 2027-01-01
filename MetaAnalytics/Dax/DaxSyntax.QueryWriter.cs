using MetaAnalytics.Syntax;
using System.Text;
using static MetaAnalytics.Syntax.SyntaxText;

namespace MetaAnalyticsDax;

public static partial class DaxSyntax
{
    private sealed partial class Writer
    {
        private void Define<T>(IEnumerable<T> rows, Func<T,Definition> parent, Func<T,string> write) where T : class
        {
            foreach (var row in rows)
                if (!definitions.TryAdd(parent(row), () => write(Visit(row))))
                    throw Invalid("A DAX definition has multiple variants.");
        }

        private void IndexQuery()
        {
            Mark(m.ExpressionParameterList,x => x.FunctionParameter,"EXPR");
            Mark(m.ValueParameterList,x => x.FunctionParameter,"VAL");
            Mark(m.AscendingOrderList,x => x.SortKey,"ASC");
            Mark(m.DescendingOrderList,x => x.SortKey,"DESC");
            Mark(m.RowAxisList,x => x.VisualAxis,"ROWS");
            Mark(m.ColumnAxisList,x => x.VisualAxis,"COLUMNS");
            Define(m.VariableDefinitionList,x => x.Definition,
                x => $"VAR {Bare(x.Name)} = {Value(x.Value)}");
            Define(m.MeasureDefinitionList,x => x.Definition,
                x => $"MEASURE {Name(x.Table)}{Bracket(Nonempty(x.Name))} = {Value(x.Value)}");
            Define(m.ColumnDefinitionList,x => x.Definition,
                x => $"COLUMN {Name(x.Table)}{Bracket(Nonempty(x.Name))} = {Value(x.Value)}");
            Define(m.TableDefinitionList,x => x.Definition,
                x => $"TABLE {Name(x.Table)} = {Value(x.Value)}" + (x.VisualShape == null ? "" : Shape(x.VisualShape)));
            Define(m.FunctionDefinitionList,x => x.Definition,x =>
            {
                var parameters = Ordered(m.FunctionParameterList.Where(p => p.FunctionDefinition == x),p => p.PreviousParameter);
                return $"FUNCTION {Function(x.FunctionName)} = ({string.Join(", ",parameters.Select(Parameter))}) => {Value(x.Body)}";
            });
        }

        private string Parameter(FunctionParameter p)
        {
            if (p.TypeName != null && !IsType(p.TypeName) ||
                p.ScalarTypeName != null && (!IsSubtype(p.ScalarTypeName) || p.TypeName is not (null or "SCALAR")))
                throw Invalid("Invalid DAX function parameter type.");
            var annotation = string.Join(" ",new[] { p.TypeName, p.ScalarTypeName, Option(p) }.Where(s => s != null));
            return Bare(p.Name) + (annotation.Length == 0 ? "" : ": " + annotation)
                + (p.DefaultValue == null ? "" : " = " + Value(p.DefaultValue));
        }

        private string QueryText(Query query)
        {
            var text = new StringBuilder();
            var decls = Ordered(m.DefinitionList.Where(x => x.Query == query),x => x.PreviousDefinition);
            if (decls.Count > 0) text.AppendLine("DEFINE");
            foreach (var decl in decls)
                text.Append("    ").AppendLine(definitions.TryGetValue(decl,out var write)
                    ? write() : throw Invalid("Missing DAX definition variant."));

            var starts = m.StartValueList.ToLookup(x => x.Evaluation);
            foreach (var evaluation in Ordered(m.EvaluationList.Where(e => e.Query == query),e => e.PreviousEvaluation,required: true))
            {
                text.Append("EVALUATE ").AppendLine(Value(evaluation.Table));
                int keys = 0;
                if (evaluation.OrderBy != null)
                    text.AppendLine(Order(evaluation.OrderBy,out keys));
                var start = Ordered(starts[evaluation],s => s.PreviousValue);
                if (start.Count > keys) throw Invalid("START AT requires corresponding ORDER BY keys.");
                if (start.Count > 0) text.Append("START AT ").AppendLine(string.Join(", ",start.Select(s => Value(s.Value))));
            }
            return text.ToString().TrimEnd('\r','\n');
        }

        private readonly ILookup<OrderBy,SortKey> sortKeys = m.SortKeyList.ToLookup(k => k.OrderBy);

        private string Order(OrderBy order, out int count)
        {
            var keys = Ordered(sortKeys[Visit(order)],k => k.PreviousKey,required: true);
            count = keys.Count;
            return "ORDER BY " + string.Join(", ",keys.Select(k => Value(k.Value)
                + (Option(k) is { } direction ? " " + direction : "")));
        }

        private string Shape(VisualShape shape)
        {
            Visit(shape);
            var text = new StringBuilder();
            text.AppendLine().Append("        WITH VISUAL SHAPE");
            var axes = Ordered(m.VisualAxisList.Where(a => a.VisualShape == shape),a => a.PreviousAxis,required: true);
            foreach (var axis in axes)
            {
                text.AppendLine().Append("        AXIS ").Append(Required(axis));
                var groups = Ordered(m.VisualGroupList.Where(g => g.VisualAxis == axis),g => g.PreviousGroup,required: true);
                foreach (var group in groups)
                {
                    var columns = Ordered(m.GroupColumnList.Where(c => c.VisualGroup == group),c => c.PreviousColumn,required: true);
                    text.Append(" GROUP ").AppendJoin(", ",columns.Select(c => Value(c.Column)))
                        .Append(" TOTAL ").Append(Value(group.Total));
                }
                text.Append(' ').Append(Order(axis.OrderBy,out _));
            }
            if (shape.DensifyName != null)
                text.AppendLine().Append("        DENSIFY ").Append(DoubleQuoted(shape.DensifyName));
            return text.ToString();
        }
    }
}
