namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Candidato interno de extracción que aún requiere autorización y verificación pura del manifiesto.</summary>
public sealed class StorageProcessingQueryCandidate
{
    /// <summary>Intención candidata.</summary>
    public long IntentId { get; set; }

    /// <summary>Ámbito interno que no se serializa como contrato público.</summary>
    public string ScopeKey { get; set; } = string.Empty;

    /// <summary>Gabinete canónico.</summary>
    public string Cabinet { get; set; } = string.Empty;

    /// <summary>Documento dentro del gabinete.</summary>
    public long DocumentId { get; set; }

    /// <summary>Manifiesto confirmado cuando existe.</summary>
    public long? ManifestId { get; set; }

    /// <summary>Versión candidata del conjunto.</summary>
    public string? ContentVersion { get; set; }

    /// <summary>Versión del perfil.</summary>
    public string ProfileVersion { get; set; } = string.Empty;

    /// <summary>Versión del extractor.</summary>
    public string ExtractorVersion { get; set; } = string.Empty;

    /// <summary>Estado de intención candidato.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Snapshot interno para verificar el conjunto; nunca devolver al cliente.</summary>
    public string PolicySnapshot { get; set; } = string.Empty;

    /// <summary>Código controlado de fallo para disponibilidad.</summary>
    public string? LastErrorCode { get; set; }
}

/// <summary>Fila interna de fragmento OCR u Office; no contiene ubicación física de artefactos.</summary>
public sealed class StorageProcessingQueryChunk
{
    /// <summary>Intención de la extracción.</summary>
    public long IntentId { get; set; }

    /// <summary>Archivo del manifiesto confirmado.</summary>
    public long ManifestFileId { get; set; }

    /// <summary>Job común interno.</summary>
    public long DocprocJobId { get; set; }

    /// <summary>Procesador OCR u Office.</summary>
    public string Processor { get; set; } = string.Empty;

    /// <summary>Artefacto interno referenciado.</summary>
    public long ArtifactId { get; set; }

    /// <summary>Fragmento persistido.</summary>
    public long ChunkId { get; set; }

    /// <summary>Referencia opaca/versionada del fragmento.</summary>
    public string ReferenceKey { get; set; } = string.Empty;

    /// <summary>Archivo lógico validado.</summary>
    public string LogicalFileId { get; set; } = string.Empty;

    /// <summary>Orden del fragmento.</summary>
    public int Sequence { get; set; }

    /// <summary>Página conocida si existe.</summary>
    public int? PageNumber { get; set; }

    /// <summary>Texto interno; entregar solo tras autorización y límites.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Hash del fragmento cuando está disponible.</summary>
    public string? Hash { get; set; }
}
