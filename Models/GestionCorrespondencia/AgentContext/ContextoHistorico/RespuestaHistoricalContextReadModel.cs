namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalContextReadModel
    {
        public long Id { get; set; }
        public long IdRespuestaRadicado { get; set; }
        public string? TramiteDocumento { get; set; }
        public string? Radicado { get; set; }
        public long? IdTareaWf { get; set; }
        public DateTime? FechaRespuesta { get; set; }
        public string? Destinatario { get; set; }
        public string? AreaResponsable { get; set; }
        public string? UsuarioResponsable { get; set; }
        public string ContextStatus { get; set; } = "pending";
        public decimal? QualityScore { get; set; }
        public decimal? CompletenessScore { get; set; }
        public decimal? FreshnessScore { get; set; }
        public string? ClassificationConfidence { get; set; }
        public bool PossibleMisclassification { get; set; }
        public string? CandidateTramitesJson { get; set; }
        public string? SummaryText { get; set; }
        public DateTime? IndexedAt { get; set; }
        public DateTime? SourceUpdatedAt { get; set; }
    }
}
