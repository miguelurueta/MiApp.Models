namespace MiApp.Models.Models.Workflow.Terminar;

/// <summary>
/// Operations whose idempotency intention is stored independently.
/// </summary>
public enum WorkflowTransitionOperation
{
    Normal = 1,
    Final = 2
}

/// <summary>
/// The only consistency mode supported by this transition cut.
/// </summary>
public enum WorkflowTransitionConsistencyMode
{
    AtomicRequired = 1
}

public enum WorkflowTaskNotificationStatus
{
    NotRequested = 0,
    Accepted = 1,
    Warning = 2
}

/// <summary>
/// Non-transactional outcome of requesting the task notification after the
/// Workflow transition was committed.
/// </summary>
public sealed record WorkflowTaskNotificationResult(
    WorkflowTaskNotificationStatus Status,
    string? WarningCode = null,
    long? EmailOutboxId = null,
    string? MessageId = null,
    string? CorrelationId = null,
    string? Provider = null,
    string? DispatchType = null,
    string? DispatchState = null,
    bool WasIdempotent = false)
{
    public static WorkflowTaskNotificationResult NotRequested { get; } =
        new(WorkflowTaskNotificationStatus.NotRequested);
}

public enum WorkflowIdempotencyState
{
    Reserved = 1,
    Completed = 2
}

public enum WorkflowIdempotencyResolution
{
    Proceed = 1,
    Replay = 2,
    Conflict = 3
}

/// <summary>
/// Server-composed idempotency intention. It is never bound directly from an HTTP body.
/// </summary>
public sealed record WorkflowIdempotencyKey
{
    public WorkflowIdempotencyKey(
        long taskId,
        int workflowUserId,
        WorkflowTransitionOperation operation,
        string clientRequestId)
    {
        if (taskId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(taskId));
        }

        if (workflowUserId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(workflowUserId));
        }

        if (string.IsNullOrWhiteSpace(clientRequestId))
        {
            throw new ArgumentException("A client request identifier is required.", nameof(clientRequestId));
        }

        TaskId = taskId;
        WorkflowUserId = workflowUserId;
        Operation = operation;
        ClientRequestId = clientRequestId;
    }

    public long TaskId { get; }
    public int WorkflowUserId { get; }
    public WorkflowTransitionOperation Operation { get; }
    public string ClientRequestId { get; }
}

/// <summary>
/// SHA-256 representation of the normalized, server-approved request payload.
/// </summary>
public sealed record WorkflowPayloadHash
{
    public WorkflowPayloadHash(string value)
    {
        if (string.IsNullOrWhiteSpace(value)
            || value.Length != 64
            || value.Any(character => !Uri.IsHexDigit(character)))
        {
            throw new ArgumentException("The payload hash must be a SHA-256 hexadecimal value.", nameof(value));
        }

        Value = value.ToUpperInvariant();
    }

    public string Value { get; }
}

/// <summary>
/// Input for the application service after route, claims and HTTP header binding.
/// </summary>
public sealed record CompleteWorkflowTaskCommand(
    long TaskId,
    int WorkflowUserId,
    long TokenVersion,
    long? ConnectorId,
    string? PolicyVersion,
    string? ManagedDestinationPreviewToken,
    WorkflowIdempotencyKey IdempotencyKey,
    WorkflowPayloadHash PayloadHash)
{
    /// <summary>
    /// Authenticated company context supplied by the API from claim <c>emp</c>.
    /// It is intentionally absent from the HTTP request DTO.
    /// </summary>
    public int CompanyId { get; init; }

    public string? RequestId { get; init; }

    public bool HasManualSelection => ConnectorId.HasValue
        && string.IsNullOrWhiteSpace(PolicyVersion)
        && string.IsNullOrWhiteSpace(ManagedDestinationPreviewToken);

    public bool HasManagedDestinationSelection => !ConnectorId.HasValue
        && !string.IsNullOrWhiteSpace(PolicyVersion)
        && !string.IsNullOrWhiteSpace(ManagedDestinationPreviewToken);

    public bool HasExactlyOneSelection => HasManualSelection || HasManagedDestinationSelection;
}

/// <summary>
/// A normalized, trusted MySQL endpoint identity. It deliberately excludes credentials.
/// </summary>
public sealed record MySqlEndpointIdentity(string Host, uint Port, string ServerProduct)
    : WorkflowDatabaseEndpointIdentity(Host, Port, ServerProduct);

/// <summary>
/// Trusted effective topology resolved before opening the shared transaction.
/// </summary>
public sealed record WorkflowAtomicTopology(
    string WorkflowAlias,
    string WorkflowSchema,
    WorkflowDatabaseEndpointIdentity WorkflowEndpoint,
    string? RadicacionAlias,
    string? RadicacionSchema,
    WorkflowDatabaseEndpointIdentity? RadicacionEndpoint,
    bool RequiresRadicacionUpdate,
    bool WorkflowTableIsInnoDb,
    bool RadicacionTableIsInnoDb,
    bool HasCrossSchemaWritePrivilege,
    bool IdempotencySchemaContractSatisfied)
{
    public bool RequiresManualRadicacionContext { get; init; }
    public bool IsSingleConnectionEligible => WorkflowTableIsInnoDb
        && IdempotencySchemaContractSatisfied
        && (!RequiresRadicacionUpdate || (
            !string.IsNullOrWhiteSpace(RadicacionAlias)
            && !string.IsNullOrWhiteSpace(RadicacionSchema)
            && RadicacionEndpoint is not null
            && WorkflowEndpoint.IsSameInstance(RadicacionEndpoint)
            && RadicacionTableIsInnoDb
            && HasCrossSchemaWritePrivilege));
}

/// <summary>
/// Confirmed, canonical result persisted before committing the transition.
/// </summary>
public sealed record CompleteWorkflowTaskResult(
    long ClosedTaskId,
    long? SuccessorTaskId,
    bool RadicacionUpdated,
    WorkflowTransitionConsistencyMode ConsistencyMode,
    long? AuditLogId)
{
    public WorkflowTaskNotificationResult Notification { get; init; } =
        WorkflowTaskNotificationResult.NotRequested;

    /// <summary>
    /// Identifies the state row created by the transition. For existing Normal
    /// transitions it defaults to the historical SuccessorTaskId value.
    /// </summary>
    public long? CreatedStateId { get; init; } = SuccessorTaskId;

    /// <summary>
    /// Explicit transition outcome. Existing callers remain Normal by default.
    /// </summary>
    public WorkflowTransitionOperation Operation { get; init; } = WorkflowTransitionOperation.Normal;

    /// <summary>
    /// Creates a terminal result without representing the final state as a
    /// successor task.
    /// </summary>
    public static CompleteWorkflowTaskResult Final(
        long closedTaskId,
        long finalStateId,
        bool radicacionUpdated,
        WorkflowTransitionConsistencyMode consistencyMode,
        long? auditLogId)
    {
        if (finalStateId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(finalStateId));
        }

        return new CompleteWorkflowTaskResult(
            closedTaskId,
            SuccessorTaskId: null,
            radicacionUpdated,
            consistencyMode,
            auditLogId)
        {
            CreatedStateId = finalStateId,
            Operation = WorkflowTransitionOperation.Final
        };
    }
}

/// <summary>
/// Durable idempotency state read under the shared transaction lock.
/// </summary>
public sealed record WorkflowIdempotencyRecord(
    WorkflowIdempotencyKey Key,
    WorkflowPayloadHash PayloadHash,
    WorkflowIdempotencyState State,
    CompleteWorkflowTaskResult? CanonicalResult)
{
    public WorkflowIdempotencyResolution Resolve(WorkflowPayloadHash requestedPayloadHash) =>
        !PayloadHash.Equals(requestedPayloadHash)
            ? WorkflowIdempotencyResolution.Conflict
            : State == WorkflowIdempotencyState.Completed && CanonicalResult is not null
                ? WorkflowIdempotencyResolution.Replay
                : WorkflowIdempotencyResolution.Proceed;
}
