using System.Text.Json.Serialization;

namespace MiApp.Models.Models.GestorDocumental.TipologiasDocumentales.Actualizacion;

/// <summary>Identifica la auditoría exacta que debe verificarse, sin usar igualdad de tipología ni RequestId como prueba.</summary>
public sealed class ReferenciaAuditoriaTipologia
{
    public long IdAuditoriaInventario { get; init; }
    public Guid IdOperacion { get; init; }
    public long IdDocumento { get; init; }
    public long IdRegistroProduccionDocumental { get; init; }
    public string NombreGabinete { get; init; } = string.Empty;
    public int UsuarioId { get; init; }
    public string Contexto { get; init; } = string.Empty;
}

/// <summary>Distingue evidencia de lectura; NoEncontrada solo permite inferir rollback tras resolver la transacción anterior.</summary>
public enum EstadoEvidenciaAuditoriaTipologia
{
    Indeterminada = 0,
    NoEncontrada = 1,
    Coincidente = 2,
    Contradictoria = 3
}

/// <summary>Conserva un error de formato como causa interna, sin convertir corrupción en auditoría ausente.</summary>
public sealed class EvidenciaAuditoriaTipologia
{
    public required EstadoEvidenciaAuditoriaTipologia Estado { get; init; }
    public string? MotivoControlado { get; init; }
    [JsonIgnore]
    public Exception? Causa { get; init; }
    [JsonIgnore]
    public string? ContenidoInterno { get; init; }
}

/// <summary>Proyección de la PK y campos necesarios de la auditoría existente.</summary>
public sealed class AuditoriaInventarioTipologiaRow
{
    public long IdAuditoria { get; init; }
    public long? IdInventario { get; init; }
    public int? UsuarioId { get; init; }
    public string? Campos { get; init; }
}

/// <summary>Identifica únicamente el formato de las nuevas filas de actualización, sin reinterpretar auditorías históricas.</summary>
public static class FormatoAuditoriaActualizacionTipologia
{
    public const string Version = "TIPDOC-UPD-1";
}
