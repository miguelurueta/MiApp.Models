using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
{
    public sealed class AlmacenarDocumentoResult
    {
        public long IdAlmacen { get; init; }
        public long? IdRegistroProduccionDocumental { get; init; }
        public string NombreArchivoFinal { get; init; } = string.Empty;
        public string RequestId { get; init; } = string.Empty;
        public StorageDocumentState Estado { get; init; }
        public StorageAnexoRespuestaMutationReport? AnexoRespuestaMutationReport { get; init; }
        public string? IndexProviderKey { get; init; }
        public bool IndexResolved { get; init; }
        public string? IndexSourceTrace { get; init; }
        public bool WorkflowLogInserted { get; init; }
        public long? IdTareaWorkflow { get; init; }
        public int? IdRutaWorkflow { get; init; }
    }
}
