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
