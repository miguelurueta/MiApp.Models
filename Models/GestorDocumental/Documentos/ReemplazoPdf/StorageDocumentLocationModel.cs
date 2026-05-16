namespace MiApp.Models.Models.GestorDocumental.Documentos.ReemplazoPdf
{
    public sealed class StorageDocumentLocationModel
    {
        public long IdAlmacen { get; init; }
        public int Disco { get; init; }
        public int Carpeta { get; init; }
        public int Paginas { get; init; }
        public int TipoDocumentoEstado { get; init; }
        public string? TipoDocumento { get; init; }
    }
}
