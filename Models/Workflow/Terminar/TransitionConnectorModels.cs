namespace MiApp.Models.Models.Workflow.Terminar;

public enum ConnectorSource { Ruta = 1, Flujo = 2 }

public sealed class RouteTransitionConnectorRecord
{
    public string? DestinationActivityName { get; set; }
    public uint Id_Actividad_Siguiente { get; set; }
    public uint Listado_Actividades_Workflow_Id_Actividad { get; set; }
    public int id_Ruta { get; set; }
    public uint Prioridad_Actividad { get; set; }
    public int Ienti_Grafica_Actividad { get; set; }
    public uint id_actividades_disponibles_envio { get; set; }
    public int Estado_evia_correo { get; set; }
    public int Estado_soicita_autorizacion { get; set; }
    public int Estado_soicita_autorizacion_firma_digital { get; set; }
    public int Estado_copia_estructura { get; set; }
    public int Estado_asigna_expediente { get; set; }
    public int estado_firma_digital { get; set; }
    public int estado_valida_balanceo { get; set; }
}

public sealed class FlowTransitionConnectorRecord
{
    public string? DestinationActivityName { get; set; }
    public uint ID_REGISTRO_ACTIVIDAD_ENVIO { get; set; }
    public int wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO { get; set; }
    public uint ID_ACTIVIDAD_FUENTE { get; set; }
    public int ID_ACTIVIDAD_DESTINO { get; set; }
    public int IDENT_ACTIVIDAD_FLUJO_TRAB_FUENTE { get; set; }
    public int IDENT_ACTIVIDAD_FLUJO_TRAB_DESTINO { get; set; }
    public int? ID_USUARIO_WORKFLOW_FUENTE { get; set; }
    public int? ID_USUARIO_WORKFLOW_DESTINO { get; set; }
    public int Estado_evia_correo { get; set; }
    public int Estado_soicita_autorizacion { get; set; }
    public int Estado_soicita_autorizacion_firma_digital { get; set; }
    public int Estado_copia_estructura { get; set; }
    public int Estado_asigna_expediente { get; set; }
    public int estado_firma_digital { get; set; }
    public int estado_valida_balanceo { get; set; }
    public int Estado_copia_estructura_total { get; set; }
}

public sealed record ConnectorRuleSet(
    bool? RequiresResponse,
    bool? RequiresAuthorization,
    bool? RequiresDigitalSignatureAuthorization,
    bool? CopiesStructure,
    bool? AssignsCaseFile,
    bool? RequiresDigitalSignature,
    bool? ValidatesBalancing,
    bool? CopiesCompleteStructure,
    IReadOnlySet<string> IndeterminateRules,
    IReadOnlyDictionary<string, string> Traceability)
{
    public bool EmailNotificationEnabled { get; init; }
}

public sealed record ResolvedTransitionConnector(
    long Id,
    int SourceActivityId,
    int DestinationActivityId,
    int? SourceFlowActivityId,
    int? DestinationFlowActivityId,
    string? Name,
    string? Type,
    int Priority,
    ConnectorSource Source,
    bool PermissionEffective,
    ConnectorRuleSet Rules)
{
    public int? DestinationWorkflowUserId { get; init; }
    public int? SourceWorkflowUserId { get; init; }
    public string? DestinationActivityName { get; init; }
}

public sealed record ConnectorRuleViolation(
    string Code,
    string UserMessage,
    string Rule,
    string Severity,
    IReadOnlyDictionary<string, string>? Metadata = null);

public sealed record ConnectorRuleValidationResult(
    ResolvedTransitionConnector Connector,
    bool Allowed,
    IReadOnlyList<ConnectorRuleViolation> Violations,
    IReadOnlyList<string> SatisfiedRequirements,
    IReadOnlyList<string> PendingRequirements);

public sealed record TransitionResolutionContext(
    long TaskId,
    int UserId,
    int RouteId,
    int SourceActivityId,
    int? SourceFlowActivityId,
    int? WorkflowId,
    int? EffectiveGroupId,
    string? WorkflowAlias)
{
    public long StateId { get; init; }
    public string? RouteName { get; init; }
}

public enum TransitionConnectorSelectionStatus
{
    Success,
    AccessDenied,
    ConfigurationIncomplete,
    UnexpectedFailure,
    TaskNotFoundOrInactive,
    ConcurrencyConflict
}

public sealed record TransitionConnectorSelectionResult(
    TransitionConnectorSelectionStatus Status,
    ConnectorSource? Source,
    IReadOnlyList<ResolvedTransitionConnector> Connectors)
{
    public WorkflowTerminationDiagnostic? Diagnostic { get; init; }
}
