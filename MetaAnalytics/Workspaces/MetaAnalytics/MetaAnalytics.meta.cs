#nullable enable
using System;
using System.Collections.Generic;

namespace MetaAnalytics;

public sealed partial class Addition
{
    public string Id { get; set; } = null!;
    public ArithmeticOperation ArithmeticOperation { get; set; } = null!;
}

public sealed partial class AdministerModel
{
    public string Id { get; set; } = null!;
    public ModelPermission ModelPermission { get; set; } = null!;
}

public sealed partial class AggregateFunction
{
    public string Id { get; set; } = null!;
}

public sealed partial class AllClauses
{
    public string Id { get; set; } = null!;
    public ConditionCombination ConditionCombination { get; set; } = null!;
}

public sealed partial class AllowCubeRead
{
    public string Id { get; set; } = null!;
    public ModelPermission ModelPermission { get; set; } = null!;
}

public sealed partial class AnalysisApplication
{
    public string Id { get; set; } = null!;
    public AnalysisExpression AnalysisExpression { get; set; } = null!;
    public AnalysisSymbol Function { get; set; } = null!;
}

public sealed partial class AnalysisArgument
{
    public string Id { get; set; } = null!;
    public AnalysisApplication AnalysisApplication { get; set; } = null!;
    public AnalysisExpression Value { get; set; } = null!;
    public string? Name { get; set; }
    public AnalysisArgument? PreviousArgument { get; set; }
}

public sealed partial class AnalysisAssignment
{
    public string Id { get; set; } = null!;
    public AnalysisArgument AnalysisArgument { get; set; } = null!;
    public AnalysisSymbol Target { get; set; } = null!;
}

public sealed partial class AnalysisColumn
{
    public string Id { get; set; } = null!;
    public AnalysisProperty AnalysisProperty { get; set; } = null!;
    public Attribute Attribute { get; set; } = null!;
}

public sealed partial class AnalysisSelection
{
    public string Id { get; set; } = null!;
    public AnalysisArgument AnalysisArgument { get; set; } = null!;
    public AnalysisSymbol Role { get; set; } = null!;
}

public sealed partial class AnalysisParameterBinding
{
    public string Id { get; set; } = null!;
    public AnalysisArgument AnalysisArgument { get; set; } = null!;
    public AnalysisParameter AnalysisParameter { get; set; } = null!;
}

public sealed partial class AnalysisCalendar
{
    public string Id { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public Hierarchy Hierarchy { get; set; } = null!;
}

public sealed partial class AnalysisDefinition
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public AnalysisExpression Body { get; set; } = null!;
}

public sealed partial class AnalysisDetail
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisSymbol Subject { get; set; } = null!;
    public AnalysisExpression Rows { get; set; } = null!;
}

public sealed partial class AnalysisExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class AnalysisField
{
    public string Id { get; set; } = null!;
    public AnalysisArgument AnalysisArgument { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
}

public sealed partial class AnalysisInput
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public AnalysisType AnalysisType { get; set; } = null!;
}

public sealed partial class AnalysisIntrinsic
{
    public string Id { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
}

public sealed partial class AnalysisMeasure
{
    public string Id { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class AnalysisNumber
{
    public string Id { get; set; } = null!;
    public AnalysisExpression AnalysisExpression { get; set; } = null!;
    public string DecimalValue { get; set; } = null!;
}

public sealed partial class AnalysisOrdering
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public AnalysisExpression Sequence { get; set; } = null!;
}

public sealed partial class AnalysisParameter
{
    public string Id { get; set; } = null!;
    public AnalysisDefinition AnalysisDefinition { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public AnalysisType AnalysisType { get; set; } = null!;
    public AnalysisParameter? PreviousParameter { get; set; }
}

public sealed partial class AnalysisPopulation
{
    public string Id { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public Population Population { get; set; } = null!;
}

public sealed partial class AnalysisProgram
{
    public string Id { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class AnalysisProperty
{
    public string Id { get; set; } = null!;
    public AnalysisExpression AnalysisExpression { get; set; } = null!;
    public AnalysisExpression Subject { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class AnalysisPublication
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisSymbol Scenario { get; set; } = null!;
    public AnalysisExpression Destination { get; set; } = null!;
}

public sealed partial class AnalysisReference
{
    public string Id { get; set; } = null!;
    public AnalysisExpression AnalysisExpression { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
}

public sealed partial class AnalysisReport
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisExpression Layout { get; set; } = null!;
}

public sealed partial class AnalysisRole
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public AnalysisType Domain { get; set; } = null!;
}

public sealed partial class AnalysisScenario
{
    public string Id { get; set; } = null!;
    public AnalysisStatement AnalysisStatement { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public AnalysisExpression Changes { get; set; } = null!;
}

public sealed partial class AnalysisSequence
{
    public string Id { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public PopulationOrder PopulationOrder { get; set; } = null!;
}

public sealed partial class AnalysisSource
{
    public string Id { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class AnalysisStatement
{
    public string Id { get; set; } = null!;
    public AnalysisProgram AnalysisProgram { get; set; } = null!;
    public AnalysisStatement? PreviousStatement { get; set; }
}

public sealed partial class AnalysisSymbol
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class AnalysisText
{
    public string Id { get; set; } = null!;
    public AnalysisExpression AnalysisExpression { get; set; } = null!;
    public string Value { get; set; } = null!;
}

public sealed partial class AnalysisType
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class AnalysisVariable
{
    public string Id { get; set; } = null!;
    public AnalysisApplication AnalysisApplication { get; set; } = null!;
    public AnalysisSymbol AnalysisSymbol { get; set; } = null!;
}

public sealed partial class AnalyticsModel
{
    public string Id { get; set; } = null!;
    public string? DefaultCulture { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class AnyClause
{
    public string Id { get; set; } = null!;
    public ConditionCombination ConditionCombination { get; set; } = null!;
}

public sealed partial class ArithmeticOperation
{
    public string Id { get; set; } = null!;
}

public sealed partial class Attribute
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string? FormatString { get; set; }
    public string? IsHidden { get; set; }
    public string? IsKey { get; set; }
    public string? IsNullable { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string? SourceName { get; set; }
    public AttributeKind? AttributeKind { get; set; }
    public AttributeSummarization? AttributeSummarization { get; set; }
    public DataCategory? DataCategory { get; set; }
    public Table Table { get; set; } = null!;
}

public sealed partial class AttributeKind
{
    public string Id { get; set; } = null!;
}

public sealed partial class AttributePermission
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Attribute Attribute { get; set; } = null!;
    public MetadataPermission MetadataPermission { get; set; } = null!;
    public SecurityRole SecurityRole { get; set; } = null!;
}

public sealed partial class AttributeRelationship
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public AttributeRelationshipType? AttributeRelationshipType { get; set; }
    public Attribute ChildAttribute { get; set; } = null!;
    public Attribute ParentAttribute { get; set; } = null!;
}

public sealed partial class AttributeRelationshipType
{
    public string Id { get; set; } = null!;
}

public sealed partial class AttributeSummarization
{
    public string Id { get; set; } = null!;
}

public sealed partial class AttributeTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Attribute Attribute { get; set; } = null!;
    public Culture Culture { get; set; } = null!;
}

public sealed partial class AutomaticCrossFiltering
{
    public string Id { get; set; } = null!;
    public CrossFilterDirection CrossFilterDirection { get; set; } = null!;
}

public sealed partial class AverageAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class AverageAttributeValues
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class BidirectionalCrossFiltering
{
    public string Id { get; set; } = null!;
    public CrossFilterDirection CrossFilterDirection { get; set; } = null!;
}

public sealed partial class CalendarDaySelection
{
    public string Id { get; set; } = null!;
}

public sealed partial class CalendarMeasure
{
    public string Id { get; set; } = null!;
    public CalendarResult CalendarResult { get; set; } = null!;
    public CalendarWindow CalendarWindow { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Relationship Relationship { get; set; } = null!;
    public Measure SourceMeasure { get; set; } = null!;
}

public sealed partial class CalendarPeriod
{
    public string Id { get; set; } = null!;
    public string Offset { get; set; } = null!;
    public CalendarDaySelection CalendarDaySelection { get; set; } = null!;
    public CalendarWindow CalendarWindow { get; set; } = null!;
    public HierarchyLevel PeriodLevel { get; set; } = null!;
}

public sealed partial class CalendarResult
{
    public string Id { get; set; } = null!;
}

public sealed partial class CalendarToDate
{
    public string Id { get; set; } = null!;
    public CalendarWindow CalendarWindow { get; set; } = null!;
    public HierarchyLevel PeriodLevel { get; set; } = null!;
}

public sealed partial class CalendarTotal
{
    public string Id { get; set; } = null!;
    public CalendarResult CalendarResult { get; set; } = null!;
}

public sealed partial class CalendarTrailingWindow
{
    public string Id { get; set; } = null!;
    public string DayCount { get; set; } = null!;
    public CalendarWindow CalendarWindow { get; set; } = null!;
}

public sealed partial class CalendarWindow
{
    public string Id { get; set; } = null!;
    public HierarchyLevel DayLevel { get; set; } = null!;
}

public sealed partial class ComparisonOperator
{
    public string Id { get; set; } = null!;
}

public sealed partial class ConditionalMeasure
{
    public string Id { get; set; } = null!;
    public MeasureComparison? MeasureComparison { get; set; }
    public MeasureCondition? MeasureCondition { get; set; }
    public Measure Measure { get; set; } = null!;
    public Measure? WhenFalse { get; set; }
    public Measure? WhenMissing { get; set; }
    public Measure WhenTrue { get; set; } = null!;
}

public sealed partial class ConditionCombination
{
    public string Id { get; set; } = null!;
}

public sealed partial class CorrespondingCalendarDay
{
    public string Id { get; set; } = null!;
    public CalendarDaySelection CalendarDaySelection { get; set; } = null!;
}

public sealed partial class CountAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class CountAttributeValues
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class CountDistinctAttributeValues
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class CrossFilterDirection
{
    public string Id { get; set; } = null!;
}

public sealed partial class Culture
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class DataCategory
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class DataMiningRelationship
{
    public string Id { get; set; } = null!;
    public RelationshipKind RelationshipKind { get; set; } = null!;
}

public sealed partial class DataProvider
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class DataSource
{
    public string Id { get; set; } = null!;
    public string? ConnectionReference { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
    public DataProvider? DataProvider { get; set; }
    public DataSourceKind? DataSourceKind { get; set; }
}

public sealed partial class DataSourceKind
{
    public string Id { get; set; } = null!;
}

public sealed partial class DefaultAttributeSummary
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class DenyMetadataAccess
{
    public string Id { get; set; } = null!;
    public MetadataPermission MetadataPermission { get; set; } = null!;
}

public sealed partial class DenyModelAccess
{
    public string Id { get; set; } = null!;
    public ModelPermission ModelPermission { get; set; } = null!;
}

public sealed partial class DescendingPopulationOrder
{
    public string Id { get; set; } = null!;
    public PopulationOrder PopulationOrder { get; set; } = null!;
}

public sealed partial class DimensionTable
{
    public string Id { get; set; } = null!;
    public TableKind TableKind { get; set; } = null!;
}

public sealed partial class DistinctCountAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class DoNotSummarizeAttribute
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class ExplicitFilterPath
{
    public string Id { get; set; } = null!;
}

public sealed partial class FactRelationship
{
    public string Id { get; set; } = null!;
    public RelationshipKind RelationshipKind { get; set; } = null!;
}

public sealed partial class FactTable
{
    public string Id { get; set; } = null!;
    public TableKind TableKind { get; set; } = null!;
}

public sealed partial class InputTable
{
    public string Id { get; set; } = null!;
    public TableKind TableKind { get; set; } = null!;
}

public sealed partial class FirstCalendarDay
{
    public string Id { get; set; } = null!;
    public CalendarResult CalendarResult { get; set; } = null!;
}

public sealed partial class FirstPresentCalendarObservation
{
    public string Id { get; set; } = null!;
    public CalendarResult CalendarResult { get; set; } = null!;
}

public sealed partial class FlexibleAttributeRelationship
{
    public string Id { get; set; } = null!;
    public AttributeRelationshipType AttributeRelationshipType { get; set; } = null!;
}

public sealed partial class GroupRoleMember
{
    public string Id { get; set; } = null!;
    public RoleMemberKind RoleMemberKind { get; set; } = null!;
}

public sealed partial class Hierarchy
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? IsHidden { get; set; }
    public string Name { get; set; } = null!;
    public HierarchyKind? HierarchyKind { get; set; }
    public Table Table { get; set; } = null!;
}

public sealed partial class HierarchyKind
{
    public string Id { get; set; } = null!;
}

public sealed partial class HierarchyLevel
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Attribute Attribute { get; set; } = null!;
    public Hierarchy Hierarchy { get; set; } = null!;
}

public sealed partial class HierarchyTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Hierarchy Hierarchy { get; set; } = null!;
}

public sealed partial class InheritMetadataAccess
{
    public string Id { get; set; } = null!;
    public MetadataPermission MetadataPermission { get; set; } = null!;
}

public sealed partial class KeyAttribute
{
    public string Id { get; set; } = null!;
    public AttributeKind AttributeKind { get; set; } = null!;
}

public sealed partial class KeyedMeasure
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Relationship Relationship { get; set; } = null!;
    public Measure SourceMeasure { get; set; } = null!;
}

public sealed partial class KeyedMeasureAverage
{
    public string Id { get; set; } = null!;
    public KeyedMeasure KeyedMeasure { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class KeyedMeasureRank
{
    public string Id { get; set; } = null!;
    public KeyedMeasure KeyedMeasure { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class KeyedMeasureSum
{
    public string Id { get; set; } = null!;
    public KeyedMeasure KeyedMeasure { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class LastCalendarDay
{
    public string Id { get; set; } = null!;
    public CalendarResult CalendarResult { get; set; } = null!;
}

public sealed partial class LastPresentCalendarObservation
{
    public string Id { get; set; } = null!;
    public CalendarResult CalendarResult { get; set; } = null!;
}

public sealed partial class ManyToManyCardinality
{
    public string Id { get; set; } = null!;
    public RelationshipCardinality RelationshipCardinality { get; set; } = null!;
}

public sealed partial class ManyToManyRelationship
{
    public string Id { get; set; } = null!;
    public RelationshipKind RelationshipKind { get; set; } = null!;
}

public sealed partial class ManyToOneCardinality
{
    public string Id { get; set; } = null!;
    public RelationshipCardinality RelationshipCardinality { get; set; } = null!;
}

public sealed partial class MaximumAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class MaximumAttributeValue
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class Measure
{
    public string Id { get; set; } = null!;
    public string? DataTypeId { get; set; }
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? FormatString { get; set; }
    public string? IsHidden { get; set; }
    public string Name { get; set; } = null!;
    public AggregateFunction? AggregateFunction { get; set; }
    public Attribute? SourceAttribute { get; set; }
    public Table Table { get; set; } = null!;
}

public sealed partial class MeasureArithmetic
{
    public string Id { get; set; } = null!;
    public ArithmeticOperation ArithmeticOperation { get; set; } = null!;
    public Measure LeftMeasure { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public MissingOperandPolicy MissingOperandPolicy { get; set; } = null!;
    public Measure RightMeasure { get; set; } = null!;
}

public sealed partial class MeasureComparison
{
    public string Id { get; set; } = null!;
    public ComparisonOperator ComparisonOperator { get; set; } = null!;
    public Measure LeftMeasure { get; set; } = null!;
    public Measure RightMeasure { get; set; } = null!;
}

public sealed partial class MeasureCondition
{
    public string Id { get; set; } = null!;
    public ConditionCombination ConditionCombination { get; set; } = null!;
}

public sealed partial class MeasureConditionComparison
{
    public string Id { get; set; } = null!;
    public string? Negated { get; set; }
    public MeasureComparison MeasureComparison { get; set; } = null!;
    public MeasureCondition MeasureCondition { get; set; } = null!;
}

public sealed partial class MeasureConditionPresence
{
    public string Id { get; set; } = null!;
    public MeasureCondition MeasureCondition { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public PresenceExpectation PresenceExpectation { get; set; } = null!;
}

public sealed partial class MeasureConstant
{
    public string Id { get; set; } = null!;
    public string IntegerValue { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class MeasureTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class MetadataPermission
{
    public string Id { get; set; } = null!;
}

public sealed partial class MinimumAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class MinimumAttributeValue
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class MissingOperandPolicy
{
    public string Id { get; set; } = null!;
}

public sealed partial class MissingValue
{
    public string Id { get; set; } = null!;
    public PresenceExpectation PresenceExpectation { get; set; } = null!;
}

public sealed partial class ModelPermission
{
    public string Id { get; set; } = null!;
}

public sealed partial class Multiplication
{
    public string Id { get; set; } = null!;
    public ArithmeticOperation ArithmeticOperation { get; set; } = null!;
}

public sealed partial class NaturalHierarchy
{
    public string Id { get; set; } = null!;
    public HierarchyKind HierarchyKind { get; set; } = null!;
}

public sealed partial class NumericEquality
{
    public string Id { get; set; } = null!;
    public ComparisonOperator ComparisonOperator { get; set; } = null!;
}

public sealed partial class NumericGreaterOrEqual
{
    public string Id { get; set; } = null!;
    public ComparisonOperator ComparisonOperator { get; set; } = null!;
}

public sealed partial class NumericGreaterThan
{
    public string Id { get; set; } = null!;
    public ComparisonOperator ComparisonOperator { get; set; } = null!;
}

public sealed partial class NumericInequality
{
    public string Id { get; set; } = null!;
    public ComparisonOperator ComparisonOperator { get; set; } = null!;
}

public sealed partial class NumericLessOrEqual
{
    public string Id { get; set; } = null!;
    public ComparisonOperator ComparisonOperator { get; set; } = null!;
}

public sealed partial class NumericLessThan
{
    public string Id { get; set; } = null!;
    public ComparisonOperator ComparisonOperator { get; set; } = null!;
}

public sealed partial class OneToManyCardinality
{
    public string Id { get; set; } = null!;
    public RelationshipCardinality RelationshipCardinality { get; set; } = null!;
}

public sealed partial class OneToOneCardinality
{
    public string Id { get; set; } = null!;
    public RelationshipCardinality RelationshipCardinality { get; set; } = null!;
}

public sealed partial class ParentAttribute
{
    public string Id { get; set; } = null!;
    public AttributeKind AttributeKind { get; set; } = null!;
}

public sealed partial class Perspective
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
}

public sealed partial class PerspectiveAttribute
{
    public string Id { get; set; } = null!;
    public Attribute Attribute { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveHierarchy
{
    public string Id { get; set; } = null!;
    public Hierarchy Hierarchy { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveMeasure
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class PerspectiveTable
{
    public string Id { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class PerspectiveTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Perspective Perspective { get; set; } = null!;
}

public sealed partial class Population
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Measure Occurrences { get; set; } = null!;
}

public sealed partial class PopulationItem
{
    public string Id { get; set; } = null!;
    public string Position { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public PopulationOrder PopulationOrder { get; set; } = null!;
    public Measure SourceMeasure { get; set; } = null!;
}

public sealed partial class PopulationOffset
{
    public string Id { get; set; } = null!;
    public string Offset { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public PopulationOrder PopulationOrder { get; set; } = null!;
    public Measure SourceMeasure { get; set; } = null!;
}

public sealed partial class PopulationOrder
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Population Population { get; set; } = null!;
    public Measure SortMeasure { get; set; } = null!;
}

public sealed partial class PopulationPosition
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public PopulationOrder PopulationOrder { get; set; } = null!;
}

public sealed partial class PopulationRank
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public PopulationOrder PopulationOrder { get; set; } = null!;
}

public sealed partial class PopulationRole
{
    public string Id { get; set; } = null!;
    public Population Population { get; set; } = null!;
    public Relationship Relationship { get; set; } = null!;
}

public sealed partial class PopulationSum
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Population Population { get; set; } = null!;
    public Measure SourceMeasure { get; set; } = null!;
}

public sealed partial class PopulationTotal
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Population Population { get; set; } = null!;
    public Measure SourceMeasure { get; set; } = null!;
}

public sealed partial class PresenceExpectation
{
    public string Id { get; set; } = null!;
}

public sealed partial class PresentValue
{
    public string Id { get; set; } = null!;
    public PresenceExpectation PresenceExpectation { get; set; } = null!;
}

public sealed partial class PropagateMissingOperands
{
    public string Id { get; set; } = null!;
    public MissingOperandPolicy MissingOperandPolicy { get; set; } = null!;
}

public sealed partial class RatioMeasure
{
    public string Id { get; set; } = null!;
    public Measure DenominatorMeasure { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Measure NumeratorMeasure { get; set; } = null!;
}

public sealed partial class ReadAndRefreshModel
{
    public string Id { get; set; } = null!;
    public ModelPermission ModelPermission { get; set; } = null!;
}

public sealed partial class ReadMetadata
{
    public string Id { get; set; } = null!;
    public MetadataPermission MetadataPermission { get; set; } = null!;
}

public sealed partial class ReadModel
{
    public string Id { get; set; } = null!;
    public ModelPermission ModelPermission { get; set; } = null!;
}

public sealed partial class ReferencedRelationship
{
    public string Id { get; set; } = null!;
    public RelationshipKind RelationshipKind { get; set; } = null!;
}

public sealed partial class ReferentialIntegrityGuarantee
{
    public string Id { get; set; } = null!;
}

public sealed partial class RefreshModel
{
    public string Id { get; set; } = null!;
    public ModelPermission ModelPermission { get; set; } = null!;
}

public sealed partial class RegularAttribute
{
    public string Id { get; set; } = null!;
    public AttributeKind AttributeKind { get; set; } = null!;
}

public sealed partial class RegularRelationship
{
    public string Id { get; set; } = null!;
    public RelationshipKind RelationshipKind { get; set; } = null!;
}

public sealed partial class RelationalSource
{
    public string Id { get; set; } = null!;
    public DataSourceKind DataSourceKind { get; set; } = null!;
}

public sealed partial class Relationship
{
    public string Id { get; set; } = null!;
    public CrossFilterDirection? CrossFilterDirection { get; set; }
    public ExplicitFilterPath? ExplicitFilterPath { get; set; }
    public Attribute FromAttribute { get; set; } = null!;
    public Table FromTable { get; set; } = null!;
    public Attribute? GranularityAttribute { get; set; }
    public Table? IntermediateTable { get; set; }
    public ReferentialIntegrityGuarantee? ReferentialIntegrityGuarantee { get; set; }
    public RelationshipCardinality RelationshipCardinality { get; set; } = null!;
    public RelationshipKind RelationshipKind { get; set; } = null!;
    public Attribute ToAttribute { get; set; } = null!;
    public Table ToTable { get; set; } = null!;
}

public sealed partial class RelationshipCardinality
{
    public string Id { get; set; } = null!;
}

public sealed partial class RelationshipKind
{
    public string Id { get; set; } = null!;
}

public sealed partial class RigidAttributeRelationship
{
    public string Id { get; set; } = null!;
    public AttributeRelationshipType AttributeRelationshipType { get; set; } = null!;
}

public sealed partial class AnalysisRoleMap
{
    public string Id { get; set; } = null!;
    public AnalysisProgram AnalysisProgram { get; set; } = null!;
}

public sealed partial class AnalysisRoleRoute
{
    public string Id { get; set; } = null!;
    public AnalysisRoleMap AnalysisRoleMap { get; set; } = null!;
    public AnalysisRole AnalysisRole { get; set; } = null!;
    public Attribute Attribute { get; set; } = null!;
}

public sealed partial class AnalysisIndependentRole
{
    public string Id { get; set; } = null!;
    public AnalysisRoleMap AnalysisRoleMap { get; set; } = null!;
    public AnalysisRole AnalysisRole { get; set; } = null!;
}

public sealed partial class AnalysisUnresolvedRole
{
    public string Id { get; set; } = null!;
    public AnalysisRoleMap AnalysisRoleMap { get; set; } = null!;
    public AnalysisRole AnalysisRole { get; set; } = null!;
}

public sealed partial class AnalysisStrictReference
{
    public string Id { get; set; } = null!;
    public AnalysisRoleRoute AnalysisRoleRoute { get; set; } = null!;
}

public sealed partial class AnalysisUnknownIntegerKey
{
    public string Id { get; set; } = null!;
    public AnalysisRoleRoute AnalysisRoleRoute { get; set; } = null!;
    public string KeyValue { get; set; } = null!;
}

public sealed partial class AnalysisUnknownTextKey
{
    public string Id { get; set; } = null!;
    public AnalysisRoleRoute AnalysisRoleRoute { get; set; } = null!;
    public string KeyValue { get; set; } = null!;
}

public sealed partial class AnalysisRoleDomain
{
    public string Id { get; set; } = null!;
    public AnalysisRole AnalysisRole { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class RoleReading
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
    public Relationship Relationship { get; set; } = null!;
    public Measure SourceMeasure { get; set; } = null!;
}

public sealed partial class SelectedRoleMeasure
{
    public string Id { get; set; } = null!;
    public RoleReading RoleReading { get; set; } = null!;
}

public sealed partial class PreviousRoleMeasure
{
    public string Id { get; set; } = null!;
    public RoleReading RoleReading { get; set; } = null!;
}

public sealed partial class RoleReduction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
    public RoleReading RoleReading { get; set; } = null!;
}

public sealed partial class TopRoleMembers
{
    public string Id { get; set; } = null!;
    public string MemberCount { get; set; } = null!;
    public RoleReduction RoleReduction { get; set; } = null!;
    public Measure SortMeasure { get; set; } = null!;
}


public sealed partial class RoleMember
{
    public string Id { get; set; } = null!;
    public string MemberName { get; set; } = null!;
    public RoleMemberKind? RoleMemberKind { get; set; }
    public SecurityRole SecurityRole { get; set; } = null!;
}

public sealed partial class RoleMemberKind
{
    public string Id { get; set; } = null!;
}

public sealed partial class SecurityRole
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
    public ModelPermission ModelPermission { get; set; } = null!;
}

public sealed partial class SelectedPopulationOrder
{
    public string Id { get; set; } = null!;
    public PopulationOrder PopulationOrder { get; set; } = null!;
}

public sealed partial class SelectedPopulationReading
{
    public string Id { get; set; } = null!;
    public Measure Measure { get; set; } = null!;
}

public sealed partial class SortByAttribute
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Attribute SortAttribute { get; set; } = null!;
    public Attribute SourceAttribute { get; set; } = null!;
}

public sealed partial class Subtraction
{
    public string Id { get; set; } = null!;
    public ArithmeticOperation ArithmeticOperation { get; set; } = null!;
}

public sealed partial class SumAggregateFunction
{
    public string Id { get; set; } = null!;
    public AggregateFunction AggregateFunction { get; set; } = null!;
}

public sealed partial class SumAttributeValues
{
    public string Id { get; set; } = null!;
    public AttributeSummarization AttributeSummarization { get; set; } = null!;
}

public sealed partial class Table
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? DisplayFolder { get; set; }
    public string? IsHidden { get; set; }
    public string Name { get; set; } = null!;
    public AnalyticsModel AnalyticsModel { get; set; } = null!;
    public DataCategory? DataCategory { get; set; }
    public TableKind TableKind { get; set; } = null!;
}

public sealed partial class TableKind
{
    public string Id { get; set; } = null!;
}

public sealed partial class TablePermission
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public MetadataPermission MetadataPermission { get; set; } = null!;
    public SecurityRole SecurityRole { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class TableTranslation
{
    public string Id { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public Culture Culture { get; set; } = null!;
    public Table Table { get; set; } = null!;
}

public sealed partial class TreatMissingOperandsAsZero
{
    public string Id { get; set; } = null!;
    public MissingOperandPolicy MissingOperandPolicy { get; set; } = null!;
}

public sealed partial class UnidirectionalCrossFiltering
{
    public string Id { get; set; } = null!;
    public CrossFilterDirection CrossFilterDirection { get; set; } = null!;
}

public sealed partial class UnnaturalHierarchy
{
    public string Id { get; set; } = null!;
    public HierarchyKind HierarchyKind { get; set; } = null!;
}

public sealed partial class UnspecifiedHierarchyStructure
{
    public string Id { get; set; } = null!;
    public HierarchyKind HierarchyKind { get; set; } = null!;
}

public sealed partial class UserRoleMember
{
    public string Id { get; set; } = null!;
    public RoleMemberKind RoleMemberKind { get; set; } = null!;
}

public sealed partial class WholeCalendarPeriod
{
    public string Id { get; set; } = null!;
    public CalendarDaySelection CalendarDaySelection { get; set; } = null!;
}

public sealed partial class WindowsGroupRoleMember
{
    public string Id { get; set; } = null!;
    public RoleMemberKind RoleMemberKind { get; set; } = null!;
}

public sealed partial class WindowsUserRoleMember
{
    public string Id { get; set; } = null!;
    public RoleMemberKind RoleMemberKind { get; set; } = null!;
}

public sealed partial class MetaAnalyticsModel
{
    public static MetaAnalyticsModel CreateEmpty() => new();

    public List<Addition> AdditionList { get; set; } = new();
    public RecordCollection<Addition> Additions => new(this, static model => model.AdditionList, static record => record.Id);

    public List<AdministerModel> AdministerModelList { get; set; } = new();
    public RecordCollection<AdministerModel> AdministerModels => new(this, static model => model.AdministerModelList, static record => record.Id);

    public List<AggregateFunction> AggregateFunctionList { get; set; } = new();
    public RecordCollection<AggregateFunction> AggregateFunctions => new(this, static model => model.AggregateFunctionList, static record => record.Id);

    public List<AllClauses> AllClausesList { get; set; } = new();
    public RecordCollection<AllClauses> AllClausess => new(this, static model => model.AllClausesList, static record => record.Id);

    public List<AllowCubeRead> AllowCubeReadList { get; set; } = new();
    public RecordCollection<AllowCubeRead> AllowCubeReads => new(this, static model => model.AllowCubeReadList, static record => record.Id);

    public List<AnalysisApplication> AnalysisApplicationList { get; set; } = new();
    public RecordCollection<AnalysisApplication> AnalysisApplications => new(this, static model => model.AnalysisApplicationList, static record => record.Id);

    public List<AnalysisArgument> AnalysisArgumentList { get; set; } = new();
    public RecordCollection<AnalysisArgument> AnalysisArguments => new(this, static model => model.AnalysisArgumentList, static record => record.Id);

    public List<AnalysisAssignment> AnalysisAssignmentList { get; set; } = new();
    public RecordCollection<AnalysisAssignment> AnalysisAssignments => new(this, static model => model.AnalysisAssignmentList, static record => record.Id);

    public List<AnalysisColumn> AnalysisColumnList { get; set; } = new();
    public RecordCollection<AnalysisColumn> AnalysisColumns => new(this, static model => model.AnalysisColumnList, static record => record.Id);

    public List<AnalysisSelection> AnalysisSelectionList { get; set; } = new();
    public RecordCollection<AnalysisSelection> AnalysisSelections => new(this, static model => model.AnalysisSelectionList, static record => record.Id);

    public List<AnalysisParameterBinding> AnalysisParameterBindingList { get; set; } = new();
    public RecordCollection<AnalysisParameterBinding> AnalysisParameterBindings => new(this, static model => model.AnalysisParameterBindingList, static record => record.Id);

    public List<AnalysisCalendar> AnalysisCalendarList { get; set; } = new();
    public RecordCollection<AnalysisCalendar> AnalysisCalendars => new(this, static model => model.AnalysisCalendarList, static record => record.Id);

    public List<AnalysisDefinition> AnalysisDefinitionList { get; set; } = new();
    public RecordCollection<AnalysisDefinition> AnalysisDefinitions => new(this, static model => model.AnalysisDefinitionList, static record => record.Id);

    public List<AnalysisDetail> AnalysisDetailList { get; set; } = new();
    public RecordCollection<AnalysisDetail> AnalysisDetails => new(this, static model => model.AnalysisDetailList, static record => record.Id);

    public List<AnalysisExpression> AnalysisExpressionList { get; set; } = new();
    public RecordCollection<AnalysisExpression> AnalysisExpressions => new(this, static model => model.AnalysisExpressionList, static record => record.Id);

    public List<AnalysisField> AnalysisFieldList { get; set; } = new();
    public RecordCollection<AnalysisField> AnalysisFields => new(this, static model => model.AnalysisFieldList, static record => record.Id);

    public List<AnalysisInput> AnalysisInputList { get; set; } = new();
    public RecordCollection<AnalysisInput> AnalysisInputs => new(this, static model => model.AnalysisInputList, static record => record.Id);

    public List<AnalysisIntrinsic> AnalysisIntrinsicList { get; set; } = new();
    public RecordCollection<AnalysisIntrinsic> AnalysisIntrinsics => new(this, static model => model.AnalysisIntrinsicList, static record => record.Id);

    public List<AnalysisMeasure> AnalysisMeasureList { get; set; } = new();
    public RecordCollection<AnalysisMeasure> AnalysisMeasures => new(this, static model => model.AnalysisMeasureList, static record => record.Id);

    public List<AnalysisNumber> AnalysisNumberList { get; set; } = new();
    public RecordCollection<AnalysisNumber> AnalysisNumbers => new(this, static model => model.AnalysisNumberList, static record => record.Id);

    public List<AnalysisOrdering> AnalysisOrderingList { get; set; } = new();
    public RecordCollection<AnalysisOrdering> AnalysisOrderings => new(this, static model => model.AnalysisOrderingList, static record => record.Id);

    public List<AnalysisParameter> AnalysisParameterList { get; set; } = new();
    public RecordCollection<AnalysisParameter> AnalysisParameters => new(this, static model => model.AnalysisParameterList, static record => record.Id);

    public List<AnalysisPopulation> AnalysisPopulationList { get; set; } = new();
    public RecordCollection<AnalysisPopulation> AnalysisPopulations => new(this, static model => model.AnalysisPopulationList, static record => record.Id);

    public List<AnalysisProgram> AnalysisProgramList { get; set; } = new();
    public RecordCollection<AnalysisProgram> AnalysisPrograms => new(this, static model => model.AnalysisProgramList, static record => record.Id);

    public List<AnalysisProperty> AnalysisPropertyList { get; set; } = new();
    public RecordCollection<AnalysisProperty> AnalysisProperties => new(this, static model => model.AnalysisPropertyList, static record => record.Id);

    public List<AnalysisPublication> AnalysisPublicationList { get; set; } = new();
    public RecordCollection<AnalysisPublication> AnalysisPublications => new(this, static model => model.AnalysisPublicationList, static record => record.Id);

    public List<AnalysisReference> AnalysisReferenceList { get; set; } = new();
    public RecordCollection<AnalysisReference> AnalysisReferences => new(this, static model => model.AnalysisReferenceList, static record => record.Id);

    public List<AnalysisReport> AnalysisReportList { get; set; } = new();
    public RecordCollection<AnalysisReport> AnalysisReports => new(this, static model => model.AnalysisReportList, static record => record.Id);

    public List<AnalysisRole> AnalysisRoleList { get; set; } = new();
    public RecordCollection<AnalysisRole> AnalysisRoles => new(this, static model => model.AnalysisRoleList, static record => record.Id);

    public List<AnalysisScenario> AnalysisScenarioList { get; set; } = new();
    public RecordCollection<AnalysisScenario> AnalysisScenarios => new(this, static model => model.AnalysisScenarioList, static record => record.Id);

    public List<AnalysisSequence> AnalysisSequenceList { get; set; } = new();
    public RecordCollection<AnalysisSequence> AnalysisSequences => new(this, static model => model.AnalysisSequenceList, static record => record.Id);

    public List<AnalysisSource> AnalysisSourceList { get; set; } = new();
    public RecordCollection<AnalysisSource> AnalysisSources => new(this, static model => model.AnalysisSourceList, static record => record.Id);

    public List<AnalysisStatement> AnalysisStatementList { get; set; } = new();
    public RecordCollection<AnalysisStatement> AnalysisStatements => new(this, static model => model.AnalysisStatementList, static record => record.Id);

    public List<AnalysisSymbol> AnalysisSymbolList { get; set; } = new();
    public RecordCollection<AnalysisSymbol> AnalysisSymbols => new(this, static model => model.AnalysisSymbolList, static record => record.Id);

    public List<AnalysisText> AnalysisTextList { get; set; } = new();
    public RecordCollection<AnalysisText> AnalysisTexts => new(this, static model => model.AnalysisTextList, static record => record.Id);

    public List<AnalysisType> AnalysisTypeList { get; set; } = new();
    public RecordCollection<AnalysisType> AnalysisTypes => new(this, static model => model.AnalysisTypeList, static record => record.Id);

    public List<AnalysisVariable> AnalysisVariableList { get; set; } = new();
    public RecordCollection<AnalysisVariable> AnalysisVariables => new(this, static model => model.AnalysisVariableList, static record => record.Id);

    public List<AnalyticsModel> AnalyticsModelList { get; set; } = new();
    public RecordCollection<AnalyticsModel> AnalyticsModels => new(this, static model => model.AnalyticsModelList, static record => record.Id);

    public List<AnyClause> AnyClauseList { get; set; } = new();
    public RecordCollection<AnyClause> AnyClauses => new(this, static model => model.AnyClauseList, static record => record.Id);

    public List<ArithmeticOperation> ArithmeticOperationList { get; set; } = new();
    public RecordCollection<ArithmeticOperation> ArithmeticOperations => new(this, static model => model.ArithmeticOperationList, static record => record.Id);

    public List<Attribute> AttributeList { get; set; } = new();
    public RecordCollection<Attribute> Attributes => new(this, static model => model.AttributeList, static record => record.Id);

    public List<AttributeKind> AttributeKindList { get; set; } = new();
    public RecordCollection<AttributeKind> AttributeKinds => new(this, static model => model.AttributeKindList, static record => record.Id);

    public List<AttributePermission> AttributePermissionList { get; set; } = new();
    public RecordCollection<AttributePermission> AttributePermissions => new(this, static model => model.AttributePermissionList, static record => record.Id);

    public List<AttributeRelationship> AttributeRelationshipList { get; set; } = new();
    public RecordCollection<AttributeRelationship> AttributeRelationships => new(this, static model => model.AttributeRelationshipList, static record => record.Id);

    public List<AttributeRelationshipType> AttributeRelationshipTypeList { get; set; } = new();
    public RecordCollection<AttributeRelationshipType> AttributeRelationshipTypes => new(this, static model => model.AttributeRelationshipTypeList, static record => record.Id);

    public List<AttributeSummarization> AttributeSummarizationList { get; set; } = new();
    public RecordCollection<AttributeSummarization> AttributeSummarizations => new(this, static model => model.AttributeSummarizationList, static record => record.Id);

    public List<AttributeTranslation> AttributeTranslationList { get; set; } = new();
    public RecordCollection<AttributeTranslation> AttributeTranslations => new(this, static model => model.AttributeTranslationList, static record => record.Id);

    public List<AutomaticCrossFiltering> AutomaticCrossFilteringList { get; set; } = new();
    public RecordCollection<AutomaticCrossFiltering> AutomaticCrossFilterings => new(this, static model => model.AutomaticCrossFilteringList, static record => record.Id);

    public List<AverageAggregateFunction> AverageAggregateFunctionList { get; set; } = new();
    public RecordCollection<AverageAggregateFunction> AverageAggregateFunctions => new(this, static model => model.AverageAggregateFunctionList, static record => record.Id);

    public List<AverageAttributeValues> AverageAttributeValuesList { get; set; } = new();
    public RecordCollection<AverageAttributeValues> AverageAttributeValuess => new(this, static model => model.AverageAttributeValuesList, static record => record.Id);

    public List<BidirectionalCrossFiltering> BidirectionalCrossFilteringList { get; set; } = new();
    public RecordCollection<BidirectionalCrossFiltering> BidirectionalCrossFilterings => new(this, static model => model.BidirectionalCrossFilteringList, static record => record.Id);

    public List<CalendarDaySelection> CalendarDaySelectionList { get; set; } = new();
    public RecordCollection<CalendarDaySelection> CalendarDaySelections => new(this, static model => model.CalendarDaySelectionList, static record => record.Id);

    public List<CalendarMeasure> CalendarMeasureList { get; set; } = new();
    public RecordCollection<CalendarMeasure> CalendarMeasures => new(this, static model => model.CalendarMeasureList, static record => record.Id);

    public List<CalendarPeriod> CalendarPeriodList { get; set; } = new();
    public RecordCollection<CalendarPeriod> CalendarPeriods => new(this, static model => model.CalendarPeriodList, static record => record.Id);

    public List<CalendarResult> CalendarResultList { get; set; } = new();
    public RecordCollection<CalendarResult> CalendarResults => new(this, static model => model.CalendarResultList, static record => record.Id);

    public List<CalendarToDate> CalendarToDateList { get; set; } = new();
    public RecordCollection<CalendarToDate> CalendarToDates => new(this, static model => model.CalendarToDateList, static record => record.Id);

    public List<CalendarTotal> CalendarTotalList { get; set; } = new();
    public RecordCollection<CalendarTotal> CalendarTotals => new(this, static model => model.CalendarTotalList, static record => record.Id);

    public List<CalendarTrailingWindow> CalendarTrailingWindowList { get; set; } = new();
    public RecordCollection<CalendarTrailingWindow> CalendarTrailingWindows => new(this, static model => model.CalendarTrailingWindowList, static record => record.Id);

    public List<CalendarWindow> CalendarWindowList { get; set; } = new();
    public RecordCollection<CalendarWindow> CalendarWindows => new(this, static model => model.CalendarWindowList, static record => record.Id);

    public List<ComparisonOperator> ComparisonOperatorList { get; set; } = new();
    public RecordCollection<ComparisonOperator> ComparisonOperators => new(this, static model => model.ComparisonOperatorList, static record => record.Id);

    public List<ConditionalMeasure> ConditionalMeasureList { get; set; } = new();
    public RecordCollection<ConditionalMeasure> ConditionalMeasures => new(this, static model => model.ConditionalMeasureList, static record => record.Id);

    public List<ConditionCombination> ConditionCombinationList { get; set; } = new();
    public RecordCollection<ConditionCombination> ConditionCombinations => new(this, static model => model.ConditionCombinationList, static record => record.Id);

    public List<CorrespondingCalendarDay> CorrespondingCalendarDayList { get; set; } = new();
    public RecordCollection<CorrespondingCalendarDay> CorrespondingCalendarDays => new(this, static model => model.CorrespondingCalendarDayList, static record => record.Id);

    public List<CountAggregateFunction> CountAggregateFunctionList { get; set; } = new();
    public RecordCollection<CountAggregateFunction> CountAggregateFunctions => new(this, static model => model.CountAggregateFunctionList, static record => record.Id);

    public List<CountAttributeValues> CountAttributeValuesList { get; set; } = new();
    public RecordCollection<CountAttributeValues> CountAttributeValuess => new(this, static model => model.CountAttributeValuesList, static record => record.Id);

    public List<CountDistinctAttributeValues> CountDistinctAttributeValuesList { get; set; } = new();
    public RecordCollection<CountDistinctAttributeValues> CountDistinctAttributeValuess => new(this, static model => model.CountDistinctAttributeValuesList, static record => record.Id);

    public List<CrossFilterDirection> CrossFilterDirectionList { get; set; } = new();
    public RecordCollection<CrossFilterDirection> CrossFilterDirections => new(this, static model => model.CrossFilterDirectionList, static record => record.Id);

    public List<Culture> CultureList { get; set; } = new();
    public RecordCollection<Culture> Cultures => new(this, static model => model.CultureList, static record => record.Id);

    public List<DataCategory> DataCategoryList { get; set; } = new();
    public RecordCollection<DataCategory> DataCategorys => new(this, static model => model.DataCategoryList, static record => record.Id);

    public List<DataMiningRelationship> DataMiningRelationshipList { get; set; } = new();
    public RecordCollection<DataMiningRelationship> DataMiningRelationships => new(this, static model => model.DataMiningRelationshipList, static record => record.Id);

    public List<DataProvider> DataProviderList { get; set; } = new();
    public RecordCollection<DataProvider> DataProviders => new(this, static model => model.DataProviderList, static record => record.Id);

    public List<DataSource> DataSourceList { get; set; } = new();
    public RecordCollection<DataSource> DataSources => new(this, static model => model.DataSourceList, static record => record.Id);

    public List<DataSourceKind> DataSourceKindList { get; set; } = new();
    public RecordCollection<DataSourceKind> DataSourceKinds => new(this, static model => model.DataSourceKindList, static record => record.Id);

    public List<DefaultAttributeSummary> DefaultAttributeSummaryList { get; set; } = new();
    public RecordCollection<DefaultAttributeSummary> DefaultAttributeSummarys => new(this, static model => model.DefaultAttributeSummaryList, static record => record.Id);

    public List<DenyMetadataAccess> DenyMetadataAccessList { get; set; } = new();
    public RecordCollection<DenyMetadataAccess> DenyMetadataAccesss => new(this, static model => model.DenyMetadataAccessList, static record => record.Id);

    public List<DenyModelAccess> DenyModelAccessList { get; set; } = new();
    public RecordCollection<DenyModelAccess> DenyModelAccesss => new(this, static model => model.DenyModelAccessList, static record => record.Id);

    public List<DescendingPopulationOrder> DescendingPopulationOrderList { get; set; } = new();
    public RecordCollection<DescendingPopulationOrder> DescendingPopulationOrders => new(this, static model => model.DescendingPopulationOrderList, static record => record.Id);

    public List<DimensionTable> DimensionTableList { get; set; } = new();
    public RecordCollection<DimensionTable> DimensionTables => new(this, static model => model.DimensionTableList, static record => record.Id);

    public List<DistinctCountAggregateFunction> DistinctCountAggregateFunctionList { get; set; } = new();
    public RecordCollection<DistinctCountAggregateFunction> DistinctCountAggregateFunctions => new(this, static model => model.DistinctCountAggregateFunctionList, static record => record.Id);

    public List<DoNotSummarizeAttribute> DoNotSummarizeAttributeList { get; set; } = new();
    public RecordCollection<DoNotSummarizeAttribute> DoNotSummarizeAttributes => new(this, static model => model.DoNotSummarizeAttributeList, static record => record.Id);

    public List<ExplicitFilterPath> ExplicitFilterPathList { get; set; } = new();
    public RecordCollection<ExplicitFilterPath> ExplicitFilterPaths => new(this, static model => model.ExplicitFilterPathList, static record => record.Id);

    public List<FactRelationship> FactRelationshipList { get; set; } = new();
    public RecordCollection<FactRelationship> FactRelationships => new(this, static model => model.FactRelationshipList, static record => record.Id);

    public List<FactTable> FactTableList { get; set; } = new();
    public RecordCollection<FactTable> FactTables => new(this, static model => model.FactTableList, static record => record.Id);

    public List<InputTable> InputTableList { get; set; } = new();
    public RecordCollection<InputTable> InputTables => new(this, static model => model.InputTableList, static record => record.Id);

    public List<FirstCalendarDay> FirstCalendarDayList { get; set; } = new();
    public RecordCollection<FirstCalendarDay> FirstCalendarDays => new(this, static model => model.FirstCalendarDayList, static record => record.Id);

    public List<FirstPresentCalendarObservation> FirstPresentCalendarObservationList { get; set; } = new();
    public RecordCollection<FirstPresentCalendarObservation> FirstPresentCalendarObservations => new(this, static model => model.FirstPresentCalendarObservationList, static record => record.Id);

    public List<FlexibleAttributeRelationship> FlexibleAttributeRelationshipList { get; set; } = new();
    public RecordCollection<FlexibleAttributeRelationship> FlexibleAttributeRelationships => new(this, static model => model.FlexibleAttributeRelationshipList, static record => record.Id);

    public List<GroupRoleMember> GroupRoleMemberList { get; set; } = new();
    public RecordCollection<GroupRoleMember> GroupRoleMembers => new(this, static model => model.GroupRoleMemberList, static record => record.Id);

    public List<Hierarchy> HierarchyList { get; set; } = new();
    public RecordCollection<Hierarchy> Hierarchys => new(this, static model => model.HierarchyList, static record => record.Id);

    public List<HierarchyKind> HierarchyKindList { get; set; } = new();
    public RecordCollection<HierarchyKind> HierarchyKinds => new(this, static model => model.HierarchyKindList, static record => record.Id);

    public List<HierarchyLevel> HierarchyLevelList { get; set; } = new();
    public RecordCollection<HierarchyLevel> HierarchyLevels => new(this, static model => model.HierarchyLevelList, static record => record.Id);

    public List<HierarchyTranslation> HierarchyTranslationList { get; set; } = new();
    public RecordCollection<HierarchyTranslation> HierarchyTranslations => new(this, static model => model.HierarchyTranslationList, static record => record.Id);

    public List<InheritMetadataAccess> InheritMetadataAccessList { get; set; } = new();
    public RecordCollection<InheritMetadataAccess> InheritMetadataAccesss => new(this, static model => model.InheritMetadataAccessList, static record => record.Id);

    public List<KeyAttribute> KeyAttributeList { get; set; } = new();
    public RecordCollection<KeyAttribute> KeyAttributes => new(this, static model => model.KeyAttributeList, static record => record.Id);

    public List<KeyedMeasure> KeyedMeasureList { get; set; } = new();
    public RecordCollection<KeyedMeasure> KeyedMeasures => new(this, static model => model.KeyedMeasureList, static record => record.Id);

    public List<KeyedMeasureAverage> KeyedMeasureAverageList { get; set; } = new();
    public RecordCollection<KeyedMeasureAverage> KeyedMeasureAverages => new(this, static model => model.KeyedMeasureAverageList, static record => record.Id);

    public List<KeyedMeasureRank> KeyedMeasureRankList { get; set; } = new();
    public RecordCollection<KeyedMeasureRank> KeyedMeasureRanks => new(this, static model => model.KeyedMeasureRankList, static record => record.Id);

    public List<KeyedMeasureSum> KeyedMeasureSumList { get; set; } = new();
    public RecordCollection<KeyedMeasureSum> KeyedMeasureSums => new(this, static model => model.KeyedMeasureSumList, static record => record.Id);

    public List<LastCalendarDay> LastCalendarDayList { get; set; } = new();
    public RecordCollection<LastCalendarDay> LastCalendarDays => new(this, static model => model.LastCalendarDayList, static record => record.Id);

    public List<LastPresentCalendarObservation> LastPresentCalendarObservationList { get; set; } = new();
    public RecordCollection<LastPresentCalendarObservation> LastPresentCalendarObservations => new(this, static model => model.LastPresentCalendarObservationList, static record => record.Id);

    public List<ManyToManyCardinality> ManyToManyCardinalityList { get; set; } = new();
    public RecordCollection<ManyToManyCardinality> ManyToManyCardinalitys => new(this, static model => model.ManyToManyCardinalityList, static record => record.Id);

    public List<ManyToManyRelationship> ManyToManyRelationshipList { get; set; } = new();
    public RecordCollection<ManyToManyRelationship> ManyToManyRelationships => new(this, static model => model.ManyToManyRelationshipList, static record => record.Id);

    public List<ManyToOneCardinality> ManyToOneCardinalityList { get; set; } = new();
    public RecordCollection<ManyToOneCardinality> ManyToOneCardinalitys => new(this, static model => model.ManyToOneCardinalityList, static record => record.Id);

    public List<MaximumAggregateFunction> MaximumAggregateFunctionList { get; set; } = new();
    public RecordCollection<MaximumAggregateFunction> MaximumAggregateFunctions => new(this, static model => model.MaximumAggregateFunctionList, static record => record.Id);

    public List<MaximumAttributeValue> MaximumAttributeValueList { get; set; } = new();
    public RecordCollection<MaximumAttributeValue> MaximumAttributeValues => new(this, static model => model.MaximumAttributeValueList, static record => record.Id);

    public List<Measure> MeasureList { get; set; } = new();
    public RecordCollection<Measure> Measures => new(this, static model => model.MeasureList, static record => record.Id);

    public List<MeasureArithmetic> MeasureArithmeticList { get; set; } = new();
    public RecordCollection<MeasureArithmetic> MeasureArithmetics => new(this, static model => model.MeasureArithmeticList, static record => record.Id);

    public List<MeasureComparison> MeasureComparisonList { get; set; } = new();
    public RecordCollection<MeasureComparison> MeasureComparisons => new(this, static model => model.MeasureComparisonList, static record => record.Id);

    public List<MeasureCondition> MeasureConditionList { get; set; } = new();
    public RecordCollection<MeasureCondition> MeasureConditions => new(this, static model => model.MeasureConditionList, static record => record.Id);

    public List<MeasureConditionComparison> MeasureConditionComparisonList { get; set; } = new();
    public RecordCollection<MeasureConditionComparison> MeasureConditionComparisons => new(this, static model => model.MeasureConditionComparisonList, static record => record.Id);

    public List<MeasureConditionPresence> MeasureConditionPresenceList { get; set; } = new();
    public RecordCollection<MeasureConditionPresence> MeasureConditionPresences => new(this, static model => model.MeasureConditionPresenceList, static record => record.Id);

    public List<MeasureConstant> MeasureConstantList { get; set; } = new();
    public RecordCollection<MeasureConstant> MeasureConstants => new(this, static model => model.MeasureConstantList, static record => record.Id);

    public List<MeasureTranslation> MeasureTranslationList { get; set; } = new();
    public RecordCollection<MeasureTranslation> MeasureTranslations => new(this, static model => model.MeasureTranslationList, static record => record.Id);

    public List<MetadataPermission> MetadataPermissionList { get; set; } = new();
    public RecordCollection<MetadataPermission> MetadataPermissions => new(this, static model => model.MetadataPermissionList, static record => record.Id);

    public List<MinimumAggregateFunction> MinimumAggregateFunctionList { get; set; } = new();
    public RecordCollection<MinimumAggregateFunction> MinimumAggregateFunctions => new(this, static model => model.MinimumAggregateFunctionList, static record => record.Id);

    public List<MinimumAttributeValue> MinimumAttributeValueList { get; set; } = new();
    public RecordCollection<MinimumAttributeValue> MinimumAttributeValues => new(this, static model => model.MinimumAttributeValueList, static record => record.Id);

    public List<MissingOperandPolicy> MissingOperandPolicyList { get; set; } = new();
    public RecordCollection<MissingOperandPolicy> MissingOperandPolicys => new(this, static model => model.MissingOperandPolicyList, static record => record.Id);

    public List<MissingValue> MissingValueList { get; set; } = new();
    public RecordCollection<MissingValue> MissingValues => new(this, static model => model.MissingValueList, static record => record.Id);

    public List<ModelPermission> ModelPermissionList { get; set; } = new();
    public RecordCollection<ModelPermission> ModelPermissions => new(this, static model => model.ModelPermissionList, static record => record.Id);

    public List<Multiplication> MultiplicationList { get; set; } = new();
    public RecordCollection<Multiplication> Multiplications => new(this, static model => model.MultiplicationList, static record => record.Id);

    public List<NaturalHierarchy> NaturalHierarchyList { get; set; } = new();
    public RecordCollection<NaturalHierarchy> NaturalHierarchys => new(this, static model => model.NaturalHierarchyList, static record => record.Id);

    public List<NumericEquality> NumericEqualityList { get; set; } = new();
    public RecordCollection<NumericEquality> NumericEqualitys => new(this, static model => model.NumericEqualityList, static record => record.Id);

    public List<NumericGreaterOrEqual> NumericGreaterOrEqualList { get; set; } = new();
    public RecordCollection<NumericGreaterOrEqual> NumericGreaterOrEquals => new(this, static model => model.NumericGreaterOrEqualList, static record => record.Id);

    public List<NumericGreaterThan> NumericGreaterThanList { get; set; } = new();
    public RecordCollection<NumericGreaterThan> NumericGreaterThans => new(this, static model => model.NumericGreaterThanList, static record => record.Id);

    public List<NumericInequality> NumericInequalityList { get; set; } = new();
    public RecordCollection<NumericInequality> NumericInequalitys => new(this, static model => model.NumericInequalityList, static record => record.Id);

    public List<NumericLessOrEqual> NumericLessOrEqualList { get; set; } = new();
    public RecordCollection<NumericLessOrEqual> NumericLessOrEquals => new(this, static model => model.NumericLessOrEqualList, static record => record.Id);

    public List<NumericLessThan> NumericLessThanList { get; set; } = new();
    public RecordCollection<NumericLessThan> NumericLessThans => new(this, static model => model.NumericLessThanList, static record => record.Id);

    public List<OneToManyCardinality> OneToManyCardinalityList { get; set; } = new();
    public RecordCollection<OneToManyCardinality> OneToManyCardinalitys => new(this, static model => model.OneToManyCardinalityList, static record => record.Id);

    public List<OneToOneCardinality> OneToOneCardinalityList { get; set; } = new();
    public RecordCollection<OneToOneCardinality> OneToOneCardinalitys => new(this, static model => model.OneToOneCardinalityList, static record => record.Id);

    public List<ParentAttribute> ParentAttributeList { get; set; } = new();
    public RecordCollection<ParentAttribute> ParentAttributes => new(this, static model => model.ParentAttributeList, static record => record.Id);

    public List<Perspective> PerspectiveList { get; set; } = new();
    public RecordCollection<Perspective> Perspectives => new(this, static model => model.PerspectiveList, static record => record.Id);

    public List<PerspectiveAttribute> PerspectiveAttributeList { get; set; } = new();
    public RecordCollection<PerspectiveAttribute> PerspectiveAttributes => new(this, static model => model.PerspectiveAttributeList, static record => record.Id);

    public List<PerspectiveHierarchy> PerspectiveHierarchyList { get; set; } = new();
    public RecordCollection<PerspectiveHierarchy> PerspectiveHierarchys => new(this, static model => model.PerspectiveHierarchyList, static record => record.Id);

    public List<PerspectiveMeasure> PerspectiveMeasureList { get; set; } = new();
    public RecordCollection<PerspectiveMeasure> PerspectiveMeasures => new(this, static model => model.PerspectiveMeasureList, static record => record.Id);

    public List<PerspectiveTable> PerspectiveTableList { get; set; } = new();
    public RecordCollection<PerspectiveTable> PerspectiveTables => new(this, static model => model.PerspectiveTableList, static record => record.Id);

    public List<PerspectiveTranslation> PerspectiveTranslationList { get; set; } = new();
    public RecordCollection<PerspectiveTranslation> PerspectiveTranslations => new(this, static model => model.PerspectiveTranslationList, static record => record.Id);

    public List<Population> PopulationList { get; set; } = new();
    public RecordCollection<Population> Populations => new(this, static model => model.PopulationList, static record => record.Id);

    public List<PopulationItem> PopulationItemList { get; set; } = new();
    public RecordCollection<PopulationItem> PopulationItems => new(this, static model => model.PopulationItemList, static record => record.Id);

    public List<PopulationOffset> PopulationOffsetList { get; set; } = new();
    public RecordCollection<PopulationOffset> PopulationOffsets => new(this, static model => model.PopulationOffsetList, static record => record.Id);

    public List<PopulationOrder> PopulationOrderList { get; set; } = new();
    public RecordCollection<PopulationOrder> PopulationOrders => new(this, static model => model.PopulationOrderList, static record => record.Id);

    public List<PopulationPosition> PopulationPositionList { get; set; } = new();
    public RecordCollection<PopulationPosition> PopulationPositions => new(this, static model => model.PopulationPositionList, static record => record.Id);

    public List<PopulationRank> PopulationRankList { get; set; } = new();
    public RecordCollection<PopulationRank> PopulationRanks => new(this, static model => model.PopulationRankList, static record => record.Id);

    public List<PopulationRole> PopulationRoleList { get; set; } = new();
    public RecordCollection<PopulationRole> PopulationRoles => new(this, static model => model.PopulationRoleList, static record => record.Id);

    public List<PopulationSum> PopulationSumList { get; set; } = new();
    public RecordCollection<PopulationSum> PopulationSums => new(this, static model => model.PopulationSumList, static record => record.Id);

    public List<PopulationTotal> PopulationTotalList { get; set; } = new();
    public RecordCollection<PopulationTotal> PopulationTotals => new(this, static model => model.PopulationTotalList, static record => record.Id);

    public List<PresenceExpectation> PresenceExpectationList { get; set; } = new();
    public RecordCollection<PresenceExpectation> PresenceExpectations => new(this, static model => model.PresenceExpectationList, static record => record.Id);

    public List<PresentValue> PresentValueList { get; set; } = new();
    public RecordCollection<PresentValue> PresentValues => new(this, static model => model.PresentValueList, static record => record.Id);

    public List<PropagateMissingOperands> PropagateMissingOperandsList { get; set; } = new();
    public RecordCollection<PropagateMissingOperands> PropagateMissingOperandss => new(this, static model => model.PropagateMissingOperandsList, static record => record.Id);

    public List<RatioMeasure> RatioMeasureList { get; set; } = new();
    public RecordCollection<RatioMeasure> RatioMeasures => new(this, static model => model.RatioMeasureList, static record => record.Id);

    public List<ReadAndRefreshModel> ReadAndRefreshModelList { get; set; } = new();
    public RecordCollection<ReadAndRefreshModel> ReadAndRefreshModels => new(this, static model => model.ReadAndRefreshModelList, static record => record.Id);

    public List<ReadMetadata> ReadMetadataList { get; set; } = new();
    public RecordCollection<ReadMetadata> ReadMetadatas => new(this, static model => model.ReadMetadataList, static record => record.Id);

    public List<ReadModel> ReadModelList { get; set; } = new();
    public RecordCollection<ReadModel> ReadModels => new(this, static model => model.ReadModelList, static record => record.Id);

    public List<ReferencedRelationship> ReferencedRelationshipList { get; set; } = new();
    public RecordCollection<ReferencedRelationship> ReferencedRelationships => new(this, static model => model.ReferencedRelationshipList, static record => record.Id);

    public List<ReferentialIntegrityGuarantee> ReferentialIntegrityGuaranteeList { get; set; } = new();
    public RecordCollection<ReferentialIntegrityGuarantee> ReferentialIntegrityGuarantees => new(this, static model => model.ReferentialIntegrityGuaranteeList, static record => record.Id);

    public List<RefreshModel> RefreshModelList { get; set; } = new();
    public RecordCollection<RefreshModel> RefreshModels => new(this, static model => model.RefreshModelList, static record => record.Id);

    public List<RegularAttribute> RegularAttributeList { get; set; } = new();
    public RecordCollection<RegularAttribute> RegularAttributes => new(this, static model => model.RegularAttributeList, static record => record.Id);

    public List<RegularRelationship> RegularRelationshipList { get; set; } = new();
    public RecordCollection<RegularRelationship> RegularRelationships => new(this, static model => model.RegularRelationshipList, static record => record.Id);

    public List<RelationalSource> RelationalSourceList { get; set; } = new();
    public RecordCollection<RelationalSource> RelationalSources => new(this, static model => model.RelationalSourceList, static record => record.Id);

    public List<Relationship> RelationshipList { get; set; } = new();
    public RecordCollection<Relationship> Relationships => new(this, static model => model.RelationshipList, static record => record.Id);

    public List<RelationshipCardinality> RelationshipCardinalityList { get; set; } = new();
    public RecordCollection<RelationshipCardinality> RelationshipCardinalitys => new(this, static model => model.RelationshipCardinalityList, static record => record.Id);

    public List<RelationshipKind> RelationshipKindList { get; set; } = new();
    public RecordCollection<RelationshipKind> RelationshipKinds => new(this, static model => model.RelationshipKindList, static record => record.Id);

    public List<RigidAttributeRelationship> RigidAttributeRelationshipList { get; set; } = new();
    public RecordCollection<RigidAttributeRelationship> RigidAttributeRelationships => new(this, static model => model.RigidAttributeRelationshipList, static record => record.Id);

    public List<AnalysisRoleMap> AnalysisRoleMapList { get; set; } = new();
    public RecordCollection<AnalysisRoleMap> AnalysisRoleMaps => new(this, static model => model.AnalysisRoleMapList, static record => record.Id);

    public List<AnalysisRoleRoute> AnalysisRoleRouteList { get; set; } = new();
    public RecordCollection<AnalysisRoleRoute> AnalysisRoleRoutes => new(this, static model => model.AnalysisRoleRouteList, static record => record.Id);

    public List<AnalysisIndependentRole> AnalysisIndependentRoleList { get; set; } = new();
    public RecordCollection<AnalysisIndependentRole> AnalysisIndependentRoles => new(this, static model => model.AnalysisIndependentRoleList, static record => record.Id);

    public List<AnalysisUnresolvedRole> AnalysisUnresolvedRoleList { get; set; } = new();
    public RecordCollection<AnalysisUnresolvedRole> AnalysisUnresolvedRoles => new(this, static model => model.AnalysisUnresolvedRoleList, static record => record.Id);

    public List<AnalysisStrictReference> AnalysisStrictReferenceList { get; set; } = new();
    public RecordCollection<AnalysisStrictReference> AnalysisStrictReferences => new(this, static model => model.AnalysisStrictReferenceList, static record => record.Id);

    public List<AnalysisUnknownIntegerKey> AnalysisUnknownIntegerKeyList { get; set; } = new();
    public RecordCollection<AnalysisUnknownIntegerKey> AnalysisUnknownIntegerKeys => new(this, static model => model.AnalysisUnknownIntegerKeyList, static record => record.Id);

    public List<AnalysisUnknownTextKey> AnalysisUnknownTextKeyList { get; set; } = new();
    public RecordCollection<AnalysisUnknownTextKey> AnalysisUnknownTextKeys => new(this, static model => model.AnalysisUnknownTextKeyList, static record => record.Id);

    public List<AnalysisRoleDomain> AnalysisRoleDomainList { get; set; } = new();
    public RecordCollection<AnalysisRoleDomain> AnalysisRoleDomains => new(this, static model => model.AnalysisRoleDomainList, static record => record.Id);

    public List<RoleReading> RoleReadingList { get; set; } = new();
    public RecordCollection<RoleReading> RoleReadings => new(this, static model => model.RoleReadingList, static record => record.Id);

    public List<SelectedRoleMeasure> SelectedRoleMeasureList { get; set; } = new();
    public RecordCollection<SelectedRoleMeasure> SelectedRoleMeasures => new(this, static model => model.SelectedRoleMeasureList, static record => record.Id);

    public List<PreviousRoleMeasure> PreviousRoleMeasureList { get; set; } = new();
    public RecordCollection<PreviousRoleMeasure> PreviousRoleMeasures => new(this, static model => model.PreviousRoleMeasureList, static record => record.Id);

    public List<RoleReduction> RoleReductionList { get; set; } = new();
    public RecordCollection<RoleReduction> RoleReductions => new(this, static model => model.RoleReductionList, static record => record.Id);

    public List<TopRoleMembers> TopRoleMembersList { get; set; } = new();
    public RecordCollection<TopRoleMembers> TopRoleMemberSets => new(this, static model => model.TopRoleMembersList, static record => record.Id);


    public List<RoleMember> RoleMemberList { get; set; } = new();
    public RecordCollection<RoleMember> RoleMembers => new(this, static model => model.RoleMemberList, static record => record.Id);

    public List<RoleMemberKind> RoleMemberKindList { get; set; } = new();
    public RecordCollection<RoleMemberKind> RoleMemberKinds => new(this, static model => model.RoleMemberKindList, static record => record.Id);

    public List<SecurityRole> SecurityRoleList { get; set; } = new();
    public RecordCollection<SecurityRole> SecurityRoles => new(this, static model => model.SecurityRoleList, static record => record.Id);

    public List<SelectedPopulationOrder> SelectedPopulationOrderList { get; set; } = new();
    public RecordCollection<SelectedPopulationOrder> SelectedPopulationOrders => new(this, static model => model.SelectedPopulationOrderList, static record => record.Id);

    public List<SelectedPopulationReading> SelectedPopulationReadingList { get; set; } = new();
    public RecordCollection<SelectedPopulationReading> SelectedPopulationReadings => new(this, static model => model.SelectedPopulationReadingList, static record => record.Id);

    public List<SortByAttribute> SortByAttributeList { get; set; } = new();
    public RecordCollection<SortByAttribute> SortByAttributes => new(this, static model => model.SortByAttributeList, static record => record.Id);

    public List<Subtraction> SubtractionList { get; set; } = new();
    public RecordCollection<Subtraction> Subtractions => new(this, static model => model.SubtractionList, static record => record.Id);

    public List<SumAggregateFunction> SumAggregateFunctionList { get; set; } = new();
    public RecordCollection<SumAggregateFunction> SumAggregateFunctions => new(this, static model => model.SumAggregateFunctionList, static record => record.Id);

    public List<SumAttributeValues> SumAttributeValuesList { get; set; } = new();
    public RecordCollection<SumAttributeValues> SumAttributeValuess => new(this, static model => model.SumAttributeValuesList, static record => record.Id);

    public List<Table> TableList { get; set; } = new();
    public RecordCollection<Table> Tables => new(this, static model => model.TableList, static record => record.Id);

    public List<TableKind> TableKindList { get; set; } = new();
    public RecordCollection<TableKind> TableKinds => new(this, static model => model.TableKindList, static record => record.Id);

    public List<TablePermission> TablePermissionList { get; set; } = new();
    public RecordCollection<TablePermission> TablePermissions => new(this, static model => model.TablePermissionList, static record => record.Id);

    public List<TableTranslation> TableTranslationList { get; set; } = new();
    public RecordCollection<TableTranslation> TableTranslations => new(this, static model => model.TableTranslationList, static record => record.Id);

    public List<TreatMissingOperandsAsZero> TreatMissingOperandsAsZeroList { get; set; } = new();
    public RecordCollection<TreatMissingOperandsAsZero> TreatMissingOperandsAsZeros => new(this, static model => model.TreatMissingOperandsAsZeroList, static record => record.Id);

    public List<UnidirectionalCrossFiltering> UnidirectionalCrossFilteringList { get; set; } = new();
    public RecordCollection<UnidirectionalCrossFiltering> UnidirectionalCrossFilterings => new(this, static model => model.UnidirectionalCrossFilteringList, static record => record.Id);

    public List<UnnaturalHierarchy> UnnaturalHierarchyList { get; set; } = new();
    public RecordCollection<UnnaturalHierarchy> UnnaturalHierarchys => new(this, static model => model.UnnaturalHierarchyList, static record => record.Id);

    public List<UnspecifiedHierarchyStructure> UnspecifiedHierarchyStructureList { get; set; } = new();
    public RecordCollection<UnspecifiedHierarchyStructure> UnspecifiedHierarchyStructures => new(this, static model => model.UnspecifiedHierarchyStructureList, static record => record.Id);

    public List<UserRoleMember> UserRoleMemberList { get; set; } = new();
    public RecordCollection<UserRoleMember> UserRoleMembers => new(this, static model => model.UserRoleMemberList, static record => record.Id);

    public List<WholeCalendarPeriod> WholeCalendarPeriodList { get; set; } = new();
    public RecordCollection<WholeCalendarPeriod> WholeCalendarPeriods => new(this, static model => model.WholeCalendarPeriodList, static record => record.Id);

    public List<WindowsGroupRoleMember> WindowsGroupRoleMemberList { get; set; } = new();
    public RecordCollection<WindowsGroupRoleMember> WindowsGroupRoleMembers => new(this, static model => model.WindowsGroupRoleMemberList, static record => record.Id);

    public List<WindowsUserRoleMember> WindowsUserRoleMemberList { get; set; } = new();
    public RecordCollection<WindowsUserRoleMember> WindowsUserRoleMembers => new(this, static model => model.WindowsUserRoleMemberList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaAnalyticsModel model,
        global::System.Func<MetaAnalyticsModel, List<T>> getRecords,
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

public static partial class MetaAnalyticsInstance
{
    public static MetaAnalyticsModel Create()
    {
        var model = MetaAnalyticsModel.CreateEmpty();

        return model;
    }
}
