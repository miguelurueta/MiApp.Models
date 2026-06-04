using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteMutationReport
    {
        public string RequestId { get; init; } = string.Empty;
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public int Disco { get; init; }
        public int Carpeta { get; init; }
        public int PaginasLiberadas { get; init; }
        public long ProduccionRecordId { get; init; }
        public long? InventarioRecordId { get; init; }
        public int? ExpedienteId { get; init; }
        public int? UnidadConservacionId { get; init; }
        public int? IdTipoUnidadConservacion { get; init; }
        public long SharedDocumentRecordId { get; init; }
        public long? WorkflowReplacementDocumentId { get; init; }
        public int ResponseAttachmentRowsFound { get; init; }
        public int ResponseAttachmentRowsDeleted { get; init; }
        public bool ResponseAttachmentCleanupExecuted { get; init; }
        public bool ResponseAttachmentCleanupFailed { get; init; }
        public bool RollbackExecuted { get; init; }
        public bool DbCommitSuccess { get; init; }
        public bool ReadyForPhysicalPhase { get; init; }
        public Dictionary<string, int> RowsAffected { get; init; } = new();
        public string? RutaDig { get; init; }
        public string? RutaXml { get; init; }
        public string? RutaFxl { get; init; }
    }
}
