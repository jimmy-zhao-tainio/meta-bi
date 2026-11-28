#nullable enable
using System;
using System.Collections.Generic;

namespace MetaOrchestration;

public sealed partial class DataObject
{
    public string Id { get; set; } = null!;
    public string NormalizedKey { get; set; } = null!;
    public string SqlIdentifier { get; set; } = null!;
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
}

public sealed partial class DependencyIssue
{
    public string Id { get; set; } = null!;
    public string BlocksAutomaticRunPlanning { get; set; } = null!;
    public string BlocksDag { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string IssueDomain { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public DataObject? DataObject { get; set; }
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
}

public sealed partial class DependencyIssuePipeline
{
    public string Id { get; set; } = null!;
    public string Role { get; set; } = null!;
    public DependencyIssue DependencyIssue { get; set; } = null!;
    public PipelineReference PipelineReference { get; set; } = null!;
}

public sealed partial class LockCompatibilityPolicy
{
    public string Id { get; set; } = null!;
    public string LeftEffect { get; set; } = null!;
    public string LockBehavior { get; set; } = null!;
    public string PolicyKind { get; set; } = null!;
    public string? Reason { get; set; }
    public string RightEffect { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DataObject DataObject { get; set; } = null!;
    public DependencyIssue? DependencyIssue { get; set; }
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
}

public sealed partial class ObjectAccess
{
    public string Id { get; set; } = null!;
    public string AccessKind { get; set; } = null!;
    public string AccessRole { get; set; } = null!;
    public string? OperationKind { get; set; }
    public string Ordinal { get; set; } = null!;
    public string? Reason { get; set; }
    public DataObject DataObject { get; set; } = null!;
    public TaskAccessProfile TaskAccessProfile { get; set; } = null!;
}

public sealed partial class OrchestrationPlan
{
    public string Id { get; set; } = null!;
    public string DagStatus { get; set; } = null!;
    public string? Description { get; set; }
    public string DeterminismStatus { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string SynchronizationStatus { get; set; } = null!;
}

public sealed partial class PipelineDependency
{
    public string Id { get; set; } = null!;
    public string DependencyKind { get; set; } = null!;
    public string? Reason { get; set; }
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
    public PipelineReference Predecessor { get; set; } = null!;
    public PipelineReference Successor { get; set; } = null!;
}

public sealed partial class PipelineObjectAccess
{
    public string Id { get; set; } = null!;
    public string AccessKind { get; set; } = null!;
    public string? Reason { get; set; }
    public DataObject DataObject { get; set; } = null!;
    public PipelineReference PipelineReference { get; set; } = null!;
}

public sealed partial class PipelineReference
{
    public string Id { get; set; } = null!;
    public string MetaPipelinePipelineId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? PipelineWorkspacePath { get; set; }
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
}

public sealed partial class PlannedTask
{
    public string Id { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string? Reason { get; set; }
    public PipelineReference PipelineReference { get; set; } = null!;
    public RunPlan RunPlan { get; set; } = null!;
    public TaskAccessProfile TaskAccessProfile { get; set; } = null!;
}

public sealed partial class PlannedTaskLock
{
    public string Id { get; set; } = null!;
    public string LockMode { get; set; } = null!;
    public string? Reason { get; set; }
    public DataObject DataObject { get; set; } = null!;
    public LockCompatibilityPolicy? LockCompatibilityPolicy { get; set; }
    public PlannedTask PlannedTask { get; set; } = null!;
    public TaskObjectEffect TaskObjectEffect { get; set; } = null!;
}

public sealed partial class RetryPolicy
{
    public string Id { get; set; } = null!;
    public string BackoffMultiplier { get; set; } = null!;
    public string InitialDelayMilliseconds { get; set; } = null!;
    public string MaxAttempts { get; set; } = null!;
    public string MaxDelayMilliseconds { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string PolicyKind { get; set; } = null!;
    public string? Reason { get; set; }
    public string RetryReadOnlyTasksByDefault { get; set; } = null!;
    public string RetryWriteTasksByDefault { get; set; } = null!;
    public string Status { get; set; } = null!;
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
}

public sealed partial class RetryPolicyFailureClass
{
    public string Id { get; set; } = null!;
    public string FailureClass { get; set; } = null!;
    public string? Reason { get; set; }
    public string RetryBehavior { get; set; } = null!;
    public RetryPolicy RetryPolicy { get; set; } = null!;
}

public sealed partial class RunPlan
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Reason { get; set; }
    public string RunPlanStatus { get; set; } = null!;
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
}

public sealed partial class RunPlanRetryPolicy
{
    public string Id { get; set; } = null!;
    public string PolicyRole { get; set; } = null!;
    public string? Reason { get; set; }
    public RetryPolicy RetryPolicy { get; set; } = null!;
    public RunPlan RunPlan { get; set; } = null!;
}

public sealed partial class TaskAccessProfile
{
    public string Id { get; set; } = null!;
    public string? BindingWorkspacePath { get; set; }
    public string MetaPipelinePipelineTaskId { get; set; } = null!;
    public string Ordinal { get; set; } = null!;
    public string StatementKind { get; set; } = null!;
    public string TaskKind { get; set; } = null!;
    public string TaskName { get; set; } = null!;
    public string? TransformBindingId { get; set; }
    public string? TransformScriptId { get; set; }
    public string? TransformScriptName { get; set; }
    public string? TransformWorkspacePath { get; set; }
    public PipelineReference PipelineReference { get; set; } = null!;
}

public sealed partial class TaskDependency
{
    public string Id { get; set; } = null!;
    public string DependencyCondition { get; set; } = null!;
    public string DependencyKind { get; set; } = null!;
    public string? Reason { get; set; }
    public DataObject? DataObject { get; set; }
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
    public TaskAccessProfile Predecessor { get; set; } = null!;
    public TaskAccessProfile Successor { get; set; } = null!;
}

public sealed partial class TaskObjectEffect
{
    public string Id { get; set; } = null!;
    public string AccessDirection { get; set; } = null!;
    public string AccessPurpose { get; set; } = null!;
    public string CreatesDataDependency { get; set; } = null!;
    public string IsPublishedProducer { get; set; } = null!;
    public string LockMode { get; set; } = null!;
    public string? Reason { get; set; }
    public string RequiresSynchronization { get; set; } = null!;
    public string WriteEffect { get; set; } = null!;
    public DataObject DataObject { get; set; } = null!;
    public TaskAccessProfile TaskAccessProfile { get; set; } = null!;
}

public sealed partial class TaskOrderingResolution
{
    public string Id { get; set; } = null!;
    public string DependencyCondition { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Reason { get; set; }
    public string ResolutionKind { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DataObject? DataObject { get; set; }
    public DependencyIssue? DependencyIssue { get; set; }
    public OrchestrationPlan OrchestrationPlan { get; set; } = null!;
    public TaskAccessProfile Predecessor { get; set; } = null!;
    public TaskAccessProfile Successor { get; set; } = null!;
}

public sealed partial class MetaOrchestrationModel
{
    public static MetaOrchestrationModel CreateEmpty() => new();

    public List<DataObject> DataObjectList { get; set; } = new();
    public RecordCollection<DataObject> DataObjects => new(this, static model => model.DataObjectList, static record => record.Id);

    public List<DependencyIssue> DependencyIssueList { get; set; } = new();
    public RecordCollection<DependencyIssue> DependencyIssues => new(this, static model => model.DependencyIssueList, static record => record.Id);

    public List<DependencyIssuePipeline> DependencyIssuePipelineList { get; set; } = new();
    public RecordCollection<DependencyIssuePipeline> DependencyIssuePipelines => new(this, static model => model.DependencyIssuePipelineList, static record => record.Id);

    public List<LockCompatibilityPolicy> LockCompatibilityPolicyList { get; set; } = new();
    public RecordCollection<LockCompatibilityPolicy> LockCompatibilityPolicys => new(this, static model => model.LockCompatibilityPolicyList, static record => record.Id);

    public List<ObjectAccess> ObjectAccessList { get; set; } = new();
    public RecordCollection<ObjectAccess> ObjectAccesss => new(this, static model => model.ObjectAccessList, static record => record.Id);

    public List<OrchestrationPlan> OrchestrationPlanList { get; set; } = new();
    public RecordCollection<OrchestrationPlan> OrchestrationPlans => new(this, static model => model.OrchestrationPlanList, static record => record.Id);

    public List<PipelineDependency> PipelineDependencyList { get; set; } = new();
    public RecordCollection<PipelineDependency> PipelineDependencys => new(this, static model => model.PipelineDependencyList, static record => record.Id);

    public List<PipelineObjectAccess> PipelineObjectAccessList { get; set; } = new();
    public RecordCollection<PipelineObjectAccess> PipelineObjectAccesss => new(this, static model => model.PipelineObjectAccessList, static record => record.Id);

    public List<PipelineReference> PipelineReferenceList { get; set; } = new();
    public RecordCollection<PipelineReference> PipelineReferences => new(this, static model => model.PipelineReferenceList, static record => record.Id);

    public List<PlannedTask> PlannedTaskList { get; set; } = new();
    public RecordCollection<PlannedTask> PlannedTasks => new(this, static model => model.PlannedTaskList, static record => record.Id);

    public List<PlannedTaskLock> PlannedTaskLockList { get; set; } = new();
    public RecordCollection<PlannedTaskLock> PlannedTaskLocks => new(this, static model => model.PlannedTaskLockList, static record => record.Id);

    public List<RetryPolicy> RetryPolicyList { get; set; } = new();
    public RecordCollection<RetryPolicy> RetryPolicys => new(this, static model => model.RetryPolicyList, static record => record.Id);

    public List<RetryPolicyFailureClass> RetryPolicyFailureClassList { get; set; } = new();
    public RecordCollection<RetryPolicyFailureClass> RetryPolicyFailureClasss => new(this, static model => model.RetryPolicyFailureClassList, static record => record.Id);

    public List<RunPlan> RunPlanList { get; set; } = new();
    public RecordCollection<RunPlan> RunPlans => new(this, static model => model.RunPlanList, static record => record.Id);

    public List<RunPlanRetryPolicy> RunPlanRetryPolicyList { get; set; } = new();
    public RecordCollection<RunPlanRetryPolicy> RunPlanRetryPolicys => new(this, static model => model.RunPlanRetryPolicyList, static record => record.Id);

    public List<TaskAccessProfile> TaskAccessProfileList { get; set; } = new();
    public RecordCollection<TaskAccessProfile> TaskAccessProfiles => new(this, static model => model.TaskAccessProfileList, static record => record.Id);

    public List<TaskDependency> TaskDependencyList { get; set; } = new();
    public RecordCollection<TaskDependency> TaskDependencys => new(this, static model => model.TaskDependencyList, static record => record.Id);

    public List<TaskObjectEffect> TaskObjectEffectList { get; set; } = new();
    public RecordCollection<TaskObjectEffect> TaskObjectEffects => new(this, static model => model.TaskObjectEffectList, static record => record.Id);

    public List<TaskOrderingResolution> TaskOrderingResolutionList { get; set; } = new();
    public RecordCollection<TaskOrderingResolution> TaskOrderingResolutions => new(this, static model => model.TaskOrderingResolutionList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaOrchestrationModel model,
        global::System.Func<MetaOrchestrationModel, List<T>> getRecords,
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

public static partial class MetaOrchestrationInstance
{
    public static MetaOrchestrationModel Create()
    {
        var model = MetaOrchestrationModel.CreateEmpty();

        return model;
    }
}
