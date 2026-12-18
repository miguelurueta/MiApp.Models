namespace MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Proyección de lectura del esquema ra_respuesta_radicado aportado por el usuario; no crea una tabla.</summary>
public sealed class SolicitudRespuestaContextoRow
{
    public long IdRespuestaRadicado { get; init; }
    public string Radicado { get; init; } = "";
    public int IdResponsable { get; init; }
    public int IdArea { get; init; }
    public int? IdRutaWorkflow { get; init; }
    public long? IdTareaWorkflow { get; init; }
    public string? GabineteOrigen { get; init; }
    public long? IdDocumentoOrigen { get; init; }
}
