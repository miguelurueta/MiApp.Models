using System.Collections.Generic;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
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
        public IReadOnlyList<DocumentoEntradaDto> Documentos { get; init; } = new List<DocumentoEntradaDto>();
        public IReadOnlyList<CampoIndexacionDto> CamposIndexacion { get; init; } = new List<CampoIndexacionDto>();
        public InventarioDocumentalDto? Inventario { get; init; }
        public TrdStorageDto? Trd { get; init; }
        public ExpedienteStorageDto? Expediente { get; init; }
        public WorkflowStorageDto? Workflow { get; init; }
        public AnexoRespuestaStorageDto? AnexoRespuesta { get; init; }
        public CabinetIndexSeedEnvelope? CabinetIndexSeed { get; init; }
        public IReadOnlyList<StorageDocumentInputModel> StorageDocumentos { get; init; } = new List<StorageDocumentInputModel>();
        public IReadOnlyList<StorageIndexFieldInputModel> StorageCamposIndexacion { get; init; } = new List<StorageIndexFieldInputModel>();
        public StorageInventoryInputModel? StorageInventario { get; init; }
        public StorageTrdInputModel? StorageTrd { get; init; }
        public StorageExpedienteInputModel? StorageExpediente { get; init; }
        public StorageWorkflowInputModel? StorageWorkflow { get; init; }
        public StorageAnexoRespuestaInputModel? StorageAnexoRespuesta { get; init; }
        public StorageCabinetIndexSeedModel? StorageCabinetIndexSeed { get; init; }
        public string? FullText { get; init; }
        public int NumeroPaginasDeclaradas { get; init; }
        public TipoAlmacenamientoEnum TipoAlmacenamiento { get; init; } = TipoAlmacenamientoEnum.Manual;
        public bool EvaluarCamposObligatorios { get; init; }
    }
}
