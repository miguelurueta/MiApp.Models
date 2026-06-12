using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation
{
    public sealed class StorageCompensationDbResult
    {
        public StorageCompensationDbStatus Estado { get; init; } = StorageCompensationDbStatus.Failed;
        public bool DiskUsageReverted { get; init; }
        public bool GabineteDeleted { get; init; }
        public bool InventarioAnnulled { get; init; }
        public bool IndiceElectronicoDeleted { get; init; }
        public bool ExpedienteReverted { get; init; }
        public bool UnidadReverted { get; init; }
        public bool WorkflowLogDeleted { get; init; }
        public bool AuditWritten { get; init; }
        public string ErrorMessage { get; init; } = string.Empty;
        public long DuracionMs { get; init; }
    }
}
