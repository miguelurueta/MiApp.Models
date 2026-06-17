using System.Collections.Generic;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class StorageCabinetIndexResolution
    {
        public required string ProviderName { get; init; }
        public required string ProviderVersion { get; init; }
        public required string CabinetName { get; init; }
        public required string SourceModule { get; init; }
        public IReadOnlyList<StorageCabinetIndexField> Fields { get; init; } = new List<StorageCabinetIndexField>();
        public IReadOnlyList<string> Warnings { get; init; } = new List<string>();
        public StorageExpedienteInputModel? ResolvedExpediente { get; init; }
        public string? SourceTrace { get; init; }
    }
}
