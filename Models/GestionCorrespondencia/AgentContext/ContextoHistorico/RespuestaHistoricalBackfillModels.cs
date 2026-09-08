using System;

namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalBackfillOptions
    {
        public string OperationId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public string ProcessName { get; set; } = "respuesta_historical_backfill";
        public string CheckpointType { get; set; } = "id_respuesta_radicado";
        public string DefaultDbAlias { get; set; } = string.Empty;
        public string? TramiteDocumento { get; set; }
        public long? DesdeIdRespuestaRadicado { get; set; }
        public long? HastaIdRespuestaRadicado { get; set; }
        public int BatchSize { get; set; } = 250;
        public int? MaxRegistros { get; set; }
        public bool DryRun { get; set; }
        public bool Force { get; set; }
        public string? Reason { get; set; }
    }

    public sealed class RespuestaHistoricalBackfillSourceRow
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
    }

    public sealed class RespuestaHistoricalBackfillDocumentCandidate
    {
        public string SourceType { get; set; } = string.Empty;
        public long IdRespuestaRadicado { get; set; }
        public long? IdAnexoRespuesta { get; set; }
        public long IdDocumento { get; set; }
        public string Gabinete { get; set; } = string.Empty;
        public string StableSourceId { get; set; } = string.Empty;
        public string? NombreArchivo { get; set; }
        public string? TipoDocumento { get; set; }
        public string? Extension { get; set; }
        public string? ContentHash { get; set; }
    }

    public sealed class RespuestaHistoricalBackfillBatchResult
    {
        public string OperationId { get; set; } = string.Empty;
        public string BatchId { get; set; } = string.Empty;
        public long? FromId { get; set; }
        public long? ToId { get; set; }
        public int ReadCount { get; set; }
        public int IndexedCount { get; set; }
        public int SkippedCount { get; set; }
        public int FailedCount { get; set; }
        public int MainDocumentCount { get; set; }
        public int AttachmentCount { get; set; }
        public long? LastIdRespuestaRadicado { get; set; }
        public long DurationMs { get; set; }
        public string MetaStatus { get; set; } = "pending";
        public List<string> Warnings { get; set; } = [];
    }
}
