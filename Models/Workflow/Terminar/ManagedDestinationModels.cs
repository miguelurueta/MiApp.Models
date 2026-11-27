namespace MiApp.Models.Models.Workflow.Terminar;

public enum WorkflowTerminationPreparationKind
{
    ManualConnector = 1,
    ManagedDestination = 2
}

public enum WorkflowManagedDestinationStatus
{
    Ready = 0,
    RadicacionUnavailable = 1,
    ResponseRequired = 2,
    ResponseAmbiguous = 3,
    ResponseOwnershipMismatch = 4,
    ResponseIncomplete = 5,
    ApprovalPending = 6,
    InvalidConfiguration = 7,
    DestinationUnavailable = 8
}

/// <summary>
/// Server-calculated successor. Connector identity is intentionally absent:
/// managed completion never invents or receives a connector.
/// </summary>
public sealed record ManagedDestinationSuccessorPlan
{
    public ManagedDestinationSuccessorPlan(
        int routeId,
        int activityId,
        int workflowUserId,
        int workflowGroupId,
        int flowId = 0,
        int flowActivityId = 0,
        int flowWorkflowUserId = 0,
        int recoveryState = 0,
        int radicacionActivityState = 0,
        int statePriority = 0,
        long? dataExtensionId = null)
    {
        if (routeId <= 0) throw new ArgumentOutOfRangeException(nameof(routeId));
        if (activityId <= 0) throw new ArgumentOutOfRangeException(nameof(activityId));
        if (workflowUserId <= 0) throw new ArgumentOutOfRangeException(nameof(workflowUserId));
        if (workflowGroupId <= 0) throw new ArgumentOutOfRangeException(nameof(workflowGroupId));

        RouteId = routeId;
        ActivityId = activityId;
        WorkflowUserId = workflowUserId;
        WorkflowGroupId = workflowGroupId;
        FlowId = flowId;
        FlowActivityId = flowActivityId;
        FlowWorkflowUserId = flowWorkflowUserId;
        RecoveryState = recoveryState;
        RadicacionActivityState = radicacionActivityState;
        StatePriority = statePriority;
        DataExtensionId = dataExtensionId;
    }

    public int RouteId { get; }
    public int ActivityId { get; }
    public int WorkflowUserId { get; }
    public int WorkflowGroupId { get; }
    public int FlowId { get; }
    public int FlowActivityId { get; }
    public int FlowWorkflowUserId { get; }
    public int RecoveryState { get; }
    public int RadicacionActivityState { get; }
    public int StatePriority { get; }
    public long? DataExtensionId { get; }
}

/// <summary>
/// Server-owned input used by both policy preview and command confirmation.
/// No destination or persistence identifier in this request is supplied by HTTP.
/// </summary>
public sealed record WorkflowManagedDestinationRequest(
    long RadicacionStateId,
    long TaskId,
    long TokenVersion,
    int ManagementUserId,
    int WorkflowUserId,
    int RouteId,
    int SourceActivityId,
    int? FlowId,
    int? FlowActivityId,
    int TemplateId,
    string RadicacionAlias,
    string WorkflowAlias,
    string PolicyVersion);

/// <summary>
/// Trusted destination plan recalculated from current persistence.
/// </summary>
public sealed record WorkflowManagedDestinationResolution
{
    /// <summary>Distinción de lectura observada, sin modificar Status ni los requisitos de IsReady.</summary>
    public WorkflowManagedDestinationProblem Problem { get; init; }

    public WorkflowManagedDestinationStatus Status { get; init; }
    public long RadicacionStateId { get; init; }
    public long TaskId { get; init; }
    public long TokenVersion { get; init; }
    public int ManagementActorId { get; init; }
    public int WorkflowActorId { get; init; }
    public int RouteId { get; init; }
    public int SourceActivityId { get; init; }
    public int? FlowId { get; init; }
    public int? FlowActivityId { get; init; }
    public long ResponseId { get; init; }
    public bool ResponseRequiresBinding { get; init; }
    public int TemplateId { get; init; }
    public int InternalResponsibleId { get; init; }
    public int DestinationWorkflowUserId { get; init; }
    public int DestinationWorkflowGroupId { get; init; }
    public int DestinationActivityId { get; init; }
    public string DestinationLabel { get; init; } = string.Empty;
    public string PolicyVersion { get; init; } = string.Empty;
    public string Fingerprint { get; init; } = string.Empty;
    public ManagedDestinationSuccessorPlan? SuccessorPlan { get; init; }

    public bool IsReady => Status == WorkflowManagedDestinationStatus.Ready
        && RadicacionStateId > 0
        && TaskId > 0
        && TokenVersion > 0
        && ManagementActorId > 0
        && WorkflowActorId > 0
        && RouteId > 0
        && SourceActivityId > 0
        && ResponseId > 0
        && TemplateId > 0
        && InternalResponsibleId > 0
        && DestinationWorkflowUserId > 0
        && DestinationWorkflowGroupId > 0
        && DestinationActivityId > 0
        && !string.IsNullOrWhiteSpace(DestinationLabel)
        && !string.IsNullOrWhiteSpace(PolicyVersion)
        && !string.IsNullOrWhiteSpace(Fingerprint)
        && SuccessorPlan is not null
        && SuccessorPlan.RouteId == RouteId
        && SuccessorPlan.ActivityId == DestinationActivityId
        && SuccessorPlan.WorkflowUserId == DestinationWorkflowUserId
        && SuccessorPlan.WorkflowGroupId == DestinationWorkflowGroupId;
}

/// <summary>
/// Authenticated payload protected by the host. It is an intent snapshot, not
/// an authorization grant; confirmation must recalculate and compare it.
/// </summary>
public sealed record ManagedDestinationPreviewTokenPayload(
    int SchemaVersion,
    string PolicyVersion,
    long RadicacionStateId,
    long TaskId,
    long TokenVersion,
    int ManagementActorId,
    int WorkflowActorId,
    int RouteId,
    int SourceActivityId,
    int DestinationWorkflowUserId,
    int DestinationWorkflowGroupId,
    int DestinationActivityId,
    long ResponseId,
    int TemplateId,
    string Fingerprint,
    DateTimeOffset IssuedAtUtc,
    DateTimeOffset ExpiresAtUtc);
/// <summary>Conserva condiciones de lectura que el estado gestionado público del módulo agrupa.</summary>
public enum WorkflowManagedDestinationProblem
{
    None, RadicationMissing, RadicationAmbiguous, RadicationInvalidConfiguration,
    DestinationMissing, DestinationAmbiguous, DestinationInvalidConfiguration
}
