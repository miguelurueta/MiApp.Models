namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Reúne las fuentes acreditadas bajo una transacción concreta; nunca se recibe desde HTTP.</summary>
public sealed record PreparacionTransaccionalTipologia
{
    public ActorActualizacionTipologia Actor { get; init; } = new();
    public ContextoAutorizadoTipologia Contexto { get; init; } = new();
    public PlanMutacionTipologiaDocumental Plan { get; init; } = new();
    public IReadOnlyList<ExpedienteActualizacionTipologia> Expedientes { get; init; } = [];
    public ContextoAuditoriaTipologia Auditoria { get; init; } = new();
}

/// <summary>Conserva el estado SQL necesario para comprobar originales/destino durante la recuperación propia.</summary>
public sealed record EstadoSqlRecuperacionTipologia
{
    public PlanMutacionTipologiaDocumental Plan { get; init; } = new();
    public string Radicado { get; init; } = string.Empty;
    public IReadOnlyList<ExpedienteActualizacionTipologia> Expedientes { get; init; } = [];
}

/// <summary>Expresa evidencia obtenida después de resolver o esperar la transacción anterior; no una intención de commit.</summary>
public enum EstadoConfirmacionSqlTipologia
{
    Indeterminada = 0,
    NoConfirmada = 1,
    Confirmada = 2
}

/// <summary>Resultado interno con valores comprobados, pendiente de su proyección al DTO HTTP por AutoMapper.</summary>
public sealed record ResultadoCoordinacionTipologia
{
    public string Contexto { get; init; } = string.Empty;
    public long IdDocumento { get; init; }
    public long IdRegistroProduccionDocumental { get; init; }
    public string NombreGabinete { get; init; } = string.Empty;
    public ClasificacionActualizacionTipologia Clasificacion { get; init; } = new();
    public bool CambioAplicado { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public Exception? IncidenciaResuelta { get; init; }
    [System.Text.Json.Serialization.JsonIgnore]
    public IReadOnlyList<Exception> FallosSecundarios { get; init; } = [];
}
