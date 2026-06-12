using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core
{
    public sealed class StoragePlanModel
    {
        public required StorageIdentityModel Identity { get; init; }
        public required StorageMetadataModel Metadata { get; init; }
        public required string RutaFinal { get; init; }
    }
}