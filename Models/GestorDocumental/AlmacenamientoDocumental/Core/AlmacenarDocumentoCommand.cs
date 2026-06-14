using System.Collections.Generic;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
{
    public sealed class AlmacenarDocumentoCommand
    {
        public required string NombreGabinete { get; init; }
        public required string RutaTemporalId { get; init; }
        public required string NombreDocumento { get; init; }
        public required string RequestId { get; init; }
        public required IReadOnlyList<StorageDocumentInputModel> Documentos { get; init; }
        public IReadOnlyList<StorageIndexFieldInputModel> CamposIndexacion { get; init; } = new List<StorageIndexFieldInputModel>();
        public StorageInventoryInputModel? Inventario { get; init; }
        public StorageTrdInputModel? Trd { get; init; }
        public StorageExpedienteInputModel? Expediente { get; init; }
        public StorageWorkflowInputModel? Workflow { get; init; }
        public StorageAnexoRespuestaInputModel? AnexoRespuesta { get; init; }
        public StorageCabinetIndexSeedModel? CabinetIndexSeed { get; init; }
        public string? FullText { get; init; }
        public int NumeroPaginasDeclaradas { get; init; }
        public TipoAlmacenamientoEnum TipoAlmacenamiento { get; init; } = TipoAlmacenamientoEnum.Manual;
        public bool EvaluarCamposObligatorios { get; init; }
    }
}
