using System.Collections.Generic;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexCommonContext
    {
        public required string NombreGabinete { get; init; }
        public required string RequestId { get; init; }
        public IReadOnlyList<CampoIndexacionDto> CamposIndexacion { get; init; } = new List<CampoIndexacionDto>();
        public InventarioDocumentalDto? Inventario { get; init; }
        public TrdStorageDto? Trd { get; init; }
        public ExpedienteStorageDto? Expediente { get; init; }
        public WorkflowStorageDto? Workflow { get; init; }
        public AnexoRespuestaStorageDto? AnexoRespuesta { get; init; }
        public IReadOnlyList<StorageIndexFieldInputModel> StorageCamposIndexacion { get; init; } = new List<StorageIndexFieldInputModel>();
        public StorageInventoryInputModel? StorageInventario { get; init; }
        public StorageTrdInputModel? StorageTrd { get; init; }
        public StorageExpedienteInputModel? StorageExpediente { get; init; }
        public StorageWorkflowInputModel? StorageWorkflow { get; init; }
        public StorageAnexoRespuestaInputModel? StorageAnexoRespuesta { get; init; }
    }
}
