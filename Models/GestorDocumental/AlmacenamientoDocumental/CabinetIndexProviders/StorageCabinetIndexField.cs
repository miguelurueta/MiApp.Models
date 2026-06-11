namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.CabinetIndexProviders
{
    public sealed class StorageCabinetIndexField
    {
        public required string LogicalName { get; init; }
        public string? Value { get; init; }
        public bool IsRequired { get; init; }
        public string? Source { get; init; }
    }
}
