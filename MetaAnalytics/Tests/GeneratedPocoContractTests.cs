namespace MetaAnalytics.Tests;

public sealed class GeneratedPocoContractTests
{
    [Fact]
    public void RelationshipsExposeObjectReferences_NotPublicTransportIds()
    {
        Assert.Null(typeof(Relationship).GetProperty("Name"));
        Assert.Null(typeof(Relationship).GetProperty("Description"));
        Assert.Null(typeof(Relationship).GetProperty("FromTableId"));
        Assert.Null(typeof(Relationship).GetProperty("FromAttributeId"));
        Assert.Null(typeof(Relationship).GetProperty("ToTableId"));
        Assert.Null(typeof(Relationship).GetProperty("ToAttributeId"));
        Assert.Equal(typeof(Table), typeof(Relationship).GetProperty(nameof(Relationship.FromTable))!.PropertyType);
        Assert.Equal(typeof(MetaAnalytics.Attribute), typeof(Relationship).GetProperty(nameof(Relationship.FromAttribute))!.PropertyType);
        Assert.Equal(typeof(Table), typeof(Relationship).GetProperty(nameof(Relationship.ToTable))!.PropertyType);
        Assert.Equal(typeof(MetaAnalytics.Attribute), typeof(Relationship).GetProperty(nameof(Relationship.ToAttribute))!.PropertyType);
    }

    [Fact]
    public void NullableRelationshipsStayReferencesOnly()
    {
        Assert.Null(typeof(Relationship).GetProperty("GranularityAttributeId"));
        Assert.Equal(typeof(MetaAnalytics.Attribute), typeof(Relationship).GetProperty(nameof(Relationship.GranularityAttribute))!.PropertyType);
    }

    [Fact]
    public void CrossCuttingMembershipUsesTypedRows()
    {
        Assert.Null(typeof(PerspectiveMeasure).GetProperty("ObjectId"));
        Assert.Null(typeof(PerspectiveMeasure).GetProperty("ObjectKind"));
        Assert.Equal(typeof(Perspective), typeof(PerspectiveMeasure).GetProperty(nameof(PerspectiveMeasure.Perspective))!.PropertyType);
        Assert.Equal(typeof(Measure), typeof(PerspectiveMeasure).GetProperty(nameof(PerspectiveMeasure.Measure))!.PropertyType);
    }

    [Fact]
    public void CalculationChoicesAreReferencesToBehaviorEntities()
    {
        Assert.Null(typeof(MeasureComparison).GetProperty("Operator"));
        Assert.Null(typeof(MeasureCondition).GetProperty("Combination"));
        Assert.Null(typeof(MeasureArithmetic).GetProperty("Operation"));
        Assert.Null(typeof(CalendarMeasure).GetProperty("Result"));
        Assert.Equal(typeof(ComparisonOperator), typeof(MeasureComparison).GetProperty(nameof(MeasureComparison.ComparisonOperator))!.PropertyType);
        Assert.Equal(typeof(ConditionCombination), typeof(MeasureCondition).GetProperty(nameof(MeasureCondition.ConditionCombination))!.PropertyType);
        Assert.Equal(typeof(ArithmeticOperation), typeof(MeasureArithmetic).GetProperty(nameof(MeasureArithmetic.ArithmeticOperation))!.PropertyType);
        Assert.Equal(typeof(CalendarResult), typeof(CalendarMeasure).GetProperty(nameof(CalendarMeasure.CalendarResult))!.PropertyType);

        var choices = MetaAnalyticsInstance.Create();
        Assert.Same(choices.ComparisonOperators["Equal"], Assert.Single(choices.NumericEqualityList).ComparisonOperator);
        Assert.Same(choices.ConditionCombinations["All"], Assert.Single(choices.AllClausesList).ConditionCombination);
    }

    [Fact]
    public void RelationshipChoicesExposeConcreteVariants()
    {
        Assert.Null(typeof(HierarchyKind).GetProperty("Name"));
        Assert.Null(typeof(RelationshipKind).GetProperty("Name"));
        Assert.Null(typeof(RelationshipCardinality).GetProperty("Name"));
        Assert.Null(typeof(CrossFilterDirection).GetProperty("Name"));

        var choices = MetaAnalyticsInstance.Create();
        Assert.Same(choices.HierarchyKinds["Natural"], Assert.Single(choices.NaturalHierarchyList).HierarchyKind);
        Assert.Same(choices.RelationshipKinds["Regular"], Assert.Single(choices.RegularRelationshipList).RelationshipKind);
        Assert.Same(choices.RelationshipCardinalitys["ManyToOne"],
            Assert.Single(choices.ManyToOneCardinalityList).RelationshipCardinality);
        Assert.Contains(choices.UnidirectionalCrossFilteringList,
            variant => ReferenceEquals(variant.CrossFilterDirection, choices.CrossFilterDirections["Single"]));
    }
}
