using System;

namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalIncrementalOptions
    {
        public string OperationId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public string ProcessName { get; set; } = "respuesta_historical_incremental";
        public string CheckpointType { get; set; } = "id_respuesta_radicado";
        public string DefaultDbAlias { get; set; } = string.Empty;
        public string Mode { get; set; } = RespuestaHistoricalIncrementalModes.ByIdPlusReconciliation;
        public string Capability { get; set; } = RespuestaHistoricalIncrementalCapabilities.InsertOnly;
        public string? TramiteDocumento { get; set; }
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public DateTime? DesdeFechaActualizacion { get; set; }
        public DateTime? HastaFechaActualizacion { get; set; }
        public int BatchSize { get; set; } = 250;
        public int? MaxRegistros { get; set; }
        public bool SourceHasReliableUpdatedAt { get; set; }
        public string? UpdatedAtColumnName { get; set; }
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalReconciliationOptions
    {
        public string OperationId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public string ProcessName { get; set; } = "respuesta_historical_reconciliation";
        public string CheckpointType { get; set; } = "reconciliation_window";
        public string DefaultDbAlias { get; set; } = string.Empty;
        public string Mode { get; set; } = RespuestaHistoricalIncrementalModes.Reconciliation;
        public string Capability { get; set; } = RespuestaHistoricalIncrementalCapabilities.Reconciliation;
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public DateTime? DesdeFechaRespuesta { get; set; }
        public DateTime? HastaFechaRespuesta { get; set; }
        public int BatchSize { get; set; } = 250;
        public int? MaxRegistros { get; set; }
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalIncrementalSourceRow
    {
        public long IdRespuestaRadicado { get; set; }
        public string? TramiteDocumento { get; set; }
        public string? Radicado { get; set; }
        public long? IdTareaWf { get; set; }
        public string? RadicadoRespuesta { get; set; }
        public DateTime? FechaRegistro { get; set; }
        public DateTime? FechaVence { get; set; }
        public DateTime? FechaRespuesta { get; set; }
        public int? EstadoRespuesta { get; set; }
        public int? EstadoAprobacion { get; set; }
        public string? TipoRespuesta { get; set; }
        public string? TipoRadicado { get; set; }
        public string? Asunto { get; set; }
        public string? Destinatario { get; set; }
        public string? AreaResponsable { get; set; }
        public string? UsuarioResponsable { get; set; }
        public long? IdImagenRespuesta { get; set; }
        public DateTime? SourceUpdatedAt { get; set; }
        public string DetectionMode { get; set; } = RespuestaHistoricalIncrementalModes.ByIdPlusReconciliation;
        public string Capability { get; set; } = RespuestaHistoricalIncrementalCapabilities.InsertOnly;
        public DateTime? ReliableUpdatedAt { get; set; }
    }

    public sealed class RespuestaHistoricalIncrementalBatchResult
    {
        public string OperationId { get; set; } = string.Empty;
        public string BatchId { get; set; } = string.Empty;
        public string Mode { get; set; } = string.Empty;
        public string Capability { get; set; } = string.Empty;
        public long? PreviousCheckpointId { get; set; }
        public long? NewCheckpointId { get; set; }
        public DateTime? PreviousCheckpointUpdatedAt { get; set; }
        public DateTime? NewCheckpointUpdatedAt { get; set; }
        public int DetectedCount { get; set; }
        public int UpdatedCount { get; set; }
        public int SkippedSameHashCount { get; set; }
        public int FailedCount { get; set; }
        public int ReconciledCount { get; set; }
        public int MainDocumentCount { get; set; }
        public int AttachmentCount { get; set; }
        public long DurationMs { get; set; }
        public string MetaStatus { get; set; } = "pending";
        public List<string> Warnings { get; set; } = [];
    }

    public static class RespuestaHistoricalIncrementalModes
    {
        public const string ByIdPlusReconciliation = "by_id_plus_reconciliation";
        public const string ByUpdatedAt = "by_updated_at";
        public const string Reconciliation = "reconciliation";
    }

    public static class RespuestaHistoricalIncrementalCapabilities
    {
        public const string InsertOnly = "insert_only";
        public const string UpdatedAtIncremental = "updated_at_incremental";
        public const string Reconciliation = "reconciliation";
    }
}
