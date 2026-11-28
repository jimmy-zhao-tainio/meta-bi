#nullable enable
using System;
using System.Collections.Generic;

namespace MetaDataWarehouse;

public sealed partial class AccumulatingSnapshotFact
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Fact Fact { get; set; } = null!;
}

public sealed partial class AccumulatingSnapshotMilestone
{
    public string Id { get; set; } = null!;
    public string DateRoleName { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public AccumulatingSnapshotFact AccumulatingSnapshotFact { get; set; } = null!;
}

public sealed partial class AggregateFact
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Fact AggregatedFact { get; set; } = null!;
    public Fact SourceFact { get; set; } = null!;
}

public sealed partial class BridgeParticipant
{
    public string Id { get; set; } = null!;
    public string? IsRequired { get; set; }
    public string Ordinal { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public BridgeTable BridgeTable { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class BridgeTable
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
}

public sealed partial class BridgeWeight
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public BridgeTable BridgeTable { get; set; } = null!;
}

public sealed partial class ConformedDimension
{
    public string Id { get; set; } = null!;
    public string ConformanceName { get; set; } = null!;
    public string? Description { get; set; }
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class DegenerateDimension
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Fact Fact { get; set; } = null!;
}

public sealed partial class Dimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
}

public sealed partial class DimensionAttribute
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string? IsNullable { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class DimensionBusinessKey
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class DimensionBusinessKeyPart
{
    public string Id { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
    public DimensionBusinessKey DimensionBusinessKey { get; set; } = null!;
}

public sealed partial class DimensionHierarchy
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class DimensionHierarchyLevel
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
    public DimensionHierarchy DimensionHierarchy { get; set; } = null!;
}

public sealed partial class Fact
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
}

public sealed partial class FactBridge
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Ordinal { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public BridgeTable BridgeTable { get; set; } = null!;
    public Fact Fact { get; set; } = null!;
}

public sealed partial class FactDimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? IsRequired { get; set; }
    public string Ordinal { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public Dimension Dimension { get; set; } = null!;
    public Fact Fact { get; set; } = null!;
}

public sealed partial class FactGrain
{
    public string Id { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Fact Fact { get; set; } = null!;
}

public sealed partial class FactlessFact
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Fact Fact { get; set; } = null!;
}

public sealed partial class FactMeasure
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string? Description { get; set; }
    public string? IsNullable { get; set; }
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public Fact Fact { get; set; } = null!;
}

public sealed partial class JunkDimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class JunkDimensionComponent
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Ordinal { get; set; } = null!;
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
    public JunkDimension JunkDimension { get; set; } = null!;
}

public sealed partial class MiniDimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? RoleName { get; set; }
    public Dimension ProfileDimension { get; set; } = null!;
    public Dimension SourceDimension { get; set; } = null!;
}

public sealed partial class OutriggerDimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? IsRequired { get; set; }
    public string Ordinal { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public Dimension ChildDimension { get; set; } = null!;
    public Dimension ParentDimension { get; set; } = null!;
}

public sealed partial class PeriodicSnapshotFact
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string PeriodName { get; set; } = null!;
    public Fact Fact { get; set; } = null!;
}

public sealed partial class SlowlyChangingDimension
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? Name { get; set; }
    public Dimension Dimension { get; set; } = null!;
}

public sealed partial class TransactionFact
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public Fact Fact { get; set; } = null!;
}

public sealed partial class Type1DimensionAttribute
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
    public SlowlyChangingDimension SlowlyChangingDimension { get; set; } = null!;
}

public sealed partial class Type2DimensionAttribute
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public DimensionAttribute DimensionAttribute { get; set; } = null!;
    public SlowlyChangingDimension SlowlyChangingDimension { get; set; } = null!;
}

public sealed partial class Warehouse
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class MetaDataWarehouseModel
{
    public static MetaDataWarehouseModel CreateEmpty() => new();

    public List<AccumulatingSnapshotFact> AccumulatingSnapshotFactList { get; set; } = new();
    public RecordCollection<AccumulatingSnapshotFact> AccumulatingSnapshotFacts => new(this, static model => model.AccumulatingSnapshotFactList, static record => record.Id);

    public List<AccumulatingSnapshotMilestone> AccumulatingSnapshotMilestoneList { get; set; } = new();
    public RecordCollection<AccumulatingSnapshotMilestone> AccumulatingSnapshotMilestones => new(this, static model => model.AccumulatingSnapshotMilestoneList, static record => record.Id);

    public List<AggregateFact> AggregateFactList { get; set; } = new();
    public RecordCollection<AggregateFact> AggregateFacts => new(this, static model => model.AggregateFactList, static record => record.Id);

    public List<BridgeParticipant> BridgeParticipantList { get; set; } = new();
    public RecordCollection<BridgeParticipant> BridgeParticipants => new(this, static model => model.BridgeParticipantList, static record => record.Id);

    public List<BridgeTable> BridgeTableList { get; set; } = new();
    public RecordCollection<BridgeTable> BridgeTables => new(this, static model => model.BridgeTableList, static record => record.Id);

    public List<BridgeWeight> BridgeWeightList { get; set; } = new();
    public RecordCollection<BridgeWeight> BridgeWeights => new(this, static model => model.BridgeWeightList, static record => record.Id);

    public List<ConformedDimension> ConformedDimensionList { get; set; } = new();
    public RecordCollection<ConformedDimension> ConformedDimensions => new(this, static model => model.ConformedDimensionList, static record => record.Id);

    public List<DegenerateDimension> DegenerateDimensionList { get; set; } = new();
    public RecordCollection<DegenerateDimension> DegenerateDimensions => new(this, static model => model.DegenerateDimensionList, static record => record.Id);

    public List<Dimension> DimensionList { get; set; } = new();
    public RecordCollection<Dimension> Dimensions => new(this, static model => model.DimensionList, static record => record.Id);

    public List<DimensionAttribute> DimensionAttributeList { get; set; } = new();
    public RecordCollection<DimensionAttribute> DimensionAttributes => new(this, static model => model.DimensionAttributeList, static record => record.Id);

    public List<DimensionBusinessKey> DimensionBusinessKeyList { get; set; } = new();
    public RecordCollection<DimensionBusinessKey> DimensionBusinessKeys => new(this, static model => model.DimensionBusinessKeyList, static record => record.Id);

    public List<DimensionBusinessKeyPart> DimensionBusinessKeyPartList { get; set; } = new();
    public RecordCollection<DimensionBusinessKeyPart> DimensionBusinessKeyParts => new(this, static model => model.DimensionBusinessKeyPartList, static record => record.Id);

    public List<DimensionHierarchy> DimensionHierarchyList { get; set; } = new();
    public RecordCollection<DimensionHierarchy> DimensionHierarchys => new(this, static model => model.DimensionHierarchyList, static record => record.Id);

    public List<DimensionHierarchyLevel> DimensionHierarchyLevelList { get; set; } = new();
    public RecordCollection<DimensionHierarchyLevel> DimensionHierarchyLevels => new(this, static model => model.DimensionHierarchyLevelList, static record => record.Id);

    public List<Fact> FactList { get; set; } = new();
    public RecordCollection<Fact> Facts => new(this, static model => model.FactList, static record => record.Id);

    public List<FactBridge> FactBridgeList { get; set; } = new();
    public RecordCollection<FactBridge> FactBridges => new(this, static model => model.FactBridgeList, static record => record.Id);

    public List<FactDimension> FactDimensionList { get; set; } = new();
    public RecordCollection<FactDimension> FactDimensions => new(this, static model => model.FactDimensionList, static record => record.Id);

    public List<FactGrain> FactGrainList { get; set; } = new();
    public RecordCollection<FactGrain> FactGrains => new(this, static model => model.FactGrainList, static record => record.Id);

    public List<FactlessFact> FactlessFactList { get; set; } = new();
    public RecordCollection<FactlessFact> FactlessFacts => new(this, static model => model.FactlessFactList, static record => record.Id);

    public List<FactMeasure> FactMeasureList { get; set; } = new();
    public RecordCollection<FactMeasure> FactMeasures => new(this, static model => model.FactMeasureList, static record => record.Id);

    public List<JunkDimension> JunkDimensionList { get; set; } = new();
    public RecordCollection<JunkDimension> JunkDimensions => new(this, static model => model.JunkDimensionList, static record => record.Id);

    public List<JunkDimensionComponent> JunkDimensionComponentList { get; set; } = new();
    public RecordCollection<JunkDimensionComponent> JunkDimensionComponents => new(this, static model => model.JunkDimensionComponentList, static record => record.Id);

    public List<MiniDimension> MiniDimensionList { get; set; } = new();
    public RecordCollection<MiniDimension> MiniDimensions => new(this, static model => model.MiniDimensionList, static record => record.Id);

    public List<OutriggerDimension> OutriggerDimensionList { get; set; } = new();
    public RecordCollection<OutriggerDimension> OutriggerDimensions => new(this, static model => model.OutriggerDimensionList, static record => record.Id);

    public List<PeriodicSnapshotFact> PeriodicSnapshotFactList { get; set; } = new();
    public RecordCollection<PeriodicSnapshotFact> PeriodicSnapshotFacts => new(this, static model => model.PeriodicSnapshotFactList, static record => record.Id);

    public List<SlowlyChangingDimension> SlowlyChangingDimensionList { get; set; } = new();
    public RecordCollection<SlowlyChangingDimension> SlowlyChangingDimensions => new(this, static model => model.SlowlyChangingDimensionList, static record => record.Id);

    public List<TransactionFact> TransactionFactList { get; set; } = new();
    public RecordCollection<TransactionFact> TransactionFacts => new(this, static model => model.TransactionFactList, static record => record.Id);

    public List<Type1DimensionAttribute> Type1DimensionAttributeList { get; set; } = new();
    public RecordCollection<Type1DimensionAttribute> Type1DimensionAttributes => new(this, static model => model.Type1DimensionAttributeList, static record => record.Id);

    public List<Type2DimensionAttribute> Type2DimensionAttributeList { get; set; } = new();
    public RecordCollection<Type2DimensionAttribute> Type2DimensionAttributes => new(this, static model => model.Type2DimensionAttributeList, static record => record.Id);

    public List<Warehouse> WarehouseList { get; set; } = new();
    public RecordCollection<Warehouse> Warehouses => new(this, static model => model.WarehouseList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaDataWarehouseModel model,
        global::System.Func<MetaDataWarehouseModel, List<T>> getRecords,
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

public static partial class MetaDataWarehouseInstance
{
    public static MetaDataWarehouseModel Create()
    {
        var model = MetaDataWarehouseModel.CreateEmpty();

        return model;
    }
}
