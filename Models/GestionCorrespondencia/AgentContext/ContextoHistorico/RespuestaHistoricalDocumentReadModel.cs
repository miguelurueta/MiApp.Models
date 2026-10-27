namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalDocumentReadModel
    {
        public long Id { get; set; }
        public long IdRespuestaRadicado { get; set; }
        public string StableSourceId { get; set; } = string.Empty;
        public string SourceType { get; set; } = string.Empty;
        public long? IdAnexoRespuesta { get; set; }
        public long? IdDocumento { get; set; }
        public string? Gabinete { get; set; }
        public string ExtractionStatus { get; set; } = "pending";
        public string? SummaryText { get; set; }
        public string? FragmentsJson { get; set; }
        public int? PageCount { get; set; }
        public int? FragmentCount { get; set; }
        public string? MetadataJson { get; set; }
        public string? ContentHash { get; set; }
        public DateTime? IndexedAt { get; set; }
    }
}
