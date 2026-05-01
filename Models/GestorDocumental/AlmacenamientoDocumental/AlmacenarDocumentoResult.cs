using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class AlmacenarDocumentoResult
    {
        public long IdAlmacen { get; init; }
        public long? IdRegistroProduccionDocumental { get; init; }
        public string NombreArchivoFinal { get; init; } = string.Empty;
        public string RequestId { get; init; } = string.Empty;
        public StorageDocumentState Estado { get; init; }
    }
}