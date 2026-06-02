namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class StorageDeleteRestrictionContext
    {
        public long IdAlmacen { get; init; }
        public string NombreGabinete { get; init; } = string.Empty;
        public string SourceModule { get; init; } = string.Empty;
        public long UsuarioId { get; init; }
        public string DefaultDbAlias { get; init; } = string.Empty;
        public string WorkflowDbAlias { get; init; } = string.Empty;
        public string RequestId { get; init; } = string.Empty;
        public string IpAddress { get; init; } = string.Empty;
        public string UsuarioLogin { get; init; } = string.Empty;
        public string DeleteAuditRutDocu { get; set; } = string.Empty;
        public string DeleteAuditTipologiaDocumental { get; set; } = string.Empty;
        public StorageDeleteSnapshot? Snapshot { get; set; }
    }
}
