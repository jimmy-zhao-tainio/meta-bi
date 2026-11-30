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

    public List<RoleMember> RoleMemberList { get; set; } = new();
    public RecordCollection<RoleMember> RoleMembers => new(this, static model => model.RoleMemberList, static record => record.Id);

    public List<RoleMemberKind> RoleMemberKindList { get; set; } = new();
    public RecordCollection<RoleMemberKind> RoleMemberKinds => new(this, static model => model.RoleMemberKindList, static record => record.Id);

    public List<SecurityRole> SecurityRoleList { get; set; } = new();
    public RecordCollection<SecurityRole> SecurityRoles => new(this, static model => model.SecurityRoleList, static record => record.Id);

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

public static partial class MetaAnalyticsInstance
{
    public static MetaAnalyticsModel Create()
    {
        var model = MetaAnalyticsModel.CreateEmpty();

        model.Additions.Add(new()
        {
            Id = "Add"
        });

        model.AdministerModels.Add(new()
        {
            Id = "Admin"
        });

        model.AllClausess.Add(new()
        {
            Id = "All"
        });

        model.AllowCubeReads.Add(new()
        {
            Id = "Allowed"
        });

        model.AnyClauses.Add(new()
        {
            Id = "Any"
        });

        model.ArithmeticOperations.Add(new()
        {
            Id = "Add"
        });

        model.ArithmeticOperations.Add(new()
        {
            Id = "Multiply"
        });

        model.ArithmeticOperations.Add(new()
        {
            Id = "Subtract"
        });

        model.AttributeKinds.Add(new()
        {
            Id = "Key"
        });

        model.AttributeKinds.Add(new()
        {
            Id = "Parent"
        });

        model.AttributeKinds.Add(new()
        {
            Id = "Regular"
        });

        model.AttributeRelationshipTypes.Add(new()
        {
            Id = "Flexible"
        });

        model.AttributeRelationshipTypes.Add(new()
        {
            Id = "Rigid"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "Average"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "Count"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "Default"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "DistinctCount"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "Max"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "Min"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "None"
        });

        model.AttributeSummarizations.Add(new()
        {
            Id = "Sum"
        });

        model.AutomaticCrossFilterings.Add(new()
        {
            Id = "Automatic"
        });

        model.AverageAttributeValuess.Add(new()
        {
            Id = "Average"
        });

        model.BidirectionalCrossFilterings.Add(new()
        {
            Id = "Both"
        });

        model.BidirectionalCrossFilterings.Add(new()
        {
            Id = "BothDirections"
        });

        model.CalendarDaySelections.Add(new()
        {
            Id = "CorrespondingDay"
        });

        model.CalendarDaySelections.Add(new()
        {
            Id = "WholePeriod"
        });

        model.CalendarResults.Add(new()
        {
            Id = "FirstDay"
        });

        model.CalendarResults.Add(new()
        {
            Id = "FirstPresent"
        });

        model.CalendarResults.Add(new()
        {
            Id = "LastDay"
        });

        model.CalendarResults.Add(new()
        {
            Id = "LastPresent"
        });

        model.CalendarResults.Add(new()
        {
            Id = "Total"
        });

        model.CalendarTotals.Add(new()
        {
            Id = "Total"
        });

        model.ComparisonOperators.Add(new()
        {
            Id = "Equal"
        });

        model.ComparisonOperators.Add(new()
        {
            Id = "GreaterOrEqual"
        });

        model.ComparisonOperators.Add(new()
        {
            Id = "GreaterThan"
        });

        model.ComparisonOperators.Add(new()
        {
            Id = "LessOrEqual"
        });

        model.ComparisonOperators.Add(new()
        {
            Id = "LessThan"
        });

        model.ComparisonOperators.Add(new()
        {
            Id = "NotEqual"
        });

        model.ConditionCombinations.Add(new()
        {
            Id = "All"
        });

        model.ConditionCombinations.Add(new()
        {
            Id = "Any"
        });

        model.CorrespondingCalendarDays.Add(new()
        {
            Id = "CorrespondingDay"
        });

        model.CountAttributeValuess.Add(new()
        {
            Id = "Count"
        });

        model.CountDistinctAttributeValuess.Add(new()
        {
            Id = "DistinctCount"
        });

        model.CrossFilterDirections.Add(new()
        {
            Id = "Automatic"
        });

        model.CrossFilterDirections.Add(new()
        {
            Id = "Both"
        });

        model.CrossFilterDirections.Add(new()
        {
            Id = "BothDirections"
        });

        model.CrossFilterDirections.Add(new()
        {
            Id = "OneDirection"
        });

        model.CrossFilterDirections.Add(new()
        {
            Id = "Single"
        });

        model.DataCategorys.Add(new()
        {
            Id = "Customers",
            Name = "Customers"
        });

        model.DataCategorys.Add(new()
        {
            Id = "Geography",
            Name = "Geography"
        });

        model.DataCategorys.Add(new()
        {
            Id = "Organization",
            Name = "Organization"
        });

        model.DataCategorys.Add(new()
        {
            Id = "People",
            Name = "People"
        });

        model.DataCategorys.Add(new()
        {
            Id = "Products",
            Name = "Products"
        });

        model.DataCategorys.Add(new()
        {
            Id = "Quantitative",
            Name = "Quantitative"
        });

        model.DataCategorys.Add(new()
        {
            Id = "Time",
            Name = "Time"
        });

        model.DataMiningRelationships.Add(new()
        {
            Id = "DataMining"
        });

        model.DataProviders.Add(new()
        {
            Id = "SQL Server",
            Name = "SQL Server"
        });

        model.DataProviders.Add(new()
        {
            Id = "SqlServer",
            Name = "SqlServer"
        });

        model.DataSourceKinds.Add(new()
        {
            Id = "Relational"
        });

        model.DefaultAttributeSummarys.Add(new()
        {
            Id = "Default"
        });

        model.DenyMetadataAccesss.Add(new()
        {
            Id = "None"
        });

        model.DenyModelAccesss.Add(new()
        {
            Id = "None"
        });

        model.DimensionTables.Add(new()
        {
            Id = "Dimension"
        });

        model.DoNotSummarizeAttributes.Add(new()
        {
            Id = "None"
        });

        model.ExplicitFilterPaths.Add(new()
        {
            Id = "explicit"
        });

        model.FactRelationships.Add(new()
        {
            Id = "Fact"
        });

        model.FactTables.Add(new()
        {
            Id = "Fact"
        });

        model.FirstCalendarDays.Add(new()
        {
            Id = "FirstDay"
        });

        model.FirstPresentCalendarObservations.Add(new()
        {
            Id = "FirstPresent"
        });

        model.FlexibleAttributeRelationships.Add(new()
        {
            Id = "Flexible"
        });

        model.GroupRoleMembers.Add(new()
        {
            Id = "Group"
        });

        model.HierarchyKinds.Add(new()
        {
            Id = "Natural"
        });

        model.HierarchyKinds.Add(new()
        {
            Id = "Unknown"
        });

        model.HierarchyKinds.Add(new()
        {
            Id = "Unnatural"
        });

        model.InheritMetadataAccesss.Add(new()
        {
            Id = "Default"
        });

        model.KeyAttributes.Add(new()
        {
            Id = "Key"
        });

        model.LastCalendarDays.Add(new()
        {
            Id = "LastDay"
        });

        model.LastPresentCalendarObservations.Add(new()
        {
            Id = "LastPresent"
        });

        model.ManyToManyCardinalitys.Add(new()
        {
            Id = "ManyToMany"
        });

        model.ManyToManyRelationships.Add(new()
        {
            Id = "ManyToMany"
        });

        model.ManyToOneCardinalitys.Add(new()
        {
            Id = "ManyToOne"
        });

        model.MaximumAttributeValues.Add(new()
        {
            Id = "Max"
        });

        model.MetadataPermissions.Add(new()
        {
            Id = "Default"
        });

        model.MetadataPermissions.Add(new()
        {
            Id = "None"
        });

        model.MetadataPermissions.Add(new()
        {
            Id = "Read"
        });

        model.MinimumAttributeValues.Add(new()
        {
            Id = "Min"
        });

        model.MissingOperandPolicys.Add(new()
        {
            Id = "Propagate"
        });

        model.MissingOperandPolicys.Add(new()
        {
            Id = "TreatAsZero"
        });

        model.MissingValues.Add(new()
        {
            Id = "Missing"
        });

        model.ModelPermissions.Add(new()
        {
            Id = "Admin"
        });

        model.ModelPermissions.Add(new()
        {
            Id = "Allowed"
        });

        model.ModelPermissions.Add(new()
        {
            Id = "None"
        });

        model.ModelPermissions.Add(new()
        {
            Id = "Read"
        });

        model.ModelPermissions.Add(new()
        {
            Id = "ReadRefresh"
        });

        model.ModelPermissions.Add(new()
        {
            Id = "Refresh"
        });

        model.Multiplications.Add(new()
        {
            Id = "Multiply"
        });

        model.NaturalHierarchys.Add(new()
        {
            Id = "Natural"
        });

        model.NumericEqualitys.Add(new()
        {
            Id = "Equal"
        });

        model.NumericGreaterOrEquals.Add(new()
        {
            Id = "GreaterOrEqual"
        });

        model.NumericGreaterThans.Add(new()
        {
            Id = "GreaterThan"
        });

        model.NumericInequalitys.Add(new()
        {
            Id = "NotEqual"
        });

        model.NumericLessOrEquals.Add(new()
        {
            Id = "LessOrEqual"
        });

        model.NumericLessThans.Add(new()
        {
            Id = "LessThan"
        });

        model.OneToManyCardinalitys.Add(new()
        {
            Id = "OneToMany"
        });

        model.OneToOneCardinalitys.Add(new()
        {
            Id = "OneToOne"
        });

        model.ParentAttributes.Add(new()
        {
            Id = "Parent"
        });

        model.PresenceExpectations.Add(new()
        {
            Id = "Missing"
        });

        model.PresenceExpectations.Add(new()
        {
            Id = "Present"
        });

        model.PresentValues.Add(new()
        {
            Id = "Present"
        });

        model.PropagateMissingOperandss.Add(new()
        {
            Id = "Propagate"
        });

        model.ReadAndRefreshModels.Add(new()
        {
            Id = "ReadRefresh"
        });

        model.ReadMetadatas.Add(new()
        {
            Id = "Read"
        });

        model.ReadModels.Add(new()
        {
            Id = "Read"
        });

        model.ReferencedRelationships.Add(new()
        {
            Id = "Referenced"
        });

        model.ReferentialIntegrityGuarantees.Add(new()
        {
            Id = "guaranteed"
        });

        model.RefreshModels.Add(new()
        {
            Id = "Refresh"
        });

        model.RegularAttributes.Add(new()
        {
            Id = "Regular"
        });

        model.RegularRelationships.Add(new()
        {
            Id = "Regular"
        });

        model.RelationalSources.Add(new()
        {
            Id = "Relational"
        });

        model.RelationshipCardinalitys.Add(new()
        {
            Id = "ManyToMany"
        });

        model.RelationshipCardinalitys.Add(new()
        {
            Id = "ManyToOne"
        });

        model.RelationshipCardinalitys.Add(new()
        {
            Id = "OneToMany"
        });

        model.RelationshipCardinalitys.Add(new()
        {
            Id = "OneToOne"
        });

        model.RelationshipKinds.Add(new()
        {
            Id = "DataMining"
        });

        model.RelationshipKinds.Add(new()
        {
            Id = "Fact"
        });

        model.RelationshipKinds.Add(new()
        {
            Id = "ManyToMany"
        });

        model.RelationshipKinds.Add(new()
        {
            Id = "Referenced"
        });

        model.RelationshipKinds.Add(new()
        {
            Id = "Regular"
        });

        model.RigidAttributeRelationships.Add(new()
        {
            Id = "Rigid"
        });

        model.RoleMemberKinds.Add(new()
        {
            Id = "Group"
        });

        model.RoleMemberKinds.Add(new()
        {
            Id = "User"
        });

        model.RoleMemberKinds.Add(new()
        {
            Id = "WindowsGroup"
        });

        model.RoleMemberKinds.Add(new()
        {
            Id = "WindowsUser"
        });

        model.Subtractions.Add(new()
        {
            Id = "Subtract"
        });

        model.SumAttributeValuess.Add(new()
        {
            Id = "Sum"
        });

        model.TableKinds.Add(new()
        {
            Id = "Dimension"
        });

        model.TableKinds.Add(new()
        {
            Id = "Fact"
        });

        model.TreatMissingOperandsAsZeros.Add(new()
        {
            Id = "TreatAsZero"
        });

        model.UnidirectionalCrossFilterings.Add(new()
        {
            Id = "OneDirection"
        });

        model.UnidirectionalCrossFilterings.Add(new()
        {
            Id = "Single"
        });

        model.UnnaturalHierarchys.Add(new()
        {
            Id = "Unnatural"
        });

        model.UnspecifiedHierarchyStructures.Add(new()
        {
            Id = "Unknown"
        });

        model.UserRoleMembers.Add(new()
        {
            Id = "User"
        });

        model.WholeCalendarPeriods.Add(new()
        {
            Id = "WholePeriod"
        });

        model.WindowsGroupRoleMembers.Add(new()
        {
            Id = "WindowsGroup"
        });

        model.WindowsUserRoleMembers.Add(new()
        {
            Id = "WindowsUser"
        });

        model.Additions["Add"].ArithmeticOperation = model.ArithmeticOperations["Add"];
        model.AdministerModels["Admin"].ModelPermission = model.ModelPermissions["Admin"];
        model.AllClausess["All"].ConditionCombination = model.ConditionCombinations["All"];
        model.AllowCubeReads["Allowed"].ModelPermission = model.ModelPermissions["Allowed"];
        model.AnyClauses["Any"].ConditionCombination = model.ConditionCombinations["Any"];
        model.AutomaticCrossFilterings["Automatic"].CrossFilterDirection = model.CrossFilterDirections["Automatic"];
        model.AverageAttributeValuess["Average"].AttributeSummarization = model.AttributeSummarizations["Average"];
        model.BidirectionalCrossFilterings["Both"].CrossFilterDirection = model.CrossFilterDirections["Both"];
        model.BidirectionalCrossFilterings["BothDirections"].CrossFilterDirection = model.CrossFilterDirections["BothDirections"];
        model.CalendarTotals["Total"].CalendarResult = model.CalendarResults["Total"];
        model.CorrespondingCalendarDays["CorrespondingDay"].CalendarDaySelection = model.CalendarDaySelections["CorrespondingDay"];
        model.CountAttributeValuess["Count"].AttributeSummarization = model.AttributeSummarizations["Count"];
        model.CountDistinctAttributeValuess["DistinctCount"].AttributeSummarization = model.AttributeSummarizations["DistinctCount"];
        model.DataMiningRelationships["DataMining"].RelationshipKind = model.RelationshipKinds["DataMining"];
        model.DefaultAttributeSummarys["Default"].AttributeSummarization = model.AttributeSummarizations["Default"];
        model.DenyMetadataAccesss["None"].MetadataPermission = model.MetadataPermissions["None"];
        model.DenyModelAccesss["None"].ModelPermission = model.ModelPermissions["None"];
        model.DimensionTables["Dimension"].TableKind = model.TableKinds["Dimension"];
        model.DoNotSummarizeAttributes["None"].AttributeSummarization = model.AttributeSummarizations["None"];
        model.FactRelationships["Fact"].RelationshipKind = model.RelationshipKinds["Fact"];
        model.FactTables["Fact"].TableKind = model.TableKinds["Fact"];
        model.FirstCalendarDays["FirstDay"].CalendarResult = model.CalendarResults["FirstDay"];
        model.FirstPresentCalendarObservations["FirstPresent"].CalendarResult = model.CalendarResults["FirstPresent"];
        model.FlexibleAttributeRelationships["Flexible"].AttributeRelationshipType = model.AttributeRelationshipTypes["Flexible"];
        model.GroupRoleMembers["Group"].RoleMemberKind = model.RoleMemberKinds["Group"];
        model.InheritMetadataAccesss["Default"].MetadataPermission = model.MetadataPermissions["Default"];
        model.KeyAttributes["Key"].AttributeKind = model.AttributeKinds["Key"];
        model.LastCalendarDays["LastDay"].CalendarResult = model.CalendarResults["LastDay"];
        model.LastPresentCalendarObservations["LastPresent"].CalendarResult = model.CalendarResults["LastPresent"];
        model.ManyToManyCardinalitys["ManyToMany"].RelationshipCardinality = model.RelationshipCardinalitys["ManyToMany"];
        model.ManyToManyRelationships["ManyToMany"].RelationshipKind = model.RelationshipKinds["ManyToMany"];
        model.ManyToOneCardinalitys["ManyToOne"].RelationshipCardinality = model.RelationshipCardinalitys["ManyToOne"];
        model.MaximumAttributeValues["Max"].AttributeSummarization = model.AttributeSummarizations["Max"];
        model.MinimumAttributeValues["Min"].AttributeSummarization = model.AttributeSummarizations["Min"];
        model.MissingValues["Missing"].PresenceExpectation = model.PresenceExpectations["Missing"];
        model.Multiplications["Multiply"].ArithmeticOperation = model.ArithmeticOperations["Multiply"];
        model.NaturalHierarchys["Natural"].HierarchyKind = model.HierarchyKinds["Natural"];
        model.NumericEqualitys["Equal"].ComparisonOperator = model.ComparisonOperators["Equal"];
        model.NumericGreaterOrEquals["GreaterOrEqual"].ComparisonOperator = model.ComparisonOperators["GreaterOrEqual"];
        model.NumericGreaterThans["GreaterThan"].ComparisonOperator = model.ComparisonOperators["GreaterThan"];
        model.NumericInequalitys["NotEqual"].ComparisonOperator = model.ComparisonOperators["NotEqual"];
        model.NumericLessOrEquals["LessOrEqual"].ComparisonOperator = model.ComparisonOperators["LessOrEqual"];
        model.NumericLessThans["LessThan"].ComparisonOperator = model.ComparisonOperators["LessThan"];
        model.OneToManyCardinalitys["OneToMany"].RelationshipCardinality = model.RelationshipCardinalitys["OneToMany"];
        model.OneToOneCardinalitys["OneToOne"].RelationshipCardinality = model.RelationshipCardinalitys["OneToOne"];
        model.ParentAttributes["Parent"].AttributeKind = model.AttributeKinds["Parent"];
        model.PresentValues["Present"].PresenceExpectation = model.PresenceExpectations["Present"];
        model.PropagateMissingOperandss["Propagate"].MissingOperandPolicy = model.MissingOperandPolicys["Propagate"];
        model.ReadAndRefreshModels["ReadRefresh"].ModelPermission = model.ModelPermissions["ReadRefresh"];
        model.ReadMetadatas["Read"].MetadataPermission = model.MetadataPermissions["Read"];
        model.ReadModels["Read"].ModelPermission = model.ModelPermissions["Read"];
        model.ReferencedRelationships["Referenced"].RelationshipKind = model.RelationshipKinds["Referenced"];
        model.RefreshModels["Refresh"].ModelPermission = model.ModelPermissions["Refresh"];
        model.RegularAttributes["Regular"].AttributeKind = model.AttributeKinds["Regular"];
        model.RegularRelationships["Regular"].RelationshipKind = model.RelationshipKinds["Regular"];
        model.RelationalSources["Relational"].DataSourceKind = model.DataSourceKinds["Relational"];
        model.RigidAttributeRelationships["Rigid"].AttributeRelationshipType = model.AttributeRelationshipTypes["Rigid"];
        model.Subtractions["Subtract"].ArithmeticOperation = model.ArithmeticOperations["Subtract"];
        model.SumAttributeValuess["Sum"].AttributeSummarization = model.AttributeSummarizations["Sum"];
        model.TreatMissingOperandsAsZeros["TreatAsZero"].MissingOperandPolicy = model.MissingOperandPolicys["TreatAsZero"];
        model.UnidirectionalCrossFilterings["OneDirection"].CrossFilterDirection = model.CrossFilterDirections["OneDirection"];
        model.UnidirectionalCrossFilterings["Single"].CrossFilterDirection = model.CrossFilterDirections["Single"];
        model.UnnaturalHierarchys["Unnatural"].HierarchyKind = model.HierarchyKinds["Unnatural"];
        model.UnspecifiedHierarchyStructures["Unknown"].HierarchyKind = model.HierarchyKinds["Unknown"];
        model.UserRoleMembers["User"].RoleMemberKind = model.RoleMemberKinds["User"];
        model.WholeCalendarPeriods["WholePeriod"].CalendarDaySelection = model.CalendarDaySelections["WholePeriod"];
        model.WindowsGroupRoleMembers["WindowsGroup"].RoleMemberKind = model.RoleMemberKinds["WindowsGroup"];
        model.WindowsUserRoleMembers["WindowsUser"].RoleMemberKind = model.RoleMemberKinds["WindowsUser"];
        return model;
    }
}
