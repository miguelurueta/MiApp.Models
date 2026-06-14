namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input
{
    public sealed class StorageDocumentInputModel
    {
        public required string IdDocumento { get; init; }
        public required string ArchivoTemporalId { get; init; }
        public string? NombreOriginal { get; init; }
        public string? Extension { get; init; }
        public int NumeroPaginas { get; init; }
    }
}
