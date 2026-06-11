using System.Collections.Generic;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class CabinetIndexEffectiveFieldsResult
    {
        public IReadOnlyList<CampoIndexacionDto> Fields { get; init; } = new List<CampoIndexacionDto>();
        public IReadOnlyList<string> Warnings { get; init; } = new List<string>();
        public int OwnershipConflicts { get; init; }
    }
}
