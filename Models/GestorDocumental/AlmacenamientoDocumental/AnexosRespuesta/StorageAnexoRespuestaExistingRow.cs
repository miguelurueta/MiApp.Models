namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta
{
    public sealed class StorageAnexoRespuestaExistingRow
    {
        public long IdAnexoRespuesta { get; init; }
        public long IdRespuestaRadicado { get; init; }
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string NombreArchivo { get; init; } = string.Empty;
    }
}
