namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta
{
    public sealed class StorageAnexoRespuestaMutationReport
    {
        public string RequestId { get; init; } = string.Empty;
        public long? IdAnexoRespuesta { get; init; }
        public long IdRespuestaRadicado { get; init; }
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string NombreArchivo { get; init; } = string.Empty;
        public int RowsAffected { get; init; }
        public bool AnexoRespuestaCreated { get; init; }
        public bool RollbackExecuted { get; init; }
        public bool DuplicateDetected { get; init; }
        public string MutationStep { get; init; } = string.Empty;
        public long DurationMs { get; init; }
    }
}
