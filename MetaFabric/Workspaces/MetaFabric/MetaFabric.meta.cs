#nullable enable
using System;
using System.Collections.Generic;

namespace MetaFabric;

public sealed partial class DirectLakeSemanticModel
{
    public string Id { get; set; } = null!;
    public SemanticModel SemanticModel { get; set; } = null!;
}

public sealed partial class DirectLakeSource
{
    public string Id { get; set; } = null!;
    public DirectLakeSemanticModel DirectLakeSemanticModel { get; set; } = null!;
    public ManagedLakehouseTable ManagedLakehouseTable { get; set; } = null!;
}

public sealed partial class FabricWorkspace
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public sealed partial class Lakehouse
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public FabricWorkspace FabricWorkspace { get; set; } = null!;
}

public sealed partial class ManagedLakehouseTable
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? SchemaName { get; set; }
    public Lakehouse Lakehouse { get; set; } = null!;
}

public sealed partial class SemanticModel
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public FabricWorkspace FabricWorkspace { get; set; } = null!;
}

public sealed partial class MetaFabricModel
{
    public static MetaFabricModel CreateEmpty() => new();

    public List<DirectLakeSemanticModel> DirectLakeSemanticModelList { get; set; } = new();
    public RecordCollection<DirectLakeSemanticModel> DirectLakeSemanticModels => new(this, static model => model.DirectLakeSemanticModelList, static record => record.Id);

    public List<DirectLakeSource> DirectLakeSourceList { get; set; } = new();
    public RecordCollection<DirectLakeSource> DirectLakeSources => new(this, static model => model.DirectLakeSourceList, static record => record.Id);

    public List<FabricWorkspace> FabricWorkspaceList { get; set; } = new();
    public RecordCollection<FabricWorkspace> FabricWorkspaces => new(this, static model => model.FabricWorkspaceList, static record => record.Id);

    public List<Lakehouse> LakehouseList { get; set; } = new();
    public RecordCollection<Lakehouse> Lakehouses => new(this, static model => model.LakehouseList, static record => record.Id);

    public List<ManagedLakehouseTable> ManagedLakehouseTableList { get; set; } = new();
    public RecordCollection<ManagedLakehouseTable> ManagedLakehouseTables => new(this, static model => model.ManagedLakehouseTableList, static record => record.Id);

    public List<SemanticModel> SemanticModelList { get; set; } = new();
    public RecordCollection<SemanticModel> SemanticModels => new(this, static model => model.SemanticModelList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaFabricModel model,
        global::System.Func<MetaFabricModel, List<T>> getRecords,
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

public static partial class MetaFabricInstance
{
    public static MetaFabricModel Create()
    {
        var model = MetaFabricModel.CreateEmpty();

        model.DirectLakeSemanticModels.Add(new()
        {
            Id = "direct-lake/orders"
        });

        model.DirectLakeSources.Add(new()
        {
            Id = "source/orders"
        });

        model.DirectLakeSources.Add(new()
        {
            Id = "source/regions"
        });

        model.FabricWorkspaces.Add(new()
        {
            Id = "workspace/analytics",
            Name = "Analytics"
        });

        model.FabricWorkspaces.Add(new()
        {
            Id = "workspace/shared",
            Name = "Shared Data"
        });

        model.FabricWorkspaces.Add(new()
        {
            Id = "workspace/source",
            Name = "Commerce"
        });

        model.Lakehouses.Add(new()
        {
            Id = "lakehouse/commerce",
            Name = "Commerce"
        });

        model.Lakehouses.Add(new()
        {
            Id = "lakehouse/geography",
            Name = "Geography"
        });

        model.ManagedLakehouseTables.Add(new()
        {
            Id = "table/orders",
            Name = "Orders",
            SchemaName = "sales"
        });

        model.ManagedLakehouseTables.Add(new()
        {
            Id = "table/regions",
            Name = "Regions"
        });

        model.SemanticModels.Add(new()
        {
            Id = "model/orders",
            Description = "Försäljning\r\nRegioner",
            Name = "Order Analysis"
        });

        model.SemanticModels.Add(new()
        {
            Id = "model/shared",
            Name = "Shared Analysis"
        });

        model.DirectLakeSemanticModels["direct-lake/orders"].SemanticModel = model.SemanticModels["model/orders"];
        model.DirectLakeSources["source/orders"].DirectLakeSemanticModel = model.DirectLakeSemanticModels["direct-lake/orders"];
        model.DirectLakeSources["source/orders"].ManagedLakehouseTable = model.ManagedLakehouseTables["table/orders"];
        model.DirectLakeSources["source/regions"].DirectLakeSemanticModel = model.DirectLakeSemanticModels["direct-lake/orders"];
        model.DirectLakeSources["source/regions"].ManagedLakehouseTable = model.ManagedLakehouseTables["table/regions"];
        model.Lakehouses["lakehouse/commerce"].FabricWorkspace = model.FabricWorkspaces["workspace/source"];
        model.Lakehouses["lakehouse/geography"].FabricWorkspace = model.FabricWorkspaces["workspace/shared"];
        model.ManagedLakehouseTables["table/orders"].Lakehouse = model.Lakehouses["lakehouse/commerce"];
        model.ManagedLakehouseTables["table/regions"].Lakehouse = model.Lakehouses["lakehouse/geography"];
        model.SemanticModels["model/orders"].FabricWorkspace = model.FabricWorkspaces["workspace/analytics"];
        model.SemanticModels["model/shared"].FabricWorkspace = model.FabricWorkspaces["workspace/shared"];
        return model;
    }
}
