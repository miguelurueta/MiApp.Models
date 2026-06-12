namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata
{
    public sealed class StorageMetadataModel
    {
        public string Formato { get; init; } = string.Empty;
        public string Tamano { get; init; } = string.Empty;
        public int NumeroPaginas { get; init; }
        public string NombreFinalDocumento { get; init; } = string.Empty;
    }
}