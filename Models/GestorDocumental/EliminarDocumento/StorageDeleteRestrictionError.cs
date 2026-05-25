namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteRestrictionError
    {
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string Type { get; init; } = "Business";
        public string? Field { get; init; }
        public int Order { get; init; }
        public string? RuleName { get; init; }
    }
}
