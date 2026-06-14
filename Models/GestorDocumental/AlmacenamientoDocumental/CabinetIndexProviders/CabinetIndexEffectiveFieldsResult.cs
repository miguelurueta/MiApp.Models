using System.Collections.Generic;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexEffectiveFieldsResult
    {
        public IReadOnlyList<StorageIndexFieldInputModel> StorageFields { get; init; } = new List<StorageIndexFieldInputModel>();
        public IReadOnlyList<string> Warnings { get; init; } = new List<string>();
        public int OwnershipConflicts { get; init; }
    }
}
