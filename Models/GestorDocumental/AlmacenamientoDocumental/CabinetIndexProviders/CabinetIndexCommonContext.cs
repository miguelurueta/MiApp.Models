using System.Collections.Generic;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexCommonContext
    {
        public required string NombreGabinete { get; init; }
        public required string RequestId { get; init; }
        public IReadOnlyList<StorageIndexFieldInputModel> StorageCamposIndexacion { get; init; } = new List<StorageIndexFieldInputModel>();
        public StorageInventoryInputModel? StorageInventario { get; init; }
        public StorageTrdInputModel? StorageTrd { get; init; }
        public StorageExpedienteInputModel? StorageExpediente { get; init; }
        public StorageWorkflowInputModel? StorageWorkflow { get; init; }
        public StorageAnexoRespuestaInputModel? StorageAnexoRespuesta { get; init; }
    }
}
