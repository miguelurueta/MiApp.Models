namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteSnapshot
    {
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public int Disco { get; init; }
        public int Carpeta { get; init; }
        public int Paginas { get; init; }
        public int TipoDocumentoEstado { get; init; }
        public string? TipoDocumento { get; init; }
        public string? UsuarioPropietario { get; init; }
        public int IdTareaWorkflow { get; init; }
        public int IdRutaWorkflow { get; init; }
        public bool HasExpedienteLink { get; init; }
        public bool IsExpedienteClosed { get; init; }
        public int SignedVersionsCount { get; init; }
        public bool IsSignedDocument { get; init; }
        public string? LastOperation { get; init; }
        public bool HasSharedDocumentRelation { get; init; }
        public long SharedDocumentRecordId { get; init; }
        public bool IsSharedDocumentRecordActive { get; init; }
        public bool HasProduccionRecord { get; init; }
        public long ProduccionRecordId { get; init; }
        public bool HasRadicadoRelacion { get; init; }
        public string? RadicadoRelacionado { get; init; }
        public WorkflowDeleteRelationState WorkflowRelationState { get; init; } =
            WorkflowDeleteRelationState.NoTask();
        public WorkflowDeleteReplacementUpdate? WorkflowReplacementUpdate { get; init; }
    }
}
