namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

public sealed record StorageProcessingFileResult(long ManifestFileId, string LogicalFileId, string Availability,
    long? DocprocJobId, string? Processor, long? ArtifactId, int? TextLength, decimal? MeanConfidence, string? ErrorCode);

public sealed record StorageProcessingFragment(string ReferenceKey, string LogicalFileId, long DocprocJobId,
    string Processor, long ArtifactId, long ChunkId, int Sequence, int? PageNumber, string Text, string? Hash);

public sealed record StorageProcessingFragmentPage(string Availability, int Page, int PageSize,
    IReadOnlyList<StorageProcessingFragment> Fragments, string? ErrorCode = null);

public sealed record StorageProcessingDocumentResult(string Availability, int TotalFiles, int ReadyFiles,
    int PendingFiles, int FailedFiles, int UnsupportedFiles, IReadOnlyList<StorageProcessingFileResult> Files);
