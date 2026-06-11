using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class StorageCabinetIndexProviderPolicy
    {
        public required string ProviderKey { get; init; }
        public required string ProviderName { get; init; }
        public string ProviderVersion { get; init; } = "1.0.0";
        public string? SourceModule { get; init; }
        public CabinetIndexSpecializedPayloadDescriptor? PayloadDescriptor { get; init; }
        public IReadOnlyDictionary<string, CabinetIndexFieldOwnershipStrategy> FieldOwnership { get; init; }
            = new Dictionary<string, CabinetIndexFieldOwnershipStrategy>();
    }
}
