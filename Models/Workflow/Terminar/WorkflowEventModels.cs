namespace MiApp.Models.Models.Workflow.Terminar;

public enum WorkflowEventPhase
{
    BeforeTransition = 1,
    AfterTransition = 2,
    CompensableIntegration = 3,
    BeforeFinalization = 4,
    AfterFinalization = 5
}

public enum WorkflowEventCapability
{
    Validation = 1,
    Integration = 2,
    Notification = 3,
    Compensation = 4,
    Finalization = 5
}

public enum WorkflowEventApprovalState
{
    Draft = 1,
    Approved = 2,
    Disabled = 3,
    Retired = 4
}

public enum WorkflowOutboxState
{
    Pending = 1,
    Leased = 2,
    Succeeded = 3,
    RetryScheduled = 4,
    DeadLetter = 5
}

public sealed record WorkflowEventViolation(
    string Code,
    string UserMessage,
    string? Rule = null,
    string? Field = null,
    IReadOnlyDictionary<string, string>? Metadata = null)
{
    public bool IsSafeForClient =>
        !string.IsNullOrWhiteSpace(Code)
        && !string.IsNullOrWhiteSpace(UserMessage);
}

public sealed record WorkflowEventCatalogEntry(
    string EventName,
    int Version,
    WorkflowEventPhase Phase,
    WorkflowEventApprovalState ApprovalState,
    string HandlerKey,
    string Owner,
    IReadOnlySet<WorkflowEventCapability> Capabilities,
    bool FeatureFlagEnabled,
    bool IsPlugin,
    string? PluginSignatureHash)
{
    public bool IsApprovedExecutable =>
        ApprovalState == WorkflowEventApprovalState.Approved
        && FeatureFlagEnabled
        && !IsPlugin;

    public bool Allows(WorkflowEventCapability capability) =>
        IsApprovedExecutable && Capabilities.Contains(capability);
}

public sealed record WorkflowEventContext(
    long TransitionId,
    long TaskId,
    long? SuccessorTaskId,
    long? ConnectorId,
    int WorkflowUserId,
    string WorkflowAlias,
    string? RadicacionAlias,
    WorkflowIdempotencyKey IdempotencyKey,
    string RequestId,
    int ContractVersion)
{
    /// <summary>
    /// Identifies the state created by the transition while SuccessorTaskId is
    /// retained for compatibility with existing Normal event consumers.
    /// </summary>
    public long? CreatedStateId { get; init; } = SuccessorTaskId;
}

public sealed record BeforeTransitionResult(
    bool Allowed,
    IReadOnlyList<WorkflowEventViolation> Violations)
{
    public static BeforeTransitionResult Allow() => new(true, []);

    public static BeforeTransitionResult Veto(params WorkflowEventViolation[] violations) =>
        new(false, violations);
}

public sealed record WorkflowOutboxIntent(
    Guid OutboxId,
    string EventName,
    int Version,
    WorkflowEventPhase Phase,
    WorkflowEventContext Context,
    string HandlerKey,
    string PayloadJson,
    string IdempotencyKey,
    string CorrelationId,
    DateTimeOffset OccurredAtUtc);

public sealed record WorkflowOutboxMessage(
    Guid OutboxId,
    string EventName,
    int Version,
    WorkflowEventPhase Phase,
    string HandlerKey,
    string PayloadJson,
    string IdempotencyKey,
    string CorrelationId,
    WorkflowOutboxState State,
    int AttemptCount,
    DateTimeOffset? NextAttemptAtUtc,
    DateTimeOffset? LeaseExpiresAtUtc,
    string? LeasedBy,
    string? SanitizedResult,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);

public sealed record WorkflowOutboxClaim(
    WorkflowOutboxMessage Message,
    string LeaseOwner,
    DateTimeOffset LeaseExpiresAtUtc);

public sealed record WorkflowEventDispatchResult(
    bool Succeeded,
    bool Retryable,
    string Code,
    string UserMessage,
    string SanitizedDetail)
{
    public static WorkflowEventDispatchResult Success() =>
        new(true, false, "WORKFLOW_EVENT_DISPATCHED", "Evento de workflow ejecutado correctamente.", "OK");

    public static WorkflowEventDispatchResult Retry(string code, string userMessage, string sanitizedDetail) =>
        new(false, true, code, userMessage, sanitizedDetail);

    public static WorkflowEventDispatchResult DeadLetter(string code, string userMessage, string sanitizedDetail) =>
        new(false, false, code, userMessage, sanitizedDetail);
}
