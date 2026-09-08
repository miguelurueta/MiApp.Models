using System;
using System.ComponentModel.DataAnnotations;

namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalContextIndexRecord
    {
        [Key]
        public long id { get; set; }
        public string? tramite_documento { get; set; }
        public string? radicado { get; set; }
        public long? id_tarea_wf { get; set; }
        public long id_respuesta_radicado { get; set; }
        public string? radicado_respuesta { get; set; }
        public DateTime? fecha_registro { get; set; }
        public DateTime? fecha_vence { get; set; }
        public DateTime? fecha_respuesta { get; set; }
        public int? estado_respuesta { get; set; }
        public int? estado_aprobacion { get; set; }
        public string? tipo_respuesta { get; set; }
        public string? tipo_radicado { get; set; }
        public string? asunto { get; set; }
        public string? destinatario { get; set; }
        public string? area_responsable { get; set; }
        public string? usuario_responsable { get; set; }
        public string context_status { get; set; } = "pending";
        public decimal? quality_score { get; set; }
        public decimal? completeness_score { get; set; }
        public decimal? freshness_score { get; set; }
        public string? classification_confidence { get; set; }
        public bool possible_misclassification { get; set; }
        public string? candidate_tramites_json { get; set; }
        public string? summary_text { get; set; }
        public string? decision_hints_json { get; set; }
        public string? source_hash { get; set; }
        public DateTime? source_updated_at { get; set; }
        public DateTime indexed_at { get; set; }
        public DateTime? expires_at { get; set; }
        public int version { get; set; } = 1;
        public DateTime created_at { get; set; }
        public DateTime? updated_at { get; set; }
    }

    public sealed class RespuestaHistoricalDocumentIndexRecord
    {
        [Key]
        public long id { get; set; }
        public string stable_source_id { get; set; } = string.Empty;
        public string source_type { get; set; } = string.Empty;
        public long? id_respuesta_radicado { get; set; }
        public long? id_anexo_respuesta { get; set; }
        public long id_documento { get; set; }
        public string gabinete { get; set; } = string.Empty;
        public string? nombre_archivo { get; set; }
        public string? tipo_documento { get; set; }
        public string? content_type { get; set; }
        public string? extension { get; set; }
        public string? content_hash { get; set; }
        public string extraction_status { get; set; } = "pending";
        public string? extraction_error_code { get; set; }
        public string? extraction_error_message { get; set; }
        public string? summary_text { get; set; }
        public string? fragments_json { get; set; }
        public string? metadata_json { get; set; }
        public int? page_count { get; set; }
        public int? fragment_count { get; set; }
        public DateTime? indexed_at { get; set; }
        public DateTime? last_attempt_at { get; set; }
        public int version { get; set; } = 1;
        public DateTime created_at { get; set; }
        public DateTime? updated_at { get; set; }
    }

    public sealed class RespuestaHistoricalDocumentFragmentRecord
    {
        [Key]
        public long id { get; set; }
        public long document_context_id { get; set; }
        public string stable_source_id { get; set; } = string.Empty;
        public string stable_source_hash { get; set; } = string.Empty;
        public string fragment_id { get; set; } = string.Empty;
        public string fragment_hash { get; set; } = string.Empty;
        public int? page_number { get; set; }
        public int sequence { get; set; }
        public string fragment_text { get; set; } = string.Empty;
        public int? token_estimate { get; set; }
        public string? metadata_json { get; set; }
        public DateTime created_at { get; set; }
    }

    public sealed class RespuestaHistoricalContextEventRecord
    {
        [Key]
        public long id { get; set; }
        public string operation_id { get; set; } = string.Empty;
        public string event_type { get; set; } = string.Empty;
        public string event_status { get; set; } = "pending";
        public string? tramite_documento { get; set; }
        public string? radicado { get; set; }
        public long? id_tarea_wf { get; set; }
        public long? id_respuesta_radicado { get; set; }
        public long? id_anexo_respuesta { get; set; }
        public long? id_documento { get; set; }
        public string? gabinete { get; set; }
        public string? payload_json { get; set; }
        public string? error_code { get; set; }
        public string? error_message { get; set; }
        public int retry_count { get; set; }
        public DateTime created_at { get; set; }
        public DateTime? processed_at { get; set; }
        public DateTime? updated_at { get; set; }
    }

    public sealed class RespuestaHistoricalIndexOperationRecord
    {
        [Key]
        public long id { get; set; }
        public string operation_id { get; set; } = string.Empty;
        public string operation_type { get; set; } = string.Empty;
        public string operation_status { get; set; } = "accepted";
        public string? request_id { get; set; }
        public string? default_db_alias { get; set; }
        public string? triggered_by_user_id { get; set; }
        public string? triggered_by_user_name { get; set; }
        public string? reason { get; set; }
        public bool dry_run { get; set; }
        public bool force { get; set; }
        public string? tramite_documento { get; set; }
        public long? desde_id_respuesta_radicado { get; set; }
        public long? hasta_id_respuesta_radicado { get; set; }
        public DateTime? desde_fecha { get; set; }
        public DateTime? hasta_fecha { get; set; }
        public int? batch_size { get; set; }
        public int? max_registros { get; set; }
        public int processed_count { get; set; }
        public int skipped_count { get; set; }
        public int failed_count { get; set; }
        public int stale_count { get; set; }
        public int enqueued_count { get; set; }
        public string? previous_checkpoint_json { get; set; }
        public string? current_checkpoint_json { get; set; }
        public string? payload_json { get; set; }
        public string? warnings_json { get; set; }
        public string? error_code { get; set; }
        public string? error_message { get; set; }
        public DateTime? started_at { get; set; }
        public DateTime? finished_at { get; set; }
        public DateTime created_at { get; set; }
        public DateTime? updated_at { get; set; }
    }

    public sealed class RespuestaHistoricalContextCheckpointRecord
    {
        [Key]
        public long id { get; set; }
        public string process_name { get; set; } = string.Empty;
        public string checkpoint_type { get; set; } = string.Empty;
        public long? last_id_respuesta_radicado { get; set; }
        public DateTime? last_source_updated_at { get; set; }
        public long? last_event_id { get; set; }
        public string status { get; set; } = "active";
        public string? metadata_json { get; set; }
        public DateTime created_at { get; set; }
        public DateTime? updated_at { get; set; }
    }
}
