namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class WorkflowDeleteReplacementUpdate
    {
        public string WorkflowDbAlias { get; init; } = string.Empty;
        public string NombreRuta { get; init; } = string.Empty;
        public long IdTareaWorkflow { get; init; }
        public long CurrentDocumentId { get; init; }
        public long ReplacementDocumentId { get; init; }
    }
}
