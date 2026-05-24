namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteRequest
    {
        public long IdAlmacen { get; init; }
        public string DefaultDbAlias { get; init; } = string.Empty;
        public long UsuarioId { get; init; }
        public string RequestId { get; init; } = string.Empty;
        public string IpAddress { get; init; } = string.Empty;
    }
}
