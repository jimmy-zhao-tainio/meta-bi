using System.Text;
using MetaAnalytics.Syntax;

namespace MetaAnalyticsMdx;

public static partial class MdxSyntax
{
    private sealed partial class Writer
    {
        private string QueryText(Query query)
        {
            Enter();
            Visit(query);
            var text = new StringBuilder();
            var with = Ordered(definitions[query], d => d.PreviousDefinition);
            if (with.Count != 0)
            {
                text.Append("WITH\n");
                foreach (var item in with) text.Append(CalculationText(item.Calculation)).Append('\n');
            }
            text.Append("SELECT ");
            var axisList = Ordered(axes[query], a => a.PreviousAxis);
            if (Flag(wildcard, query))
            {
                if (axisList.Count != 0) throw new InvalidOperationException("An MDX wildcard cannot also specify axes.");
                text.Append("* ");
            }
            else if (axisList.Count != 0) text.Append(string.Join(",\n", axisList.Select(Axis))).Append('\n');
            text.Append("FROM ");
            switch (Variant(sources, query))
            {
                case CubeSource cube: text.Append(Name(cube.Cube)); break;
                case Subselect sub:
                    if (Flag(nonVisual, sub)) text.Append("NON VISUAL ");
                    text.Append('(').Append(QueryText(sub.InnerQuery)).Append(')');
                    break;
            }
            if (query.Slicer != null) text.Append("\nWHERE ").Append(Expr(query.Slicer));
            var cellList = Ordered(cells[query], x => x.PreviousProperty);
            if (cellList.Count != 0)
                text.Append("\nCELL PROPERTIES ").Append(string.Join(", ", cellList.Select(x => Path(x.Property))));
            depth--;
            return text.ToString();
        }

        private string Path(Expression expression)
        {
            Enter();
            string text = Variant(expressions, Visit(expression)) switch
            {
                PropertyAccess p => Path(p.Receiver) + "." + Name(p.Identifier),
                NameReference n => Reference(n.Identifier),
                _ => throw new InvalidOperationException("Expected a qualified MDX name.")
            };
            depth--;
            return text;
        }

        private string Axis(QueryAxis axis)
        {
            string members = Expr(axis.Members);
            if (Flag(nonEmpty, axis)) members = "NON EMPTY " + members;
            var props = Ordered(properties[axis], x => x.PreviousProperty);
            if (props.Count != 0)
                members += " DIMENSION PROPERTIES " + string.Join(", ", props.Select(p => Path(p.Property)));
            var target = Variant(axisNames, axis) switch
            {
                NamedAxis name when IsAxisName(name.AxisName) => name.AxisName,
                NumberedAxis number when IsAxisNumber(number.AxisNumber) => number.AxisNumber,
                _ => throw new InvalidOperationException("Invalid MDX axis specification.")
            };
            return members + " ON " + target;
        }

        private string CalculationText(Calculation calculation)
        {
            bool set = Variant(calculations, Visit(calculation)) is SetCalculation;
            string name = Path(calculation.Name);
            string formula = Expr(calculation.Formula);
            if (Flag(enclosed, calculation)) formula = SyntaxText.SingleQuoted(formula);
            else if (Required(expressions, calculation.Formula) is StringLiteral s && singleQuoted.ContainsKey(s))
                throw new InvalidOperationException("An unwrapped MDX string formula requires double quotes.");
            var text = new StringBuilder(set ? "SET " : "MEMBER ").Append(name).Append(" AS ").Append(formula);
            foreach (var property in Ordered(options[calculation], p => p.PreviousProperty))
                text.Append(", ").Append(Name(property.Identifier)).Append(" = ").Append(Expr(property.Value));
            return text.ToString();
        }

        private string Script(StatementBlock root)
        {
            var output = new StringBuilder();
            Block(root, "");
            return output.Length == 0 ? throw new InvalidOperationException("Empty MDX script.") : output.ToString().TrimEnd('\n');

            void Block(StatementBlock block, string indent)
            {
                Enter();
                Visit(block);
                foreach (var statement in Ordered(blocks[block], x => x.PreviousStatement))
                {
                    output.Append(indent);
                    switch (Variant(statements, statement))
                    {
                        case CalculateStatement: output.Append("CALCULATE"); break;
                        case CreateStatement create:
                            output.Append("CREATE ");
                            if (Flag(session, create)) output.Append("SESSION ");
                            bool dynamicSet = Flag(dynamicSets, create), staticSet = Flag(staticSets, create);
                            if (dynamicSet || staticSet)
                            {
                                if (dynamicSet == staticSet || Required(calculations, create.Calculation) is not SetCalculation)
                                    throw new InvalidOperationException("Expected STATIC or DYNAMIC on an MDX set.");
                                output.Append(dynamicSet ? "DYNAMIC " : "STATIC ");
                            }
                            if (Flag(hidden, create)) output.Append("HIDDEN ");
                            output.Append(CalculationText(create.Calculation));
                            break;
                        case ScopeStatement scope:
                            if (Required(expressions, scope.Subcube) is not (TupleExpression or ParenthesizedExpression))
                                throw new InvalidOperationException("SCOPE requires a parenthesized subcube.");
                            output.Append("SCOPE").Append(Expr(scope.Subcube)).Append(";\n");
                            Block(scope.Body, indent + "  ");
                            output.Append(indent).Append("END SCOPE");
                            break;
                        case Assignment assignment:
                            if (Required(expressions, assignment.Target) is not (NameReference or ThisReference or
                                PropertyAccess or KeyAccess or TupleExpression or ParenthesizedExpression or FunctionCall))
                                throw new InvalidOperationException("Invalid MDX assignment target.");
                            output.Append(Expr(assignment.Target)).Append(" = ").Append(Expr(assignment.Value));
                            break;
                        case FreezeStatement freeze:
                            output.Append("FREEZE ").Append(Expr(freeze.Subcube));
                            break;
                    }
                    output.Append(";\n");
                }
                depth--;
            }
        }
    }
}
