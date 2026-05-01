using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class StorageValidationResult
    {
        public bool IsValid { get; init; }
        public List<StorageError> Errors { get; init; } = new();
    }
}