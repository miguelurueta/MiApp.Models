namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata
{
    public sealed class StorageDocumentPhysicalMetadata
    {
        public long TotalBytes { get; init; }
        public string TamanoLegacy { get; init; } = string.Empty;
        public string Formato { get; init; } = string.Empty;
        public int NumeroPaginas { get; init; }
        public bool PaginasCalculadasDesdeArchivo { get; init; }
    }
}
