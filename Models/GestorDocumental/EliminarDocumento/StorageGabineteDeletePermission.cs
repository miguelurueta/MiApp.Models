namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageGabineteDeletePermission
    {
        public bool HasRow { get; init; }
        public bool EliminarRegistro { get; init; }
        public bool MasterEliminarRegistro { get; init; }
        public string Source { get; init; } = "NONE";
    }
}
