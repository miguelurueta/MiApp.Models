namespace MiApp.Models.Models.GestionCorrespondencia.AgentContext.ContextoHistorico
{
    public sealed class RespuestaHistoricalContextQuery
    {
        public string? TramiteDocumento { get; set; }
        public string? Radicado { get; set; }
        public long? IdTareaWf { get; set; }
        public long? IdRespuestaRadicado { get; set; }
        public int MaxRespuestas { get; set; }
        public int MaxDocumentos { get; set; }
        public bool IncludeFailedDocuments { get; set; }
    }
}
