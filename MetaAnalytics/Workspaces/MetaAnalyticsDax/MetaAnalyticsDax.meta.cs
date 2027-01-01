#nullable enable
using System;
using System.Collections.Generic;

namespace MetaAnalyticsDax;

public sealed partial class Addition
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Argument
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public Argument? PreviousArgument { get; set; }
    public Expression? Value { get; set; }
}

public sealed partial class AscendingOrder
{
    public string Id { get; set; } = null!;
    public SortKey SortKey { get; set; } = null!;
}

public sealed partial class BinaryOperation
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Left { get; set; } = null!;
    public Expression Right { get; set; } = null!;
}

public sealed partial class BlankOrdering
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Direction { get; set; } = null!;
}

public sealed partial class BlanksDefault
{
    public string Id { get; set; } = null!;
    public BlankOrdering BlankOrdering { get; set; } = null!;
}

public sealed partial class BlanksFirst
{
    public string Id { get; set; } = null!;
    public BlankOrdering BlankOrdering { get; set; } = null!;
}

public sealed partial class BlanksLast
{
    public string Id { get; set; } = null!;
    public BlankOrdering BlankOrdering { get; set; } = null!;
}

public sealed partial class ColumnAxis
{
    public string Id { get; set; } = null!;
    public VisualAxis VisualAxis { get; set; } = null!;
}

public sealed partial class ColumnDefinition
{
    public string Id { get; set; } = null!;
    public Definition Definition { get; set; } = null!;
    public Identifier Table { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Expression Value { get; set; } = null!;
}

public sealed partial class Concatenation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Conjunction
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class DateTimeLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public string Value { get; set; } = null!;
}

public sealed partial class Definition
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
    public Definition? PreviousDefinition { get; set; }
}

public sealed partial class DescendingOrder
{
    public string Id { get; set; } = null!;
    public SortKey SortKey { get; set; } = null!;
}

public sealed partial class Disjunction
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Division
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Equality
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Evaluation
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
    public Evaluation? PreviousEvaluation { get; set; }
    public Expression Table { get; set; } = null!;
    public OrderBy? OrderBy { get; set; }
}

public sealed partial class Exponentiation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Expression
{
    public string Id { get; set; } = null!;
}

public sealed partial class ExpressionParameter
{
    public string Id { get; set; } = null!;
    public FunctionParameter FunctionParameter { get; set; } = null!;
}

public sealed partial class ExpressionRoot
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class FalseLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class FieldReference
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Identifier? Qualifier { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class FunctionCall
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public FunctionName FunctionName { get; set; } = null!;
}

public sealed partial class FunctionDefinition
{
    public string Id { get; set; } = null!;
    public Definition Definition { get; set; } = null!;
    public FunctionName FunctionName { get; set; } = null!;
    public Expression Body { get; set; } = null!;
}

public sealed partial class FunctionName
{
    public string Id { get; set; } = null!;
    public FunctionName? Qualifier { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class FunctionParameter
{
    public string Id { get; set; } = null!;
    public FunctionDefinition FunctionDefinition { get; set; } = null!;
    public FunctionParameter? PreviousParameter { get; set; }
    public string Name { get; set; } = null!;
    public string? TypeName { get; set; }
    public string? ScalarTypeName { get; set; }
    public Expression? DefaultValue { get; set; }
}

public sealed partial class GreaterOrEqual
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class GreaterThan
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class GroupColumn
{
    public string Id { get; set; } = null!;
    public VisualGroup VisualGroup { get; set; } = null!;
    public GroupColumn? PreviousColumn { get; set; }
    public Expression Column { get; set; } = null!;
}

public sealed partial class Identifier
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class Inequality
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class LessOrEqual
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class LessThan
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class LevelReference
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Field { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class LogicalNot
{
    public string Id { get; set; } = null!;
    public UnaryOperation UnaryOperation { get; set; } = null!;
}

public sealed partial class MeasureDefinition
{
    public string Id { get; set; } = null!;
    public Definition Definition { get; set; } = null!;
    public Identifier Table { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Expression Value { get; set; } = null!;
}

public sealed partial class Membership
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Multiplication
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class NameReference
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class Negative
{
    public string Id { get; set; } = null!;
    public UnaryOperation UnaryOperation { get; set; } = null!;
}

public sealed partial class NumberLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public string Value { get; set; } = null!;
}

public sealed partial class OrderBy
{
    public string Id { get; set; } = null!;
}

public sealed partial class ParameterReference
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class Positive
{
    public string Id { get; set; } = null!;
    public UnaryOperation UnaryOperation { get; set; } = null!;
}

public sealed partial class Query
{
    public string Id { get; set; } = null!;
}

public sealed partial class QuotedIdentifier
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class RowAxis
{
    public string Id { get; set; } = null!;
    public VisualAxis VisualAxis { get; set; } = null!;
}

public sealed partial class RowConstructor
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class RowElement
{
    public string Id { get; set; } = null!;
    public RowConstructor RowConstructor { get; set; } = null!;
    public RowElement? PreviousElement { get; set; }
    public Expression Value { get; set; } = null!;
}

public sealed partial class SortKey
{
    public string Id { get; set; } = null!;
    public OrderBy OrderBy { get; set; } = null!;
    public SortKey? PreviousKey { get; set; }
    public Expression Value { get; set; } = null!;
}

public sealed partial class StartValue
{
    public string Id { get; set; } = null!;
    public Evaluation Evaluation { get; set; } = null!;
    public StartValue? PreviousValue { get; set; }
    public Expression Value { get; set; } = null!;
}

public sealed partial class StrictEquality
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Subtraction
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class TableConstructor
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class TableDefinition
{
    public string Id { get; set; } = null!;
    public Definition Definition { get; set; } = null!;
    public Identifier Table { get; set; } = null!;
    public Expression Value { get; set; } = null!;
    public VisualShape? VisualShape { get; set; }
}

public sealed partial class TableElement
{
    public string Id { get; set; } = null!;
    public TableConstructor TableConstructor { get; set; } = null!;
    public TableElement? PreviousElement { get; set; }
    public Expression Value { get; set; } = null!;
}

public sealed partial class TextLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public string Value { get; set; } = null!;
}

public sealed partial class TrueLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class UnaryOperation
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Operand { get; set; } = null!;
}

public sealed partial class ValueParameter
{
    public string Id { get; set; } = null!;
    public FunctionParameter FunctionParameter { get; set; } = null!;
}

public sealed partial class VariableBinding
{
    public string Id { get; set; } = null!;
    public VariableScope VariableScope { get; set; } = null!;
    public VariableBinding? PreviousBinding { get; set; }
    public string Name { get; set; } = null!;
    public Expression Value { get; set; } = null!;
}

public sealed partial class VariableDefinition
{
    public string Id { get; set; } = null!;
    public Definition Definition { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Expression Value { get; set; } = null!;
}

public sealed partial class VariableScope
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Result { get; set; } = null!;
}

public sealed partial class VisualAxis
{
    public string Id { get; set; } = null!;
    public VisualShape VisualShape { get; set; } = null!;
    public VisualAxis? PreviousAxis { get; set; }
    public OrderBy OrderBy { get; set; } = null!;
}

public sealed partial class VisualGroup
{
    public string Id { get; set; } = null!;
    public VisualAxis VisualAxis { get; set; } = null!;
    public VisualGroup? PreviousGroup { get; set; }
    public Expression Total { get; set; } = null!;
}

public sealed partial class VisualShape
{
    public string Id { get; set; } = null!;
    public string? DensifyName { get; set; }
}

public sealed partial class MetaAnalyticsDaxModel
{
    public static MetaAnalyticsDaxModel CreateEmpty() => new();

    public List<Addition> AdditionList { get; set; } = new();
    public RecordCollection<Addition> Additions => new(this, static model => model.AdditionList, static record => record.Id);

    public List<Argument> ArgumentList { get; set; } = new();
    public RecordCollection<Argument> Arguments => new(this, static model => model.ArgumentList, static record => record.Id);

    public List<AscendingOrder> AscendingOrderList { get; set; } = new();
    public RecordCollection<AscendingOrder> AscendingOrders => new(this, static model => model.AscendingOrderList, static record => record.Id);

    public List<BinaryOperation> BinaryOperationList { get; set; } = new();
    public RecordCollection<BinaryOperation> BinaryOperations => new(this, static model => model.BinaryOperationList, static record => record.Id);

    public List<BlankOrdering> BlankOrderingList { get; set; } = new();
    public RecordCollection<BlankOrdering> BlankOrderings => new(this, static model => model.BlankOrderingList, static record => record.Id);

    public List<BlanksDefault> BlanksDefaultList { get; set; } = new();
    public RecordCollection<BlanksDefault> BlanksDefaults => new(this, static model => model.BlanksDefaultList, static record => record.Id);

    public List<BlanksFirst> BlanksFirstList { get; set; } = new();
    public RecordCollection<BlanksFirst> BlanksFirsts => new(this, static model => model.BlanksFirstList, static record => record.Id);

    public List<BlanksLast> BlanksLastList { get; set; } = new();
    public RecordCollection<BlanksLast> BlanksLasts => new(this, static model => model.BlanksLastList, static record => record.Id);

    public List<ColumnAxis> ColumnAxisList { get; set; } = new();
    public RecordCollection<ColumnAxis> ColumnAxiss => new(this, static model => model.ColumnAxisList, static record => record.Id);

    public List<ColumnDefinition> ColumnDefinitionList { get; set; } = new();
    public RecordCollection<ColumnDefinition> ColumnDefinitions => new(this, static model => model.ColumnDefinitionList, static record => record.Id);

    public List<Concatenation> ConcatenationList { get; set; } = new();
    public RecordCollection<Concatenation> Concatenations => new(this, static model => model.ConcatenationList, static record => record.Id);

    public List<Conjunction> ConjunctionList { get; set; } = new();
    public RecordCollection<Conjunction> Conjunctions => new(this, static model => model.ConjunctionList, static record => record.Id);

    public List<DateTimeLiteral> DateTimeLiteralList { get; set; } = new();
    public RecordCollection<DateTimeLiteral> DateTimeLiterals => new(this, static model => model.DateTimeLiteralList, static record => record.Id);

    public List<Definition> DefinitionList { get; set; } = new();
    public RecordCollection<Definition> Definitions => new(this, static model => model.DefinitionList, static record => record.Id);

    public List<DescendingOrder> DescendingOrderList { get; set; } = new();
    public RecordCollection<DescendingOrder> DescendingOrders => new(this, static model => model.DescendingOrderList, static record => record.Id);

    public List<Disjunction> DisjunctionList { get; set; } = new();
    public RecordCollection<Disjunction> Disjunctions => new(this, static model => model.DisjunctionList, static record => record.Id);

    public List<Division> DivisionList { get; set; } = new();
    public RecordCollection<Division> Divisions => new(this, static model => model.DivisionList, static record => record.Id);

    public List<Equality> EqualityList { get; set; } = new();
    public RecordCollection<Equality> Equalitys => new(this, static model => model.EqualityList, static record => record.Id);

    public List<Evaluation> EvaluationList { get; set; } = new();
    public RecordCollection<Evaluation> Evaluations => new(this, static model => model.EvaluationList, static record => record.Id);

    public List<Exponentiation> ExponentiationList { get; set; } = new();
    public RecordCollection<Exponentiation> Exponentiations => new(this, static model => model.ExponentiationList, static record => record.Id);

    public List<Expression> ExpressionList { get; set; } = new();
    public RecordCollection<Expression> Expressions => new(this, static model => model.ExpressionList, static record => record.Id);

    public List<ExpressionParameter> ExpressionParameterList { get; set; } = new();
    public RecordCollection<ExpressionParameter> ExpressionParameters => new(this, static model => model.ExpressionParameterList, static record => record.Id);

    public List<ExpressionRoot> ExpressionRootList { get; set; } = new();
    public RecordCollection<ExpressionRoot> ExpressionRoots => new(this, static model => model.ExpressionRootList, static record => record.Id);

    public List<FalseLiteral> FalseLiteralList { get; set; } = new();
    public RecordCollection<FalseLiteral> FalseLiterals => new(this, static model => model.FalseLiteralList, static record => record.Id);

    public List<FieldReference> FieldReferenceList { get; set; } = new();
    public RecordCollection<FieldReference> FieldReferences => new(this, static model => model.FieldReferenceList, static record => record.Id);

    public List<FunctionCall> FunctionCallList { get; set; } = new();
    public RecordCollection<FunctionCall> FunctionCalls => new(this, static model => model.FunctionCallList, static record => record.Id);

    public List<FunctionDefinition> FunctionDefinitionList { get; set; } = new();
    public RecordCollection<FunctionDefinition> FunctionDefinitions => new(this, static model => model.FunctionDefinitionList, static record => record.Id);

    public List<FunctionName> FunctionNameList { get; set; } = new();
    public RecordCollection<FunctionName> FunctionNames => new(this, static model => model.FunctionNameList, static record => record.Id);

    public List<FunctionParameter> FunctionParameterList { get; set; } = new();
    public RecordCollection<FunctionParameter> FunctionParameters => new(this, static model => model.FunctionParameterList, static record => record.Id);

    public List<GreaterOrEqual> GreaterOrEqualList { get; set; } = new();
    public RecordCollection<GreaterOrEqual> GreaterOrEquals => new(this, static model => model.GreaterOrEqualList, static record => record.Id);

    public List<GreaterThan> GreaterThanList { get; set; } = new();
    public RecordCollection<GreaterThan> GreaterThans => new(this, static model => model.GreaterThanList, static record => record.Id);

    public List<GroupColumn> GroupColumnList { get; set; } = new();
    public RecordCollection<GroupColumn> GroupColumns => new(this, static model => model.GroupColumnList, static record => record.Id);

    public List<Identifier> IdentifierList { get; set; } = new();
    public RecordCollection<Identifier> Identifiers => new(this, static model => model.IdentifierList, static record => record.Id);

    public List<Inequality> InequalityList { get; set; } = new();
    public RecordCollection<Inequality> Inequalitys => new(this, static model => model.InequalityList, static record => record.Id);

    public List<LessOrEqual> LessOrEqualList { get; set; } = new();
    public RecordCollection<LessOrEqual> LessOrEquals => new(this, static model => model.LessOrEqualList, static record => record.Id);

    public List<LessThan> LessThanList { get; set; } = new();
    public RecordCollection<LessThan> LessThans => new(this, static model => model.LessThanList, static record => record.Id);

    public List<LevelReference> LevelReferenceList { get; set; } = new();
    public RecordCollection<LevelReference> LevelReferences => new(this, static model => model.LevelReferenceList, static record => record.Id);

    public List<LogicalNot> LogicalNotList { get; set; } = new();
    public RecordCollection<LogicalNot> LogicalNots => new(this, static model => model.LogicalNotList, static record => record.Id);

    public List<MeasureDefinition> MeasureDefinitionList { get; set; } = new();
    public RecordCollection<MeasureDefinition> MeasureDefinitions => new(this, static model => model.MeasureDefinitionList, static record => record.Id);

    public List<Membership> MembershipList { get; set; } = new();
    public RecordCollection<Membership> Memberships => new(this, static model => model.MembershipList, static record => record.Id);

    public List<Multiplication> MultiplicationList { get; set; } = new();
    public RecordCollection<Multiplication> Multiplications => new(this, static model => model.MultiplicationList, static record => record.Id);

    public List<NameReference> NameReferenceList { get; set; } = new();
    public RecordCollection<NameReference> NameReferences => new(this, static model => model.NameReferenceList, static record => record.Id);

    public List<Negative> NegativeList { get; set; } = new();
    public RecordCollection<Negative> Negatives => new(this, static model => model.NegativeList, static record => record.Id);

    public List<NumberLiteral> NumberLiteralList { get; set; } = new();
    public RecordCollection<NumberLiteral> NumberLiterals => new(this, static model => model.NumberLiteralList, static record => record.Id);

    public List<OrderBy> OrderByList { get; set; } = new();
    public RecordCollection<OrderBy> OrderBys => new(this, static model => model.OrderByList, static record => record.Id);

    public List<ParameterReference> ParameterReferenceList { get; set; } = new();
    public RecordCollection<ParameterReference> ParameterReferences => new(this, static model => model.ParameterReferenceList, static record => record.Id);

    public List<Positive> PositiveList { get; set; } = new();
    public RecordCollection<Positive> Positives => new(this, static model => model.PositiveList, static record => record.Id);

    public List<Query> QueryList { get; set; } = new();
    public RecordCollection<Query> Querys => new(this, static model => model.QueryList, static record => record.Id);

    public List<QuotedIdentifier> QuotedIdentifierList { get; set; } = new();
    public RecordCollection<QuotedIdentifier> QuotedIdentifiers => new(this, static model => model.QuotedIdentifierList, static record => record.Id);

    public List<RowAxis> RowAxisList { get; set; } = new();
    public RecordCollection<RowAxis> RowAxiss => new(this, static model => model.RowAxisList, static record => record.Id);

    public List<RowConstructor> RowConstructorList { get; set; } = new();
    public RecordCollection<RowConstructor> RowConstructors => new(this, static model => model.RowConstructorList, static record => record.Id);

    public List<RowElement> RowElementList { get; set; } = new();
    public RecordCollection<RowElement> RowElements => new(this, static model => model.RowElementList, static record => record.Id);

    public List<SortKey> SortKeyList { get; set; } = new();
    public RecordCollection<SortKey> SortKeys => new(this, static model => model.SortKeyList, static record => record.Id);

    public List<StartValue> StartValueList { get; set; } = new();
    public RecordCollection<StartValue> StartValues => new(this, static model => model.StartValueList, static record => record.Id);

    public List<StrictEquality> StrictEqualityList { get; set; } = new();
    public RecordCollection<StrictEquality> StrictEqualitys => new(this, static model => model.StrictEqualityList, static record => record.Id);

    public List<Subtraction> SubtractionList { get; set; } = new();
    public RecordCollection<Subtraction> Subtractions => new(this, static model => model.SubtractionList, static record => record.Id);

    public List<TableConstructor> TableConstructorList { get; set; } = new();
    public RecordCollection<TableConstructor> TableConstructors => new(this, static model => model.TableConstructorList, static record => record.Id);

    public List<TableDefinition> TableDefinitionList { get; set; } = new();
    public RecordCollection<TableDefinition> TableDefinitions => new(this, static model => model.TableDefinitionList, static record => record.Id);

    public List<TableElement> TableElementList { get; set; } = new();
    public RecordCollection<TableElement> TableElements => new(this, static model => model.TableElementList, static record => record.Id);

    public List<TextLiteral> TextLiteralList { get; set; } = new();
    public RecordCollection<TextLiteral> TextLiterals => new(this, static model => model.TextLiteralList, static record => record.Id);

    public List<TrueLiteral> TrueLiteralList { get; set; } = new();
    public RecordCollection<TrueLiteral> TrueLiterals => new(this, static model => model.TrueLiteralList, static record => record.Id);

    public List<UnaryOperation> UnaryOperationList { get; set; } = new();
    public RecordCollection<UnaryOperation> UnaryOperations => new(this, static model => model.UnaryOperationList, static record => record.Id);

    public List<ValueParameter> ValueParameterList { get; set; } = new();
    public RecordCollection<ValueParameter> ValueParameters => new(this, static model => model.ValueParameterList, static record => record.Id);

    public List<VariableBinding> VariableBindingList { get; set; } = new();
    public RecordCollection<VariableBinding> VariableBindings => new(this, static model => model.VariableBindingList, static record => record.Id);

    public List<VariableDefinition> VariableDefinitionList { get; set; } = new();
    public RecordCollection<VariableDefinition> VariableDefinitions => new(this, static model => model.VariableDefinitionList, static record => record.Id);

    public List<VariableScope> VariableScopeList { get; set; } = new();
    public RecordCollection<VariableScope> VariableScopes => new(this, static model => model.VariableScopeList, static record => record.Id);

    public List<VisualAxis> VisualAxisList { get; set; } = new();
    public RecordCollection<VisualAxis> VisualAxiss => new(this, static model => model.VisualAxisList, static record => record.Id);

    public List<VisualGroup> VisualGroupList { get; set; } = new();
    public RecordCollection<VisualGroup> VisualGroups => new(this, static model => model.VisualGroupList, static record => record.Id);

    public List<VisualShape> VisualShapeList { get; set; } = new();
    public RecordCollection<VisualShape> VisualShapes => new(this, static model => model.VisualShapeList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaAnalyticsDaxModel model,
        global::System.Func<MetaAnalyticsDaxModel, List<T>> getRecords,
        global::System.Func<T, string> getId) : IReadOnlyList<T>
    {
        private List<T> Records => getRecords(model);

        public int Count => Records.Count;
        public T this[int index] => Records[index];
        public T this[string id]
        {
            get
            {
                foreach (var record in Records)
                {
                    if (global::System.StringComparer.Ordinal.Equals(getId(record), id))
                        return record;
                }

                throw new KeyNotFoundException($"Record '{id}' was not found.");
            }
        }

        public void Add(T record) => Records.Add(record);
        public IEnumerator<T> GetEnumerator() => Records.GetEnumerator();
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() =>
            GetEnumerator();
    }
}

public static partial class MetaAnalyticsDaxInstance
{
    public static MetaAnalyticsDaxModel Create()
    {
        var model = MetaAnalyticsDaxModel.CreateEmpty();

        return model;
    }
}
