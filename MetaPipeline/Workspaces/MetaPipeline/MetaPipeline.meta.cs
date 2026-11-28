#nullable enable
using System;
using System.Collections.Generic;

namespace MetaPipeline;

public sealed partial class ConnectionReference
{
    public string Id { get; set; } = null!;
    public string EnvironmentVariableName { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Pipeline Pipeline { get; set; } = null!;
}

public sealed partial class ExecutableTask
{
    public string Id { get; set; } = null!;
    public string? Arguments { get; set; }
    public string ExecutablePath { get; set; } = null!;
    public string? SuccessExitCode { get; set; }
    public string? TimeoutSeconds { get; set; }
    public string? WorkingDirectory { get; set; }
    public PipelineTask PipelineTask { get; set; } = null!;
}

public sealed partial class InsertRowsTargetWriteTask
{
    public string Id { get; set; } = null!;
    public string? BatchSize { get; set; }
    public string? TargetDataTypeSystemName { get; set; }
    public string TargetSqlIdentifier { get; set; } = null!;
    public TargetWriteTask TargetWriteTask { get; set; } = null!;
}

public sealed partial class Pipeline
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
}

public sealed partial class PipelineTask
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Pipeline Pipeline { get; set; } = null!;
}

public sealed partial class RowStream
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Pipeline Pipeline { get; set; } = null!;
}

public sealed partial class RowStreamColumn
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public RowStream RowStream { get; set; } = null!;
}

public sealed partial class RowStreamConsumer
{
    public string Id { get; set; } = null!;
    public PipelineTask PipelineTask { get; set; } = null!;
    public RowStream RowStream { get; set; } = null!;
}

public sealed partial class RowStreamProducer
{
    public string Id { get; set; } = null!;
    public PipelineTask PipelineTask { get; set; } = null!;
    public RowStream RowStream { get; set; } = null!;
}

public sealed partial class TargetWriteTask
{
    public string Id { get; set; } = null!;
    public PipelineTask PipelineTask { get; set; } = null!;
    public ConnectionReference TargetConnectionReference { get; set; } = null!;
}

public sealed partial class TaskDependency
{
    public string Id { get; set; } = null!;
    public Pipeline Pipeline { get; set; } = null!;
    public PipelineTask Predecessor { get; set; } = null!;
    public PipelineTask Successor { get; set; } = null!;
}

public sealed partial class TransformExecutionTask
{
    public string Id { get; set; } = null!;
    public string BindingWorkspacePath { get; set; } = null!;
    public string? TimeoutSeconds { get; set; }
    public string TransformBindingId { get; set; } = null!;
    public string TransformScriptId { get; set; } = null!;
    public string TransformWorkspacePath { get; set; } = null!;
    public ConnectionReference ExecutionConnectionReference { get; set; } = null!;
    public PipelineTask PipelineTask { get; set; } = null!;
}

public sealed partial class MetaPipelineModel
{
    public static MetaPipelineModel CreateEmpty() => new();

    public List<ConnectionReference> ConnectionReferenceList { get; set; } = new();
    public RecordCollection<ConnectionReference> ConnectionReferences => new(this, static model => model.ConnectionReferenceList, static record => record.Id);

    public List<ExecutableTask> ExecutableTaskList { get; set; } = new();
    public RecordCollection<ExecutableTask> ExecutableTasks => new(this, static model => model.ExecutableTaskList, static record => record.Id);

    public List<InsertRowsTargetWriteTask> InsertRowsTargetWriteTaskList { get; set; } = new();
    public RecordCollection<InsertRowsTargetWriteTask> InsertRowsTargetWriteTasks => new(this, static model => model.InsertRowsTargetWriteTaskList, static record => record.Id);

    public List<Pipeline> PipelineList { get; set; } = new();
    public RecordCollection<Pipeline> Pipelines => new(this, static model => model.PipelineList, static record => record.Id);

    public List<PipelineTask> PipelineTaskList { get; set; } = new();
    public RecordCollection<PipelineTask> PipelineTasks => new(this, static model => model.PipelineTaskList, static record => record.Id);

    public List<RowStream> RowStreamList { get; set; } = new();
    public RecordCollection<RowStream> RowStreams => new(this, static model => model.RowStreamList, static record => record.Id);

    public List<RowStreamColumn> RowStreamColumnList { get; set; } = new();
    public RecordCollection<RowStreamColumn> RowStreamColumns => new(this, static model => model.RowStreamColumnList, static record => record.Id);

    public List<RowStreamConsumer> RowStreamConsumerList { get; set; } = new();
    public RecordCollection<RowStreamConsumer> RowStreamConsumers => new(this, static model => model.RowStreamConsumerList, static record => record.Id);

    public List<RowStreamProducer> RowStreamProducerList { get; set; } = new();
    public RecordCollection<RowStreamProducer> RowStreamProducers => new(this, static model => model.RowStreamProducerList, static record => record.Id);

    public List<TargetWriteTask> TargetWriteTaskList { get; set; } = new();
    public RecordCollection<TargetWriteTask> TargetWriteTasks => new(this, static model => model.TargetWriteTaskList, static record => record.Id);

    public List<TaskDependency> TaskDependencyList { get; set; } = new();
    public RecordCollection<TaskDependency> TaskDependencys => new(this, static model => model.TaskDependencyList, static record => record.Id);

    public List<TransformExecutionTask> TransformExecutionTaskList { get; set; } = new();
    public RecordCollection<TransformExecutionTask> TransformExecutionTasks => new(this, static model => model.TransformExecutionTaskList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaPipelineModel model,
        global::System.Func<MetaPipelineModel, List<T>> getRecords,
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

public static partial class MetaPipelineInstance
{
    public static MetaPipelineModel Create()
    {
        var model = MetaPipelineModel.CreateEmpty();

        return model;
    }
}
