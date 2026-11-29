namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Registro administrativo durable del DDL SCRUM-453; no es una cola ni un contrato HTTP.</summary>
public sealed class StorageProcessingAdministrativeOperation
{
    /// <summary>Clave primaria interna.</summary>
    public long Id { get; set; }

    /// <summary>Identificador público opaco generado en servidor.</summary>
    public string OperationId { get; set; } = string.Empty;

    /// <summary>Digest de idempotencia por ámbito, gabinete, tipo y objetivo.</summary>
    public string OperationKey { get; set; } = string.Empty;

    /// <summary>Payload canónico interno para comparar replays; nunca se publica.</summary>
    public string CanonicalRequest { get; set; } = string.Empty;

    /// <summary>Ámbito de base resuelto por el servidor.</summary>
    public string ScopeKey { get; set; } = string.Empty;

    /// <summary>Gabinete canónico.</summary>
    public string Cabinet { get; set; } = string.Empty;

    /// <summary>Tipo de comando administrativo.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Intención u operación objetivo según tipo.</summary>
    public long? TargetId { get; set; }

    /// <summary>Backfill existente vinculado, sin duplicar su checkpoint.</summary>
    public long? BackfillId { get; set; }

    /// <summary>Revisión esperada del recurso objetivo.</summary>
    public long ExpectedRevision { get; set; }

    /// <summary>Estado de aceptación del comando.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Actor administrativo acreditado.</summary>
    public int ActorId { get; set; }

    /// <summary>Correlación del comando aceptado.</summary>
    public string RequestId { get; set; } = string.Empty;

    /// <summary>Creación UTC.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Modificación UTC cuando existe.</summary>
    public DateTime? UpdatedAt { get; set; }
}
