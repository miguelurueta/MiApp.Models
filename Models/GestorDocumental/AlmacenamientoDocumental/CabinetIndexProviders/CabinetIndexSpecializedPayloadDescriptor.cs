using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexSpecializedPayloadDescriptor
    {
        public string ProviderKey { get; init; } = string.Empty;
        public string Version { get; init; } = string.Empty;
        public IReadOnlyCollection<string> AllowedProperties { get; init; } = [];
        public IReadOnlyCollection<string> ForbiddenCommonProperties { get; init; } = [];
        public int MaxPayloadBytes { get; init; } = 16 * 1024;
        public bool AllowNullPayload { get; init; }
    }
}
