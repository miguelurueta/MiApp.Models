namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input
{
    public sealed class StorageAnexoRespuestaInputModel
    {
        public long IdRespuestaRadicado { get; init; }
        public string? NombreArchivo { get; init; }
        public string? TipoAdjunto { get; init; }
        public string? Observacion { get; init; }
    }
}
