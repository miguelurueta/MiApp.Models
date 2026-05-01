namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class StoragePlanModel
    {
        public required StorageIdentityModel Identity { get; init; }
        public required StorageMetadataModel Metadata { get; init; }
        public required string RutaFinal { get; init; }
    }
}