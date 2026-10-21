namespace MiApp.Models.Models.Radicacion.Terminar;

public enum CloseRadicationFailureKind
{
    InvalidRequest, AccessDenied, NotFound, PolicyMismatch, ConcurrencyConflict,
    IdempotencyConflict, AtomicityUnavailable, Unexpected
}

public sealed record CloseRadicationCommand(long IdEstadoRadicado, int IdUsuarioGestion,
    string Alias, string ClientRequestId, string PayloadHash, string PolicyVersion,
    string RequestId, string Ip);

public sealed record CloseRadicationResult(long IdEstadoRadicado, int PreviousState,
    int CurrentState, DateTime ClosedAtUtc, bool Replayed, long AuditId);

/// <summary>Internal cause chain. Never serialize or log this exception directly.</summary>
public sealed class CloseRadicationException : Exception
{
    public CloseRadicationException(CloseRadicationFailureKind kind, string stage,
        string technicalCode, Exception? cause = null) : base(technicalCode, cause)
    { Kind = kind; Stage = stage; TechnicalCode = technicalCode; }
    public CloseRadicationFailureKind Kind { get; }
    public string Stage { get; }
    public string TechnicalCode { get; }
    public Exception? RollbackFailure { get; set; }
}

public enum RadicationPolicyConfigurationFailure { None, NotConfigured, Conflict }
public sealed record RadicationPolicyDecision(RadicationCompletionMode? Mode,
    RadicationPolicyConfigurationFailure Failure);

/// <summary>Shared pure matrix; authorization/state and Workflow resolution remain separate.</summary>
public static class RadicationCompletionPolicyRules
{
    public static RadicationPolicyDecision Evaluate(RadicationCompletionPolicyRecord record)
    {
        if (record.IdPlantilla <= 0 || record.IdTipoDocEntrante <= 0 || record.IdPlantillaTipoDocEntrante <= 0)
            return new(null, RadicationPolicyConfigurationFailure.NotConfigured);
        if (record.IdPlantilla != record.IdPlantillaTipoDocEntrante)
            return new(null, RadicationPolicyConfigurationFailure.Conflict);
        RadicationCompletionMode? mode = record.UtilTipoModuloEnvio switch
        {
            2 when record.RequiereRespuesta == 1 => RadicationCompletionMode.WorkflowManagedDestination,
            2 => RadicationCompletionMode.WorkflowConnectorSelection,
            3 => RadicationCompletionMode.CloseRadication,
            _ => null
        };
        return new(mode, mode.HasValue ? RadicationPolicyConfigurationFailure.None
            : RadicationPolicyConfigurationFailure.NotConfigured);
    }
}
