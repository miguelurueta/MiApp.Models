namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Página interna de intenciones; el servicio debe proyectarla a DTOs seguros sin snapshots ni leases.</summary>
public sealed class StorageProcessingIntentPage
{
    /// <summary>Registros internos del filtro; no se serializan directamente a HTTP.</summary>
    public IReadOnlyList<StorageProcessingIntent> Items { get; init; } = Array.Empty<StorageProcessingIntent>();
    /// <summary>Página solicitada desde uno.</summary>
    public int Page { get; init; }
    /// <summary>Cantidad máxima de elementos.</summary>
    public int PageSize { get; init; }
    /// <summary>Total del filtro dentro del ámbito resuelto por el servidor.</summary>
    public long Total { get; init; }
}
