#nullable enable
using System;
using System.Collections.Generic;

namespace MetaBusinessDataVault;

public sealed partial class BusinessBridge
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public BusinessHub BusinessHub { get; set; } = null!;
}

public sealed partial class BusinessBridgeTraversal
{
    public string Id { get; set; } = null!;
    public BusinessBridge BusinessBridge { get; set; } = null!;
    public BusinessBridgeTraversal? PreviousTraversal { get; set; }
    public BusinessLinkRole SourceRole { get; set; } = null!;
    public BusinessLinkRole TargetRole { get; set; } = null!;
}

public sealed partial class BusinessHierarchicalLink
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public BusinessHub ChildHub { get; set; } = null!;
    public BusinessHub ParentHub { get; set; } = null!;
}

public sealed partial class BusinessHierarchicalLinkSatellite
{
    public string Id { get; set; } = null!;
    public BusinessHierarchicalLink BusinessHierarchicalLink { get; set; } = null!;
    public BusinessSatellite BusinessSatellite { get; set; } = null!;
}

public sealed partial class BusinessHub
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class BusinessHubKeyPart
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public BusinessHub BusinessHub { get; set; } = null!;
    public BusinessHubKeyPart? PreviousKeyPart { get; set; }
}

public sealed partial class BusinessHubKeyPartDataTypeDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public BusinessHubKeyPart BusinessHubKeyPart { get; set; } = null!;
}

public sealed partial class BusinessHubSatellite
{
    public string Id { get; set; } = null!;
    public BusinessHub BusinessHub { get; set; } = null!;
    public BusinessSatellite BusinessSatellite { get; set; } = null!;
}

public sealed partial class BusinessLink
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class BusinessLinkRole
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public BusinessHub BusinessHub { get; set; } = null!;
    public BusinessLink BusinessLink { get; set; } = null!;
}

public sealed partial class BusinessLinkSatellite
{
    public string Id { get; set; } = null!;
    public BusinessLink BusinessLink { get; set; } = null!;
    public BusinessSatellite BusinessSatellite { get; set; } = null!;
}

public sealed partial class BusinessPointInTime
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public BusinessHub BusinessHub { get; set; } = null!;
}

public sealed partial class BusinessPointInTimeHubSatellite
{
    public string Id { get; set; } = null!;
    public BusinessHubSatellite BusinessHubSatellite { get; set; } = null!;
    public BusinessPointInTime BusinessPointInTime { get; set; } = null!;
}

public sealed partial class BusinessPointInTimeLinkSatellite
{
    public string Id { get; set; } = null!;
    public BusinessLinkSatellite BusinessLinkSatellite { get; set; } = null!;
    public BusinessPointInTime BusinessPointInTime { get; set; } = null!;
}

public sealed partial class BusinessPointInTimeStamp
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public BusinessPointInTime BusinessPointInTime { get; set; } = null!;
}

public sealed partial class BusinessPointInTimeStampDataTypeDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public BusinessPointInTimeStamp BusinessPointInTimeStamp { get; set; } = null!;
}

public sealed partial class BusinessReference
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class BusinessReferenceKeyPart
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public BusinessReference BusinessReference { get; set; } = null!;
    public BusinessReferenceKeyPart? PreviousKeyPart { get; set; }
}

public sealed partial class BusinessReferenceKeyPartDataTypeDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public BusinessReferenceKeyPart BusinessReferenceKeyPart { get; set; } = null!;
}

public sealed partial class BusinessReferenceSatellite
{
    public string Id { get; set; } = null!;
    public BusinessReference BusinessReference { get; set; } = null!;
    public BusinessSatellite BusinessSatellite { get; set; } = null!;
}

public sealed partial class BusinessSameAsLink
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public BusinessHub EquivalentHub { get; set; } = null!;
    public BusinessHub PrimaryHub { get; set; } = null!;
}

public sealed partial class BusinessSameAsLinkSatellite
{
    public string Id { get; set; } = null!;
    public BusinessSameAsLink BusinessSameAsLink { get; set; } = null!;
    public BusinessSatellite BusinessSatellite { get; set; } = null!;
}

public sealed partial class BusinessSatellite
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class BusinessSatelliteAttribute
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public BusinessSatellite BusinessSatellite { get; set; } = null!;
}

public sealed partial class BusinessSatelliteAttributeDataTypeDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public BusinessSatelliteAttribute BusinessSatelliteAttribute { get; set; } = null!;
}

public sealed partial class MetaBusinessDataVaultModel
{
    public static MetaBusinessDataVaultModel CreateEmpty() => new();

    public List<BusinessBridge> BusinessBridgeList { get; set; } = new();
    public RecordCollection<BusinessBridge> BusinessBridges => new(this, static model => model.BusinessBridgeList, static record => record.Id);

    public List<BusinessBridgeTraversal> BusinessBridgeTraversalList { get; set; } = new();
    public RecordCollection<BusinessBridgeTraversal> BusinessBridgeTraversals => new(this, static model => model.BusinessBridgeTraversalList, static record => record.Id);

    public List<BusinessHierarchicalLink> BusinessHierarchicalLinkList { get; set; } = new();
    public RecordCollection<BusinessHierarchicalLink> BusinessHierarchicalLinks => new(this, static model => model.BusinessHierarchicalLinkList, static record => record.Id);

    public List<BusinessHierarchicalLinkSatellite> BusinessHierarchicalLinkSatelliteList { get; set; } = new();
    public RecordCollection<BusinessHierarchicalLinkSatellite> BusinessHierarchicalLinkSatellites => new(this, static model => model.BusinessHierarchicalLinkSatelliteList, static record => record.Id);

    public List<BusinessHub> BusinessHubList { get; set; } = new();
    public RecordCollection<BusinessHub> BusinessHubs => new(this, static model => model.BusinessHubList, static record => record.Id);

    public List<BusinessHubKeyPart> BusinessHubKeyPartList { get; set; } = new();
    public RecordCollection<BusinessHubKeyPart> BusinessHubKeyParts => new(this, static model => model.BusinessHubKeyPartList, static record => record.Id);

    public List<BusinessHubKeyPartDataTypeDetail> BusinessHubKeyPartDataTypeDetailList { get; set; } = new();
    public RecordCollection<BusinessHubKeyPartDataTypeDetail> BusinessHubKeyPartDataTypeDetails => new(this, static model => model.BusinessHubKeyPartDataTypeDetailList, static record => record.Id);

    public List<BusinessHubSatellite> BusinessHubSatelliteList { get; set; } = new();
    public RecordCollection<BusinessHubSatellite> BusinessHubSatellites => new(this, static model => model.BusinessHubSatelliteList, static record => record.Id);

    public List<BusinessLink> BusinessLinkList { get; set; } = new();
    public RecordCollection<BusinessLink> BusinessLinks => new(this, static model => model.BusinessLinkList, static record => record.Id);

    public List<BusinessLinkRole> BusinessLinkRoleList { get; set; } = new();
    public RecordCollection<BusinessLinkRole> BusinessLinkRoles => new(this, static model => model.BusinessLinkRoleList, static record => record.Id);

    public List<BusinessLinkSatellite> BusinessLinkSatelliteList { get; set; } = new();
    public RecordCollection<BusinessLinkSatellite> BusinessLinkSatellites => new(this, static model => model.BusinessLinkSatelliteList, static record => record.Id);

    public List<BusinessPointInTime> BusinessPointInTimeList { get; set; } = new();
    public RecordCollection<BusinessPointInTime> BusinessPointInTimes => new(this, static model => model.BusinessPointInTimeList, static record => record.Id);

    public List<BusinessPointInTimeHubSatellite> BusinessPointInTimeHubSatelliteList { get; set; } = new();
    public RecordCollection<BusinessPointInTimeHubSatellite> BusinessPointInTimeHubSatellites => new(this, static model => model.BusinessPointInTimeHubSatelliteList, static record => record.Id);

    public List<BusinessPointInTimeLinkSatellite> BusinessPointInTimeLinkSatelliteList { get; set; } = new();
    public RecordCollection<BusinessPointInTimeLinkSatellite> BusinessPointInTimeLinkSatellites => new(this, static model => model.BusinessPointInTimeLinkSatelliteList, static record => record.Id);

    public List<BusinessPointInTimeStamp> BusinessPointInTimeStampList { get; set; } = new();
    public RecordCollection<BusinessPointInTimeStamp> BusinessPointInTimeStamps => new(this, static model => model.BusinessPointInTimeStampList, static record => record.Id);

    public List<BusinessPointInTimeStampDataTypeDetail> BusinessPointInTimeStampDataTypeDetailList { get; set; } = new();
    public RecordCollection<BusinessPointInTimeStampDataTypeDetail> BusinessPointInTimeStampDataTypeDetails => new(this, static model => model.BusinessPointInTimeStampDataTypeDetailList, static record => record.Id);

    public List<BusinessReference> BusinessReferenceList { get; set; } = new();
    public RecordCollection<BusinessReference> BusinessReferences => new(this, static model => model.BusinessReferenceList, static record => record.Id);

    public List<BusinessReferenceKeyPart> BusinessReferenceKeyPartList { get; set; } = new();
    public RecordCollection<BusinessReferenceKeyPart> BusinessReferenceKeyParts => new(this, static model => model.BusinessReferenceKeyPartList, static record => record.Id);

    public List<BusinessReferenceKeyPartDataTypeDetail> BusinessReferenceKeyPartDataTypeDetailList { get; set; } = new();
    public RecordCollection<BusinessReferenceKeyPartDataTypeDetail> BusinessReferenceKeyPartDataTypeDetails => new(this, static model => model.BusinessReferenceKeyPartDataTypeDetailList, static record => record.Id);

    public List<BusinessReferenceSatellite> BusinessReferenceSatelliteList { get; set; } = new();
    public RecordCollection<BusinessReferenceSatellite> BusinessReferenceSatellites => new(this, static model => model.BusinessReferenceSatelliteList, static record => record.Id);

    public List<BusinessSameAsLink> BusinessSameAsLinkList { get; set; } = new();
    public RecordCollection<BusinessSameAsLink> BusinessSameAsLinks => new(this, static model => model.BusinessSameAsLinkList, static record => record.Id);

    public List<BusinessSameAsLinkSatellite> BusinessSameAsLinkSatelliteList { get; set; } = new();
    public RecordCollection<BusinessSameAsLinkSatellite> BusinessSameAsLinkSatellites => new(this, static model => model.BusinessSameAsLinkSatelliteList, static record => record.Id);

    public List<BusinessSatellite> BusinessSatelliteList { get; set; } = new();
    public RecordCollection<BusinessSatellite> BusinessSatellites => new(this, static model => model.BusinessSatelliteList, static record => record.Id);

    public List<BusinessSatelliteAttribute> BusinessSatelliteAttributeList { get; set; } = new();
    public RecordCollection<BusinessSatelliteAttribute> BusinessSatelliteAttributes => new(this, static model => model.BusinessSatelliteAttributeList, static record => record.Id);

    public List<BusinessSatelliteAttributeDataTypeDetail> BusinessSatelliteAttributeDataTypeDetailList { get; set; } = new();
    public RecordCollection<BusinessSatelliteAttributeDataTypeDetail> BusinessSatelliteAttributeDataTypeDetails => new(this, static model => model.BusinessSatelliteAttributeDataTypeDetailList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaBusinessDataVaultModel model,
        global::System.Func<MetaBusinessDataVaultModel, List<T>> getRecords,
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

public static partial class MetaBusinessDataVaultInstance
{
    public static MetaBusinessDataVaultModel Create()
    {
        var model = MetaBusinessDataVaultModel.CreateEmpty();

        return model;
    }
}
