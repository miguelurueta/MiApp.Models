namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta
{
    public sealed class StorageAnexoRespuestaParentValidationRow
    {
        public long IdRespuestaRadicado { get; init; }
        public string? Radicado { get; init; }
        public int? EstadoRespuesta { get; init; }
        public int? EstadoAprobacion { get; init; }
        public long? IdImagenRespuesta { get; init; }
        public string? GabineteRespuesta { get; init; }
    }
}
