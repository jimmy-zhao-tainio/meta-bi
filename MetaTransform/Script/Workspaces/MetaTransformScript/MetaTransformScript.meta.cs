#nullable enable
using System;
using System.Collections.Generic;

namespace MetaTransformScript;

public sealed partial class AtTimeZoneCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class AtTimeZoneCallDateValueLink
{
    public string Id { get; set; } = null!;
    public AtTimeZoneCall AtTimeZoneCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class AtTimeZoneCallTimeZoneLink
{
    public string Id { get; set; } = null!;
    public AtTimeZoneCall AtTimeZoneCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BinaryExpression
{
    public string Id { get; set; } = null!;
    public string? BinaryExpressionType { get; set; }
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BinaryExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public BinaryExpression BinaryExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BinaryExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public BinaryExpression BinaryExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BinaryLiteral
{
    public string Id { get; set; } = null!;
    public string? IsLargeObject { get; set; }
    public string? LiteralType { get; set; }
    public Literal Literal { get; set; } = null!;
}

public sealed partial class BinaryQueryExpression
{
    public string Id { get; set; } = null!;
    public string? All { get; set; }
    public string? BinaryQueryExpressionType { get; set; }
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class BinaryQueryExpressionFirstQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public BinaryQueryExpression BinaryQueryExpression { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class BinaryQueryExpressionSecondQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public BinaryQueryExpression BinaryQueryExpression { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class BooleanBinaryExpression
{
    public string Id { get; set; } = null!;
    public string? BinaryExpressionType { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanBinaryExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanBinaryExpression BooleanBinaryExpression { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanBinaryExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanBinaryExpression BooleanBinaryExpression { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanComparisonExpression
{
    public string Id { get; set; } = null!;
    public string? ComparisonType { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanComparisonExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanComparisonExpression BooleanComparisonExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanComparisonExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanComparisonExpression BooleanComparisonExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class BooleanIsNullExpression
{
    public string Id { get; set; } = null!;
    public string? IsNot { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanIsNullExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanIsNullExpression BooleanIsNullExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanNotExpression
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanNotExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public BooleanNotExpression BooleanNotExpression { get; set; } = null!;
}

public sealed partial class BooleanParenthesisExpression
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanParenthesisExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public BooleanParenthesisExpression BooleanParenthesisExpression { get; set; } = null!;
}

public sealed partial class BooleanTernaryExpression
{
    public string Id { get; set; } = null!;
    public string? TernaryExpressionType { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanTernaryExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanTernaryExpression BooleanTernaryExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanTernaryExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanTernaryExpression BooleanTernaryExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanTernaryExpressionThirdExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanTernaryExpression BooleanTernaryExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class CallTarget
{
    public string Id { get; set; } = null!;
}

public sealed partial class CaseExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class CaseExpressionElseExpressionLink
{
    public string Id { get; set; } = null!;
    public CaseExpression CaseExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class CastCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class CastCallDataTypeLink
{
    public string Id { get; set; } = null!;
    public CastCall CastCall { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
}

public sealed partial class CastCallParameterLink
{
    public string Id { get; set; } = null!;
    public CastCall CastCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class CoalesceExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class CoalesceExpressionExpressionsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public CoalesceExpression CoalesceExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ColumnReferenceExpression
{
    public string Id { get; set; } = null!;
    public string? ColumnType { get; set; }
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ColumnReferenceExpressionMultiPartIdentifierLink
{
    public string Id { get; set; } = null!;
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
}

public sealed partial class CommonTableExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class CommonTableExpressionColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public CommonTableExpression CommonTableExpression { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class CommonTableExpressionExpressionNameLink
{
    public string Id { get; set; } = null!;
    public CommonTableExpression CommonTableExpression { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class CommonTableExpressionQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public CommonTableExpression CommonTableExpression { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class CompositeGroupingSpecification
{
    public string Id { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class CompositeGroupingSpecificationItemsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public CompositeGroupingSpecification CompositeGroupingSpecification { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class ConvertCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ConvertCallDataTypeLink
{
    public string Id { get; set; } = null!;
    public ConvertCall ConvertCall { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
}

public sealed partial class ConvertCallParameterLink
{
    public string Id { get; set; } = null!;
    public ConvertCall ConvertCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ConvertCallStyleLink
{
    public string Id { get; set; } = null!;
    public ConvertCall ConvertCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class CubeGroupingSpecification
{
    public string Id { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class CubeGroupingSpecificationArgumentsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public CubeGroupingSpecification CubeGroupingSpecification { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class DataTypeReference
{
    public string Id { get; set; } = null!;
}

public sealed partial class DataTypeReferenceNameLink
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class DeleteStatement
{
    public string Id { get; set; } = null!;
    public StatementWithCtesAndXmlNamespaces StatementWithCtesAndXmlNamespaces { get; set; } = null!;
}

public sealed partial class DeleteStatementFromClauseLink
{
    public string Id { get; set; } = null!;
    public DeleteStatement DeleteStatement { get; set; } = null!;
    public FromClause FromClause { get; set; } = null!;
}

public sealed partial class DeleteStatementTargetLink
{
    public string Id { get; set; } = null!;
    public DeleteStatement DeleteStatement { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class DeleteStatementWhereClauseLink
{
    public string Id { get; set; } = null!;
    public DeleteStatement DeleteStatement { get; set; } = null!;
    public WhereClause WhereClause { get; set; } = null!;
}

public sealed partial class DistinctPredicate
{
    public string Id { get; set; } = null!;
    public string? IsNot { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class DistinctPredicateFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public DistinctPredicate DistinctPredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class DistinctPredicateSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public DistinctPredicate DistinctPredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ExistsPredicate
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class ExistsPredicateSubqueryLink
{
    public string Id { get; set; } = null!;
    public ExistsPredicate ExistsPredicate { get; set; } = null!;
    public ScalarSubquery ScalarSubquery { get; set; } = null!;
}

public sealed partial class ExpressionGroupingSpecification
{
    public string Id { get; set; } = null!;
    public string? DistributedAggregation { get; set; }
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class ExpressionGroupingSpecificationExpressionLink
{
    public string Id { get; set; } = null!;
    public ExpressionGroupingSpecification ExpressionGroupingSpecification { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ExpressionWithSortOrder
{
    public string Id { get; set; } = null!;
    public string? SortOrder { get; set; }
}

public sealed partial class ExpressionWithSortOrderExpressionLink
{
    public string Id { get; set; } = null!;
    public ExpressionWithSortOrder ExpressionWithSortOrder { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class FromClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class FromClauseTableReferencesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public FromClause FromClause { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class FullTextPredicate
{
    public string Id { get; set; } = null!;
    public string? FullTextFunctionType { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class FullTextPredicateColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public FullTextPredicate FullTextPredicate { get; set; } = null!;
}

public sealed partial class FullTextPredicateValueLink
{
    public string Id { get; set; } = null!;
    public FullTextPredicate FullTextPredicate { get; set; } = null!;
    public ValueExpression ValueExpression { get; set; } = null!;
}

public sealed partial class FullTextTableReference
{
    public string Id { get; set; } = null!;
    public string? FullTextFunctionType { get; set; }
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class FullTextTableReferenceColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public FullTextTableReference FullTextTableReference { get; set; } = null!;
}

public sealed partial class FullTextTableReferenceSearchConditionLink
{
    public string Id { get; set; } = null!;
    public FullTextTableReference FullTextTableReference { get; set; } = null!;
    public ValueExpression ValueExpression { get; set; } = null!;
}

public sealed partial class FullTextTableReferenceTableNameLink
{
    public string Id { get; set; } = null!;
    public FullTextTableReference FullTextTableReference { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class FunctionCall
{
    public string Id { get; set; } = null!;
    public string? UniqueRowFilter { get; set; }
    public string? WithArrayWrapper { get; set; }
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class FunctionCallCallTargetLink
{
    public string Id { get; set; } = null!;
    public CallTarget CallTarget { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
}

public sealed partial class FunctionCallFunctionNameLink
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class FunctionCallOverClauseLink
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public OverClause OverClause { get; set; } = null!;
}

public sealed partial class FunctionCallParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public FunctionCall FunctionCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class FunctionCallWithinGroupOrderByClauseLink
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
}

public sealed partial class GlobalFunctionTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class GlobalFunctionTableReferenceNameLink
{
    public string Id { get; set; } = null!;
    public GlobalFunctionTableReference GlobalFunctionTableReference { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class GlobalFunctionTableReferenceParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public GlobalFunctionTableReference GlobalFunctionTableReference { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class GlobalVariableExpression
{
    public string Id { get; set; } = null!;
    public string? Name { get; set; }
    public ValueExpression ValueExpression { get; set; } = null!;
}

public sealed partial class GrandTotalGroupingSpecification
{
    public string Id { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class GroupByClause
{
    public string Id { get; set; } = null!;
    public string? All { get; set; }
    public string? GroupByOption { get; set; }
}

public sealed partial class GroupByClauseGroupingSpecificationsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public GroupByClause GroupByClause { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class GroupingSetsGroupingSpecification
{
    public string Id { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class GroupingSetsGroupingSpecificationSetsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public GroupingSetsGroupingSpecification GroupingSetsGroupingSpecification { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class GroupingSpecification
{
    public string Id { get; set; } = null!;
}

public sealed partial class HavingClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class HavingClauseSearchConditionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public HavingClause HavingClause { get; set; } = null!;
}

public sealed partial class Identifier
{
    public string Id { get; set; } = null!;
    public string? QuoteType { get; set; }
    public string? Value { get; set; }
}

public sealed partial class IdentifierOrValueExpression
{
    public string Id { get; set; } = null!;
    public string? Value { get; set; }
}

public sealed partial class IdentifierOrValueExpressionIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public IdentifierOrValueExpression IdentifierOrValueExpression { get; set; } = null!;
}

public sealed partial class IIfCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class IIfCallElseExpressionLink
{
    public string Id { get; set; } = null!;
    public IIfCall IIfCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class IIfCallPredicateLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public IIfCall IIfCall { get; set; } = null!;
}

public sealed partial class IIfCallThenExpressionLink
{
    public string Id { get; set; } = null!;
    public IIfCall IIfCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class InlineDerivedTable
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class InlineDerivedTableRowValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public InlineDerivedTable InlineDerivedTable { get; set; } = null!;
    public RowValue RowValue { get; set; } = null!;
}

public sealed partial class InPredicate
{
    public string Id { get; set; } = null!;
    public string? NotDefined { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class InPredicateExpressionLink
{
    public string Id { get; set; } = null!;
    public InPredicate InPredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class InPredicateSubqueryLink
{
    public string Id { get; set; } = null!;
    public InPredicate InPredicate { get; set; } = null!;
    public ScalarSubquery ScalarSubquery { get; set; } = null!;
}

public sealed partial class InPredicateValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public InPredicate InPredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class InsertQuerySource
{
    public string Id { get; set; } = null!;
    public InsertSource InsertSource { get; set; } = null!;
}

public sealed partial class InsertQuerySourceQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public InsertQuerySource InsertQuerySource { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class InsertSource
{
    public string Id { get; set; } = null!;
}

public sealed partial class InsertStatement
{
    public string Id { get; set; } = null!;
    public StatementWithCtesAndXmlNamespaces StatementWithCtesAndXmlNamespaces { get; set; } = null!;
}

public sealed partial class InsertStatementColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public InsertStatement InsertStatement { get; set; } = null!;
}

public sealed partial class InsertStatementSourceLink
{
    public string Id { get; set; } = null!;
    public InsertSource InsertSource { get; set; } = null!;
    public InsertStatement InsertStatement { get; set; } = null!;
}

public sealed partial class InsertStatementTargetLink
{
    public string Id { get; set; } = null!;
    public InsertStatement InsertStatement { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class InsertValuesSource
{
    public string Id { get; set; } = null!;
    public InsertSource InsertSource { get; set; } = null!;
}

public sealed partial class InsertValuesSourceRowValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public InsertValuesSource InsertValuesSource { get; set; } = null!;
    public RowValue RowValue { get; set; } = null!;
}

public sealed partial class IntegerLiteral
{
    public string Id { get; set; } = null!;
    public string? LiteralType { get; set; }
    public Literal Literal { get; set; } = null!;
}

public sealed partial class JoinParenthesisTableReference
{
    public string Id { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class JoinParenthesisTableReferenceJoinLink
{
    public string Id { get; set; } = null!;
    public JoinParenthesisTableReference JoinParenthesisTableReference { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class JoinTableReference
{
    public string Id { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class JoinTableReferenceFirstTableReferenceLink
{
    public string Id { get; set; } = null!;
    public JoinTableReference JoinTableReference { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class JoinTableReferenceSecondTableReferenceLink
{
    public string Id { get; set; } = null!;
    public JoinTableReference JoinTableReference { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class LeftFunctionCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class LeftFunctionCallParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public LeftFunctionCall LeftFunctionCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class LikePredicate
{
    public string Id { get; set; } = null!;
    public string? NotDefined { get; set; }
    public string? OdbcEscape { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class LikePredicateEscapeExpressionLink
{
    public string Id { get; set; } = null!;
    public LikePredicate LikePredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class LikePredicateFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public LikePredicate LikePredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class LikePredicateSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public LikePredicate LikePredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class Literal
{
    public string Id { get; set; } = null!;
    public string? LiteralType { get; set; }
    public string? Value { get; set; }
    public ValueExpression ValueExpression { get; set; } = null!;
}

public sealed partial class MaxLiteral
{
    public string Id { get; set; } = null!;
    public string? LiteralType { get; set; }
    public Literal Literal { get; set; } = null!;
}

public sealed partial class MergeAction
{
    public string Id { get; set; } = null!;
}

public sealed partial class MergeDeleteAction
{
    public string Id { get; set; } = null!;
    public MergeAction MergeAction { get; set; } = null!;
}

public sealed partial class MergeInsertAction
{
    public string Id { get; set; } = null!;
    public MergeAction MergeAction { get; set; } = null!;
}

public sealed partial class MergeInsertActionColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public MergeInsertAction MergeInsertAction { get; set; } = null!;
}

public sealed partial class MergeInsertActionValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public MergeInsertAction MergeInsertAction { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class MergeMatchedWhenClause
{
    public string Id { get; set; } = null!;
    public MergeWhenClause MergeWhenClause { get; set; } = null!;
}

public sealed partial class MergeNotMatchedBySourceWhenClause
{
    public string Id { get; set; } = null!;
    public MergeWhenClause MergeWhenClause { get; set; } = null!;
}

public sealed partial class MergeNotMatchedByTargetWhenClause
{
    public string Id { get; set; } = null!;
    public MergeWhenClause MergeWhenClause { get; set; } = null!;
}

public sealed partial class MergeStatement
{
    public string Id { get; set; } = null!;
    public StatementWithCtesAndXmlNamespaces StatementWithCtesAndXmlNamespaces { get; set; } = null!;
}

public sealed partial class MergeStatementOptionClauseLink
{
    public string Id { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
    public OptionClause OptionClause { get; set; } = null!;
}

public sealed partial class MergeStatementOutputClauseLink
{
    public string Id { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
    public OutputClause OutputClause { get; set; } = null!;
}

public sealed partial class MergeStatementSearchConditionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
}

public sealed partial class MergeStatementSourceLink
{
    public string Id { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class MergeStatementTargetAliasLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
}

public sealed partial class MergeStatementTargetHintsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public MergeStatement MergeStatement { get; set; } = null!;
    public SqlHint SqlHint { get; set; } = null!;
}

public sealed partial class MergeStatementTargetLink
{
    public string Id { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class MergeStatementTopRowFilterLink
{
    public string Id { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
    public TopRowFilter TopRowFilter { get; set; } = null!;
}

public sealed partial class MergeStatementWhenClausesItem
{
    public string Id { get; set; } = null!;
    public MergeStatement MergeStatement { get; set; } = null!;
    public MergeWhenClause MergeWhenClause { get; set; } = null!;
    public MergeStatementWhenClausesItem? PreviousMergeWhenClause { get; set; }
}

public sealed partial class MergeUpdateAction
{
    public string Id { get; set; } = null!;
    public MergeAction MergeAction { get; set; } = null!;
}

public sealed partial class MergeUpdateActionSetClauseLink
{
    public string Id { get; set; } = null!;
    public MergeUpdateAction MergeUpdateAction { get; set; } = null!;
    public SetClause SetClause { get; set; } = null!;
}

public sealed partial class MergeWhenClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class MergeWhenClauseActionLink
{
    public string Id { get; set; } = null!;
    public MergeAction MergeAction { get; set; } = null!;
    public MergeWhenClause MergeWhenClause { get; set; } = null!;
}

public sealed partial class MergeWhenClauseSearchConditionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public MergeWhenClause MergeWhenClause { get; set; } = null!;
}

public sealed partial class MultiPartIdentifier
{
    public string Id { get; set; } = null!;
    public string? Count { get; set; }
}

public sealed partial class MultiPartIdentifierCallTarget
{
    public string Id { get; set; } = null!;
    public CallTarget CallTarget { get; set; } = null!;
}

public sealed partial class MultiPartIdentifierCallTargetMultiPartIdentifierLink
{
    public string Id { get; set; } = null!;
    public MultiPartIdentifierCallTarget MultiPartIdentifierCallTarget { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
}

public sealed partial class MultiPartIdentifierIdentifiersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
}

public sealed partial class NamedTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class NamedTableReferenceSchemaObjectLink
{
    public string Id { get; set; } = null!;
    public NamedTableReference NamedTableReference { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class NamedTableReferenceTableSampleClauseLink
{
    public string Id { get; set; } = null!;
    public NamedTableReference NamedTableReference { get; set; } = null!;
    public TableSampleClause TableSampleClause { get; set; } = null!;
}

public sealed partial class NextValueForExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class NextValueForExpressionSequenceNameLink
{
    public string Id { get; set; } = null!;
    public NextValueForExpression NextValueForExpression { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class NullIfExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class NullIfExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public NullIfExpression NullIfExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class NullIfExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public NullIfExpression NullIfExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class NullLiteral
{
    public string Id { get; set; } = null!;
    public string? LiteralType { get; set; }
    public Literal Literal { get; set; } = null!;
}

public sealed partial class NumericLiteral
{
    public string Id { get; set; } = null!;
    public string? LiteralType { get; set; }
    public Literal Literal { get; set; } = null!;
}

public sealed partial class OffsetClause
{
    public string Id { get; set; } = null!;
    public string? WithApproximate { get; set; }
}

public sealed partial class OffsetClauseFetchExpressionLink
{
    public string Id { get; set; } = null!;
    public OffsetClause OffsetClause { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class OffsetClauseOffsetExpressionLink
{
    public string Id { get; set; } = null!;
    public OffsetClause OffsetClause { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class OptionClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class OptionClauseQueryHintsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public OptionClause OptionClause { get; set; } = null!;
    public SqlHint SqlHint { get; set; } = null!;
}

public sealed partial class OrderByClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class OrderByClauseOrderByElementsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ExpressionWithSortOrder ExpressionWithSortOrder { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
}

public sealed partial class OutputClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class OutputClauseIntoColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public OutputClause OutputClause { get; set; } = null!;
}

public sealed partial class OutputClauseIntoTargetLink
{
    public string Id { get; set; } = null!;
    public OutputClause OutputClause { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class OutputClauseSelectElementsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public OutputClause OutputClause { get; set; } = null!;
    public SelectElement SelectElement { get; set; } = null!;
}

public sealed partial class OverClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class OverClauseOrderByClauseLink
{
    public string Id { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
    public OverClause OverClause { get; set; } = null!;
}

public sealed partial class OverClausePartitionsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public OverClause OverClause { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class OverClauseWindowFrameClauseLink
{
    public string Id { get; set; } = null!;
    public OverClause OverClause { get; set; } = null!;
    public WindowFrameClause WindowFrameClause { get; set; } = null!;
}

public sealed partial class OverClauseWindowNameLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public OverClause OverClause { get; set; } = null!;
}

public sealed partial class ParameterizedDataTypeReference
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
}

public sealed partial class ParameterizedDataTypeReferenceParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Literal Literal { get; set; } = null!;
    public ParameterizedDataTypeReference ParameterizedDataTypeReference { get; set; } = null!;
}

public sealed partial class ParameterlessCall
{
    public string Id { get; set; } = null!;
    public string? ParameterlessCallType { get; set; }
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ParenthesisExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ParenthesisExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public ParenthesisExpression ParenthesisExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ParseCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ParseCallCultureLink
{
    public string Id { get; set; } = null!;
    public ParseCall ParseCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ParseCallDataTypeLink
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public ParseCall ParseCall { get; set; } = null!;
}

public sealed partial class ParseCallStringValueLink
{
    public string Id { get; set; } = null!;
    public ParseCall ParseCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class PivotedTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class PivotedTableReferenceAggregateFunctionIdentifierLink
{
    public string Id { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
    public PivotedTableReference PivotedTableReference { get; set; } = null!;
}

public sealed partial class PivotedTableReferenceInColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public PivotedTableReference PivotedTableReference { get; set; } = null!;
}

public sealed partial class PivotedTableReferencePivotColumnLink
{
    public string Id { get; set; } = null!;
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public PivotedTableReference PivotedTableReference { get; set; } = null!;
}

public sealed partial class PivotedTableReferenceTableReferenceLink
{
    public string Id { get; set; } = null!;
    public PivotedTableReference PivotedTableReference { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class PivotedTableReferenceValueColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public PivotedTableReference PivotedTableReference { get; set; } = null!;
}

public sealed partial class PrimaryExpression
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class PrimaryExpressionCollationLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class QualifiedJoin
{
    public string Id { get; set; } = null!;
    public string? JoinHint { get; set; }
    public string? QualifiedJoinType { get; set; }
    public JoinTableReference JoinTableReference { get; set; } = null!;
}

public sealed partial class QualifiedJoinSearchConditionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public QualifiedJoin QualifiedJoin { get; set; } = null!;
}

public sealed partial class QueryDerivedTable
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class QueryDerivedTableQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryDerivedTable QueryDerivedTable { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QueryExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class QueryExpressionOffsetClauseLink
{
    public string Id { get; set; } = null!;
    public OffsetClause OffsetClause { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QueryExpressionOrderByClauseLink
{
    public string Id { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QueryParenthesisExpression
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QueryParenthesisExpressionQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
    public QueryParenthesisExpression QueryParenthesisExpression { get; set; } = null!;
}

public sealed partial class QuerySpecification
{
    public string Id { get; set; } = null!;
    public string? UniqueRowFilter { get; set; }
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QuerySpecificationFromClauseLink
{
    public string Id { get; set; } = null!;
    public FromClause FromClause { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
}

public sealed partial class QuerySpecificationGroupByClauseLink
{
    public string Id { get; set; } = null!;
    public GroupByClause GroupByClause { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
}

public sealed partial class QuerySpecificationHavingClauseLink
{
    public string Id { get; set; } = null!;
    public HavingClause HavingClause { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
}

public sealed partial class QuerySpecificationSelectElementsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public QuerySpecification QuerySpecification { get; set; } = null!;
    public SelectElement SelectElement { get; set; } = null!;
}

public sealed partial class QuerySpecificationTopRowFilterLink
{
    public string Id { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
    public TopRowFilter TopRowFilter { get; set; } = null!;
}

public sealed partial class QuerySpecificationWhereClauseLink
{
    public string Id { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
    public WhereClause WhereClause { get; set; } = null!;
}

public sealed partial class QuerySpecificationWindowClauseLink
{
    public string Id { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
    public WindowClause WindowClause { get; set; } = null!;
}

public sealed partial class RealLiteral
{
    public string Id { get; set; } = null!;
    public string? LiteralType { get; set; }
    public Literal Literal { get; set; } = null!;
}

public sealed partial class RightFunctionCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class RightFunctionCallParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public RightFunctionCall RightFunctionCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class RollupGroupingSpecification
{
    public string Id { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class RollupGroupingSpecificationArgumentsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
    public RollupGroupingSpecification RollupGroupingSpecification { get; set; } = null!;
}

public sealed partial class RowValue
{
    public string Id { get; set; } = null!;
}

public sealed partial class RowValueColumnValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public RowValue RowValue { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ScalarExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class ScalarSubquery
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ScalarSubqueryQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
    public ScalarSubquery ScalarSubquery { get; set; } = null!;
}

public sealed partial class SchemaObjectFunctionTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class SchemaObjectFunctionTableReferenceParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SchemaObjectFunctionTableReference SchemaObjectFunctionTableReference { get; set; } = null!;
}

public sealed partial class SchemaObjectFunctionTableReferenceSchemaObjectLink
{
    public string Id { get; set; } = null!;
    public SchemaObjectFunctionTableReference SchemaObjectFunctionTableReference { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class SchemaObjectName
{
    public string Id { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
}

public sealed partial class SchemaObjectNameBaseIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class SchemaObjectNameSchemaIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class ScriptObjectScalarFunction
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class ScriptObjectStoredProcedure
{
    public string Id { get; set; } = null!;
    public string DefinitionSql { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class ScriptObjectTVF
{
    public string Id { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class ScriptObjectView
{
    public string Id { get; set; } = null!;
    public string TargetSqlIdentifier { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class SearchedCaseExpression
{
    public string Id { get; set; } = null!;
    public CaseExpression CaseExpression { get; set; } = null!;
}

public sealed partial class SearchedCaseExpressionWhenClausesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public SearchedCaseExpression SearchedCaseExpression { get; set; } = null!;
    public SearchedWhenClause SearchedWhenClause { get; set; } = null!;
}

public sealed partial class SearchedWhenClause
{
    public string Id { get; set; } = null!;
    public WhenClause WhenClause { get; set; } = null!;
}

public sealed partial class SearchedWhenClauseWhenExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public SearchedWhenClause SearchedWhenClause { get; set; } = null!;
}

public sealed partial class SelectElement
{
    public string Id { get; set; } = null!;
}

public sealed partial class SelectScalarExpression
{
    public string Id { get; set; } = null!;
    public SelectElement SelectElement { get; set; } = null!;
}

public sealed partial class SelectScalarExpressionColumnNameLink
{
    public string Id { get; set; } = null!;
    public IdentifierOrValueExpression IdentifierOrValueExpression { get; set; } = null!;
    public SelectScalarExpression SelectScalarExpression { get; set; } = null!;
}

public sealed partial class SelectScalarExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SelectScalarExpression SelectScalarExpression { get; set; } = null!;
}

public sealed partial class SelectStarExpression
{
    public string Id { get; set; } = null!;
    public SelectElement SelectElement { get; set; } = null!;
}

public sealed partial class SelectStarExpressionQualifierLink
{
    public string Id { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
    public SelectStarExpression SelectStarExpression { get; set; } = null!;
}

public sealed partial class SelectStatement
{
    public string Id { get; set; } = null!;
    public StatementWithCtesAndXmlNamespaces StatementWithCtesAndXmlNamespaces { get; set; } = null!;
}

public sealed partial class SelectStatementQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
    public SelectStatement SelectStatement { get; set; } = null!;
}

public sealed partial class SetAssignment
{
    public string Id { get; set; } = null!;
}

public sealed partial class SetAssignmentTargetLink
{
    public string Id { get; set; } = null!;
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public SetAssignment SetAssignment { get; set; } = null!;
}

public sealed partial class SetAssignmentValueLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SetAssignment SetAssignment { get; set; } = null!;
}

public sealed partial class SetClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class SetClauseAssignmentsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public SetAssignment SetAssignment { get; set; } = null!;
    public SetClause SetClause { get; set; } = null!;
}

public sealed partial class SimpleCaseExpression
{
    public string Id { get; set; } = null!;
    public CaseExpression CaseExpression { get; set; } = null!;
}

public sealed partial class SimpleCaseExpressionInputExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SimpleCaseExpression SimpleCaseExpression { get; set; } = null!;
}

public sealed partial class SimpleCaseExpressionWhenClausesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public SimpleCaseExpression SimpleCaseExpression { get; set; } = null!;
    public SimpleWhenClause SimpleWhenClause { get; set; } = null!;
}

public sealed partial class SimpleWhenClause
{
    public string Id { get; set; } = null!;
    public WhenClause WhenClause { get; set; } = null!;
}

public sealed partial class SimpleWhenClauseWhenExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SimpleWhenClause SimpleWhenClause { get; set; } = null!;
}

public sealed partial class SqlDataTypeReference
{
    public string Id { get; set; } = null!;
    public string? SqlDataTypeOption { get; set; }
    public ParameterizedDataTypeReference ParameterizedDataTypeReference { get; set; } = null!;
}

public sealed partial class SqlHint
{
    public string Id { get; set; } = null!;
    public string? ArgumentStyle { get; set; }
}

public sealed partial class SqlHintArgumentsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SqlHint SqlHint { get; set; } = null!;
}

public sealed partial class SqlHintKeywordsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public SqlHint SqlHint { get; set; } = null!;
}

public sealed partial class StatementWithCtesAndXmlNamespaces
{
    public string Id { get; set; } = null!;
    public TSqlStatement TSqlStatement { get; set; } = null!;
}

public sealed partial class StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink
{
    public string Id { get; set; } = null!;
    public StatementWithCtesAndXmlNamespaces StatementWithCtesAndXmlNamespaces { get; set; } = null!;
    public WithCtesAndXmlNamespaces WithCtesAndXmlNamespaces { get; set; } = null!;
}

public sealed partial class StoredProcedureContract
{
    public string Id { get; set; } = null!;
    public string? Notes { get; set; }
    public ScriptObjectStoredProcedure ScriptObjectStoredProcedure { get; set; } = null!;
}

public sealed partial class StoredProcedureContractOperation
{
    public string Id { get; set; } = null!;
    public string? AccessRole { get; set; }
    public string? Notes { get; set; }
    public string OperationKind { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string SqlIdentifier { get; set; } = null!;
    public StoredProcedureContract StoredProcedureContract { get; set; } = null!;
}

public sealed partial class StoredProcedureResultColumnItem
{
    public string Id { get; set; } = null!;
    public string? IsNullable { get; set; }
    public string? MetaDataTypeId { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public StoredProcedureResultRowsetItem StoredProcedureResultRowsetItem { get; set; } = null!;
}

public sealed partial class StoredProcedureResultRowsetItem
{
    public string Id { get; set; } = null!;
    public string? Name { get; set; }
    public string Ordinal { get; set; } = null!;
    public StoredProcedureContract StoredProcedureContract { get; set; } = null!;
}

public sealed partial class StringLiteral
{
    public string Id { get; set; } = null!;
    public string? IsLargeObject { get; set; }
    public string? IsNational { get; set; }
    public string? LiteralType { get; set; }
    public Literal Literal { get; set; } = null!;
}

public sealed partial class SubqueryComparisonPredicate
{
    public string Id { get; set; } = null!;
    public string? ComparisonType { get; set; }
    public string? SubqueryComparisonPredicateType { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class SubqueryComparisonPredicateExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SubqueryComparisonPredicate SubqueryComparisonPredicate { get; set; } = null!;
}

public sealed partial class SubqueryComparisonPredicateSubqueryLink
{
    public string Id { get; set; } = null!;
    public ScalarSubquery ScalarSubquery { get; set; } = null!;
    public SubqueryComparisonPredicate SubqueryComparisonPredicate { get; set; } = null!;
}

public sealed partial class TableReference
{
    public string Id { get; set; } = null!;
}

public sealed partial class TableReferenceWithAlias
{
    public string Id { get; set; } = null!;
    public string? ForPath { get; set; }
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class TableReferenceWithAliasAliasLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class TableReferenceWithAliasAndColumns
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class TableReferenceWithAliasAndColumnsColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class TableReferenceWithAliasTableHintsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public SqlHint SqlHint { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class TableSampleClause
{
    public string Id { get; set; } = null!;
    public string? System { get; set; }
    public string? TableSampleClauseOption { get; set; }
}

public sealed partial class TableSampleClauseRepeatSeedLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TableSampleClause TableSampleClause { get; set; } = null!;
}

public sealed partial class TableSampleClauseSampleNumberLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TableSampleClause TableSampleClause { get; set; } = null!;
}

public sealed partial class TopRowFilter
{
    public string Id { get; set; } = null!;
    public string? Percent { get; set; }
    public string? WithApproximate { get; set; }
    public string? WithTies { get; set; }
}

public sealed partial class TopRowFilterExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TopRowFilter TopRowFilter { get; set; } = null!;
}

public sealed partial class TransformScript
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? SourcePath { get; set; }
}

public sealed partial class TransformScriptFunctionParametersItem
{
    public string Id { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class TransformScriptObjectIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class TransformScriptSchemaIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class TransformScriptStatementLink
{
    public string Id { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
    public TSqlStatement TSqlStatement { get; set; } = null!;
}

public sealed partial class TransformScriptViewColumnsItem
{
    public string Id { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public TransformScript TransformScript { get; set; } = null!;
}

public sealed partial class TruncateStatement
{
    public string Id { get; set; } = null!;
    public TSqlStatement TSqlStatement { get; set; } = null!;
}

public sealed partial class TruncateStatementTargetLink
{
    public string Id { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
    public TruncateStatement TruncateStatement { get; set; } = null!;
}

public sealed partial class TryCastCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class TryCastCallDataTypeLink
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public TryCastCall TryCastCall { get; set; } = null!;
}

public sealed partial class TryCastCallParameterLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TryCastCall TryCastCall { get; set; } = null!;
}

public sealed partial class TryConvertCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class TryConvertCallDataTypeLink
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public TryConvertCall TryConvertCall { get; set; } = null!;
}

public sealed partial class TryConvertCallParameterLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TryConvertCall TryConvertCall { get; set; } = null!;
}

public sealed partial class TryConvertCallStyleLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TryConvertCall TryConvertCall { get; set; } = null!;
}

public sealed partial class TryParseCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class TryParseCallCultureLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TryParseCall TryParseCall { get; set; } = null!;
}

public sealed partial class TryParseCallDataTypeLink
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public TryParseCall TryParseCall { get; set; } = null!;
}

public sealed partial class TryParseCallStringValueLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TryParseCall TryParseCall { get; set; } = null!;
}

public sealed partial class TSqlStatement
{
    public string Id { get; set; } = null!;
}

public sealed partial class UnaryExpression
{
    public string Id { get; set; } = null!;
    public string? UnaryExpressionType { get; set; }
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class UnaryExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public UnaryExpression UnaryExpression { get; set; } = null!;
}

public sealed partial class UnpivotedTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class UnpivotedTableReferenceInColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public UnpivotedTableReference UnpivotedTableReference { get; set; } = null!;
}

public sealed partial class UnpivotedTableReferencePivotColumnLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public UnpivotedTableReference UnpivotedTableReference { get; set; } = null!;
}

public sealed partial class UnpivotedTableReferenceTableReferenceLink
{
    public string Id { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
    public UnpivotedTableReference UnpivotedTableReference { get; set; } = null!;
}

public sealed partial class UnpivotedTableReferenceValueColumnLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public UnpivotedTableReference UnpivotedTableReference { get; set; } = null!;
}

public sealed partial class UnqualifiedJoin
{
    public string Id { get; set; } = null!;
    public string? UnqualifiedJoinType { get; set; }
    public JoinTableReference JoinTableReference { get; set; } = null!;
}

public sealed partial class UpdateStatement
{
    public string Id { get; set; } = null!;
    public StatementWithCtesAndXmlNamespaces StatementWithCtesAndXmlNamespaces { get; set; } = null!;
}

public sealed partial class UpdateStatementFromClauseLink
{
    public string Id { get; set; } = null!;
    public FromClause FromClause { get; set; } = null!;
    public UpdateStatement UpdateStatement { get; set; } = null!;
}

public sealed partial class UpdateStatementSetClauseLink
{
    public string Id { get; set; } = null!;
    public SetClause SetClause { get; set; } = null!;
    public UpdateStatement UpdateStatement { get; set; } = null!;
}

public sealed partial class UpdateStatementTargetAliasLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public UpdateStatement UpdateStatement { get; set; } = null!;
}

public sealed partial class UpdateStatementTargetLink
{
    public string Id { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
    public UpdateStatement UpdateStatement { get; set; } = null!;
}

public sealed partial class UpdateStatementWhereClauseLink
{
    public string Id { get; set; } = null!;
    public UpdateStatement UpdateStatement { get; set; } = null!;
    public WhereClause WhereClause { get; set; } = null!;
}

public sealed partial class ValueExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class WhenClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class WhenClauseThenExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public WhenClause WhenClause { get; set; } = null!;
}

public sealed partial class WhereClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class WhereClauseSearchConditionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public WhereClause WhereClause { get; set; } = null!;
}

public sealed partial class WindowClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class WindowClauseWindowDefinitionItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public WindowClause WindowClause { get; set; } = null!;
    public WindowDefinition WindowDefinition { get; set; } = null!;
}

public sealed partial class WindowDefinition
{
    public string Id { get; set; } = null!;
}

public sealed partial class WindowDefinitionOrderByClauseLink
{
    public string Id { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
    public WindowDefinition WindowDefinition { get; set; } = null!;
}

public sealed partial class WindowDefinitionPartitionsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public WindowDefinition WindowDefinition { get; set; } = null!;
}

public sealed partial class WindowDefinitionRefWindowNameLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public WindowDefinition WindowDefinition { get; set; } = null!;
}

public sealed partial class WindowDefinitionWindowFrameClauseLink
{
    public string Id { get; set; } = null!;
    public WindowDefinition WindowDefinition { get; set; } = null!;
    public WindowFrameClause WindowFrameClause { get; set; } = null!;
}

public sealed partial class WindowDefinitionWindowNameLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public WindowDefinition WindowDefinition { get; set; } = null!;
}

public sealed partial class WindowDelimiter
{
    public string Id { get; set; } = null!;
    public string? WindowDelimiterType { get; set; }
}

public sealed partial class WindowDelimiterOffsetValueLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public WindowDelimiter WindowDelimiter { get; set; } = null!;
}

public sealed partial class WindowFrameClause
{
    public string Id { get; set; } = null!;
    public string? WindowFrameType { get; set; }
}

public sealed partial class WindowFrameClauseBottomLink
{
    public string Id { get; set; } = null!;
    public WindowDelimiter WindowDelimiter { get; set; } = null!;
    public WindowFrameClause WindowFrameClause { get; set; } = null!;
}

public sealed partial class WindowFrameClauseTopLink
{
    public string Id { get; set; } = null!;
    public WindowDelimiter WindowDelimiter { get; set; } = null!;
    public WindowFrameClause WindowFrameClause { get; set; } = null!;
}

public sealed partial class WithCtesAndXmlNamespaces
{
    public string Id { get; set; } = null!;
}

public sealed partial class WithCtesAndXmlNamespacesCommonTableExpressionsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public CommonTableExpression CommonTableExpression { get; set; } = null!;
    public WithCtesAndXmlNamespaces WithCtesAndXmlNamespaces { get; set; } = null!;
}

public sealed partial class WithCtesAndXmlNamespacesXmlNamespacesLink
{
    public string Id { get; set; } = null!;
    public WithCtesAndXmlNamespaces WithCtesAndXmlNamespaces { get; set; } = null!;
    public XmlNamespaces XmlNamespaces { get; set; } = null!;
}

public sealed partial class XmlNamespaces
{
    public string Id { get; set; } = null!;
}

public sealed partial class XmlNamespacesAliasElement
{
    public string Id { get; set; } = null!;
    public XmlNamespacesElement XmlNamespacesElement { get; set; } = null!;
}

public sealed partial class XmlNamespacesAliasElementIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public XmlNamespacesAliasElement XmlNamespacesAliasElement { get; set; } = null!;
}

public sealed partial class XmlNamespacesDefaultElement
{
    public string Id { get; set; } = null!;
    public XmlNamespacesElement XmlNamespacesElement { get; set; } = null!;
}

public sealed partial class XmlNamespacesElement
{
    public string Id { get; set; } = null!;
}

public sealed partial class XmlNamespacesElementStringLink
{
    public string Id { get; set; } = null!;
    public StringLiteral StringLiteral { get; set; } = null!;
    public XmlNamespacesElement XmlNamespacesElement { get; set; } = null!;
}

public sealed partial class XmlNamespacesXmlNamespacesElementsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public XmlNamespacesElement XmlNamespacesElement { get; set; } = null!;
    public XmlNamespaces XmlNamespaces { get; set; } = null!;
}

public sealed partial class XmlNodesTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class XmlNodesTableReferenceTargetExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public XmlNodesTableReference XmlNodesTableReference { get; set; } = null!;
}

public sealed partial class XmlNodesTableReferenceXQueryStringLink
{
    public string Id { get; set; } = null!;
    public StringLiteral StringLiteral { get; set; } = null!;
    public XmlNodesTableReference XmlNodesTableReference { get; set; } = null!;
}

public sealed partial class MetaTransformScriptModel
{
    public static MetaTransformScriptModel CreateEmpty() => new();

    public List<AtTimeZoneCall> AtTimeZoneCallList { get; set; } = new();
    public RecordCollection<AtTimeZoneCall> AtTimeZoneCalls => new(this, static model => model.AtTimeZoneCallList, static record => record.Id);

    public List<AtTimeZoneCallDateValueLink> AtTimeZoneCallDateValueLinkList { get; set; } = new();
    public RecordCollection<AtTimeZoneCallDateValueLink> AtTimeZoneCallDateValueLinks => new(this, static model => model.AtTimeZoneCallDateValueLinkList, static record => record.Id);

    public List<AtTimeZoneCallTimeZoneLink> AtTimeZoneCallTimeZoneLinkList { get; set; } = new();
    public RecordCollection<AtTimeZoneCallTimeZoneLink> AtTimeZoneCallTimeZoneLinks => new(this, static model => model.AtTimeZoneCallTimeZoneLinkList, static record => record.Id);

    public List<BinaryExpression> BinaryExpressionList { get; set; } = new();
    public RecordCollection<BinaryExpression> BinaryExpressions => new(this, static model => model.BinaryExpressionList, static record => record.Id);

    public List<BinaryExpressionFirstExpressionLink> BinaryExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<BinaryExpressionFirstExpressionLink> BinaryExpressionFirstExpressionLinks => new(this, static model => model.BinaryExpressionFirstExpressionLinkList, static record => record.Id);

    public List<BinaryExpressionSecondExpressionLink> BinaryExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<BinaryExpressionSecondExpressionLink> BinaryExpressionSecondExpressionLinks => new(this, static model => model.BinaryExpressionSecondExpressionLinkList, static record => record.Id);

    public List<BinaryLiteral> BinaryLiteralList { get; set; } = new();
    public RecordCollection<BinaryLiteral> BinaryLiterals => new(this, static model => model.BinaryLiteralList, static record => record.Id);

    public List<BinaryQueryExpression> BinaryQueryExpressionList { get; set; } = new();
    public RecordCollection<BinaryQueryExpression> BinaryQueryExpressions => new(this, static model => model.BinaryQueryExpressionList, static record => record.Id);

    public List<BinaryQueryExpressionFirstQueryExpressionLink> BinaryQueryExpressionFirstQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<BinaryQueryExpressionFirstQueryExpressionLink> BinaryQueryExpressionFirstQueryExpressionLinks => new(this, static model => model.BinaryQueryExpressionFirstQueryExpressionLinkList, static record => record.Id);

    public List<BinaryQueryExpressionSecondQueryExpressionLink> BinaryQueryExpressionSecondQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<BinaryQueryExpressionSecondQueryExpressionLink> BinaryQueryExpressionSecondQueryExpressionLinks => new(this, static model => model.BinaryQueryExpressionSecondQueryExpressionLinkList, static record => record.Id);

    public List<BooleanBinaryExpression> BooleanBinaryExpressionList { get; set; } = new();
    public RecordCollection<BooleanBinaryExpression> BooleanBinaryExpressions => new(this, static model => model.BooleanBinaryExpressionList, static record => record.Id);

    public List<BooleanBinaryExpressionFirstExpressionLink> BooleanBinaryExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanBinaryExpressionFirstExpressionLink> BooleanBinaryExpressionFirstExpressionLinks => new(this, static model => model.BooleanBinaryExpressionFirstExpressionLinkList, static record => record.Id);

    public List<BooleanBinaryExpressionSecondExpressionLink> BooleanBinaryExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanBinaryExpressionSecondExpressionLink> BooleanBinaryExpressionSecondExpressionLinks => new(this, static model => model.BooleanBinaryExpressionSecondExpressionLinkList, static record => record.Id);

    public List<BooleanComparisonExpression> BooleanComparisonExpressionList { get; set; } = new();
    public RecordCollection<BooleanComparisonExpression> BooleanComparisonExpressions => new(this, static model => model.BooleanComparisonExpressionList, static record => record.Id);

    public List<BooleanComparisonExpressionFirstExpressionLink> BooleanComparisonExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanComparisonExpressionFirstExpressionLink> BooleanComparisonExpressionFirstExpressionLinks => new(this, static model => model.BooleanComparisonExpressionFirstExpressionLinkList, static record => record.Id);

    public List<BooleanComparisonExpressionSecondExpressionLink> BooleanComparisonExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanComparisonExpressionSecondExpressionLink> BooleanComparisonExpressionSecondExpressionLinks => new(this, static model => model.BooleanComparisonExpressionSecondExpressionLinkList, static record => record.Id);

    public List<BooleanExpression> BooleanExpressionList { get; set; } = new();
    public RecordCollection<BooleanExpression> BooleanExpressions => new(this, static model => model.BooleanExpressionList, static record => record.Id);

    public List<BooleanIsNullExpression> BooleanIsNullExpressionList { get; set; } = new();
    public RecordCollection<BooleanIsNullExpression> BooleanIsNullExpressions => new(this, static model => model.BooleanIsNullExpressionList, static record => record.Id);

    public List<BooleanIsNullExpressionExpressionLink> BooleanIsNullExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanIsNullExpressionExpressionLink> BooleanIsNullExpressionExpressionLinks => new(this, static model => model.BooleanIsNullExpressionExpressionLinkList, static record => record.Id);

    public List<BooleanNotExpression> BooleanNotExpressionList { get; set; } = new();
    public RecordCollection<BooleanNotExpression> BooleanNotExpressions => new(this, static model => model.BooleanNotExpressionList, static record => record.Id);

    public List<BooleanNotExpressionExpressionLink> BooleanNotExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanNotExpressionExpressionLink> BooleanNotExpressionExpressionLinks => new(this, static model => model.BooleanNotExpressionExpressionLinkList, static record => record.Id);

    public List<BooleanParenthesisExpression> BooleanParenthesisExpressionList { get; set; } = new();
    public RecordCollection<BooleanParenthesisExpression> BooleanParenthesisExpressions => new(this, static model => model.BooleanParenthesisExpressionList, static record => record.Id);

    public List<BooleanParenthesisExpressionExpressionLink> BooleanParenthesisExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanParenthesisExpressionExpressionLink> BooleanParenthesisExpressionExpressionLinks => new(this, static model => model.BooleanParenthesisExpressionExpressionLinkList, static record => record.Id);

    public List<BooleanTernaryExpression> BooleanTernaryExpressionList { get; set; } = new();
    public RecordCollection<BooleanTernaryExpression> BooleanTernaryExpressions => new(this, static model => model.BooleanTernaryExpressionList, static record => record.Id);

    public List<BooleanTernaryExpressionFirstExpressionLink> BooleanTernaryExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanTernaryExpressionFirstExpressionLink> BooleanTernaryExpressionFirstExpressionLinks => new(this, static model => model.BooleanTernaryExpressionFirstExpressionLinkList, static record => record.Id);

    public List<BooleanTernaryExpressionSecondExpressionLink> BooleanTernaryExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanTernaryExpressionSecondExpressionLink> BooleanTernaryExpressionSecondExpressionLinks => new(this, static model => model.BooleanTernaryExpressionSecondExpressionLinkList, static record => record.Id);

    public List<BooleanTernaryExpressionThirdExpressionLink> BooleanTernaryExpressionThirdExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanTernaryExpressionThirdExpressionLink> BooleanTernaryExpressionThirdExpressionLinks => new(this, static model => model.BooleanTernaryExpressionThirdExpressionLinkList, static record => record.Id);

    public List<CallTarget> CallTargetList { get; set; } = new();
    public RecordCollection<CallTarget> CallTargets => new(this, static model => model.CallTargetList, static record => record.Id);

    public List<CaseExpression> CaseExpressionList { get; set; } = new();
    public RecordCollection<CaseExpression> CaseExpressions => new(this, static model => model.CaseExpressionList, static record => record.Id);

    public List<CaseExpressionElseExpressionLink> CaseExpressionElseExpressionLinkList { get; set; } = new();
    public RecordCollection<CaseExpressionElseExpressionLink> CaseExpressionElseExpressionLinks => new(this, static model => model.CaseExpressionElseExpressionLinkList, static record => record.Id);

    public List<CastCall> CastCallList { get; set; } = new();
    public RecordCollection<CastCall> CastCalls => new(this, static model => model.CastCallList, static record => record.Id);

    public List<CastCallDataTypeLink> CastCallDataTypeLinkList { get; set; } = new();
    public RecordCollection<CastCallDataTypeLink> CastCallDataTypeLinks => new(this, static model => model.CastCallDataTypeLinkList, static record => record.Id);

    public List<CastCallParameterLink> CastCallParameterLinkList { get; set; } = new();
    public RecordCollection<CastCallParameterLink> CastCallParameterLinks => new(this, static model => model.CastCallParameterLinkList, static record => record.Id);

    public List<CoalesceExpression> CoalesceExpressionList { get; set; } = new();
    public RecordCollection<CoalesceExpression> CoalesceExpressions => new(this, static model => model.CoalesceExpressionList, static record => record.Id);

    public List<CoalesceExpressionExpressionsItem> CoalesceExpressionExpressionsItemList { get; set; } = new();
    public RecordCollection<CoalesceExpressionExpressionsItem> CoalesceExpressionExpressionsItems => new(this, static model => model.CoalesceExpressionExpressionsItemList, static record => record.Id);

    public List<ColumnReferenceExpression> ColumnReferenceExpressionList { get; set; } = new();
    public RecordCollection<ColumnReferenceExpression> ColumnReferenceExpressions => new(this, static model => model.ColumnReferenceExpressionList, static record => record.Id);

    public List<ColumnReferenceExpressionMultiPartIdentifierLink> ColumnReferenceExpressionMultiPartIdentifierLinkList { get; set; } = new();
    public RecordCollection<ColumnReferenceExpressionMultiPartIdentifierLink> ColumnReferenceExpressionMultiPartIdentifierLinks => new(this, static model => model.ColumnReferenceExpressionMultiPartIdentifierLinkList, static record => record.Id);

    public List<CommonTableExpression> CommonTableExpressionList { get; set; } = new();
    public RecordCollection<CommonTableExpression> CommonTableExpressions => new(this, static model => model.CommonTableExpressionList, static record => record.Id);

    public List<CommonTableExpressionColumnsItem> CommonTableExpressionColumnsItemList { get; set; } = new();
    public RecordCollection<CommonTableExpressionColumnsItem> CommonTableExpressionColumnsItems => new(this, static model => model.CommonTableExpressionColumnsItemList, static record => record.Id);

    public List<CommonTableExpressionExpressionNameLink> CommonTableExpressionExpressionNameLinkList { get; set; } = new();
    public RecordCollection<CommonTableExpressionExpressionNameLink> CommonTableExpressionExpressionNameLinks => new(this, static model => model.CommonTableExpressionExpressionNameLinkList, static record => record.Id);

    public List<CommonTableExpressionQueryExpressionLink> CommonTableExpressionQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<CommonTableExpressionQueryExpressionLink> CommonTableExpressionQueryExpressionLinks => new(this, static model => model.CommonTableExpressionQueryExpressionLinkList, static record => record.Id);

    public List<CompositeGroupingSpecification> CompositeGroupingSpecificationList { get; set; } = new();
    public RecordCollection<CompositeGroupingSpecification> CompositeGroupingSpecifications => new(this, static model => model.CompositeGroupingSpecificationList, static record => record.Id);

    public List<CompositeGroupingSpecificationItemsItem> CompositeGroupingSpecificationItemsItemList { get; set; } = new();
    public RecordCollection<CompositeGroupingSpecificationItemsItem> CompositeGroupingSpecificationItemsItems => new(this, static model => model.CompositeGroupingSpecificationItemsItemList, static record => record.Id);

    public List<ConvertCall> ConvertCallList { get; set; } = new();
    public RecordCollection<ConvertCall> ConvertCalls => new(this, static model => model.ConvertCallList, static record => record.Id);

    public List<ConvertCallDataTypeLink> ConvertCallDataTypeLinkList { get; set; } = new();
    public RecordCollection<ConvertCallDataTypeLink> ConvertCallDataTypeLinks => new(this, static model => model.ConvertCallDataTypeLinkList, static record => record.Id);

    public List<ConvertCallParameterLink> ConvertCallParameterLinkList { get; set; } = new();
    public RecordCollection<ConvertCallParameterLink> ConvertCallParameterLinks => new(this, static model => model.ConvertCallParameterLinkList, static record => record.Id);

    public List<ConvertCallStyleLink> ConvertCallStyleLinkList { get; set; } = new();
    public RecordCollection<ConvertCallStyleLink> ConvertCallStyleLinks => new(this, static model => model.ConvertCallStyleLinkList, static record => record.Id);

    public List<CubeGroupingSpecification> CubeGroupingSpecificationList { get; set; } = new();
    public RecordCollection<CubeGroupingSpecification> CubeGroupingSpecifications => new(this, static model => model.CubeGroupingSpecificationList, static record => record.Id);

    public List<CubeGroupingSpecificationArgumentsItem> CubeGroupingSpecificationArgumentsItemList { get; set; } = new();
    public RecordCollection<CubeGroupingSpecificationArgumentsItem> CubeGroupingSpecificationArgumentsItems => new(this, static model => model.CubeGroupingSpecificationArgumentsItemList, static record => record.Id);

    public List<DataTypeReference> DataTypeReferenceList { get; set; } = new();
    public RecordCollection<DataTypeReference> DataTypeReferences => new(this, static model => model.DataTypeReferenceList, static record => record.Id);

    public List<DataTypeReferenceNameLink> DataTypeReferenceNameLinkList { get; set; } = new();
    public RecordCollection<DataTypeReferenceNameLink> DataTypeReferenceNameLinks => new(this, static model => model.DataTypeReferenceNameLinkList, static record => record.Id);

    public List<DeleteStatement> DeleteStatementList { get; set; } = new();
    public RecordCollection<DeleteStatement> DeleteStatements => new(this, static model => model.DeleteStatementList, static record => record.Id);

    public List<DeleteStatementFromClauseLink> DeleteStatementFromClauseLinkList { get; set; } = new();
    public RecordCollection<DeleteStatementFromClauseLink> DeleteStatementFromClauseLinks => new(this, static model => model.DeleteStatementFromClauseLinkList, static record => record.Id);

    public List<DeleteStatementTargetLink> DeleteStatementTargetLinkList { get; set; } = new();
    public RecordCollection<DeleteStatementTargetLink> DeleteStatementTargetLinks => new(this, static model => model.DeleteStatementTargetLinkList, static record => record.Id);

    public List<DeleteStatementWhereClauseLink> DeleteStatementWhereClauseLinkList { get; set; } = new();
    public RecordCollection<DeleteStatementWhereClauseLink> DeleteStatementWhereClauseLinks => new(this, static model => model.DeleteStatementWhereClauseLinkList, static record => record.Id);

    public List<DistinctPredicate> DistinctPredicateList { get; set; } = new();
    public RecordCollection<DistinctPredicate> DistinctPredicates => new(this, static model => model.DistinctPredicateList, static record => record.Id);

    public List<DistinctPredicateFirstExpressionLink> DistinctPredicateFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<DistinctPredicateFirstExpressionLink> DistinctPredicateFirstExpressionLinks => new(this, static model => model.DistinctPredicateFirstExpressionLinkList, static record => record.Id);

    public List<DistinctPredicateSecondExpressionLink> DistinctPredicateSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<DistinctPredicateSecondExpressionLink> DistinctPredicateSecondExpressionLinks => new(this, static model => model.DistinctPredicateSecondExpressionLinkList, static record => record.Id);

    public List<ExistsPredicate> ExistsPredicateList { get; set; } = new();
    public RecordCollection<ExistsPredicate> ExistsPredicates => new(this, static model => model.ExistsPredicateList, static record => record.Id);

    public List<ExistsPredicateSubqueryLink> ExistsPredicateSubqueryLinkList { get; set; } = new();
    public RecordCollection<ExistsPredicateSubqueryLink> ExistsPredicateSubqueryLinks => new(this, static model => model.ExistsPredicateSubqueryLinkList, static record => record.Id);

    public List<ExpressionGroupingSpecification> ExpressionGroupingSpecificationList { get; set; } = new();
    public RecordCollection<ExpressionGroupingSpecification> ExpressionGroupingSpecifications => new(this, static model => model.ExpressionGroupingSpecificationList, static record => record.Id);

    public List<ExpressionGroupingSpecificationExpressionLink> ExpressionGroupingSpecificationExpressionLinkList { get; set; } = new();
    public RecordCollection<ExpressionGroupingSpecificationExpressionLink> ExpressionGroupingSpecificationExpressionLinks => new(this, static model => model.ExpressionGroupingSpecificationExpressionLinkList, static record => record.Id);

    public List<ExpressionWithSortOrder> ExpressionWithSortOrderList { get; set; } = new();
    public RecordCollection<ExpressionWithSortOrder> ExpressionWithSortOrders => new(this, static model => model.ExpressionWithSortOrderList, static record => record.Id);

    public List<ExpressionWithSortOrderExpressionLink> ExpressionWithSortOrderExpressionLinkList { get; set; } = new();
    public RecordCollection<ExpressionWithSortOrderExpressionLink> ExpressionWithSortOrderExpressionLinks => new(this, static model => model.ExpressionWithSortOrderExpressionLinkList, static record => record.Id);

    public List<FromClause> FromClauseList { get; set; } = new();
    public RecordCollection<FromClause> FromClauses => new(this, static model => model.FromClauseList, static record => record.Id);

    public List<FromClauseTableReferencesItem> FromClauseTableReferencesItemList { get; set; } = new();
    public RecordCollection<FromClauseTableReferencesItem> FromClauseTableReferencesItems => new(this, static model => model.FromClauseTableReferencesItemList, static record => record.Id);

    public List<FullTextPredicate> FullTextPredicateList { get; set; } = new();
    public RecordCollection<FullTextPredicate> FullTextPredicates => new(this, static model => model.FullTextPredicateList, static record => record.Id);

    public List<FullTextPredicateColumnsItem> FullTextPredicateColumnsItemList { get; set; } = new();
    public RecordCollection<FullTextPredicateColumnsItem> FullTextPredicateColumnsItems => new(this, static model => model.FullTextPredicateColumnsItemList, static record => record.Id);

    public List<FullTextPredicateValueLink> FullTextPredicateValueLinkList { get; set; } = new();
    public RecordCollection<FullTextPredicateValueLink> FullTextPredicateValueLinks => new(this, static model => model.FullTextPredicateValueLinkList, static record => record.Id);

    public List<FullTextTableReference> FullTextTableReferenceList { get; set; } = new();
    public RecordCollection<FullTextTableReference> FullTextTableReferences => new(this, static model => model.FullTextTableReferenceList, static record => record.Id);

    public List<FullTextTableReferenceColumnsItem> FullTextTableReferenceColumnsItemList { get; set; } = new();
    public RecordCollection<FullTextTableReferenceColumnsItem> FullTextTableReferenceColumnsItems => new(this, static model => model.FullTextTableReferenceColumnsItemList, static record => record.Id);

    public List<FullTextTableReferenceSearchConditionLink> FullTextTableReferenceSearchConditionLinkList { get; set; } = new();
    public RecordCollection<FullTextTableReferenceSearchConditionLink> FullTextTableReferenceSearchConditionLinks => new(this, static model => model.FullTextTableReferenceSearchConditionLinkList, static record => record.Id);

    public List<FullTextTableReferenceTableNameLink> FullTextTableReferenceTableNameLinkList { get; set; } = new();
    public RecordCollection<FullTextTableReferenceTableNameLink> FullTextTableReferenceTableNameLinks => new(this, static model => model.FullTextTableReferenceTableNameLinkList, static record => record.Id);

    public List<FunctionCall> FunctionCallList { get; set; } = new();
    public RecordCollection<FunctionCall> FunctionCalls => new(this, static model => model.FunctionCallList, static record => record.Id);

    public List<FunctionCallCallTargetLink> FunctionCallCallTargetLinkList { get; set; } = new();
    public RecordCollection<FunctionCallCallTargetLink> FunctionCallCallTargetLinks => new(this, static model => model.FunctionCallCallTargetLinkList, static record => record.Id);

    public List<FunctionCallFunctionNameLink> FunctionCallFunctionNameLinkList { get; set; } = new();
    public RecordCollection<FunctionCallFunctionNameLink> FunctionCallFunctionNameLinks => new(this, static model => model.FunctionCallFunctionNameLinkList, static record => record.Id);

    public List<FunctionCallOverClauseLink> FunctionCallOverClauseLinkList { get; set; } = new();
    public RecordCollection<FunctionCallOverClauseLink> FunctionCallOverClauseLinks => new(this, static model => model.FunctionCallOverClauseLinkList, static record => record.Id);

    public List<FunctionCallParametersItem> FunctionCallParametersItemList { get; set; } = new();
    public RecordCollection<FunctionCallParametersItem> FunctionCallParametersItems => new(this, static model => model.FunctionCallParametersItemList, static record => record.Id);

    public List<FunctionCallWithinGroupOrderByClauseLink> FunctionCallWithinGroupOrderByClauseLinkList { get; set; } = new();
    public RecordCollection<FunctionCallWithinGroupOrderByClauseLink> FunctionCallWithinGroupOrderByClauseLinks => new(this, static model => model.FunctionCallWithinGroupOrderByClauseLinkList, static record => record.Id);

    public List<GlobalFunctionTableReference> GlobalFunctionTableReferenceList { get; set; } = new();
    public RecordCollection<GlobalFunctionTableReference> GlobalFunctionTableReferences => new(this, static model => model.GlobalFunctionTableReferenceList, static record => record.Id);

    public List<GlobalFunctionTableReferenceNameLink> GlobalFunctionTableReferenceNameLinkList { get; set; } = new();
    public RecordCollection<GlobalFunctionTableReferenceNameLink> GlobalFunctionTableReferenceNameLinks => new(this, static model => model.GlobalFunctionTableReferenceNameLinkList, static record => record.Id);

    public List<GlobalFunctionTableReferenceParametersItem> GlobalFunctionTableReferenceParametersItemList { get; set; } = new();
    public RecordCollection<GlobalFunctionTableReferenceParametersItem> GlobalFunctionTableReferenceParametersItems => new(this, static model => model.GlobalFunctionTableReferenceParametersItemList, static record => record.Id);

    public List<GlobalVariableExpression> GlobalVariableExpressionList { get; set; } = new();
    public RecordCollection<GlobalVariableExpression> GlobalVariableExpressions => new(this, static model => model.GlobalVariableExpressionList, static record => record.Id);

    public List<GrandTotalGroupingSpecification> GrandTotalGroupingSpecificationList { get; set; } = new();
    public RecordCollection<GrandTotalGroupingSpecification> GrandTotalGroupingSpecifications => new(this, static model => model.GrandTotalGroupingSpecificationList, static record => record.Id);

    public List<GroupByClause> GroupByClauseList { get; set; } = new();
    public RecordCollection<GroupByClause> GroupByClauses => new(this, static model => model.GroupByClauseList, static record => record.Id);

    public List<GroupByClauseGroupingSpecificationsItem> GroupByClauseGroupingSpecificationsItemList { get; set; } = new();
    public RecordCollection<GroupByClauseGroupingSpecificationsItem> GroupByClauseGroupingSpecificationsItems => new(this, static model => model.GroupByClauseGroupingSpecificationsItemList, static record => record.Id);

    public List<GroupingSetsGroupingSpecification> GroupingSetsGroupingSpecificationList { get; set; } = new();
    public RecordCollection<GroupingSetsGroupingSpecification> GroupingSetsGroupingSpecifications => new(this, static model => model.GroupingSetsGroupingSpecificationList, static record => record.Id);

    public List<GroupingSetsGroupingSpecificationSetsItem> GroupingSetsGroupingSpecificationSetsItemList { get; set; } = new();
    public RecordCollection<GroupingSetsGroupingSpecificationSetsItem> GroupingSetsGroupingSpecificationSetsItems => new(this, static model => model.GroupingSetsGroupingSpecificationSetsItemList, static record => record.Id);

    public List<GroupingSpecification> GroupingSpecificationList { get; set; } = new();
    public RecordCollection<GroupingSpecification> GroupingSpecifications => new(this, static model => model.GroupingSpecificationList, static record => record.Id);

    public List<HavingClause> HavingClauseList { get; set; } = new();
    public RecordCollection<HavingClause> HavingClauses => new(this, static model => model.HavingClauseList, static record => record.Id);

    public List<HavingClauseSearchConditionLink> HavingClauseSearchConditionLinkList { get; set; } = new();
    public RecordCollection<HavingClauseSearchConditionLink> HavingClauseSearchConditionLinks => new(this, static model => model.HavingClauseSearchConditionLinkList, static record => record.Id);

    public List<Identifier> IdentifierList { get; set; } = new();
    public RecordCollection<Identifier> Identifiers => new(this, static model => model.IdentifierList, static record => record.Id);

    public List<IdentifierOrValueExpression> IdentifierOrValueExpressionList { get; set; } = new();
    public RecordCollection<IdentifierOrValueExpression> IdentifierOrValueExpressions => new(this, static model => model.IdentifierOrValueExpressionList, static record => record.Id);

    public List<IdentifierOrValueExpressionIdentifierLink> IdentifierOrValueExpressionIdentifierLinkList { get; set; } = new();
    public RecordCollection<IdentifierOrValueExpressionIdentifierLink> IdentifierOrValueExpressionIdentifierLinks => new(this, static model => model.IdentifierOrValueExpressionIdentifierLinkList, static record => record.Id);

    public List<IIfCall> IIfCallList { get; set; } = new();
    public RecordCollection<IIfCall> IIfCalls => new(this, static model => model.IIfCallList, static record => record.Id);

    public List<IIfCallElseExpressionLink> IIfCallElseExpressionLinkList { get; set; } = new();
    public RecordCollection<IIfCallElseExpressionLink> IIfCallElseExpressionLinks => new(this, static model => model.IIfCallElseExpressionLinkList, static record => record.Id);

    public List<IIfCallPredicateLink> IIfCallPredicateLinkList { get; set; } = new();
    public RecordCollection<IIfCallPredicateLink> IIfCallPredicateLinks => new(this, static model => model.IIfCallPredicateLinkList, static record => record.Id);

    public List<IIfCallThenExpressionLink> IIfCallThenExpressionLinkList { get; set; } = new();
    public RecordCollection<IIfCallThenExpressionLink> IIfCallThenExpressionLinks => new(this, static model => model.IIfCallThenExpressionLinkList, static record => record.Id);

    public List<InlineDerivedTable> InlineDerivedTableList { get; set; } = new();
    public RecordCollection<InlineDerivedTable> InlineDerivedTables => new(this, static model => model.InlineDerivedTableList, static record => record.Id);

    public List<InlineDerivedTableRowValuesItem> InlineDerivedTableRowValuesItemList { get; set; } = new();
    public RecordCollection<InlineDerivedTableRowValuesItem> InlineDerivedTableRowValuesItems => new(this, static model => model.InlineDerivedTableRowValuesItemList, static record => record.Id);

    public List<InPredicate> InPredicateList { get; set; } = new();
    public RecordCollection<InPredicate> InPredicates => new(this, static model => model.InPredicateList, static record => record.Id);

    public List<InPredicateExpressionLink> InPredicateExpressionLinkList { get; set; } = new();
    public RecordCollection<InPredicateExpressionLink> InPredicateExpressionLinks => new(this, static model => model.InPredicateExpressionLinkList, static record => record.Id);

    public List<InPredicateSubqueryLink> InPredicateSubqueryLinkList { get; set; } = new();
    public RecordCollection<InPredicateSubqueryLink> InPredicateSubqueryLinks => new(this, static model => model.InPredicateSubqueryLinkList, static record => record.Id);

    public List<InPredicateValuesItem> InPredicateValuesItemList { get; set; } = new();
    public RecordCollection<InPredicateValuesItem> InPredicateValuesItems => new(this, static model => model.InPredicateValuesItemList, static record => record.Id);

    public List<InsertQuerySource> InsertQuerySourceList { get; set; } = new();
    public RecordCollection<InsertQuerySource> InsertQuerySources => new(this, static model => model.InsertQuerySourceList, static record => record.Id);

    public List<InsertQuerySourceQueryExpressionLink> InsertQuerySourceQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<InsertQuerySourceQueryExpressionLink> InsertQuerySourceQueryExpressionLinks => new(this, static model => model.InsertQuerySourceQueryExpressionLinkList, static record => record.Id);

    public List<InsertSource> InsertSourceList { get; set; } = new();
    public RecordCollection<InsertSource> InsertSources => new(this, static model => model.InsertSourceList, static record => record.Id);

    public List<InsertStatement> InsertStatementList { get; set; } = new();
    public RecordCollection<InsertStatement> InsertStatements => new(this, static model => model.InsertStatementList, static record => record.Id);

    public List<InsertStatementColumnsItem> InsertStatementColumnsItemList { get; set; } = new();
    public RecordCollection<InsertStatementColumnsItem> InsertStatementColumnsItems => new(this, static model => model.InsertStatementColumnsItemList, static record => record.Id);

    public List<InsertStatementSourceLink> InsertStatementSourceLinkList { get; set; } = new();
    public RecordCollection<InsertStatementSourceLink> InsertStatementSourceLinks => new(this, static model => model.InsertStatementSourceLinkList, static record => record.Id);

    public List<InsertStatementTargetLink> InsertStatementTargetLinkList { get; set; } = new();
    public RecordCollection<InsertStatementTargetLink> InsertStatementTargetLinks => new(this, static model => model.InsertStatementTargetLinkList, static record => record.Id);

    public List<InsertValuesSource> InsertValuesSourceList { get; set; } = new();
    public RecordCollection<InsertValuesSource> InsertValuesSources => new(this, static model => model.InsertValuesSourceList, static record => record.Id);

    public List<InsertValuesSourceRowValuesItem> InsertValuesSourceRowValuesItemList { get; set; } = new();
    public RecordCollection<InsertValuesSourceRowValuesItem> InsertValuesSourceRowValuesItems => new(this, static model => model.InsertValuesSourceRowValuesItemList, static record => record.Id);

    public List<IntegerLiteral> IntegerLiteralList { get; set; } = new();
    public RecordCollection<IntegerLiteral> IntegerLiterals => new(this, static model => model.IntegerLiteralList, static record => record.Id);

    public List<JoinParenthesisTableReference> JoinParenthesisTableReferenceList { get; set; } = new();
    public RecordCollection<JoinParenthesisTableReference> JoinParenthesisTableReferences => new(this, static model => model.JoinParenthesisTableReferenceList, static record => record.Id);

    public List<JoinParenthesisTableReferenceJoinLink> JoinParenthesisTableReferenceJoinLinkList { get; set; } = new();
    public RecordCollection<JoinParenthesisTableReferenceJoinLink> JoinParenthesisTableReferenceJoinLinks => new(this, static model => model.JoinParenthesisTableReferenceJoinLinkList, static record => record.Id);

    public List<JoinTableReference> JoinTableReferenceList { get; set; } = new();
    public RecordCollection<JoinTableReference> JoinTableReferences => new(this, static model => model.JoinTableReferenceList, static record => record.Id);

    public List<JoinTableReferenceFirstTableReferenceLink> JoinTableReferenceFirstTableReferenceLinkList { get; set; } = new();
    public RecordCollection<JoinTableReferenceFirstTableReferenceLink> JoinTableReferenceFirstTableReferenceLinks => new(this, static model => model.JoinTableReferenceFirstTableReferenceLinkList, static record => record.Id);

    public List<JoinTableReferenceSecondTableReferenceLink> JoinTableReferenceSecondTableReferenceLinkList { get; set; } = new();
    public RecordCollection<JoinTableReferenceSecondTableReferenceLink> JoinTableReferenceSecondTableReferenceLinks => new(this, static model => model.JoinTableReferenceSecondTableReferenceLinkList, static record => record.Id);

    public List<LeftFunctionCall> LeftFunctionCallList { get; set; } = new();
    public RecordCollection<LeftFunctionCall> LeftFunctionCalls => new(this, static model => model.LeftFunctionCallList, static record => record.Id);

    public List<LeftFunctionCallParametersItem> LeftFunctionCallParametersItemList { get; set; } = new();
    public RecordCollection<LeftFunctionCallParametersItem> LeftFunctionCallParametersItems => new(this, static model => model.LeftFunctionCallParametersItemList, static record => record.Id);

    public List<LikePredicate> LikePredicateList { get; set; } = new();
    public RecordCollection<LikePredicate> LikePredicates => new(this, static model => model.LikePredicateList, static record => record.Id);

    public List<LikePredicateEscapeExpressionLink> LikePredicateEscapeExpressionLinkList { get; set; } = new();
    public RecordCollection<LikePredicateEscapeExpressionLink> LikePredicateEscapeExpressionLinks => new(this, static model => model.LikePredicateEscapeExpressionLinkList, static record => record.Id);

    public List<LikePredicateFirstExpressionLink> LikePredicateFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<LikePredicateFirstExpressionLink> LikePredicateFirstExpressionLinks => new(this, static model => model.LikePredicateFirstExpressionLinkList, static record => record.Id);

    public List<LikePredicateSecondExpressionLink> LikePredicateSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<LikePredicateSecondExpressionLink> LikePredicateSecondExpressionLinks => new(this, static model => model.LikePredicateSecondExpressionLinkList, static record => record.Id);

    public List<Literal> LiteralList { get; set; } = new();
    public RecordCollection<Literal> Literals => new(this, static model => model.LiteralList, static record => record.Id);

    public List<MaxLiteral> MaxLiteralList { get; set; } = new();
    public RecordCollection<MaxLiteral> MaxLiterals => new(this, static model => model.MaxLiteralList, static record => record.Id);

    public List<MergeAction> MergeActionList { get; set; } = new();
    public RecordCollection<MergeAction> MergeActions => new(this, static model => model.MergeActionList, static record => record.Id);

    public List<MergeDeleteAction> MergeDeleteActionList { get; set; } = new();
    public RecordCollection<MergeDeleteAction> MergeDeleteActions => new(this, static model => model.MergeDeleteActionList, static record => record.Id);

    public List<MergeInsertAction> MergeInsertActionList { get; set; } = new();
    public RecordCollection<MergeInsertAction> MergeInsertActions => new(this, static model => model.MergeInsertActionList, static record => record.Id);

    public List<MergeInsertActionColumnsItem> MergeInsertActionColumnsItemList { get; set; } = new();
    public RecordCollection<MergeInsertActionColumnsItem> MergeInsertActionColumnsItems => new(this, static model => model.MergeInsertActionColumnsItemList, static record => record.Id);

    public List<MergeInsertActionValuesItem> MergeInsertActionValuesItemList { get; set; } = new();
    public RecordCollection<MergeInsertActionValuesItem> MergeInsertActionValuesItems => new(this, static model => model.MergeInsertActionValuesItemList, static record => record.Id);

    public List<MergeMatchedWhenClause> MergeMatchedWhenClauseList { get; set; } = new();
    public RecordCollection<MergeMatchedWhenClause> MergeMatchedWhenClauses => new(this, static model => model.MergeMatchedWhenClauseList, static record => record.Id);

    public List<MergeNotMatchedBySourceWhenClause> MergeNotMatchedBySourceWhenClauseList { get; set; } = new();
    public RecordCollection<MergeNotMatchedBySourceWhenClause> MergeNotMatchedBySourceWhenClauses => new(this, static model => model.MergeNotMatchedBySourceWhenClauseList, static record => record.Id);

    public List<MergeNotMatchedByTargetWhenClause> MergeNotMatchedByTargetWhenClauseList { get; set; } = new();
    public RecordCollection<MergeNotMatchedByTargetWhenClause> MergeNotMatchedByTargetWhenClauses => new(this, static model => model.MergeNotMatchedByTargetWhenClauseList, static record => record.Id);

    public List<MergeStatement> MergeStatementList { get; set; } = new();
    public RecordCollection<MergeStatement> MergeStatements => new(this, static model => model.MergeStatementList, static record => record.Id);

    public List<MergeStatementOptionClauseLink> MergeStatementOptionClauseLinkList { get; set; } = new();
    public RecordCollection<MergeStatementOptionClauseLink> MergeStatementOptionClauseLinks => new(this, static model => model.MergeStatementOptionClauseLinkList, static record => record.Id);

    public List<MergeStatementOutputClauseLink> MergeStatementOutputClauseLinkList { get; set; } = new();
    public RecordCollection<MergeStatementOutputClauseLink> MergeStatementOutputClauseLinks => new(this, static model => model.MergeStatementOutputClauseLinkList, static record => record.Id);

    public List<MergeStatementSearchConditionLink> MergeStatementSearchConditionLinkList { get; set; } = new();
    public RecordCollection<MergeStatementSearchConditionLink> MergeStatementSearchConditionLinks => new(this, static model => model.MergeStatementSearchConditionLinkList, static record => record.Id);

    public List<MergeStatementSourceLink> MergeStatementSourceLinkList { get; set; } = new();
    public RecordCollection<MergeStatementSourceLink> MergeStatementSourceLinks => new(this, static model => model.MergeStatementSourceLinkList, static record => record.Id);

    public List<MergeStatementTargetAliasLink> MergeStatementTargetAliasLinkList { get; set; } = new();
    public RecordCollection<MergeStatementTargetAliasLink> MergeStatementTargetAliasLinks => new(this, static model => model.MergeStatementTargetAliasLinkList, static record => record.Id);

    public List<MergeStatementTargetHintsItem> MergeStatementTargetHintsItemList { get; set; } = new();
    public RecordCollection<MergeStatementTargetHintsItem> MergeStatementTargetHintsItems => new(this, static model => model.MergeStatementTargetHintsItemList, static record => record.Id);

    public List<MergeStatementTargetLink> MergeStatementTargetLinkList { get; set; } = new();
    public RecordCollection<MergeStatementTargetLink> MergeStatementTargetLinks => new(this, static model => model.MergeStatementTargetLinkList, static record => record.Id);

    public List<MergeStatementTopRowFilterLink> MergeStatementTopRowFilterLinkList { get; set; } = new();
    public RecordCollection<MergeStatementTopRowFilterLink> MergeStatementTopRowFilterLinks => new(this, static model => model.MergeStatementTopRowFilterLinkList, static record => record.Id);

    public List<MergeStatementWhenClausesItem> MergeStatementWhenClausesItemList { get; set; } = new();
    public RecordCollection<MergeStatementWhenClausesItem> MergeStatementWhenClausesItems => new(this, static model => model.MergeStatementWhenClausesItemList, static record => record.Id);

    public List<MergeUpdateAction> MergeUpdateActionList { get; set; } = new();
    public RecordCollection<MergeUpdateAction> MergeUpdateActions => new(this, static model => model.MergeUpdateActionList, static record => record.Id);

    public List<MergeUpdateActionSetClauseLink> MergeUpdateActionSetClauseLinkList { get; set; } = new();
    public RecordCollection<MergeUpdateActionSetClauseLink> MergeUpdateActionSetClauseLinks => new(this, static model => model.MergeUpdateActionSetClauseLinkList, static record => record.Id);

    public List<MergeWhenClause> MergeWhenClauseList { get; set; } = new();
    public RecordCollection<MergeWhenClause> MergeWhenClauses => new(this, static model => model.MergeWhenClauseList, static record => record.Id);

    public List<MergeWhenClauseActionLink> MergeWhenClauseActionLinkList { get; set; } = new();
    public RecordCollection<MergeWhenClauseActionLink> MergeWhenClauseActionLinks => new(this, static model => model.MergeWhenClauseActionLinkList, static record => record.Id);

    public List<MergeWhenClauseSearchConditionLink> MergeWhenClauseSearchConditionLinkList { get; set; } = new();
    public RecordCollection<MergeWhenClauseSearchConditionLink> MergeWhenClauseSearchConditionLinks => new(this, static model => model.MergeWhenClauseSearchConditionLinkList, static record => record.Id);

    public List<MultiPartIdentifier> MultiPartIdentifierList { get; set; } = new();
    public RecordCollection<MultiPartIdentifier> MultiPartIdentifiers => new(this, static model => model.MultiPartIdentifierList, static record => record.Id);

    public List<MultiPartIdentifierCallTarget> MultiPartIdentifierCallTargetList { get; set; } = new();
    public RecordCollection<MultiPartIdentifierCallTarget> MultiPartIdentifierCallTargets => new(this, static model => model.MultiPartIdentifierCallTargetList, static record => record.Id);

    public List<MultiPartIdentifierCallTargetMultiPartIdentifierLink> MultiPartIdentifierCallTargetMultiPartIdentifierLinkList { get; set; } = new();
    public RecordCollection<MultiPartIdentifierCallTargetMultiPartIdentifierLink> MultiPartIdentifierCallTargetMultiPartIdentifierLinks => new(this, static model => model.MultiPartIdentifierCallTargetMultiPartIdentifierLinkList, static record => record.Id);

    public List<MultiPartIdentifierIdentifiersItem> MultiPartIdentifierIdentifiersItemList { get; set; } = new();
    public RecordCollection<MultiPartIdentifierIdentifiersItem> MultiPartIdentifierIdentifiersItems => new(this, static model => model.MultiPartIdentifierIdentifiersItemList, static record => record.Id);

    public List<NamedTableReference> NamedTableReferenceList { get; set; } = new();
    public RecordCollection<NamedTableReference> NamedTableReferences => new(this, static model => model.NamedTableReferenceList, static record => record.Id);

    public List<NamedTableReferenceSchemaObjectLink> NamedTableReferenceSchemaObjectLinkList { get; set; } = new();
    public RecordCollection<NamedTableReferenceSchemaObjectLink> NamedTableReferenceSchemaObjectLinks => new(this, static model => model.NamedTableReferenceSchemaObjectLinkList, static record => record.Id);

    public List<NamedTableReferenceTableSampleClauseLink> NamedTableReferenceTableSampleClauseLinkList { get; set; } = new();
    public RecordCollection<NamedTableReferenceTableSampleClauseLink> NamedTableReferenceTableSampleClauseLinks => new(this, static model => model.NamedTableReferenceTableSampleClauseLinkList, static record => record.Id);

    public List<NextValueForExpression> NextValueForExpressionList { get; set; } = new();
    public RecordCollection<NextValueForExpression> NextValueForExpressions => new(this, static model => model.NextValueForExpressionList, static record => record.Id);

    public List<NextValueForExpressionSequenceNameLink> NextValueForExpressionSequenceNameLinkList { get; set; } = new();
    public RecordCollection<NextValueForExpressionSequenceNameLink> NextValueForExpressionSequenceNameLinks => new(this, static model => model.NextValueForExpressionSequenceNameLinkList, static record => record.Id);

    public List<NullIfExpression> NullIfExpressionList { get; set; } = new();
    public RecordCollection<NullIfExpression> NullIfExpressions => new(this, static model => model.NullIfExpressionList, static record => record.Id);

    public List<NullIfExpressionFirstExpressionLink> NullIfExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<NullIfExpressionFirstExpressionLink> NullIfExpressionFirstExpressionLinks => new(this, static model => model.NullIfExpressionFirstExpressionLinkList, static record => record.Id);

    public List<NullIfExpressionSecondExpressionLink> NullIfExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<NullIfExpressionSecondExpressionLink> NullIfExpressionSecondExpressionLinks => new(this, static model => model.NullIfExpressionSecondExpressionLinkList, static record => record.Id);

    public List<NullLiteral> NullLiteralList { get; set; } = new();
    public RecordCollection<NullLiteral> NullLiterals => new(this, static model => model.NullLiteralList, static record => record.Id);

    public List<NumericLiteral> NumericLiteralList { get; set; } = new();
    public RecordCollection<NumericLiteral> NumericLiterals => new(this, static model => model.NumericLiteralList, static record => record.Id);

    public List<OffsetClause> OffsetClauseList { get; set; } = new();
    public RecordCollection<OffsetClause> OffsetClauses => new(this, static model => model.OffsetClauseList, static record => record.Id);

    public List<OffsetClauseFetchExpressionLink> OffsetClauseFetchExpressionLinkList { get; set; } = new();
    public RecordCollection<OffsetClauseFetchExpressionLink> OffsetClauseFetchExpressionLinks => new(this, static model => model.OffsetClauseFetchExpressionLinkList, static record => record.Id);

    public List<OffsetClauseOffsetExpressionLink> OffsetClauseOffsetExpressionLinkList { get; set; } = new();
    public RecordCollection<OffsetClauseOffsetExpressionLink> OffsetClauseOffsetExpressionLinks => new(this, static model => model.OffsetClauseOffsetExpressionLinkList, static record => record.Id);

    public List<OptionClause> OptionClauseList { get; set; } = new();
    public RecordCollection<OptionClause> OptionClauses => new(this, static model => model.OptionClauseList, static record => record.Id);

    public List<OptionClauseQueryHintsItem> OptionClauseQueryHintsItemList { get; set; } = new();
    public RecordCollection<OptionClauseQueryHintsItem> OptionClauseQueryHintsItems => new(this, static model => model.OptionClauseQueryHintsItemList, static record => record.Id);

    public List<OrderByClause> OrderByClauseList { get; set; } = new();
    public RecordCollection<OrderByClause> OrderByClauses => new(this, static model => model.OrderByClauseList, static record => record.Id);

    public List<OrderByClauseOrderByElementsItem> OrderByClauseOrderByElementsItemList { get; set; } = new();
    public RecordCollection<OrderByClauseOrderByElementsItem> OrderByClauseOrderByElementsItems => new(this, static model => model.OrderByClauseOrderByElementsItemList, static record => record.Id);

    public List<OutputClause> OutputClauseList { get; set; } = new();
    public RecordCollection<OutputClause> OutputClauses => new(this, static model => model.OutputClauseList, static record => record.Id);

    public List<OutputClauseIntoColumnsItem> OutputClauseIntoColumnsItemList { get; set; } = new();
    public RecordCollection<OutputClauseIntoColumnsItem> OutputClauseIntoColumnsItems => new(this, static model => model.OutputClauseIntoColumnsItemList, static record => record.Id);

    public List<OutputClauseIntoTargetLink> OutputClauseIntoTargetLinkList { get; set; } = new();
    public RecordCollection<OutputClauseIntoTargetLink> OutputClauseIntoTargetLinks => new(this, static model => model.OutputClauseIntoTargetLinkList, static record => record.Id);

    public List<OutputClauseSelectElementsItem> OutputClauseSelectElementsItemList { get; set; } = new();
    public RecordCollection<OutputClauseSelectElementsItem> OutputClauseSelectElementsItems => new(this, static model => model.OutputClauseSelectElementsItemList, static record => record.Id);

    public List<OverClause> OverClauseList { get; set; } = new();
    public RecordCollection<OverClause> OverClauses => new(this, static model => model.OverClauseList, static record => record.Id);

    public List<OverClauseOrderByClauseLink> OverClauseOrderByClauseLinkList { get; set; } = new();
    public RecordCollection<OverClauseOrderByClauseLink> OverClauseOrderByClauseLinks => new(this, static model => model.OverClauseOrderByClauseLinkList, static record => record.Id);

    public List<OverClausePartitionsItem> OverClausePartitionsItemList { get; set; } = new();
    public RecordCollection<OverClausePartitionsItem> OverClausePartitionsItems => new(this, static model => model.OverClausePartitionsItemList, static record => record.Id);

    public List<OverClauseWindowFrameClauseLink> OverClauseWindowFrameClauseLinkList { get; set; } = new();
    public RecordCollection<OverClauseWindowFrameClauseLink> OverClauseWindowFrameClauseLinks => new(this, static model => model.OverClauseWindowFrameClauseLinkList, static record => record.Id);

    public List<OverClauseWindowNameLink> OverClauseWindowNameLinkList { get; set; } = new();
    public RecordCollection<OverClauseWindowNameLink> OverClauseWindowNameLinks => new(this, static model => model.OverClauseWindowNameLinkList, static record => record.Id);

    public List<ParameterizedDataTypeReference> ParameterizedDataTypeReferenceList { get; set; } = new();
    public RecordCollection<ParameterizedDataTypeReference> ParameterizedDataTypeReferences => new(this, static model => model.ParameterizedDataTypeReferenceList, static record => record.Id);

    public List<ParameterizedDataTypeReferenceParametersItem> ParameterizedDataTypeReferenceParametersItemList { get; set; } = new();
    public RecordCollection<ParameterizedDataTypeReferenceParametersItem> ParameterizedDataTypeReferenceParametersItems => new(this, static model => model.ParameterizedDataTypeReferenceParametersItemList, static record => record.Id);

    public List<ParameterlessCall> ParameterlessCallList { get; set; } = new();
    public RecordCollection<ParameterlessCall> ParameterlessCalls => new(this, static model => model.ParameterlessCallList, static record => record.Id);

    public List<ParenthesisExpression> ParenthesisExpressionList { get; set; } = new();
    public RecordCollection<ParenthesisExpression> ParenthesisExpressions => new(this, static model => model.ParenthesisExpressionList, static record => record.Id);

    public List<ParenthesisExpressionExpressionLink> ParenthesisExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<ParenthesisExpressionExpressionLink> ParenthesisExpressionExpressionLinks => new(this, static model => model.ParenthesisExpressionExpressionLinkList, static record => record.Id);

    public List<ParseCall> ParseCallList { get; set; } = new();
    public RecordCollection<ParseCall> ParseCalls => new(this, static model => model.ParseCallList, static record => record.Id);

    public List<ParseCallCultureLink> ParseCallCultureLinkList { get; set; } = new();
    public RecordCollection<ParseCallCultureLink> ParseCallCultureLinks => new(this, static model => model.ParseCallCultureLinkList, static record => record.Id);

    public List<ParseCallDataTypeLink> ParseCallDataTypeLinkList { get; set; } = new();
    public RecordCollection<ParseCallDataTypeLink> ParseCallDataTypeLinks => new(this, static model => model.ParseCallDataTypeLinkList, static record => record.Id);

    public List<ParseCallStringValueLink> ParseCallStringValueLinkList { get; set; } = new();
    public RecordCollection<ParseCallStringValueLink> ParseCallStringValueLinks => new(this, static model => model.ParseCallStringValueLinkList, static record => record.Id);

    public List<PivotedTableReference> PivotedTableReferenceList { get; set; } = new();
    public RecordCollection<PivotedTableReference> PivotedTableReferences => new(this, static model => model.PivotedTableReferenceList, static record => record.Id);

    public List<PivotedTableReferenceAggregateFunctionIdentifierLink> PivotedTableReferenceAggregateFunctionIdentifierLinkList { get; set; } = new();
    public RecordCollection<PivotedTableReferenceAggregateFunctionIdentifierLink> PivotedTableReferenceAggregateFunctionIdentifierLinks => new(this, static model => model.PivotedTableReferenceAggregateFunctionIdentifierLinkList, static record => record.Id);

    public List<PivotedTableReferenceInColumnsItem> PivotedTableReferenceInColumnsItemList { get; set; } = new();
    public RecordCollection<PivotedTableReferenceInColumnsItem> PivotedTableReferenceInColumnsItems => new(this, static model => model.PivotedTableReferenceInColumnsItemList, static record => record.Id);

    public List<PivotedTableReferencePivotColumnLink> PivotedTableReferencePivotColumnLinkList { get; set; } = new();
    public RecordCollection<PivotedTableReferencePivotColumnLink> PivotedTableReferencePivotColumnLinks => new(this, static model => model.PivotedTableReferencePivotColumnLinkList, static record => record.Id);

    public List<PivotedTableReferenceTableReferenceLink> PivotedTableReferenceTableReferenceLinkList { get; set; } = new();
    public RecordCollection<PivotedTableReferenceTableReferenceLink> PivotedTableReferenceTableReferenceLinks => new(this, static model => model.PivotedTableReferenceTableReferenceLinkList, static record => record.Id);

    public List<PivotedTableReferenceValueColumnsItem> PivotedTableReferenceValueColumnsItemList { get; set; } = new();
    public RecordCollection<PivotedTableReferenceValueColumnsItem> PivotedTableReferenceValueColumnsItems => new(this, static model => model.PivotedTableReferenceValueColumnsItemList, static record => record.Id);

    public List<PrimaryExpression> PrimaryExpressionList { get; set; } = new();
    public RecordCollection<PrimaryExpression> PrimaryExpressions => new(this, static model => model.PrimaryExpressionList, static record => record.Id);

    public List<PrimaryExpressionCollationLink> PrimaryExpressionCollationLinkList { get; set; } = new();
    public RecordCollection<PrimaryExpressionCollationLink> PrimaryExpressionCollationLinks => new(this, static model => model.PrimaryExpressionCollationLinkList, static record => record.Id);

    public List<QualifiedJoin> QualifiedJoinList { get; set; } = new();
    public RecordCollection<QualifiedJoin> QualifiedJoins => new(this, static model => model.QualifiedJoinList, static record => record.Id);

    public List<QualifiedJoinSearchConditionLink> QualifiedJoinSearchConditionLinkList { get; set; } = new();
    public RecordCollection<QualifiedJoinSearchConditionLink> QualifiedJoinSearchConditionLinks => new(this, static model => model.QualifiedJoinSearchConditionLinkList, static record => record.Id);

    public List<QueryDerivedTable> QueryDerivedTableList { get; set; } = new();
    public RecordCollection<QueryDerivedTable> QueryDerivedTables => new(this, static model => model.QueryDerivedTableList, static record => record.Id);

    public List<QueryDerivedTableQueryExpressionLink> QueryDerivedTableQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<QueryDerivedTableQueryExpressionLink> QueryDerivedTableQueryExpressionLinks => new(this, static model => model.QueryDerivedTableQueryExpressionLinkList, static record => record.Id);

    public List<QueryExpression> QueryExpressionList { get; set; } = new();
    public RecordCollection<QueryExpression> QueryExpressions => new(this, static model => model.QueryExpressionList, static record => record.Id);

    public List<QueryExpressionOffsetClauseLink> QueryExpressionOffsetClauseLinkList { get; set; } = new();
    public RecordCollection<QueryExpressionOffsetClauseLink> QueryExpressionOffsetClauseLinks => new(this, static model => model.QueryExpressionOffsetClauseLinkList, static record => record.Id);

    public List<QueryExpressionOrderByClauseLink> QueryExpressionOrderByClauseLinkList { get; set; } = new();
    public RecordCollection<QueryExpressionOrderByClauseLink> QueryExpressionOrderByClauseLinks => new(this, static model => model.QueryExpressionOrderByClauseLinkList, static record => record.Id);

    public List<QueryParenthesisExpression> QueryParenthesisExpressionList { get; set; } = new();
    public RecordCollection<QueryParenthesisExpression> QueryParenthesisExpressions => new(this, static model => model.QueryParenthesisExpressionList, static record => record.Id);

    public List<QueryParenthesisExpressionQueryExpressionLink> QueryParenthesisExpressionQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<QueryParenthesisExpressionQueryExpressionLink> QueryParenthesisExpressionQueryExpressionLinks => new(this, static model => model.QueryParenthesisExpressionQueryExpressionLinkList, static record => record.Id);

    public List<QuerySpecification> QuerySpecificationList { get; set; } = new();
    public RecordCollection<QuerySpecification> QuerySpecifications => new(this, static model => model.QuerySpecificationList, static record => record.Id);

    public List<QuerySpecificationFromClauseLink> QuerySpecificationFromClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationFromClauseLink> QuerySpecificationFromClauseLinks => new(this, static model => model.QuerySpecificationFromClauseLinkList, static record => record.Id);

    public List<QuerySpecificationGroupByClauseLink> QuerySpecificationGroupByClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationGroupByClauseLink> QuerySpecificationGroupByClauseLinks => new(this, static model => model.QuerySpecificationGroupByClauseLinkList, static record => record.Id);

    public List<QuerySpecificationHavingClauseLink> QuerySpecificationHavingClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationHavingClauseLink> QuerySpecificationHavingClauseLinks => new(this, static model => model.QuerySpecificationHavingClauseLinkList, static record => record.Id);

    public List<QuerySpecificationSelectElementsItem> QuerySpecificationSelectElementsItemList { get; set; } = new();
    public RecordCollection<QuerySpecificationSelectElementsItem> QuerySpecificationSelectElementsItems => new(this, static model => model.QuerySpecificationSelectElementsItemList, static record => record.Id);

    public List<QuerySpecificationTopRowFilterLink> QuerySpecificationTopRowFilterLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationTopRowFilterLink> QuerySpecificationTopRowFilterLinks => new(this, static model => model.QuerySpecificationTopRowFilterLinkList, static record => record.Id);

    public List<QuerySpecificationWhereClauseLink> QuerySpecificationWhereClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationWhereClauseLink> QuerySpecificationWhereClauseLinks => new(this, static model => model.QuerySpecificationWhereClauseLinkList, static record => record.Id);

    public List<QuerySpecificationWindowClauseLink> QuerySpecificationWindowClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationWindowClauseLink> QuerySpecificationWindowClauseLinks => new(this, static model => model.QuerySpecificationWindowClauseLinkList, static record => record.Id);

    public List<RealLiteral> RealLiteralList { get; set; } = new();
    public RecordCollection<RealLiteral> RealLiterals => new(this, static model => model.RealLiteralList, static record => record.Id);

    public List<RightFunctionCall> RightFunctionCallList { get; set; } = new();
    public RecordCollection<RightFunctionCall> RightFunctionCalls => new(this, static model => model.RightFunctionCallList, static record => record.Id);

    public List<RightFunctionCallParametersItem> RightFunctionCallParametersItemList { get; set; } = new();
    public RecordCollection<RightFunctionCallParametersItem> RightFunctionCallParametersItems => new(this, static model => model.RightFunctionCallParametersItemList, static record => record.Id);

    public List<RollupGroupingSpecification> RollupGroupingSpecificationList { get; set; } = new();
    public RecordCollection<RollupGroupingSpecification> RollupGroupingSpecifications => new(this, static model => model.RollupGroupingSpecificationList, static record => record.Id);

    public List<RollupGroupingSpecificationArgumentsItem> RollupGroupingSpecificationArgumentsItemList { get; set; } = new();
    public RecordCollection<RollupGroupingSpecificationArgumentsItem> RollupGroupingSpecificationArgumentsItems => new(this, static model => model.RollupGroupingSpecificationArgumentsItemList, static record => record.Id);

    public List<RowValue> RowValueList { get; set; } = new();
    public RecordCollection<RowValue> RowValues => new(this, static model => model.RowValueList, static record => record.Id);

    public List<RowValueColumnValuesItem> RowValueColumnValuesItemList { get; set; } = new();
    public RecordCollection<RowValueColumnValuesItem> RowValueColumnValuesItems => new(this, static model => model.RowValueColumnValuesItemList, static record => record.Id);

    public List<ScalarExpression> ScalarExpressionList { get; set; } = new();
    public RecordCollection<ScalarExpression> ScalarExpressions => new(this, static model => model.ScalarExpressionList, static record => record.Id);

    public List<ScalarSubquery> ScalarSubqueryList { get; set; } = new();
    public RecordCollection<ScalarSubquery> ScalarSubquerys => new(this, static model => model.ScalarSubqueryList, static record => record.Id);

    public List<ScalarSubqueryQueryExpressionLink> ScalarSubqueryQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<ScalarSubqueryQueryExpressionLink> ScalarSubqueryQueryExpressionLinks => new(this, static model => model.ScalarSubqueryQueryExpressionLinkList, static record => record.Id);

    public List<SchemaObjectFunctionTableReference> SchemaObjectFunctionTableReferenceList { get; set; } = new();
    public RecordCollection<SchemaObjectFunctionTableReference> SchemaObjectFunctionTableReferences => new(this, static model => model.SchemaObjectFunctionTableReferenceList, static record => record.Id);

    public List<SchemaObjectFunctionTableReferenceParametersItem> SchemaObjectFunctionTableReferenceParametersItemList { get; set; } = new();
    public RecordCollection<SchemaObjectFunctionTableReferenceParametersItem> SchemaObjectFunctionTableReferenceParametersItems => new(this, static model => model.SchemaObjectFunctionTableReferenceParametersItemList, static record => record.Id);

    public List<SchemaObjectFunctionTableReferenceSchemaObjectLink> SchemaObjectFunctionTableReferenceSchemaObjectLinkList { get; set; } = new();
    public RecordCollection<SchemaObjectFunctionTableReferenceSchemaObjectLink> SchemaObjectFunctionTableReferenceSchemaObjectLinks => new(this, static model => model.SchemaObjectFunctionTableReferenceSchemaObjectLinkList, static record => record.Id);

    public List<SchemaObjectName> SchemaObjectNameList { get; set; } = new();
    public RecordCollection<SchemaObjectName> SchemaObjectNames => new(this, static model => model.SchemaObjectNameList, static record => record.Id);

    public List<SchemaObjectNameBaseIdentifierLink> SchemaObjectNameBaseIdentifierLinkList { get; set; } = new();
    public RecordCollection<SchemaObjectNameBaseIdentifierLink> SchemaObjectNameBaseIdentifierLinks => new(this, static model => model.SchemaObjectNameBaseIdentifierLinkList, static record => record.Id);

    public List<SchemaObjectNameSchemaIdentifierLink> SchemaObjectNameSchemaIdentifierLinkList { get; set; } = new();
    public RecordCollection<SchemaObjectNameSchemaIdentifierLink> SchemaObjectNameSchemaIdentifierLinks => new(this, static model => model.SchemaObjectNameSchemaIdentifierLinkList, static record => record.Id);

    public List<ScriptObjectScalarFunction> ScriptObjectScalarFunctionList { get; set; } = new();
    public RecordCollection<ScriptObjectScalarFunction> ScriptObjectScalarFunctions => new(this, static model => model.ScriptObjectScalarFunctionList, static record => record.Id);

    public List<ScriptObjectStoredProcedure> ScriptObjectStoredProcedureList { get; set; } = new();
    public RecordCollection<ScriptObjectStoredProcedure> ScriptObjectStoredProcedures => new(this, static model => model.ScriptObjectStoredProcedureList, static record => record.Id);

    public List<ScriptObjectTVF> ScriptObjectTVFList { get; set; } = new();
    public RecordCollection<ScriptObjectTVF> ScriptObjectTVFs => new(this, static model => model.ScriptObjectTVFList, static record => record.Id);

    public List<ScriptObjectView> ScriptObjectViewList { get; set; } = new();
    public RecordCollection<ScriptObjectView> ScriptObjectViews => new(this, static model => model.ScriptObjectViewList, static record => record.Id);

    public List<SearchedCaseExpression> SearchedCaseExpressionList { get; set; } = new();
    public RecordCollection<SearchedCaseExpression> SearchedCaseExpressions => new(this, static model => model.SearchedCaseExpressionList, static record => record.Id);

    public List<SearchedCaseExpressionWhenClausesItem> SearchedCaseExpressionWhenClausesItemList { get; set; } = new();
    public RecordCollection<SearchedCaseExpressionWhenClausesItem> SearchedCaseExpressionWhenClausesItems => new(this, static model => model.SearchedCaseExpressionWhenClausesItemList, static record => record.Id);

    public List<SearchedWhenClause> SearchedWhenClauseList { get; set; } = new();
    public RecordCollection<SearchedWhenClause> SearchedWhenClauses => new(this, static model => model.SearchedWhenClauseList, static record => record.Id);

    public List<SearchedWhenClauseWhenExpressionLink> SearchedWhenClauseWhenExpressionLinkList { get; set; } = new();
    public RecordCollection<SearchedWhenClauseWhenExpressionLink> SearchedWhenClauseWhenExpressionLinks => new(this, static model => model.SearchedWhenClauseWhenExpressionLinkList, static record => record.Id);

    public List<SelectElement> SelectElementList { get; set; } = new();
    public RecordCollection<SelectElement> SelectElements => new(this, static model => model.SelectElementList, static record => record.Id);

    public List<SelectScalarExpression> SelectScalarExpressionList { get; set; } = new();
    public RecordCollection<SelectScalarExpression> SelectScalarExpressions => new(this, static model => model.SelectScalarExpressionList, static record => record.Id);

    public List<SelectScalarExpressionColumnNameLink> SelectScalarExpressionColumnNameLinkList { get; set; } = new();
    public RecordCollection<SelectScalarExpressionColumnNameLink> SelectScalarExpressionColumnNameLinks => new(this, static model => model.SelectScalarExpressionColumnNameLinkList, static record => record.Id);

    public List<SelectScalarExpressionExpressionLink> SelectScalarExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<SelectScalarExpressionExpressionLink> SelectScalarExpressionExpressionLinks => new(this, static model => model.SelectScalarExpressionExpressionLinkList, static record => record.Id);

    public List<SelectStarExpression> SelectStarExpressionList { get; set; } = new();
    public RecordCollection<SelectStarExpression> SelectStarExpressions => new(this, static model => model.SelectStarExpressionList, static record => record.Id);

    public List<SelectStarExpressionQualifierLink> SelectStarExpressionQualifierLinkList { get; set; } = new();
    public RecordCollection<SelectStarExpressionQualifierLink> SelectStarExpressionQualifierLinks => new(this, static model => model.SelectStarExpressionQualifierLinkList, static record => record.Id);

    public List<SelectStatement> SelectStatementList { get; set; } = new();
    public RecordCollection<SelectStatement> SelectStatements => new(this, static model => model.SelectStatementList, static record => record.Id);

    public List<SelectStatementQueryExpressionLink> SelectStatementQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<SelectStatementQueryExpressionLink> SelectStatementQueryExpressionLinks => new(this, static model => model.SelectStatementQueryExpressionLinkList, static record => record.Id);

    public List<SetAssignment> SetAssignmentList { get; set; } = new();
    public RecordCollection<SetAssignment> SetAssignments => new(this, static model => model.SetAssignmentList, static record => record.Id);

    public List<SetAssignmentTargetLink> SetAssignmentTargetLinkList { get; set; } = new();
    public RecordCollection<SetAssignmentTargetLink> SetAssignmentTargetLinks => new(this, static model => model.SetAssignmentTargetLinkList, static record => record.Id);

    public List<SetAssignmentValueLink> SetAssignmentValueLinkList { get; set; } = new();
    public RecordCollection<SetAssignmentValueLink> SetAssignmentValueLinks => new(this, static model => model.SetAssignmentValueLinkList, static record => record.Id);

    public List<SetClause> SetClauseList { get; set; } = new();
    public RecordCollection<SetClause> SetClauses => new(this, static model => model.SetClauseList, static record => record.Id);

    public List<SetClauseAssignmentsItem> SetClauseAssignmentsItemList { get; set; } = new();
    public RecordCollection<SetClauseAssignmentsItem> SetClauseAssignmentsItems => new(this, static model => model.SetClauseAssignmentsItemList, static record => record.Id);

    public List<SimpleCaseExpression> SimpleCaseExpressionList { get; set; } = new();
    public RecordCollection<SimpleCaseExpression> SimpleCaseExpressions => new(this, static model => model.SimpleCaseExpressionList, static record => record.Id);

    public List<SimpleCaseExpressionInputExpressionLink> SimpleCaseExpressionInputExpressionLinkList { get; set; } = new();
    public RecordCollection<SimpleCaseExpressionInputExpressionLink> SimpleCaseExpressionInputExpressionLinks => new(this, static model => model.SimpleCaseExpressionInputExpressionLinkList, static record => record.Id);

    public List<SimpleCaseExpressionWhenClausesItem> SimpleCaseExpressionWhenClausesItemList { get; set; } = new();
    public RecordCollection<SimpleCaseExpressionWhenClausesItem> SimpleCaseExpressionWhenClausesItems => new(this, static model => model.SimpleCaseExpressionWhenClausesItemList, static record => record.Id);

    public List<SimpleWhenClause> SimpleWhenClauseList { get; set; } = new();
    public RecordCollection<SimpleWhenClause> SimpleWhenClauses => new(this, static model => model.SimpleWhenClauseList, static record => record.Id);

    public List<SimpleWhenClauseWhenExpressionLink> SimpleWhenClauseWhenExpressionLinkList { get; set; } = new();
    public RecordCollection<SimpleWhenClauseWhenExpressionLink> SimpleWhenClauseWhenExpressionLinks => new(this, static model => model.SimpleWhenClauseWhenExpressionLinkList, static record => record.Id);

    public List<SqlDataTypeReference> SqlDataTypeReferenceList { get; set; } = new();
    public RecordCollection<SqlDataTypeReference> SqlDataTypeReferences => new(this, static model => model.SqlDataTypeReferenceList, static record => record.Id);

    public List<SqlHint> SqlHintList { get; set; } = new();
    public RecordCollection<SqlHint> SqlHints => new(this, static model => model.SqlHintList, static record => record.Id);

    public List<SqlHintArgumentsItem> SqlHintArgumentsItemList { get; set; } = new();
    public RecordCollection<SqlHintArgumentsItem> SqlHintArgumentsItems => new(this, static model => model.SqlHintArgumentsItemList, static record => record.Id);

    public List<SqlHintKeywordsItem> SqlHintKeywordsItemList { get; set; } = new();
    public RecordCollection<SqlHintKeywordsItem> SqlHintKeywordsItems => new(this, static model => model.SqlHintKeywordsItemList, static record => record.Id);

    public List<StatementWithCtesAndXmlNamespaces> StatementWithCtesAndXmlNamespacesList { get; set; } = new();
    public RecordCollection<StatementWithCtesAndXmlNamespaces> StatementWithCtesAndXmlNamespacess => new(this, static model => model.StatementWithCtesAndXmlNamespacesList, static record => record.Id);

    public List<StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink> StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLinkList { get; set; } = new();
    public RecordCollection<StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLink> StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLinks => new(this, static model => model.StatementWithCtesAndXmlNamespacesWithCtesAndXmlNamespacesLinkList, static record => record.Id);

    public List<StoredProcedureContract> StoredProcedureContractList { get; set; } = new();
    public RecordCollection<StoredProcedureContract> StoredProcedureContracts => new(this, static model => model.StoredProcedureContractList, static record => record.Id);

    public List<StoredProcedureContractOperation> StoredProcedureContractOperationList { get; set; } = new();
    public RecordCollection<StoredProcedureContractOperation> StoredProcedureContractOperations => new(this, static model => model.StoredProcedureContractOperationList, static record => record.Id);

    public List<StoredProcedureResultColumnItem> StoredProcedureResultColumnItemList { get; set; } = new();
    public RecordCollection<StoredProcedureResultColumnItem> StoredProcedureResultColumnItems => new(this, static model => model.StoredProcedureResultColumnItemList, static record => record.Id);

    public List<StoredProcedureResultRowsetItem> StoredProcedureResultRowsetItemList { get; set; } = new();
    public RecordCollection<StoredProcedureResultRowsetItem> StoredProcedureResultRowsetItems => new(this, static model => model.StoredProcedureResultRowsetItemList, static record => record.Id);

    public List<StringLiteral> StringLiteralList { get; set; } = new();
    public RecordCollection<StringLiteral> StringLiterals => new(this, static model => model.StringLiteralList, static record => record.Id);

    public List<SubqueryComparisonPredicate> SubqueryComparisonPredicateList { get; set; } = new();
    public RecordCollection<SubqueryComparisonPredicate> SubqueryComparisonPredicates => new(this, static model => model.SubqueryComparisonPredicateList, static record => record.Id);

    public List<SubqueryComparisonPredicateExpressionLink> SubqueryComparisonPredicateExpressionLinkList { get; set; } = new();
    public RecordCollection<SubqueryComparisonPredicateExpressionLink> SubqueryComparisonPredicateExpressionLinks => new(this, static model => model.SubqueryComparisonPredicateExpressionLinkList, static record => record.Id);

    public List<SubqueryComparisonPredicateSubqueryLink> SubqueryComparisonPredicateSubqueryLinkList { get; set; } = new();
    public RecordCollection<SubqueryComparisonPredicateSubqueryLink> SubqueryComparisonPredicateSubqueryLinks => new(this, static model => model.SubqueryComparisonPredicateSubqueryLinkList, static record => record.Id);

    public List<TableReference> TableReferenceList { get; set; } = new();
    public RecordCollection<TableReference> TableReferences => new(this, static model => model.TableReferenceList, static record => record.Id);

    public List<TableReferenceWithAlias> TableReferenceWithAliasList { get; set; } = new();
    public RecordCollection<TableReferenceWithAlias> TableReferenceWithAliass => new(this, static model => model.TableReferenceWithAliasList, static record => record.Id);

    public List<TableReferenceWithAliasAliasLink> TableReferenceWithAliasAliasLinkList { get; set; } = new();
    public RecordCollection<TableReferenceWithAliasAliasLink> TableReferenceWithAliasAliasLinks => new(this, static model => model.TableReferenceWithAliasAliasLinkList, static record => record.Id);

    public List<TableReferenceWithAliasAndColumns> TableReferenceWithAliasAndColumnsList { get; set; } = new();
    public RecordCollection<TableReferenceWithAliasAndColumns> TableReferenceWithAliasAndColumnss => new(this, static model => model.TableReferenceWithAliasAndColumnsList, static record => record.Id);

    public List<TableReferenceWithAliasAndColumnsColumnsItem> TableReferenceWithAliasAndColumnsColumnsItemList { get; set; } = new();
    public RecordCollection<TableReferenceWithAliasAndColumnsColumnsItem> TableReferenceWithAliasAndColumnsColumnsItems => new(this, static model => model.TableReferenceWithAliasAndColumnsColumnsItemList, static record => record.Id);

    public List<TableReferenceWithAliasTableHintsItem> TableReferenceWithAliasTableHintsItemList { get; set; } = new();
    public RecordCollection<TableReferenceWithAliasTableHintsItem> TableReferenceWithAliasTableHintsItems => new(this, static model => model.TableReferenceWithAliasTableHintsItemList, static record => record.Id);

    public List<TableSampleClause> TableSampleClauseList { get; set; } = new();
    public RecordCollection<TableSampleClause> TableSampleClauses => new(this, static model => model.TableSampleClauseList, static record => record.Id);

    public List<TableSampleClauseRepeatSeedLink> TableSampleClauseRepeatSeedLinkList { get; set; } = new();
    public RecordCollection<TableSampleClauseRepeatSeedLink> TableSampleClauseRepeatSeedLinks => new(this, static model => model.TableSampleClauseRepeatSeedLinkList, static record => record.Id);

    public List<TableSampleClauseSampleNumberLink> TableSampleClauseSampleNumberLinkList { get; set; } = new();
    public RecordCollection<TableSampleClauseSampleNumberLink> TableSampleClauseSampleNumberLinks => new(this, static model => model.TableSampleClauseSampleNumberLinkList, static record => record.Id);

    public List<TopRowFilter> TopRowFilterList { get; set; } = new();
    public RecordCollection<TopRowFilter> TopRowFilters => new(this, static model => model.TopRowFilterList, static record => record.Id);

    public List<TopRowFilterExpressionLink> TopRowFilterExpressionLinkList { get; set; } = new();
    public RecordCollection<TopRowFilterExpressionLink> TopRowFilterExpressionLinks => new(this, static model => model.TopRowFilterExpressionLinkList, static record => record.Id);

    public List<TransformScript> TransformScriptList { get; set; } = new();
    public RecordCollection<TransformScript> TransformScripts => new(this, static model => model.TransformScriptList, static record => record.Id);

    public List<TransformScriptFunctionParametersItem> TransformScriptFunctionParametersItemList { get; set; } = new();
    public RecordCollection<TransformScriptFunctionParametersItem> TransformScriptFunctionParametersItems => new(this, static model => model.TransformScriptFunctionParametersItemList, static record => record.Id);

    public List<TransformScriptObjectIdentifierLink> TransformScriptObjectIdentifierLinkList { get; set; } = new();
    public RecordCollection<TransformScriptObjectIdentifierLink> TransformScriptObjectIdentifierLinks => new(this, static model => model.TransformScriptObjectIdentifierLinkList, static record => record.Id);

    public List<TransformScriptSchemaIdentifierLink> TransformScriptSchemaIdentifierLinkList { get; set; } = new();
    public RecordCollection<TransformScriptSchemaIdentifierLink> TransformScriptSchemaIdentifierLinks => new(this, static model => model.TransformScriptSchemaIdentifierLinkList, static record => record.Id);

    public List<TransformScriptStatementLink> TransformScriptStatementLinkList { get; set; } = new();
    public RecordCollection<TransformScriptStatementLink> TransformScriptStatementLinks => new(this, static model => model.TransformScriptStatementLinkList, static record => record.Id);

    public List<TransformScriptViewColumnsItem> TransformScriptViewColumnsItemList { get; set; } = new();
    public RecordCollection<TransformScriptViewColumnsItem> TransformScriptViewColumnsItems => new(this, static model => model.TransformScriptViewColumnsItemList, static record => record.Id);

    public List<TruncateStatement> TruncateStatementList { get; set; } = new();
    public RecordCollection<TruncateStatement> TruncateStatements => new(this, static model => model.TruncateStatementList, static record => record.Id);

    public List<TruncateStatementTargetLink> TruncateStatementTargetLinkList { get; set; } = new();
    public RecordCollection<TruncateStatementTargetLink> TruncateStatementTargetLinks => new(this, static model => model.TruncateStatementTargetLinkList, static record => record.Id);

    public List<TryCastCall> TryCastCallList { get; set; } = new();
    public RecordCollection<TryCastCall> TryCastCalls => new(this, static model => model.TryCastCallList, static record => record.Id);

    public List<TryCastCallDataTypeLink> TryCastCallDataTypeLinkList { get; set; } = new();
    public RecordCollection<TryCastCallDataTypeLink> TryCastCallDataTypeLinks => new(this, static model => model.TryCastCallDataTypeLinkList, static record => record.Id);

    public List<TryCastCallParameterLink> TryCastCallParameterLinkList { get; set; } = new();
    public RecordCollection<TryCastCallParameterLink> TryCastCallParameterLinks => new(this, static model => model.TryCastCallParameterLinkList, static record => record.Id);

    public List<TryConvertCall> TryConvertCallList { get; set; } = new();
    public RecordCollection<TryConvertCall> TryConvertCalls => new(this, static model => model.TryConvertCallList, static record => record.Id);

    public List<TryConvertCallDataTypeLink> TryConvertCallDataTypeLinkList { get; set; } = new();
    public RecordCollection<TryConvertCallDataTypeLink> TryConvertCallDataTypeLinks => new(this, static model => model.TryConvertCallDataTypeLinkList, static record => record.Id);

    public List<TryConvertCallParameterLink> TryConvertCallParameterLinkList { get; set; } = new();
    public RecordCollection<TryConvertCallParameterLink> TryConvertCallParameterLinks => new(this, static model => model.TryConvertCallParameterLinkList, static record => record.Id);

    public List<TryConvertCallStyleLink> TryConvertCallStyleLinkList { get; set; } = new();
    public RecordCollection<TryConvertCallStyleLink> TryConvertCallStyleLinks => new(this, static model => model.TryConvertCallStyleLinkList, static record => record.Id);

    public List<TryParseCall> TryParseCallList { get; set; } = new();
    public RecordCollection<TryParseCall> TryParseCalls => new(this, static model => model.TryParseCallList, static record => record.Id);

    public List<TryParseCallCultureLink> TryParseCallCultureLinkList { get; set; } = new();
    public RecordCollection<TryParseCallCultureLink> TryParseCallCultureLinks => new(this, static model => model.TryParseCallCultureLinkList, static record => record.Id);

    public List<TryParseCallDataTypeLink> TryParseCallDataTypeLinkList { get; set; } = new();
    public RecordCollection<TryParseCallDataTypeLink> TryParseCallDataTypeLinks => new(this, static model => model.TryParseCallDataTypeLinkList, static record => record.Id);

    public List<TryParseCallStringValueLink> TryParseCallStringValueLinkList { get; set; } = new();
    public RecordCollection<TryParseCallStringValueLink> TryParseCallStringValueLinks => new(this, static model => model.TryParseCallStringValueLinkList, static record => record.Id);

    public List<TSqlStatement> TSqlStatementList { get; set; } = new();
    public RecordCollection<TSqlStatement> TSqlStatements => new(this, static model => model.TSqlStatementList, static record => record.Id);

    public List<UnaryExpression> UnaryExpressionList { get; set; } = new();
    public RecordCollection<UnaryExpression> UnaryExpressions => new(this, static model => model.UnaryExpressionList, static record => record.Id);

    public List<UnaryExpressionExpressionLink> UnaryExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<UnaryExpressionExpressionLink> UnaryExpressionExpressionLinks => new(this, static model => model.UnaryExpressionExpressionLinkList, static record => record.Id);

    public List<UnpivotedTableReference> UnpivotedTableReferenceList { get; set; } = new();
    public RecordCollection<UnpivotedTableReference> UnpivotedTableReferences => new(this, static model => model.UnpivotedTableReferenceList, static record => record.Id);

    public List<UnpivotedTableReferenceInColumnsItem> UnpivotedTableReferenceInColumnsItemList { get; set; } = new();
    public RecordCollection<UnpivotedTableReferenceInColumnsItem> UnpivotedTableReferenceInColumnsItems => new(this, static model => model.UnpivotedTableReferenceInColumnsItemList, static record => record.Id);

    public List<UnpivotedTableReferencePivotColumnLink> UnpivotedTableReferencePivotColumnLinkList { get; set; } = new();
    public RecordCollection<UnpivotedTableReferencePivotColumnLink> UnpivotedTableReferencePivotColumnLinks => new(this, static model => model.UnpivotedTableReferencePivotColumnLinkList, static record => record.Id);

    public List<UnpivotedTableReferenceTableReferenceLink> UnpivotedTableReferenceTableReferenceLinkList { get; set; } = new();
    public RecordCollection<UnpivotedTableReferenceTableReferenceLink> UnpivotedTableReferenceTableReferenceLinks => new(this, static model => model.UnpivotedTableReferenceTableReferenceLinkList, static record => record.Id);

    public List<UnpivotedTableReferenceValueColumnLink> UnpivotedTableReferenceValueColumnLinkList { get; set; } = new();
    public RecordCollection<UnpivotedTableReferenceValueColumnLink> UnpivotedTableReferenceValueColumnLinks => new(this, static model => model.UnpivotedTableReferenceValueColumnLinkList, static record => record.Id);

    public List<UnqualifiedJoin> UnqualifiedJoinList { get; set; } = new();
    public RecordCollection<UnqualifiedJoin> UnqualifiedJoins => new(this, static model => model.UnqualifiedJoinList, static record => record.Id);

    public List<UpdateStatement> UpdateStatementList { get; set; } = new();
    public RecordCollection<UpdateStatement> UpdateStatements => new(this, static model => model.UpdateStatementList, static record => record.Id);

    public List<UpdateStatementFromClauseLink> UpdateStatementFromClauseLinkList { get; set; } = new();
    public RecordCollection<UpdateStatementFromClauseLink> UpdateStatementFromClauseLinks => new(this, static model => model.UpdateStatementFromClauseLinkList, static record => record.Id);

    public List<UpdateStatementSetClauseLink> UpdateStatementSetClauseLinkList { get; set; } = new();
    public RecordCollection<UpdateStatementSetClauseLink> UpdateStatementSetClauseLinks => new(this, static model => model.UpdateStatementSetClauseLinkList, static record => record.Id);

    public List<UpdateStatementTargetAliasLink> UpdateStatementTargetAliasLinkList { get; set; } = new();
    public RecordCollection<UpdateStatementTargetAliasLink> UpdateStatementTargetAliasLinks => new(this, static model => model.UpdateStatementTargetAliasLinkList, static record => record.Id);

    public List<UpdateStatementTargetLink> UpdateStatementTargetLinkList { get; set; } = new();
    public RecordCollection<UpdateStatementTargetLink> UpdateStatementTargetLinks => new(this, static model => model.UpdateStatementTargetLinkList, static record => record.Id);

    public List<UpdateStatementWhereClauseLink> UpdateStatementWhereClauseLinkList { get; set; } = new();
    public RecordCollection<UpdateStatementWhereClauseLink> UpdateStatementWhereClauseLinks => new(this, static model => model.UpdateStatementWhereClauseLinkList, static record => record.Id);

    public List<ValueExpression> ValueExpressionList { get; set; } = new();
    public RecordCollection<ValueExpression> ValueExpressions => new(this, static model => model.ValueExpressionList, static record => record.Id);

    public List<WhenClause> WhenClauseList { get; set; } = new();
    public RecordCollection<WhenClause> WhenClauses => new(this, static model => model.WhenClauseList, static record => record.Id);

    public List<WhenClauseThenExpressionLink> WhenClauseThenExpressionLinkList { get; set; } = new();
    public RecordCollection<WhenClauseThenExpressionLink> WhenClauseThenExpressionLinks => new(this, static model => model.WhenClauseThenExpressionLinkList, static record => record.Id);

    public List<WhereClause> WhereClauseList { get; set; } = new();
    public RecordCollection<WhereClause> WhereClauses => new(this, static model => model.WhereClauseList, static record => record.Id);

    public List<WhereClauseSearchConditionLink> WhereClauseSearchConditionLinkList { get; set; } = new();
    public RecordCollection<WhereClauseSearchConditionLink> WhereClauseSearchConditionLinks => new(this, static model => model.WhereClauseSearchConditionLinkList, static record => record.Id);

    public List<WindowClause> WindowClauseList { get; set; } = new();
    public RecordCollection<WindowClause> WindowClauses => new(this, static model => model.WindowClauseList, static record => record.Id);

    public List<WindowClauseWindowDefinitionItem> WindowClauseWindowDefinitionItemList { get; set; } = new();
    public RecordCollection<WindowClauseWindowDefinitionItem> WindowClauseWindowDefinitionItems => new(this, static model => model.WindowClauseWindowDefinitionItemList, static record => record.Id);

    public List<WindowDefinition> WindowDefinitionList { get; set; } = new();
    public RecordCollection<WindowDefinition> WindowDefinitions => new(this, static model => model.WindowDefinitionList, static record => record.Id);

    public List<WindowDefinitionOrderByClauseLink> WindowDefinitionOrderByClauseLinkList { get; set; } = new();
    public RecordCollection<WindowDefinitionOrderByClauseLink> WindowDefinitionOrderByClauseLinks => new(this, static model => model.WindowDefinitionOrderByClauseLinkList, static record => record.Id);

    public List<WindowDefinitionPartitionsItem> WindowDefinitionPartitionsItemList { get; set; } = new();
    public RecordCollection<WindowDefinitionPartitionsItem> WindowDefinitionPartitionsItems => new(this, static model => model.WindowDefinitionPartitionsItemList, static record => record.Id);

    public List<WindowDefinitionRefWindowNameLink> WindowDefinitionRefWindowNameLinkList { get; set; } = new();
    public RecordCollection<WindowDefinitionRefWindowNameLink> WindowDefinitionRefWindowNameLinks => new(this, static model => model.WindowDefinitionRefWindowNameLinkList, static record => record.Id);

    public List<WindowDefinitionWindowFrameClauseLink> WindowDefinitionWindowFrameClauseLinkList { get; set; } = new();
    public RecordCollection<WindowDefinitionWindowFrameClauseLink> WindowDefinitionWindowFrameClauseLinks => new(this, static model => model.WindowDefinitionWindowFrameClauseLinkList, static record => record.Id);

    public List<WindowDefinitionWindowNameLink> WindowDefinitionWindowNameLinkList { get; set; } = new();
    public RecordCollection<WindowDefinitionWindowNameLink> WindowDefinitionWindowNameLinks => new(this, static model => model.WindowDefinitionWindowNameLinkList, static record => record.Id);

    public List<WindowDelimiter> WindowDelimiterList { get; set; } = new();
    public RecordCollection<WindowDelimiter> WindowDelimiters => new(this, static model => model.WindowDelimiterList, static record => record.Id);

    public List<WindowDelimiterOffsetValueLink> WindowDelimiterOffsetValueLinkList { get; set; } = new();
    public RecordCollection<WindowDelimiterOffsetValueLink> WindowDelimiterOffsetValueLinks => new(this, static model => model.WindowDelimiterOffsetValueLinkList, static record => record.Id);

    public List<WindowFrameClause> WindowFrameClauseList { get; set; } = new();
    public RecordCollection<WindowFrameClause> WindowFrameClauses => new(this, static model => model.WindowFrameClauseList, static record => record.Id);

    public List<WindowFrameClauseBottomLink> WindowFrameClauseBottomLinkList { get; set; } = new();
    public RecordCollection<WindowFrameClauseBottomLink> WindowFrameClauseBottomLinks => new(this, static model => model.WindowFrameClauseBottomLinkList, static record => record.Id);

    public List<WindowFrameClauseTopLink> WindowFrameClauseTopLinkList { get; set; } = new();
    public RecordCollection<WindowFrameClauseTopLink> WindowFrameClauseTopLinks => new(this, static model => model.WindowFrameClauseTopLinkList, static record => record.Id);

    public List<WithCtesAndXmlNamespaces> WithCtesAndXmlNamespacesList { get; set; } = new();
    public RecordCollection<WithCtesAndXmlNamespaces> WithCtesAndXmlNamespacess => new(this, static model => model.WithCtesAndXmlNamespacesList, static record => record.Id);

    public List<WithCtesAndXmlNamespacesCommonTableExpressionsItem> WithCtesAndXmlNamespacesCommonTableExpressionsItemList { get; set; } = new();
    public RecordCollection<WithCtesAndXmlNamespacesCommonTableExpressionsItem> WithCtesAndXmlNamespacesCommonTableExpressionsItems => new(this, static model => model.WithCtesAndXmlNamespacesCommonTableExpressionsItemList, static record => record.Id);

    public List<WithCtesAndXmlNamespacesXmlNamespacesLink> WithCtesAndXmlNamespacesXmlNamespacesLinkList { get; set; } = new();
    public RecordCollection<WithCtesAndXmlNamespacesXmlNamespacesLink> WithCtesAndXmlNamespacesXmlNamespacesLinks => new(this, static model => model.WithCtesAndXmlNamespacesXmlNamespacesLinkList, static record => record.Id);

    public List<XmlNamespaces> XmlNamespacesList { get; set; } = new();
    public RecordCollection<XmlNamespaces> XmlNamespacess => new(this, static model => model.XmlNamespacesList, static record => record.Id);

    public List<XmlNamespacesAliasElement> XmlNamespacesAliasElementList { get; set; } = new();
    public RecordCollection<XmlNamespacesAliasElement> XmlNamespacesAliasElements => new(this, static model => model.XmlNamespacesAliasElementList, static record => record.Id);

    public List<XmlNamespacesAliasElementIdentifierLink> XmlNamespacesAliasElementIdentifierLinkList { get; set; } = new();
    public RecordCollection<XmlNamespacesAliasElementIdentifierLink> XmlNamespacesAliasElementIdentifierLinks => new(this, static model => model.XmlNamespacesAliasElementIdentifierLinkList, static record => record.Id);

    public List<XmlNamespacesDefaultElement> XmlNamespacesDefaultElementList { get; set; } = new();
    public RecordCollection<XmlNamespacesDefaultElement> XmlNamespacesDefaultElements => new(this, static model => model.XmlNamespacesDefaultElementList, static record => record.Id);

    public List<XmlNamespacesElement> XmlNamespacesElementList { get; set; } = new();
    public RecordCollection<XmlNamespacesElement> XmlNamespacesElements => new(this, static model => model.XmlNamespacesElementList, static record => record.Id);

    public List<XmlNamespacesElementStringLink> XmlNamespacesElementStringLinkList { get; set; } = new();
    public RecordCollection<XmlNamespacesElementStringLink> XmlNamespacesElementStringLinks => new(this, static model => model.XmlNamespacesElementStringLinkList, static record => record.Id);

    public List<XmlNamespacesXmlNamespacesElementsItem> XmlNamespacesXmlNamespacesElementsItemList { get; set; } = new();
    public RecordCollection<XmlNamespacesXmlNamespacesElementsItem> XmlNamespacesXmlNamespacesElementsItems => new(this, static model => model.XmlNamespacesXmlNamespacesElementsItemList, static record => record.Id);

    public List<XmlNodesTableReference> XmlNodesTableReferenceList { get; set; } = new();
    public RecordCollection<XmlNodesTableReference> XmlNodesTableReferences => new(this, static model => model.XmlNodesTableReferenceList, static record => record.Id);

    public List<XmlNodesTableReferenceTargetExpressionLink> XmlNodesTableReferenceTargetExpressionLinkList { get; set; } = new();
    public RecordCollection<XmlNodesTableReferenceTargetExpressionLink> XmlNodesTableReferenceTargetExpressionLinks => new(this, static model => model.XmlNodesTableReferenceTargetExpressionLinkList, static record => record.Id);

    public List<XmlNodesTableReferenceXQueryStringLink> XmlNodesTableReferenceXQueryStringLinkList { get; set; } = new();
    public RecordCollection<XmlNodesTableReferenceXQueryStringLink> XmlNodesTableReferenceXQueryStringLinks => new(this, static model => model.XmlNodesTableReferenceXQueryStringLinkList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaTransformScriptModel model,
        global::System.Func<MetaTransformScriptModel, List<T>> getRecords,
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
                    if (global::System.StringComparer.OrdinalIgnoreCase.Equals(getId(record), id))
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

public static partial class MetaTransformScriptInstance
{
    public static MetaTransformScriptModel Create()
    {
        var model = MetaTransformScriptModel.CreateEmpty();

        return model;
    }
}
