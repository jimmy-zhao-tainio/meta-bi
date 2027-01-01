#nullable enable
using System;
using System.Collections.Generic;

namespace MetaAnalyticsMdx;

public sealed partial class AliasedExpression
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Value { get; set; } = null!;
    public Identifier Alias { get; set; } = null!;
}

public sealed partial class AndOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Argument
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public Expression? Value { get; set; }
    public Argument? PreviousArgument { get; set; }
}

public sealed partial class Assignment
{
    public string Id { get; set; } = null!;
    public Statement Statement { get; set; } = null!;
    public Expression Target { get; set; } = null!;
    public Expression Value { get; set; } = null!;
}

public sealed partial class AxisProperty
{
    public string Id { get; set; } = null!;
    public QueryAxis QueryAxis { get; set; } = null!;
    public Expression Property { get; set; } = null!;
    public AxisProperty? PreviousProperty { get; set; }
}

public sealed partial class BinaryOperation
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Left { get; set; } = null!;
    public Expression Right { get; set; } = null!;
}

public sealed partial class CalculateStatement
{
    public string Id { get; set; } = null!;
    public Statement Statement { get; set; } = null!;
}

public sealed partial class Calculation
{
    public string Id { get; set; } = null!;
    public Expression Name { get; set; } = null!;
    public Expression Formula { get; set; } = null!;
}

public sealed partial class CalculationProperty
{
    public string Id { get; set; } = null!;
    public Calculation Calculation { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public Expression Value { get; set; } = null!;
    public CalculationProperty? PreviousProperty { get; set; }
}

public sealed partial class CaseExpression
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression? Selector { get; set; }
    public Expression? Otherwise { get; set; }
}

public sealed partial class CellProperty
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
    public Expression Property { get; set; } = null!;
    public CellProperty? PreviousProperty { get; set; }
}

public sealed partial class CreateStatement
{
    public string Id { get; set; } = null!;
    public Statement Statement { get; set; } = null!;
    public Calculation Calculation { get; set; } = null!;
}

public sealed partial class CubeSource
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
    public Identifier Cube { get; set; } = null!;
}

public sealed partial class DelimitedIdentifier
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class DivideOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class Document
{
    public string Id { get; set; } = null!;
}

public sealed partial class DynamicSet
{
    public string Id { get; set; } = null!;
    public CreateStatement CreateStatement { get; set; } = null!;
}

public sealed partial class EagerHint
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class EqualTo
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class ExistingOperation
{
    public string Id { get; set; } = null!;
    public UnaryOperation UnaryOperation { get; set; } = null!;
}

public sealed partial class Expression
{
    public string Id { get; set; } = null!;
}

public sealed partial class ExpressionDocument
{
    public string Id { get; set; } = null!;
    public Document Document { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class FalseLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class FreezeStatement
{
    public string Id { get; set; } = null!;
    public Statement Statement { get; set; } = null!;
    public Expression Subcube { get; set; } = null!;
}

public sealed partial class FunctionCall
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Function { get; set; } = null!;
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

public sealed partial class HiddenCalculation
{
    public string Id { get; set; } = null!;
    public CreateStatement CreateStatement { get; set; } = null!;
}

public sealed partial class Identifier
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class IsOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class KeyAccess
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression? Receiver { get; set; }
}

public sealed partial class KeyComponent
{
    public string Id { get; set; } = null!;
    public KeyAccess KeyAccess { get; set; } = null!;
    public string KeyValue { get; set; } = null!;
    public KeyComponent? PreviousComponent { get; set; }
}

public sealed partial class LazyHint
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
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

public sealed partial class LibraryAccess
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Library { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class MemberCalculation
{
    public string Id { get; set; } = null!;
    public Calculation Calculation { get; set; } = null!;
}

public sealed partial class MinusOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class MultiplyOperation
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

public sealed partial class NamedAxis
{
    public string Id { get; set; } = null!;
    public QueryAxis QueryAxis { get; set; } = null!;
    public string AxisName { get; set; } = null!;
}

public sealed partial class NonEmptyAxis
{
    public string Id { get; set; } = null!;
    public QueryAxis QueryAxis { get; set; } = null!;
}

public sealed partial class NonVisualSubselect
{
    public string Id { get; set; } = null!;
    public Subselect Subselect { get; set; } = null!;
}

public sealed partial class NotEqualTo
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class NotOperation
{
    public string Id { get; set; } = null!;
    public UnaryOperation UnaryOperation { get; set; } = null!;
}

public sealed partial class NullLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class NumberedAxis
{
    public string Id { get; set; } = null!;
    public QueryAxis QueryAxis { get; set; } = null!;
    public string AxisNumber { get; set; } = null!;
}

public sealed partial class NumericLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public string NumberText { get; set; } = null!;
}

public sealed partial class OrOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class ParenthesizedExpression
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Inner { get; set; } = null!;
}

public sealed partial class PlusOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class PowerOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class PropertyAccess
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Receiver { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class Query
{
    public string Id { get; set; } = null!;
    public Expression? Slicer { get; set; }
}

public sealed partial class QueryAxis
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
    public Expression Members { get; set; } = null!;
    public QueryAxis? PreviousAxis { get; set; }
}

public sealed partial class QueryDocument
{
    public string Id { get; set; } = null!;
    public Document Document { get; set; } = null!;
    public Query Query { get; set; } = null!;
}

public sealed partial class QuotedFormula
{
    public string Id { get; set; } = null!;
    public Calculation Calculation { get; set; } = null!;
}

public sealed partial class RangeOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class ScopeStatement
{
    public string Id { get; set; } = null!;
    public Statement Statement { get; set; } = null!;
    public Expression Subcube { get; set; } = null!;
    public StatementBlock Body { get; set; } = null!;
}

public sealed partial class ScriptDocument
{
    public string Id { get; set; } = null!;
    public Document Document { get; set; } = null!;
    public StatementBlock StatementBlock { get; set; } = null!;
}

public sealed partial class SessionCalculation
{
    public string Id { get; set; } = null!;
    public CreateStatement CreateStatement { get; set; } = null!;
}

public sealed partial class SetCalculation
{
    public string Id { get; set; } = null!;
    public Calculation Calculation { get; set; } = null!;
}

public sealed partial class SetElement
{
    public string Id { get; set; } = null!;
    public SetExpression SetExpression { get; set; } = null!;
    public Expression Element { get; set; } = null!;
    public SetElement? PreviousElement { get; set; }
}

public sealed partial class SetExpression
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class SingleQuotedLiteral
{
    public string Id { get; set; } = null!;
    public StringLiteral StringLiteral { get; set; } = null!;
}

public sealed partial class Statement
{
    public string Id { get; set; } = null!;
    public StatementBlock StatementBlock { get; set; } = null!;
    public Statement? PreviousStatement { get; set; }
}

public sealed partial class StatementBlock
{
    public string Id { get; set; } = null!;
}

public sealed partial class StaticSet
{
    public string Id { get; set; } = null!;
    public CreateStatement CreateStatement { get; set; } = null!;
}

public sealed partial class StrictHint
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class StringLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public string Value { get; set; } = null!;
}

public sealed partial class Subselect
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
    public Query InnerQuery { get; set; } = null!;
}

public sealed partial class ThisReference
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class TrueLiteral
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class TupleExpression
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
}

public sealed partial class TupleMember
{
    public string Id { get; set; } = null!;
    public TupleExpression TupleExpression { get; set; } = null!;
    public Expression Member { get; set; } = null!;
    public TupleMember? PreviousMember { get; set; }
}

public sealed partial class UnaryMinus
{
    public string Id { get; set; } = null!;
    public UnaryOperation UnaryOperation { get; set; } = null!;
}

public sealed partial class UnaryOperation
{
    public string Id { get; set; } = null!;
    public Expression Expression { get; set; } = null!;
    public Expression Operand { get; set; } = null!;
}

public sealed partial class UnaryPlus
{
    public string Id { get; set; } = null!;
    public UnaryOperation UnaryOperation { get; set; } = null!;
}

public sealed partial class WhenClause
{
    public string Id { get; set; } = null!;
    public CaseExpression CaseExpression { get; set; } = null!;
    public Expression Condition { get; set; } = null!;
    public Expression Result { get; set; } = null!;
    public WhenClause? PreviousClause { get; set; }
}

public sealed partial class WildcardSelection
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
}

public sealed partial class WithDefinition
{
    public string Id { get; set; } = null!;
    public Query Query { get; set; } = null!;
    public Calculation Calculation { get; set; } = null!;
    public WithDefinition? PreviousDefinition { get; set; }
}

public sealed partial class XorOperation
{
    public string Id { get; set; } = null!;
    public BinaryOperation BinaryOperation { get; set; } = null!;
}

public sealed partial class MetaAnalyticsMdxModel
{
    public static MetaAnalyticsMdxModel CreateEmpty() => new();

    public List<AliasedExpression> AliasedExpressionList { get; set; } = new();
    public RecordCollection<AliasedExpression> AliasedExpressions => new(this, static model => model.AliasedExpressionList, static record => record.Id);

    public List<AndOperation> AndOperationList { get; set; } = new();
    public RecordCollection<AndOperation> AndOperations => new(this, static model => model.AndOperationList, static record => record.Id);

    public List<Argument> ArgumentList { get; set; } = new();
    public RecordCollection<Argument> Arguments => new(this, static model => model.ArgumentList, static record => record.Id);

    public List<Assignment> AssignmentList { get; set; } = new();
    public RecordCollection<Assignment> Assignments => new(this, static model => model.AssignmentList, static record => record.Id);

    public List<AxisProperty> AxisPropertyList { get; set; } = new();
    public RecordCollection<AxisProperty> AxisProperties => new(this, static model => model.AxisPropertyList, static record => record.Id);

    public List<BinaryOperation> BinaryOperationList { get; set; } = new();
    public RecordCollection<BinaryOperation> BinaryOperations => new(this, static model => model.BinaryOperationList, static record => record.Id);

    public List<CalculateStatement> CalculateStatementList { get; set; } = new();
    public RecordCollection<CalculateStatement> CalculateStatements => new(this, static model => model.CalculateStatementList, static record => record.Id);

    public List<Calculation> CalculationList { get; set; } = new();
    public RecordCollection<Calculation> Calculations => new(this, static model => model.CalculationList, static record => record.Id);

    public List<CalculationProperty> CalculationPropertyList { get; set; } = new();
    public RecordCollection<CalculationProperty> CalculationProperties => new(this, static model => model.CalculationPropertyList, static record => record.Id);

    public List<CaseExpression> CaseExpressionList { get; set; } = new();
    public RecordCollection<CaseExpression> CaseExpressions => new(this, static model => model.CaseExpressionList, static record => record.Id);

    public List<CellProperty> CellPropertyList { get; set; } = new();
    public RecordCollection<CellProperty> CellProperties => new(this, static model => model.CellPropertyList, static record => record.Id);

    public List<CreateStatement> CreateStatementList { get; set; } = new();
    public RecordCollection<CreateStatement> CreateStatements => new(this, static model => model.CreateStatementList, static record => record.Id);

    public List<CubeSource> CubeSourceList { get; set; } = new();
    public RecordCollection<CubeSource> CubeSources => new(this, static model => model.CubeSourceList, static record => record.Id);

    public List<DelimitedIdentifier> DelimitedIdentifierList { get; set; } = new();
    public RecordCollection<DelimitedIdentifier> DelimitedIdentifiers => new(this, static model => model.DelimitedIdentifierList, static record => record.Id);

    public List<DivideOperation> DivideOperationList { get; set; } = new();
    public RecordCollection<DivideOperation> DivideOperations => new(this, static model => model.DivideOperationList, static record => record.Id);

    public List<Document> DocumentList { get; set; } = new();
    public RecordCollection<Document> Documents => new(this, static model => model.DocumentList, static record => record.Id);

    public List<DynamicSet> DynamicSetList { get; set; } = new();
    public RecordCollection<DynamicSet> DynamicSets => new(this, static model => model.DynamicSetList, static record => record.Id);

    public List<EagerHint> EagerHintList { get; set; } = new();
    public RecordCollection<EagerHint> EagerHints => new(this, static model => model.EagerHintList, static record => record.Id);

    public List<EqualTo> EqualToList { get; set; } = new();
    public RecordCollection<EqualTo> EqualTos => new(this, static model => model.EqualToList, static record => record.Id);

    public List<ExistingOperation> ExistingOperationList { get; set; } = new();
    public RecordCollection<ExistingOperation> ExistingOperations => new(this, static model => model.ExistingOperationList, static record => record.Id);

    public List<Expression> ExpressionList { get; set; } = new();
    public RecordCollection<Expression> Expressions => new(this, static model => model.ExpressionList, static record => record.Id);

    public List<ExpressionDocument> ExpressionDocumentList { get; set; } = new();
    public RecordCollection<ExpressionDocument> ExpressionDocuments => new(this, static model => model.ExpressionDocumentList, static record => record.Id);

    public List<FalseLiteral> FalseLiteralList { get; set; } = new();
    public RecordCollection<FalseLiteral> FalseLiterals => new(this, static model => model.FalseLiteralList, static record => record.Id);

    public List<FreezeStatement> FreezeStatementList { get; set; } = new();
    public RecordCollection<FreezeStatement> FreezeStatements => new(this, static model => model.FreezeStatementList, static record => record.Id);

    public List<FunctionCall> FunctionCallList { get; set; } = new();
    public RecordCollection<FunctionCall> FunctionCalls => new(this, static model => model.FunctionCallList, static record => record.Id);

    public List<GreaterOrEqual> GreaterOrEqualList { get; set; } = new();
    public RecordCollection<GreaterOrEqual> GreaterOrEquals => new(this, static model => model.GreaterOrEqualList, static record => record.Id);

    public List<GreaterThan> GreaterThanList { get; set; } = new();
    public RecordCollection<GreaterThan> GreaterThans => new(this, static model => model.GreaterThanList, static record => record.Id);

    public List<HiddenCalculation> HiddenCalculationList { get; set; } = new();
    public RecordCollection<HiddenCalculation> HiddenCalculations => new(this, static model => model.HiddenCalculationList, static record => record.Id);

    public List<Identifier> IdentifierList { get; set; } = new();
    public RecordCollection<Identifier> Identifiers => new(this, static model => model.IdentifierList, static record => record.Id);

    public List<IsOperation> IsOperationList { get; set; } = new();
    public RecordCollection<IsOperation> IsOperations => new(this, static model => model.IsOperationList, static record => record.Id);

    public List<KeyAccess> KeyAccessList { get; set; } = new();
    public RecordCollection<KeyAccess> KeyAccesses => new(this, static model => model.KeyAccessList, static record => record.Id);

    public List<KeyComponent> KeyComponentList { get; set; } = new();
    public RecordCollection<KeyComponent> KeyComponents => new(this, static model => model.KeyComponentList, static record => record.Id);

    public List<LazyHint> LazyHintList { get; set; } = new();
    public RecordCollection<LazyHint> LazyHints => new(this, static model => model.LazyHintList, static record => record.Id);

    public List<LessOrEqual> LessOrEqualList { get; set; } = new();
    public RecordCollection<LessOrEqual> LessOrEquals => new(this, static model => model.LessOrEqualList, static record => record.Id);

    public List<LessThan> LessThanList { get; set; } = new();
    public RecordCollection<LessThan> LessThans => new(this, static model => model.LessThanList, static record => record.Id);

    public List<LibraryAccess> LibraryAccessList { get; set; } = new();
    public RecordCollection<LibraryAccess> LibraryAccesses => new(this, static model => model.LibraryAccessList, static record => record.Id);

    public List<MemberCalculation> MemberCalculationList { get; set; } = new();
    public RecordCollection<MemberCalculation> MemberCalculations => new(this, static model => model.MemberCalculationList, static record => record.Id);

    public List<MinusOperation> MinusOperationList { get; set; } = new();
    public RecordCollection<MinusOperation> MinusOperations => new(this, static model => model.MinusOperationList, static record => record.Id);

    public List<MultiplyOperation> MultiplyOperationList { get; set; } = new();
    public RecordCollection<MultiplyOperation> MultiplyOperations => new(this, static model => model.MultiplyOperationList, static record => record.Id);

    public List<NameReference> NameReferenceList { get; set; } = new();
    public RecordCollection<NameReference> NameReferences => new(this, static model => model.NameReferenceList, static record => record.Id);

    public List<NamedAxis> NamedAxisList { get; set; } = new();
    public RecordCollection<NamedAxis> NamedAxes => new(this, static model => model.NamedAxisList, static record => record.Id);

    public List<NonEmptyAxis> NonEmptyAxisList { get; set; } = new();
    public RecordCollection<NonEmptyAxis> NonEmptyAxes => new(this, static model => model.NonEmptyAxisList, static record => record.Id);

    public List<NonVisualSubselect> NonVisualSubselectList { get; set; } = new();
    public RecordCollection<NonVisualSubselect> NonVisualSubselects => new(this, static model => model.NonVisualSubselectList, static record => record.Id);

    public List<NotEqualTo> NotEqualToList { get; set; } = new();
    public RecordCollection<NotEqualTo> NotEqualTos => new(this, static model => model.NotEqualToList, static record => record.Id);

    public List<NotOperation> NotOperationList { get; set; } = new();
    public RecordCollection<NotOperation> NotOperations => new(this, static model => model.NotOperationList, static record => record.Id);

    public List<NullLiteral> NullLiteralList { get; set; } = new();
    public RecordCollection<NullLiteral> NullLiterals => new(this, static model => model.NullLiteralList, static record => record.Id);

    public List<NumberedAxis> NumberedAxisList { get; set; } = new();
    public RecordCollection<NumberedAxis> NumberedAxes => new(this, static model => model.NumberedAxisList, static record => record.Id);

    public List<NumericLiteral> NumericLiteralList { get; set; } = new();
    public RecordCollection<NumericLiteral> NumericLiterals => new(this, static model => model.NumericLiteralList, static record => record.Id);

    public List<OrOperation> OrOperationList { get; set; } = new();
    public RecordCollection<OrOperation> OrOperations => new(this, static model => model.OrOperationList, static record => record.Id);

    public List<ParenthesizedExpression> ParenthesizedExpressionList { get; set; } = new();
    public RecordCollection<ParenthesizedExpression> ParenthesizedExpressions => new(this, static model => model.ParenthesizedExpressionList, static record => record.Id);

    public List<PlusOperation> PlusOperationList { get; set; } = new();
    public RecordCollection<PlusOperation> PlusOperations => new(this, static model => model.PlusOperationList, static record => record.Id);

    public List<PowerOperation> PowerOperationList { get; set; } = new();
    public RecordCollection<PowerOperation> PowerOperations => new(this, static model => model.PowerOperationList, static record => record.Id);

    public List<PropertyAccess> PropertyAccessList { get; set; } = new();
    public RecordCollection<PropertyAccess> PropertyAccesses => new(this, static model => model.PropertyAccessList, static record => record.Id);

    public List<Query> QueryList { get; set; } = new();
    public RecordCollection<Query> Queries => new(this, static model => model.QueryList, static record => record.Id);

    public List<QueryAxis> QueryAxisList { get; set; } = new();
    public RecordCollection<QueryAxis> QueryAxes => new(this, static model => model.QueryAxisList, static record => record.Id);

    public List<QueryDocument> QueryDocumentList { get; set; } = new();
    public RecordCollection<QueryDocument> QueryDocuments => new(this, static model => model.QueryDocumentList, static record => record.Id);

    public List<QuotedFormula> QuotedFormulaList { get; set; } = new();
    public RecordCollection<QuotedFormula> QuotedFormulas => new(this, static model => model.QuotedFormulaList, static record => record.Id);

    public List<RangeOperation> RangeOperationList { get; set; } = new();
    public RecordCollection<RangeOperation> RangeOperations => new(this, static model => model.RangeOperationList, static record => record.Id);

    public List<ScopeStatement> ScopeStatementList { get; set; } = new();
    public RecordCollection<ScopeStatement> ScopeStatements => new(this, static model => model.ScopeStatementList, static record => record.Id);

    public List<ScriptDocument> ScriptDocumentList { get; set; } = new();
    public RecordCollection<ScriptDocument> ScriptDocuments => new(this, static model => model.ScriptDocumentList, static record => record.Id);

    public List<SessionCalculation> SessionCalculationList { get; set; } = new();
    public RecordCollection<SessionCalculation> SessionCalculations => new(this, static model => model.SessionCalculationList, static record => record.Id);

    public List<SetCalculation> SetCalculationList { get; set; } = new();
    public RecordCollection<SetCalculation> SetCalculations => new(this, static model => model.SetCalculationList, static record => record.Id);

    public List<SetElement> SetElementList { get; set; } = new();
    public RecordCollection<SetElement> SetElements => new(this, static model => model.SetElementList, static record => record.Id);

    public List<SetExpression> SetExpressionList { get; set; } = new();
    public RecordCollection<SetExpression> SetExpressions => new(this, static model => model.SetExpressionList, static record => record.Id);

    public List<SingleQuotedLiteral> SingleQuotedLiteralList { get; set; } = new();
    public RecordCollection<SingleQuotedLiteral> SingleQuotedLiterals => new(this, static model => model.SingleQuotedLiteralList, static record => record.Id);

    public List<Statement> StatementList { get; set; } = new();
    public RecordCollection<Statement> Statements => new(this, static model => model.StatementList, static record => record.Id);

    public List<StatementBlock> StatementBlockList { get; set; } = new();
    public RecordCollection<StatementBlock> StatementBlocks => new(this, static model => model.StatementBlockList, static record => record.Id);

    public List<StaticSet> StaticSetList { get; set; } = new();
    public RecordCollection<StaticSet> StaticSets => new(this, static model => model.StaticSetList, static record => record.Id);

    public List<StrictHint> StrictHintList { get; set; } = new();
    public RecordCollection<StrictHint> StrictHints => new(this, static model => model.StrictHintList, static record => record.Id);

    public List<StringLiteral> StringLiteralList { get; set; } = new();
    public RecordCollection<StringLiteral> StringLiterals => new(this, static model => model.StringLiteralList, static record => record.Id);

    public List<Subselect> SubselectList { get; set; } = new();
    public RecordCollection<Subselect> Subselects => new(this, static model => model.SubselectList, static record => record.Id);

    public List<ThisReference> ThisReferenceList { get; set; } = new();
    public RecordCollection<ThisReference> ThisReferences => new(this, static model => model.ThisReferenceList, static record => record.Id);

    public List<TrueLiteral> TrueLiteralList { get; set; } = new();
    public RecordCollection<TrueLiteral> TrueLiterals => new(this, static model => model.TrueLiteralList, static record => record.Id);

    public List<TupleExpression> TupleExpressionList { get; set; } = new();
    public RecordCollection<TupleExpression> TupleExpressions => new(this, static model => model.TupleExpressionList, static record => record.Id);

    public List<TupleMember> TupleMemberList { get; set; } = new();
    public RecordCollection<TupleMember> TupleMembers => new(this, static model => model.TupleMemberList, static record => record.Id);

    public List<UnaryMinus> UnaryMinusList { get; set; } = new();
    public RecordCollection<UnaryMinus> UnaryMinuses => new(this, static model => model.UnaryMinusList, static record => record.Id);

    public List<UnaryOperation> UnaryOperationList { get; set; } = new();
    public RecordCollection<UnaryOperation> UnaryOperations => new(this, static model => model.UnaryOperationList, static record => record.Id);

    public List<UnaryPlus> UnaryPlusList { get; set; } = new();
    public RecordCollection<UnaryPlus> UnaryPluses => new(this, static model => model.UnaryPlusList, static record => record.Id);

    public List<WhenClause> WhenClauseList { get; set; } = new();
    public RecordCollection<WhenClause> WhenClauses => new(this, static model => model.WhenClauseList, static record => record.Id);

    public List<WildcardSelection> WildcardSelectionList { get; set; } = new();
    public RecordCollection<WildcardSelection> WildcardSelections => new(this, static model => model.WildcardSelectionList, static record => record.Id);

    public List<WithDefinition> WithDefinitionList { get; set; } = new();
    public RecordCollection<WithDefinition> WithDefinitions => new(this, static model => model.WithDefinitionList, static record => record.Id);

    public List<XorOperation> XorOperationList { get; set; } = new();
    public RecordCollection<XorOperation> XorOperations => new(this, static model => model.XorOperationList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaAnalyticsMdxModel model,
        global::System.Func<MetaAnalyticsMdxModel, List<T>> getRecords,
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

public static partial class MetaAnalyticsMdxInstance
{
    public static MetaAnalyticsMdxModel Create()
    {
        var model = MetaAnalyticsMdxModel.CreateEmpty();

        return model;
    }
}
