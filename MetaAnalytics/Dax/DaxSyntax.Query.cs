using MetaAnalytics.Syntax;

namespace MetaAnalyticsDax;

public static partial class DaxSyntax
{
    private sealed partial class Parser
    {
        private void ReadQuery()
        {
            var query = Add(m.QueryList,new() { Id = Id() });
            if (r.Take("DEFINE"))
            {
                Definition? previous = null;
                do
                {
                    previous = Add(m.DefinitionList,new() { Id = Id(), Query = query, PreviousDefinition = previous });
                    Define(previous);
                } while (!r.Is("EVALUATE") && !r.End);
            }

            Evaluation? evaluation = null;
            do
            {
                r.Expect("EVALUATE");
                evaluation = Add(m.EvaluationList,new()
                    { Id = Id(), Query = query, PreviousEvaluation = evaluation, Table = Read() });
                if (r.Is("ORDER"))
                {
                    evaluation.OrderBy = Order(out var keys);
                    if (r.Take("START"))
                    {
                        r.Expect("AT");
                        StartValue? previous = null;
                        do
                        {
                            if (--keys < 0) throw r.Error("START AT has more values than ORDER BY has keys.");
                            previous = Add(m.StartValueList,new()
                                { Id = Id(), Evaluation = evaluation, PreviousValue = previous, Value = Read() });
                        } while (r.Take(","));
                    }
                }
            } while (r.Is("EVALUATE"));
        }

        private void Define(Definition definition)
        {
            if (r.Take("VAR"))
            {
                var name = Word();
                r.Expect("=");
                m.VariableDefinitionList.Add(new() { Id = Id(), Definition = definition, Name = name, Value = Read() });
            }
            else if (r.Take("TABLE"))
            {
                var table = Name();
                r.Expect("=");
                var value = Read();
                m.TableDefinitionList.Add(new() { Id = Id(), Definition = definition, Table = table,
                    Value = value, VisualShape = r.Is("WITH") ? Shape() : null });
            }
            else if (r.Take("FUNCTION")) Function(definition);
            else if (r.Is("MEASURE") || r.Is("COLUMN"))
            {
                bool measure = r.Read().Is("MEASURE");
                var table = Name();
                var name = Delimited(TokenKind.Bracket);
                r.Expect("=");
                var value = Read();
                if (measure) m.MeasureDefinitionList.Add(new()
                    { Id = Id(), Definition = definition, Table = table, Name = name, Value = value });
                else m.ColumnDefinitionList.Add(new()
                    { Id = Id(), Definition = definition, Table = table, Name = name, Value = value });
            }
            else throw r.Error("Expected MEASURE, COLUMN, VAR, TABLE or FUNCTION in DEFINE.");
        }

        private void Function(Definition definition)
        {
            var function = Add(m.FunctionDefinitionList,new()
                { Id = Id(), Definition = definition, FunctionName = ReadFunctionName() });
            r.Expect("=");
            r.Expect("(");
            FunctionParameter? previous = null;
            if (!r.Take(")"))
            {
                do
                {
                    var p = Add(m.FunctionParameterList,new()
                        { Id = Id(), FunctionDefinition = function, PreviousParameter = previous, Name = Word() });
                    if (r.Take(":"))
                    {
                        if (r.Current.Kind == TokenKind.Word && IsType(r.Current.Value.ToUpperInvariant()))
                            p.TypeName = Word().ToUpperInvariant();
                        if (r.Current.Kind == TokenKind.Word && IsSubtype(r.Current.Value.ToUpperInvariant()))
                        {
                            if (p.TypeName is not (null or "SCALAR")) throw r.Error("Only SCALAR can have a subtype.");
                            p.ScalarTypeName = Word().ToUpperInvariant();
                        }
                        if (r.Take("VAL")) m.ValueParameterList.Add(new() { Id = Id(), FunctionParameter = p });
                        else if (r.Take("EXPR")) m.ExpressionParameterList.Add(new() { Id = Id(), FunctionParameter = p });
                        else if (p.TypeName == null && p.ScalarTypeName == null) throw r.Error("Expected a parameter type or passing mode.");
                    }
                    if (r.Take("=")) p.DefaultValue = Read();
                    previous = p;
                } while (r.Take(","));
                r.Expect(")");
            }
            r.Expect("=>");
            function.Body = Read();
        }

        private OrderBy Order(out int keys)
        {
            r.Expect("ORDER");
            r.Expect("BY");
            var order = Add(m.OrderByList,new() { Id = Id() });
            SortKey? previous = null;
            keys = 0;
            do
            {
                keys++;
                previous = Add(m.SortKeyList,new()
                    { Id = Id(), OrderBy = order, PreviousKey = previous, Value = Read() });
                if (r.Take("ASC")) m.AscendingOrderList.Add(new() { Id = Id(), SortKey = previous });
                else if (r.Take("DESC")) m.DescendingOrderList.Add(new() { Id = Id(), SortKey = previous });
            } while (r.Take(","));
            return order;
        }

        private VisualShape Shape()
        {
            r.Expect("WITH");
            r.Expect("VISUAL");
            r.Expect("SHAPE");
            var shape = Add(m.VisualShapeList,new() { Id = Id() });
            VisualAxis? axis = null;
            do
            {
                r.Expect("AXIS");
                axis = Add(m.VisualAxisList,new() { Id = Id(), VisualShape = shape, PreviousAxis = axis });
                if (r.Take("ROWS")) m.RowAxisList.Add(new() { Id = Id(), VisualAxis = axis });
                else
                {
                    r.Expect("COLUMNS");
                    m.ColumnAxisList.Add(new() { Id = Id(), VisualAxis = axis });
                }
                VisualGroup? group = null;
                do
                {
                    r.Expect("GROUP");
                    group = Add(m.VisualGroupList,new() { Id = Id(), VisualAxis = axis, PreviousGroup = group });
                    GroupColumn? column = null;
                    do
                    {
                        column = Add(m.GroupColumnList,new()
                            { Id = Id(), VisualGroup = group, PreviousColumn = column, Column = Read() });
                    } while (r.Take(","));
                    r.Expect("TOTAL");
                    group.Total = Read();
                } while (r.Is("GROUP"));
                axis.OrderBy = Order(out _);
            } while (r.Is("AXIS"));
            if (r.Take("DENSIFY"))
            {
                if (r.Current.Kind != TokenKind.DoubleQuoted) throw r.Error("Expected a DENSIFY column name.");
                shape.DensifyName = r.Read().Value;
            }
            return shape;
        }
    }
}
