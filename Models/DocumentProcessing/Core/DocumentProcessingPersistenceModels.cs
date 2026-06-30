using System.ComponentModel.DataAnnotations;

namespace MiApp.Models.Models.DocumentProcessing.Core
{
    public sealed class DocumentProcessingJob
    {
        [Key]
        public long Id { get; set; }
        public string OperationId { get; set; } = string.Empty;
        public string SourceType { get; set; } = string.Empty;
        public string? RutaTemporalId { get; set; }
        public string? ArchivoTemporalId { get; set; }
        public string? StoredGabinete { get; set; }
        public long? StoredIdDocumento { get; set; }
        public string? StoredAlias { get; set; }
        public string StableSourceId { get; set; } = string.Empty;
        public string InputFilePath { get; set; } = string.Empty;
        public string? InputFileHash { get; set; }
        public ulong? InputFileSizeBytes { get; set; }
        public string FileExtension { get; set; } = string.Empty;
        public string? DetectedMimeType { get; set; }
        public string ProcessorType { get; set; } = string.Empty;
        public long? ProcessorJobId { get; set; }
        public string Status { get; set; } = "queued";
        public string Priority { get; set; } = "normal";
        public string? RequestedOutputJson { get; set; }
        public string? MetadataJson { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
        public int? CreatedByUsuarioId { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class DocumentProcessingArtifact
    {
        [Key]
        public long Id { get; set; }
        public long DocprocJobId { get; set; }
        public string ProcessorType { get; set; } = string.Empty;
        public long? ProcessorArtifactId { get; set; }
        public string ArtifactType { get; set; } = string.Empty;
        public string ArtifactPath { get; set; } = string.Empty;
        public string? ArtifactHash { get; set; }
        public ulong? SizeBytes { get; set; }
        public string? MimeType { get; set; }
        public string AccessPolicy { get; set; } = "owner";
        public DateTime CreatedAt { get; set; }
    }

    public sealed class DocumentProcessingEvent
    {
        [Key]
        public long Id { get; set; }
        public long DocprocJobId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string EventStatus { get; set; } = string.Empty;
        public string? Message { get; set; }
        public string? ErrorCode { get; set; }
        public string? MetadataJson { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
