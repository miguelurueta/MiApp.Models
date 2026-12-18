namespace MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext;

/// <summary>Proyeccion interna de ra_contex_solic_context_index; no constituye un contrato HTTP ni concede permisos.</summary>
public sealed class SolicitudContextoFila
{
    /// <summary>Valor de id; obligatorio en la proyeccion.</summary>
    public long Id { get; set; }
    /// <summary>Valor de scope_key; obligatorio en la proyeccion.</summary>
    public string ScopeKey { get; set; } = "";
    /// <summary>Valor de context_key; obligatorio en la proyeccion.</summary>
    public string ContextKey { get; set; } = "";
    /// <summary>Valor de solicitud_identity; obligatorio en la proyeccion.</summary>
    public string SolicitudIdentity { get; set; } = "";
    /// <summary>Valor de radicado; admite ausencia.</summary>
    public string? Radicado { get; set; }
    /// <summary>Valor de id_tarea_wf; admite ausencia.</summary>
    public long? IdTareaWf { get; set; }
    /// <summary>Valor de id_solicitud; admite ausencia.</summary>
    public long? IdSolicitud { get; set; }
    /// <summary>Valor de context_status; obligatorio en la proyeccion.</summary>
    public string ContextStatus { get; set; } = "";
    /// <summary>Valor de inventory_complete; obligatorio en la proyeccion.</summary>
    public bool InventoryComplete { get; set; }
    /// <summary>Valor de documents_found; obligatorio en la proyeccion.</summary>
    public int DocumentsFound { get; set; }
    /// <summary>Valor de documents_indexed; obligatorio en la proyeccion.</summary>
    public int DocumentsIndexed { get; set; }
    /// <summary>Valor de documents_ready; obligatorio en la proyeccion.</summary>
    public int DocumentsReady { get; set; }
    /// <summary>Valor de documents_pending; obligatorio en la proyeccion.</summary>
    public int DocumentsPending { get; set; }
    /// <summary>Valor de documents_processing; obligatorio en la proyeccion.</summary>
    public int DocumentsProcessing { get; set; }
    /// <summary>Valor de documents_paused; obligatorio en la proyeccion.</summary>
    public int DocumentsPaused { get; set; }
    /// <summary>Valor de documents_excluded; obligatorio en la proyeccion.</summary>
    public int DocumentsExcluded { get; set; }
    /// <summary>Valor de documents_partial; obligatorio en la proyeccion.</summary>
    public int DocumentsPartial { get; set; }
    /// <summary>Valor de documents_failed; obligatorio en la proyeccion.</summary>
    public int DocumentsFailed { get; set; }
    /// <summary>Valor de documents_unsupported; obligatorio en la proyeccion.</summary>
    public int DocumentsUnsupported { get; set; }
    /// <summary>Valor de documents_stale; obligatorio en la proyeccion.</summary>
    public int DocumentsStale { get; set; }
    /// <summary>Valor de quality_score; admite ausencia.</summary>
    public decimal? QualityScore { get; set; }
    /// <summary>Valor de completeness_score; admite ausencia.</summary>
    public decimal? CompletenessScore { get; set; }
    /// <summary>Valor de freshness_score; admite ausencia.</summary>
    public decimal? FreshnessScore { get; set; }
    /// <summary>Valor de source_hash; admite ausencia.</summary>
    public string? SourceHash { get; set; }
    /// <summary>Valor de source_updated_at en UTC; admite ausencia.</summary>
    public DateTime? SourceUpdatedAt { get; set; }
    /// <summary>Valor de indexed_at en UTC; admite ausencia.</summary>
    public DateTime? IndexedAt { get; set; }
    /// <summary>Valor de context_version; obligatorio en la proyeccion.</summary>
    public long ContextVersion { get; set; }
    /// <summary>Valor de metadata_json; admite ausencia.</summary>
    public string? MetadataJson { get; set; }
    /// <summary>Valor de created_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Valor de updated_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Proyeccion interna de ra_contex_solic_document_index; no constituye un contrato HTTP ni concede permisos.</summary>
public sealed class SolicitudDocumentoFila
{
    /// <summary>Valor de id; obligatorio en la proyeccion.</summary>
    public long Id { get; set; }
    /// <summary>Valor de context_id; obligatorio en la proyeccion.</summary>
    public long ContextId { get; set; }
    /// <summary>Valor de source_key; obligatorio en la proyeccion.</summary>
    public string SourceKey { get; set; } = "";
    /// <summary>Valor de source_type; obligatorio en la proyeccion.</summary>
    public string SourceType { get; set; } = "";
    /// <summary>Valor de id_documento; obligatorio en la proyeccion.</summary>
    public long IdDocumento { get; set; }
    /// <summary>Valor de gabinete; obligatorio en la proyeccion.</summary>
    public string Gabinete { get; set; } = "";
    /// <summary>Valor de stable_source_id; obligatorio en la proyeccion.</summary>
    public string StableSourceId { get; set; } = "";
    /// <summary>Valor de source_version; admite ausencia.</summary>
    public string? SourceVersion { get; set; }
    /// <summary>Valor de extraction_ref; admite ausencia.</summary>
    public string? ExtractionRef { get; set; }
    /// <summary>Valor de nombre_archivo; admite ausencia.</summary>
    public string? NombreArchivo { get; set; }
    /// <summary>Valor de tipo_documento; admite ausencia.</summary>
    public string? TipoDocumento { get; set; }
    /// <summary>Valor de content_type; admite ausencia.</summary>
    public string? ContentType { get; set; }
    /// <summary>Valor de extension; admite ausencia.</summary>
    public string? Extension { get; set; }
    /// <summary>Valor de content_hash; admite ausencia.</summary>
    public string? ContentHash { get; set; }
    /// <summary>Valor de extraction_status; obligatorio en la proyeccion.</summary>
    public string ExtractionStatus { get; set; } = "";
    /// <summary>Valor de availability_reason; admite ausencia.</summary>
    public string? AvailabilityReason { get; set; }
    /// <summary>Valor de extraction_error_code; admite ausencia.</summary>
    public string? ExtractionErrorCode { get; set; }
    /// <summary>Valor de extraction_error_message; admite ausencia.</summary>
    public string? ExtractionErrorMessage { get; set; }
    /// <summary>Valor de policy_version; admite ausencia.</summary>
    public string? PolicyVersion { get; set; }
    /// <summary>Valor de metadata_json; admite ausencia.</summary>
    public string? MetadataJson { get; set; }
    /// <summary>Valor de page_count; admite ausencia.</summary>
    public int? PageCount { get; set; }
    /// <summary>Valor de fragment_count; admite ausencia.</summary>
    public int? FragmentCount { get; set; }
    /// <summary>Valor de context_version; obligatorio en la proyeccion.</summary>
    public long ContextVersion { get; set; }
    /// <summary>Valor de indexed_at en UTC; admite ausencia.</summary>
    public DateTime? IndexedAt { get; set; }
    /// <summary>Valor de source_updated_at en UTC; admite ausencia.</summary>
    public DateTime? SourceUpdatedAt { get; set; }
    /// <summary>Valor de created_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Valor de updated_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Proyeccion interna de ra_contex_solic_document_fragment; no constituye un contrato HTTP ni concede permisos.</summary>
public sealed class SolicitudFragmentoFila
{
    /// <summary>Valor de id; obligatorio en la proyeccion.</summary>
    public long Id { get; set; }
    /// <summary>Valor de document_context_id; obligatorio en la proyeccion.</summary>
    public long DocumentContextId { get; set; }
    /// <summary>Valor de fragment_key; obligatorio en la proyeccion.</summary>
    public string FragmentKey { get; set; } = "";
    /// <summary>Valor de extraction_ref; obligatorio en la proyeccion.</summary>
    public string ExtractionRef { get; set; } = "";
    /// <summary>Valor de fragment_id; obligatorio en la proyeccion.</summary>
    public string FragmentId { get; set; } = "";
    /// <summary>Valor de source_file_ref; admite ausencia.</summary>
    public string? SourceFileRef { get; set; }
    /// <summary>Valor de page_number; admite ausencia.</summary>
    public int? PageNumber { get; set; }
    /// <summary>Valor de selection_order; obligatorio en la proyeccion.</summary>
    public int SelectionOrder { get; set; }
    /// <summary>Valor de token_estimate; admite ausencia.</summary>
    public int? TokenEstimate { get; set; }
    /// <summary>Valor de metadata_json; admite ausencia.</summary>
    public string? MetadataJson { get; set; }
    /// <summary>Valor de created_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>Proyeccion interna de ra_contex_solic_document_event; no constituye un contrato HTTP ni concede permisos.</summary>
public sealed class SolicitudEventoFila
{
    /// <summary>Valor de id; obligatorio en la proyeccion.</summary>
    public long Id { get; set; }
    /// <summary>Valor de scope_key; obligatorio en la proyeccion.</summary>
    public string ScopeKey { get; set; } = "";
    /// <summary>Valor de event_key; obligatorio en la proyeccion.</summary>
    public string EventKey { get; set; } = "";
    /// <summary>Valor de context_id; admite ausencia.</summary>
    public long? ContextId { get; set; }
    /// <summary>Valor de document_context_id; admite ausencia.</summary>
    public long? DocumentContextId { get; set; }
    /// <summary>Valor de source_key; admite ausencia.</summary>
    public string? SourceKey { get; set; }
    /// <summary>Valor de source_version; admite ausencia.</summary>
    public string? SourceVersion { get; set; }
    /// <summary>Valor de extraction_ref; admite ausencia.</summary>
    public string? ExtractionRef { get; set; }
    /// <summary>Valor de event_type; obligatorio en la proyeccion.</summary>
    public string EventType { get; set; } = "";
    /// <summary>Valor de event_status; obligatorio en la proyeccion.</summary>
    public string EventStatus { get; set; } = "";
    /// <summary>Valor de payload_json; admite ausencia.</summary>
    public string? PayloadJson { get; set; }
    /// <summary>Valor de error_code; admite ausencia.</summary>
    public string? ErrorCode { get; set; }
    /// <summary>Valor de error_message; admite ausencia.</summary>
    public string? ErrorMessage { get; set; }
    /// <summary>Valor de retry_count; obligatorio en la proyeccion.</summary>
    public int RetryCount { get; set; }
    /// <summary>Valor de next_attempt_at en UTC; admite ausencia.</summary>
    public DateTime? NextAttemptAt { get; set; }
    /// <summary>Valor de lease_owner; admite ausencia.</summary>
    public string? LeaseOwner { get; set; }
    /// <summary>Valor de lease_until en UTC; admite ausencia.</summary>
    public DateTime? LeaseUntil { get; set; }
    /// <summary>Valor de created_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Valor de processed_at en UTC; admite ausencia.</summary>
    public DateTime? ProcessedAt { get; set; }
    /// <summary>Valor de updated_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Proyeccion interna de ra_contex_solic_checkpoint; no constituye un contrato HTTP ni concede permisos.</summary>
public sealed class SolicitudCheckpointFila
{
    /// <summary>Valor de id; obligatorio en la proyeccion.</summary>
    public long Id { get; set; }
    /// <summary>Valor de scope_key; obligatorio en la proyeccion.</summary>
    public string ScopeKey { get; set; } = "";
    /// <summary>Valor de partition_key; obligatorio en la proyeccion.</summary>
    public string PartitionKey { get; set; } = "";
    /// <summary>Valor de process_name; obligatorio en la proyeccion.</summary>
    public string ProcessName { get; set; } = "";
    /// <summary>Valor de checkpoint_type; obligatorio en la proyeccion.</summary>
    public string CheckpointType { get; set; } = "";
    /// <summary>Valor de cursor_json; admite ausencia.</summary>
    public string? CursorJson { get; set; }
    /// <summary>Valor de last_processed_at en UTC; admite ausencia.</summary>
    public DateTime? LastProcessedAt { get; set; }
    /// <summary>Valor de status; obligatorio en la proyeccion.</summary>
    public string Status { get; set; } = "";
    /// <summary>Valor de revision; obligatorio en la proyeccion.</summary>
    public long Revision { get; set; }
    /// <summary>Valor de metadata_json; admite ausencia.</summary>
    public string? MetadataJson { get; set; }
    /// <summary>Valor de created_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Valor de updated_at en UTC; obligatorio en la proyeccion.</summary>
    public DateTime UpdatedAt { get; set; }
}

