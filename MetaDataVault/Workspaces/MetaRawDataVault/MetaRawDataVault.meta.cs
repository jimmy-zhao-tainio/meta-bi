#nullable enable
using System;
using System.Collections.Generic;

namespace MetaRawDataVault;

public sealed partial class Field
{
    public string Id { get; set; } = null!;
    public string DataTypeId { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class FieldDataTypeDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Value { get; set; } = null!;
    public Field Field { get; set; } = null!;
}

public sealed partial class RawHub
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class RawHubKeyPart
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Field Field { get; set; } = null!;
    public RawHub RawHub { get; set; } = null!;
}

public sealed partial class RawHubSatellite
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string SatelliteKind { get; set; } = null!;
    public RawHub RawHub { get; set; } = null!;
}

public sealed partial class RawHubSatelliteAttribute
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Field Field { get; set; } = null!;
    public RawHubSatellite RawHubSatellite { get; set; } = null!;
}

public sealed partial class RawLink
{
    public string Id { get; set; } = null!;
    public string LinkKind { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class RawLinkRole
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public RawHub RawHub { get; set; } = null!;
    public RawLink RawLink { get; set; } = null!;
}

public sealed partial class RawLinkSatellite
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string SatelliteKind { get; set; } = null!;
    public RawLink RawLink { get; set; } = null!;
}

public sealed partial class RawLinkSatelliteAttribute
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Field Field { get; set; } = null!;
    public RawLinkSatellite RawLinkSatellite { get; set; } = null!;
}

public sealed partial class MetaRawDataVaultModel
{
    public static MetaRawDataVaultModel CreateEmpty() => new();

    public List<Field> FieldList { get; set; } = new();
    public RecordCollection<Field> Fields => new(this, static model => model.FieldList, static record => record.Id);

    public List<FieldDataTypeDetail> FieldDataTypeDetailList { get; set; } = new();
    public RecordCollection<FieldDataTypeDetail> FieldDataTypeDetails => new(this, static model => model.FieldDataTypeDetailList, static record => record.Id);

    public List<RawHub> RawHubList { get; set; } = new();
    public RecordCollection<RawHub> RawHubs => new(this, static model => model.RawHubList, static record => record.Id);

    public List<RawHubKeyPart> RawHubKeyPartList { get; set; } = new();
    public RecordCollection<RawHubKeyPart> RawHubKeyParts => new(this, static model => model.RawHubKeyPartList, static record => record.Id);

    public List<RawHubSatellite> RawHubSatelliteList { get; set; } = new();
    public RecordCollection<RawHubSatellite> RawHubSatellites => new(this, static model => model.RawHubSatelliteList, static record => record.Id);

    public List<RawHubSatelliteAttribute> RawHubSatelliteAttributeList { get; set; } = new();
    public RecordCollection<RawHubSatelliteAttribute> RawHubSatelliteAttributes => new(this, static model => model.RawHubSatelliteAttributeList, static record => record.Id);

    public List<RawLink> RawLinkList { get; set; } = new();
    public RecordCollection<RawLink> RawLinks => new(this, static model => model.RawLinkList, static record => record.Id);

    public List<RawLinkRole> RawLinkRoleList { get; set; } = new();
    public RecordCollection<RawLinkRole> RawLinkRoles => new(this, static model => model.RawLinkRoleList, static record => record.Id);

    public List<RawLinkSatellite> RawLinkSatelliteList { get; set; } = new();
    public RecordCollection<RawLinkSatellite> RawLinkSatellites => new(this, static model => model.RawLinkSatelliteList, static record => record.Id);

    public List<RawLinkSatelliteAttribute> RawLinkSatelliteAttributeList { get; set; } = new();
    public RecordCollection<RawLinkSatelliteAttribute> RawLinkSatelliteAttributes => new(this, static model => model.RawLinkSatelliteAttributeList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaRawDataVaultModel model,
        global::System.Func<MetaRawDataVaultModel, List<T>> getRecords,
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

public static partial class MetaRawDataVaultInstance
{
    public static MetaRawDataVaultModel Create()
    {
        var model = MetaRawDataVaultModel.CreateEmpty();

        return model;
    }
}
