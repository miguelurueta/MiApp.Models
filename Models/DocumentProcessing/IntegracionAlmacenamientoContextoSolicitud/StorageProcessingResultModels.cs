namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

/// <summary>Inspección interna de un archivo que conserva el contrato posicional existente y la causa del procesador.</summary>
/// <param name="ManifestFileId">Archivo del manifiesto confirmado.</param>
/// <param name="LogicalFileId">Identificador lógico sin ubicación física.</param>
/// <param name="Availability">Disponibilidad observada del resultado.</param>
/// <param name="DocprocJobId">Job padre existente o null.</param>
/// <param name="Processor">Procesador registrado del archivo.</param>
/// <param name="ArtifactId">Artefacto de texto disponible o null.</param>
/// <param name="TextLength">Longitud de texto conocida o null.</param>
/// <param name="MeanConfidence">Confianza OCR conocida o null.</param>
/// <param name="ErrorCode">Código histórico de disponibilidad del archivo.</param>
public sealed record StorageProcessingFileResult(long ManifestFileId, string LogicalFileId, string Availability,
    long? DocprocJobId, string? Processor, long? ArtifactId, int? TextLength, decimal? MeanConfidence, string? ErrorCode)
{
    /// <summary>Causa estructurada disponible del hijo; solo se publica mediante una proyección controlada.</summary>
    public string? ProcessorErrorCode { get; init; }
}

public sealed record StorageProcessingFragment(string ReferenceKey, string LogicalFileId, long DocprocJobId,
    string Processor, long ArtifactId, long ChunkId, int Sequence, int? PageNumber, string Text, string? Hash);

public sealed record StorageProcessingFragmentPage(string Availability, int Page, int PageSize,
    IReadOnlyList<StorageProcessingFragment> Fragments, string? ErrorCode = null);

public sealed record StorageProcessingDocumentResult(string Availability, int TotalFiles, int ReadyFiles,
    int PendingFiles, int FailedFiles, int UnsupportedFiles, IReadOnlyList<StorageProcessingFileResult> Files);
