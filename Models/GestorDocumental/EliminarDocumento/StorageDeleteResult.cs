namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteResult
    {
        public long IdAlmacen { get; init; }
        public bool Deleted { get; init; }
        public string RequestId { get; init; } = string.Empty;
    }
}
