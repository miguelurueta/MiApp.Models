using System.ComponentModel.DataAnnotations;

namespace MiApp.Models.Models.DocumentProcessing.Office
{
    public sealed class OfficeEngineConfig
    {
        [Key]
        public long Id { get; set; }
        public string EngineKey { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string SupportedExtensions { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; }
        public int MaxParallelJobs { get; set; }
        public string? ExecutableConfigJson { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class OfficeProfileConfig
    {
        [Key]
        public long Id { get; set; }
        public string ProfileKey { get; set; } = string.Empty;
        public long EngineConfigId { get; set; }
        public string FileExtensions { get; set; } = string.Empty;
        public bool EnableTextExtraction { get; set; }
        public bool EnableLegacyConversion { get; set; }
        public int MaxChars { get; set; }
        public ulong? MaxConvertedFileBytes { get; set; }
        public string OutputDocumentMode { get; set; } = "none";
        public string ConversionFailureAction { get; set; } = "fail_job";
        public string? RetryPolicyJson { get; set; }
        public string ArtifactPolicy { get; set; } = "default";
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class OfficeJob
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

    public sealed class OfficeArtifact
    {
        [Key]
        public long Id { get; set; }
        public long OfficeJobId { get; set; }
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

    public sealed class OfficeTextChunk
    {
        [Key]
        public long Id { get; set; }
        public long OfficeJobId { get; set; }
        public long ArtifactId { get; set; }
        public int ChunkIndex { get; set; }
        public string ChunkText { get; set; } = string.Empty;
        public string? ChunkHash { get; set; }
        public int? CharStart { get; set; }
        public int? CharEnd { get; set; }
        public int? TokenCount { get; set; }
        public string? SheetName { get; set; }
        public int? PageNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
