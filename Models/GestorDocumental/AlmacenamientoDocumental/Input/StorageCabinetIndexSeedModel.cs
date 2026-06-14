using System.Text.Json;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input
{
    public sealed class StorageCabinetIndexSeedModel
    {
        public string? SourceModule { get; init; }
        public string? ProviderKey { get; init; }
        public string? Version { get; init; }
        public JsonElement? Payload { get; init; }
    }
}
