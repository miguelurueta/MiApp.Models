using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Enums;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class StorageTransactionResult
    {
        public long IdAlmacen { get; init; }
        public long? IdRegistroProduccionDocumental { get; init; }
        public StorageDocumentState Estado { get; init; }
    }
}
