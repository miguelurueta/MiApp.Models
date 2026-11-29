namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Presupuestos de lectura; no habilitan OCR ni conceden autorización documental.</summary>
public sealed class StorageProcessingQueryOptions
{
    /// <summary>Máximo de documentos candidatos completos por consulta.</summary>
    public int MaxDocuments { get; set; } = 200;
    /// <summary>Máximo de fragmentos vinculados antes del filtro textual.</summary>
    public int MaxChunks { get; set; } = 10000;
    /// <summary>Máximo acumulado de bytes del conjunto original que se permite verificar en una petición.</summary>
    public ulong MaxVerificationBytes { get; set; } = 64UL * 1024 * 1024;
    /// <summary>Tiempo de cancelación cooperativa de la lectura y verificación física.</summary>
    public int TimeoutSeconds { get; set; } = 15;
}
