using System;

namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalDocumentExtractionOptions
    {
        public string OperationId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public string DefaultDbAlias { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public List<RespuestaHistoricalDocumentExtractionReference> Documents { get; set; } = [];
        public int BatchSize { get; set; } = 100;
        public long MaxFileBytes { get; set; } = 10 * 1024 * 1024;
        public int MaxExtractedChars { get; set; } = 120_000;
        public int FragmentMaxChars { get; set; } = 2_000;
        public int MaxFragments { get; set; } = 80;
        public bool IncludeOcr { get; set; }
        public string? OcrProvider { get; set; }
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalDocumentExtractionReference
    {
        public string StableSourceId { get; set; } = string.Empty;
    }

    public sealed class RespuestaHistoricalDocumentExtractionBatchResult
    {
        public string OperationId { get; set; } = string.Empty;
        public string BatchId { get; set; } = string.Empty;
        public int RequestedCount { get; set; }
        public int ProcessedCount { get; set; }
        public int ReadyCount { get; set; }
        public int PendingOcrCount { get; set; }
        public int UnsupportedCount { get; set; }
        public int FailedCount { get; set; }
        public int SkippedCount { get; set; }
        public int OcrProcessedCount { get; set; }
        public int OcrReadyCount { get; set; }
        public int OcrPendingCount { get; set; }
        public int OcrFailedCount { get; set; }
        public long DurationMs { get; set; }
        public string MetaStatus { get; set; } = "pending";
        public List<RespuestaHistoricalDocumentExtractionItemResult> Items { get; set; } = [];
        public List<string> Warnings { get; set; } = [];
    }

    public sealed class RespuestaHistoricalDocumentExtractionItemResult
    {
        public string StableSourceId { get; set; } = string.Empty;
        public long? IdRespuestaRadicado { get; set; }
        public long IdDocumento { get; set; }
        public string Gabinete { get; set; } = string.Empty;
        public string? Extension { get; set; }
        public string ExtractionStatus { get; set; } = "pending";
        public string? ErrorCode { get; set; }
        public int FragmentCount { get; set; }
        public int ExtractedChars { get; set; }
        public bool OcrAttempted { get; set; }
        public string? OcrProvider { get; set; }
        public decimal? OcrMeanConfidence { get; set; }
        public long DurationMs { get; set; }
    }

    public sealed class RespuestaHistoricalDocumentExtractionFragment
    {
        public string FragmentId { get; set; } = string.Empty;
        public int Sequence { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    public static class RespuestaHistoricalDocumentExtractionStatuses
    {
        public const string Ready = "ready";
        public const string Failed = "failed";
        public const string Unsupported = "unsupported";
        public const string Pending = "pending";
        public const string PendingOcr = "pending_ocr";
        public const string LowQuality = "low_quality";
        public const string Skipped = "skipped";
        public const string SkippedDuplicate = "skipped_duplicate";
    }
}
