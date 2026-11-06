namespace MiApp.Models.Models.Workflow.Terminar;

/// <summary>Internal operations, never supplied by an HTTP request.</summary>
public enum WorkflowFailureOperation
{
    BindRequest, Prepare, EvaluateDocumentRequirements, ResolveTopology,
    ReadTask, ReadIdentity, ReadConnectors, ReadActivity, ReadFinalActivity,
    ReadDestination, ReadRadicacion, ReadIdempotency, LockTask,
    CloseSource, CreateState, UpdateRadicacion, BindResponse, WriteAudit,
    ReserveIdempotency, CompleteIdempotency, Commit, ReadNotification,
    RequestNotification, ResolveEvents, PersistOutbox
}

public enum WorkflowFailureCause
{
    Unknown, Unsatisfied, ReaderMissing, ReaderAmbiguous, Indeterminate,
    InvalidEvaluation, Timeout, MissingSchemaObject, AccessDenied,
    ConnectionUnavailable, ForeignKey, DuplicateKey, Concurrency, PersistenceContract,
    NotificationContextUnavailable, NotificationNoRecipient, NotificationDispatchRejected,
    NotificationNotConfigured, NotificationPartialSuccess, NotificationPersistedWarning,
    RadicacionLinkMissing, RadicacionLinkAmbiguous, RadicacionOwnerMismatch,
    RadicacionPending, RadicacionInitialContextInvalid, RadicacionConfigurationInvalid,
    RadicacionContextChanged
}

/// <summary>Only typed, non-sensitive context crosses application layers.</summary>
public sealed record WorkflowTerminationDiagnostic(
    WorkflowFailureOperation Operation,
    WorkflowFailureCause Cause = WorkflowFailureCause.Unknown,
    bool RollbackFailed = false,
    bool CleanupFailed = false);

/// <summary>Internal cause chain; never serialize this exception.</summary>
public sealed class WorkflowPersistenceFailureException(
    WorkflowFailureOperation operation,
    Exception? cause = null,
    WorkflowFailureCause failureCause = WorkflowFailureCause.Unknown)
    : InvalidOperationException("A Workflow database operation failed.", cause)
{
    public WorkflowFailureOperation Operation { get; } = operation;
    public WorkflowFailureCause FailureCause { get; } = failureCause;
}

public static class WorkflowFailureEvidence
{
    public const string RollbackFailedKey = "Workflow.RollbackFailed";
    public const string CleanupFailedKey = "Workflow.CleanupFailed";
}
