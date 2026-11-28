namespace MiApp.Models.Models.Radicacion.Terminar;

public enum RadicationCompletionMode
{
    WorkflowManagedDestination,
    WorkflowConnectorSelection,
    CloseRadication
}

public sealed class RadicationCompletionPolicyRecord
{
    public long IdEstadoRadicado { get; set; }

    public int IdUsuarioRadicador { get; set; }

    public int IdPlantilla { get; set; }

    public int IdTipoDocEntrante { get; set; }

    public int IdPlantillaTipoDocEntrante { get; set; }

    public int Estado { get; set; }

    public long IdTareaWorkflow { get; set; }

    public int UtilTipoModuloEnvio { get; set; }

    public int RequiereRespuesta { get; set; }
}

public sealed class WorkflowTerminationPolicyRequest
{
    public long IdEstadoRadicado { get; init; }

    public int EstadoRadicacion { get; init; }

    public long IdTareaWorkflow { get; init; }

    public int IdPlantilla { get; init; }

    public int IdTipoDocEntrante { get; init; }

    public int IdUsuarioGestion { get; init; }

    public string? DefaultRadicacionAlias { get; init; }

    public string? DefaultWorkflowAlias { get; init; }

    public string RequestId { get; init; } = string.Empty;

    public RadicationCompletionMode Mode { get; init; }
}

public sealed class WorkflowTerminationPolicyResolution
{
    /// <summary>Diagnóstico interno tipado; solo la fábrica de errores proyecta sus descriptores permitidos.</summary>
    public RadicationCompletionPolicyDiagnostic? Diagnostic { get; init; }

    public bool Success { get; init; }

    public string? ErrorCode { get; init; }

    public string? UserMessage { get; init; }

    public string? TaskId { get; init; }

    public long TokenVersion { get; init; }

    public string? PolicyVersion { get; init; }

    public string? TransitionsPreviewUri { get; init; }

    public string? DestinationLabel { get; init; }

    public string? PreviewToken { get; init; }

    public string? CommandUri { get; init; }
}

public interface IWorkflowTerminationPolicyGateway
{
    Task<WorkflowTerminationPolicyResolution> ResolveAsync(
        WorkflowTerminationPolicyRequest request,
        CancellationToken cancellationToken);
}
/// <summary>Condiciones comprobadas de la consulta; no contiene mensajes ni identificadores del proveedor.</summary>
public enum RadicationCompletionPolicyFailure
{
    FeatureDisabled, RequiredClaimInvalid, RecordIdentifierInvalid,
    ManagementUserUnavailable, ManagementUserRelationInvalid, ManagementUserReadFailed,
    RecordNotFound, RecordNotActive, RecordAmbiguous, RecordReadFailed, RecordOwnerDenied,
    ConfigurationMissing, ConfigurationConflict, ConfigurationTemplateMissing, ConfigurationDocumentTypeMissing,
    ConfigurationDocumentTemplateMissing, ConfigurationModuleUnsupported, TaskLinkMissing,
    WorkflowContextInvalid, IdentityUnavailable, IdentityConfigurationInvalid, IdentityReadFailed, IdentityMismatch,
    TaskLookupEmpty, TaskLookupAmbiguous, TaskOwnerDenied, TaskOwnerInconsistent, TaskStructureInvalid,
    RadicationWorkflowLinkInvalid, ManagedResponseRequired, ManagedResponseAmbiguous,
    ManagedResponseMismatch, ManagedResponseIncomplete, ManagedApprovalPending,
    ManagedDestinationInvalid, ManagedDestinationMissing, ManagedDestinationAmbiguous, PolicyResultIncomplete, DependencyFailed, GatewayUnavailable, Unexpected
}

/// <summary>Campos permitidos para describir un resultado incompleto sin publicar sus valores.</summary>
public enum RadicationCompletionPolicyField
{
    TaskId, TokenVersion, PolicyVersion, TransitionsPreviewUri, DestinationLabel, PreviewToken, CommandUri
}

/// <summary>Operaciones de lectura o preparación reconocidas; su representación pública se resuelve en el catálogo.</summary>
public enum RadicationCompletionPolicyOperation
{
    FeatureFlag, Claims, ManagementIdentity, PolicyRecord, Configuration, WorkflowAuthorization,
    WorkflowTask, RadicationLink, ManagedResponse, ManagedApproval, ManagedDestination, PreviewToken, PolicyResult
}

/// <summary>Conserva la condición de política y la causa técnica segura durante los remapeos entre capas.</summary>
/// <param name="Reason">Condición comprobada sin texto libre ni datos personales.</param>
/// <param name="Dependency">Causa técnica tipada existente; nula cuando no se observó un fallo dependiente.</param>
/// <param name="MissingField">Nombre permitido de un campo obligatorio ausente; nunca su valor.</param>
/// <param name="Origin">Operación concreta observada cuando el contexto delegado permite identificarla.</param>
public sealed record RadicationCompletionPolicyDiagnostic(
    RadicationCompletionPolicyFailure Reason,
    MiApp.Models.Models.Workflow.Terminar.WorkflowTerminationDiagnostic? Dependency = null,
    RadicationCompletionPolicyField? MissingField = null,
    RadicationCompletionPolicyOperation? Origin = null);
