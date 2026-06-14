using System.Collections.Generic;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexCommonContext
    {
        public required string NombreGabinete { get; init; }
        public required string RequestId { get; init; }
        public IReadOnlyList<StorageIndexFieldInputModel> CamposIndexacion { get; init; } = new List<StorageIndexFieldInputModel>();
        public StorageInventoryInputModel? Inventario { get; init; }
        public StorageTrdInputModel? Trd { get; init; }
        public StorageExpedienteInputModel? Expediente { get; init; }
        public StorageWorkflowInputModel? Workflow { get; init; }
        public StorageAnexoRespuestaInputModel? AnexoRespuesta { get; init; }
    }
}
