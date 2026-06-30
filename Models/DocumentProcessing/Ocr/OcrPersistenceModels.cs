using System.ComponentModel.DataAnnotations;

namespace MiApp.Models.Models.DocumentProcessing.Ocr
{
    public sealed class OcrEngineConfig
    {
        [Key]
        public long Id { get; set; }
        public string EngineKey { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Languages { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; }
        public int MaxParallelJobs { get; set; }
        public string? ExecutableConfigJson { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class OcrProfileConfig
    {
        [Key]
        public long Id { get; set; }
        public string ProfileKey { get; set; } = string.Empty;
        public long EngineConfigId { get; set; }
        public string SourceKind { get; set; } = string.Empty;
        public string FileExtensions { get; set; } = string.Empty;
        public bool ForceOcr { get; set; }
        public bool RedoOcr { get; set; }
        public bool SkipText { get; set; }
        public bool Deskew { get; set; }
        public int OptimizeLevel { get; set; }
        public int MinTextLength { get; set; }
        public decimal MinMeanConfidence { get; set; }
        public ulong? MaxFileBytes { get; set; }
        public int? MaxPages { get; set; }
        public string OutputPdfMode { get; set; } = "pdf";
        public string? PdfaVersion { get; set; }
        public bool ValidatePdfa { get; set; }
        public string PdfaFailureAction { get; set; } = "fallback_pdf";
        public string? RetryPolicyJson { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class OcrJob
    {
        [Key]
        public long Id { get; set; }
        public string OperationId { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string InputFilePath { get; set; } = string.Empty;
        public string? InputFileHash { get; set; }
        public ulong? InputFileSizeBytes { get; set; }
        public long? ProfileConfigId { get; set; }
        public string Provider { get; set; } = string.Empty;
        public string Status { get; set; } = "prepared";
        public decimal? MeanConfidence { get; set; }
        public int? TextLength { get; set; }
        public int? PageCount { get; set; }
        public int AttemptCount { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
        public string? SelectedConfigJson { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class OcrArtifact
    {
        [Key]
        public long Id { get; set; }
        public long OcrJobId { get; set; }
        public string ArtifactType { get; set; } = string.Empty;
        public string ArtifactPath { get; set; } = string.Empty;
        public string? StorageProvider { get; set; }
        public string? StorageRootKey { get; set; }
        public string? RelativePath { get; set; }
        public string? ArtifactHash { get; set; }
        public ulong? SizeBytes { get; set; }
        public string? MimeType { get; set; }
        public string RetentionPolicy { get; set; } = "default";
        public DateTime CreatedAt { get; set; }
    }

    public sealed class OcrTextChunk
    {
        [Key]
        public long Id { get; set; }
        public long OcrJobId { get; set; }
        public long ArtifactId { get; set; }
        public int ChunkIndex { get; set; }
        public string ChunkText { get; set; } = string.Empty;
        public string? ChunkHash { get; set; }
        public int? CharStart { get; set; }
        public int? CharEnd { get; set; }
        public int? TokenCount { get; set; }
        public int? PageNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
