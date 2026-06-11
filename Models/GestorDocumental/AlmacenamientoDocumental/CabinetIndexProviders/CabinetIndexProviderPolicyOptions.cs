using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexProviderPolicyOptions
    {
        public string? ProviderKey { get; init; }
        public string? ProviderName { get; init; }
        public string? ProviderVersion { get; init; }
        public string? SourceModule { get; init; }
        public bool AllowNullPayload { get; init; } = true;
        public List<string> AllowedProperties { get; init; } = [];
        public List<string> ForbiddenCommonProperties { get; init; } = [];
        public Dictionary<string, string> FieldOwnership { get; init; } = [];
    }
}
