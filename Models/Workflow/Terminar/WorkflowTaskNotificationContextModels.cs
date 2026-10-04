namespace MiApp.Models.Models.Workflow.Terminar;

public enum WorkflowTaskNotificationDestinationType
{
    Individual = 1,
    Group = 2
}

/// <summary>
/// Server-owned identity used to read the committed destination state. It is
/// composed after the Workflow transition and is never bound from HTTP input.
/// </summary>
public sealed record TrustedWorkflowTaskNotificationReference
{
    public TrustedWorkflowTaskNotificationReference(
        long taskId,
        long createdStateId,
        bool emailEnabled)
    {
        if (taskId <= 0) throw new ArgumentOutOfRangeException(nameof(taskId));
        if (createdStateId <= 0) throw new ArgumentOutOfRangeException(nameof(createdStateId));

        TaskId = taskId;
        CreatedStateId = createdStateId;
        EmailEnabled = emailEnabled;
    }

    public long TaskId { get; }
    public long CreatedStateId { get; }
    public bool EmailEnabled { get; }
}

/// <summary>
/// Trusted server-side facts required to compose a Workflow task email.
/// Recipient addresses are resolved separately from the persisted user/group.
/// </summary>
public sealed record WorkflowTaskNotificationProjection(
    long TaskId,
    long CreatedStateId,
    int RouteId,
    int ActivityId,
    string Radicado,
    string Tramite,
    string? Beneficiary,
    WorkflowTaskNotificationDestinationType DestinationType,
    int? WorkflowUserId,
    int? WorkflowGroupId,
    bool EmailEnabled)
{
    public string? DestinationName { get; init; }

    public bool HasConsistentDestination => DestinationType switch
    {
        WorkflowTaskNotificationDestinationType.Individual =>
            WorkflowUserId is > 0 && WorkflowGroupId is null,
        WorkflowTaskNotificationDestinationType.Group =>
            WorkflowGroupId is > 0 && WorkflowUserId is null,
        _ => false
    };
}

public enum WorkflowTaskNotificationProjectionStatus
{
    Ready = 0,
    Missing = 1,
    Ambiguous = 2,
    InvalidConfiguration = 3
}

public sealed record WorkflowTaskNotificationProjectionResult(
    WorkflowTaskNotificationProjectionStatus Status,
    WorkflowTaskNotificationProjection? Projection)
{
    public bool IsReady => Status == WorkflowTaskNotificationProjectionStatus.Ready
        && Projection is { HasConsistentDestination: true };
}

public sealed record WorkflowTaskNotificationRecipient(
    int WorkflowUserId,
    string Email,
    string? DisplayName);
