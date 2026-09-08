namespace MiApp.Models.Models.DocumentProcessing.Ocr
{
    public sealed class DocumentProcessingOcrTextRequest
    {
        public long DocprocJobId { get; set; }
        public long OcrJobId { get; set; }
        public string DefaultDbAlias { get; set; } = string.Empty;
    }

    public sealed class DocumentProcessingOcrTextResult
    {
        public bool Success { get; set; }
        public long DocprocJobId { get; set; }
        public long OcrJobId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int TextLength { get; set; }
        public string Source { get; set; } = string.Empty;
        public string? WarningCode { get; set; }
        public string? WarningMessage { get; set; }
        public DocumentProcessingOcrArtifactLocation? Artifact { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public sealed class DocumentProcessingOcrChunkPageRequest
    {
        public long DocprocJobId { get; set; }
        public long OcrJobId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string DefaultDbAlias { get; set; } = string.Empty;
    }

    public sealed class DocumentProcessingOcrChunkPageResult
    {
        public bool Success { get; set; }
        public long DocprocJobId { get; set; }
        public long OcrJobId { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public IReadOnlyList<DocumentProcessingOcrChunkView> Chunks { get; set; } = Array.Empty<DocumentProcessingOcrChunkView>();
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public sealed class DocumentProcessingOcrChunkView
    {
        public long Id { get; set; }
        public int ChunkIndex { get; set; }
        public string ChunkText { get; set; } = string.Empty;
        public string? ChunkHash { get; set; }
        public int? CharStart { get; set; }
        public int? CharEnd { get; set; }
        public int? TokenCount { get; set; }
        public int? PageNumber { get; set; }
    }

    public sealed class DocumentProcessingOcrArtifactLocation
    {
        public long ArtifactId { get; set; }
        public string ArtifactType { get; set; } = string.Empty;
        public string StorageProvider { get; set; } = string.Empty;
        public string StorageRootKey { get; set; } = string.Empty;
        public string RelativePath { get; set; } = string.Empty;
        public string? ArtifactHash { get; set; }
        public ulong? SizeBytes { get; set; }
        public string? MimeType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
