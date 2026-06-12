namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options
{
    public sealed class StorageMetadataOptions
    {
        public int CacheTtlMinutes { get; init; } = 30;
        public bool ValidatePhysicalSchema { get; init; }
    }
}
