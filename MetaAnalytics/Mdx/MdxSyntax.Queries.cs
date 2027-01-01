using MetaAnalytics.Syntax;

namespace MetaAnalyticsMdx;

public static partial class MdxSyntax
{
    private sealed partial class Parser
    {
        private Query ReadQuery()
        {
            Enter();
            var query = Add(model.QueryList, new() { Id = Id() });
            if (input.Take("WITH"))
            {
                WithDefinition? previous = null;
                do
                {
                    if (input.Is("MEASURE"))
                        throw input.Error("Mixed-language WITH MEASURE definitions are outside the MDX syntax model.");
                    previous = Add(model.WithDefinitionList, new()
                    {
                        Id = Id(), Query = query, PreviousDefinition = previous, Calculation = ReadCalculation()
                    });
                } while (input.Take(",") || !input.Is("SELECT"));
            }
            input.Expect("SELECT");
            QueryAxis? axis = null;
            if (input.Take("*")) model.WildcardSelectionList.Add(new() { Id = Id(), Query = query });
            else if (!input.Is("FROM"))
                do { axis = ReadAxis(query, axis); } while (input.Take(","));
            input.Expect("FROM");
            if (input.Is("$SYSTEM"))
                throw input.Error("DMV rowset queries are outside the MDX syntax model.");
            bool nonVisual = input.Take("NON");
            if (nonVisual) input.Expect("VISUAL");
            if (nonVisual || input.Is("("))
            {
                input.Expect("(");
                var sub = Add(model.SubselectList, new() { Id = Id(), Query = query, InnerQuery = ReadQuery() });
                if (nonVisual) model.NonVisualSubselectList.Add(new() { Id = Id(), Subselect = sub });
                input.Expect(")");
            }
            else model.CubeSourceList.Add(new() { Id = Id(), Query = query, Cube = Name() });

            if (input.Take("WHERE")) query.Slicer = ReadExpression();
            if (input.Take("CELL"))
            {
                input.Expect("PROPERTIES");
                CellProperty? previous = null;
                do
                {
                    previous = Add(model.CellPropertyList, new()
                    {
                        Id = Id(), Query = query, PreviousProperty = previous, Property = ReadPath()
                    });
                } while (input.Take(","));
            }
            depth--;
            return query;
        }

        private QueryAxis ReadAxis(Query query, QueryAxis? previous)
        {
            bool nonEmpty = input.Take("NON");
            if (nonEmpty) input.Expect("EMPTY");
            var axis = Add(model.QueryAxisList, new()
            {
                Id = Id(), Query = query, PreviousAxis = previous, Members = ReadExpression()
            });
            if (nonEmpty) model.NonEmptyAxisList.Add(new() { Id = Id(), QueryAxis = axis });
            if (input.Take("DIMENSION") || input.Is("PROPERTIES"))
            {
                input.Expect("PROPERTIES");
                AxisProperty? property = null;
                do
                {
                    property = Add(model.AxisPropertyList, new()
                    {
                        Id = Id(), QueryAxis = axis, PreviousProperty = property, Property = ReadPath()
                    });
                } while (input.Take(","));
            }
            if (!input.Is("ON"))
            {
                // A DMV SELECT can project several column names before FROM.
                int ahead = 0;
                while (input.Peek(ahead).Is(",") &&
                    input.Peek(ahead + 1).Kind is TokenKind.Word or TokenKind.Bracket)
                    ahead += 2;
                if (input.Peek(ahead).Is("FROM") && input.Peek(ahead + 1).Is("$SYSTEM"))
                    throw input.Peek(ahead + 1).Error("DMV rowset queries are outside the MDX syntax model.");
            }
            input.Expect("ON");
            if (input.Current.Kind == TokenKind.Word && IsAxisName(input.Current.Value.ToUpperInvariant()))
                model.NamedAxisList.Add(new()
                {
                    Id = Id(), QueryAxis = axis, AxisName = input.Read().Value.ToUpperInvariant()
                });
            else
            {
                bool wrapped = input.Take("AXIS");
                if (wrapped) input.Expect("(");
                if (input.Current.Kind != TokenKind.Number || !IsAxisNumber(input.Current.Value))
                    throw input.Error("Expected an MDX axis name or number.");
                model.NumberedAxisList.Add(new() { Id = Id(), QueryAxis = axis, AxisNumber = input.Read().Value });
                if (wrapped) input.Expect(")");
            }
            return axis;
        }

        private Expression ReadPath()
        {
            if (input.Current.Kind == TokenKind.Word && ReservedOperand(input.Current.Value))
                throw input.Error("Expected a name.");
            var name = Add(model.NameReferenceList, new()
            {
                Id = Id(), Expression = NewExpression(), Identifier = Name()
            }).Expression;
            while (input.Take("."))
                name = Add(model.PropertyAccessList, new()
                {
                    Id = Id(), Expression = NewExpression(), Receiver = name, Identifier = Name()
                }).Expression;
            return name;
        }

        private Calculation ReadCalculation(bool setOnly = false)
        {
            bool set = input.Take("SET");
            if (!set)
            {
                if (setOnly) throw input.Error("STATIC and DYNAMIC apply only to SET.");
                input.Take("CALCULATED");
                input.Expect("MEMBER");
            }
            var name = ReadPath();
            input.Expect("AS");
            // In legacy definition syntax AS '...' encloses an MDX formula.
            // Decode once, then parse the complete inner expression into this graph.
            bool quoted = input.Current.Kind == TokenKind.SingleQuoted &&
                (input.Peek().Kind == TokenKind.End || input.Peek().Is(",") || input.Peek().Is(";") ||
                 input.Peek().Is("MEMBER") || input.Peek().Is("CALCULATED") ||
                 input.Peek().Is("SET") || input.Peek().Is("SELECT"));
            Expression formula;
            if (quoted)
            {
                var outer = input;
                var token = outer.Read();
                try
                {
                    input = new SyntaxReader(token.Value);
                    formula = ReadExpression();
                    if (!input.End) throw input.Error("Trailing input in quoted formula.");
                }
                catch (FormatException error) { throw token.Error("Invalid quoted MDX formula. " + error.Message); }
                finally { input = outer; }
            }
            else formula = ReadExpression();
            var calculation = Add(model.CalculationList, new() { Id = Id(), Name = name, Formula = formula });
            if (set) model.SetCalculationList.Add(new() { Id = Id(), Calculation = calculation });
            else model.MemberCalculationList.Add(new() { Id = Id(), Calculation = calculation });
            if (quoted) model.QuotedFormulaList.Add(new() { Id = Id(), Calculation = calculation });

            CalculationProperty? property = null;
            while (input.Is(",") && !input.Peek().Is("MEMBER") && !input.Peek().Is("CALCULATED") &&
                !input.Peek().Is("SET") && !input.Peek().Is("MEASURE"))
            {
                input.Read();
                var identifier = Name();
                input.Expect("=");
                property = Add(model.CalculationPropertyList, new()
                {
                    Id = Id(), Calculation = calculation, PreviousProperty = property, Identifier = identifier, Value = ReadExpression()
                });
            }
            return calculation;
        }

        private StatementBlock ReadBlock(bool scoped)
        {
            Enter();
            var block = Add(model.StatementBlockList, new() { Id = Id() });
            Statement? previous = null;
            while (!input.End && !(scoped && input.Is("END")))
            {
                var row = Add(model.StatementList, new() { Id = Id(), StatementBlock = block, PreviousStatement = previous });
                if (input.Take("CALCULATE")) model.CalculateStatementList.Add(new() { Id = Id(), Statement = row });
                else if (input.Take("CREATE"))
                {
                    bool session = input.Take("SESSION"), dynamicSet = input.Take("DYNAMIC");
                    bool staticSet = !dynamicSet && input.Take("STATIC"), hidden = input.Take("HIDDEN");
                    var create = Add(model.CreateStatementList, new()
                    {
                        Id = Id(), Statement = row, Calculation = ReadCalculation(dynamicSet || staticSet)
                    });
                    if (session) model.SessionCalculationList.Add(new() { Id = Id(), CreateStatement = create });
                    if (hidden) model.HiddenCalculationList.Add(new() { Id = Id(), CreateStatement = create });
                    if (dynamicSet) model.DynamicSetList.Add(new() { Id = Id(), CreateStatement = create });
                    if (staticSet) model.StaticSetList.Add(new() { Id = Id(), CreateStatement = create });
                }
                else if (input.Take("SCOPE"))
                {
                    if (!input.Is("(")) throw input.Error("SCOPE requires a parenthesized subcube.");
                    var subcube = ReadAtom();
                    input.Expect(";");
                    var body = ReadBlock(true);
                    input.Expect("END");
                    input.Expect("SCOPE");
                    model.ScopeStatementList.Add(new() { Id = Id(), Statement = row, Subcube = subcube, Body = body });
                }
                else if (input.Take("FREEZE"))
                    model.FreezeStatementList.Add(new() { Id = Id(), Statement = row, Subcube = ReadExpression() });
                else
                {
                    if (input.Current.Kind is not (TokenKind.Bracket or TokenKind.Word) && !input.Is("(") && !input.Is("&"))
                        throw input.Error("Expected an MDX assignment target.");
                    var target = ReadAtom();
                    input.Expect("=");
                    model.AssignmentList.Add(new() { Id = Id(), Statement = row, Target = target, Value = ReadExpression() });
                }
                previous = row;
                if (!input.End) input.Expect(";");
            }
            depth--;
            return block;
        }
    }
}
