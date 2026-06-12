using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
{
    public sealed class StorageError
    {
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public StoragePhase? Phase { get; init; }
    }
}