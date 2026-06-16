using System.Text.Json;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexProviderExecutionContext
    {
        public required string RequestId { get; init; }
        public string? DefaultDbAlias { get; init; }
        public required CabinetIndexCommonContext CommonContext { get; init; }
        public JsonElement? SpecializedPayload { get; init; }
        public StorageCabinetIndexProviderPolicy? Policy { get; init; }
        public string? SourceModule { get; init; }
        public string? ProviderKey { get; init; }
        public string? PayloadVersion { get; init; }
    }
}
