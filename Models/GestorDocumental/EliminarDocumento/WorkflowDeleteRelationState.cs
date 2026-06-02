namespace MiApp.Models.Models.GestorDocumental.EliminarDocumento
{
    public sealed class WorkflowDeleteRelationState
    {
        public bool HasWorkflowTaskHint { get; init; }
        public bool HasRelationRow { get; init; }
        public bool IsRuntimeInvalid { get; init; }
        public string? RuntimeInvalidMessage { get; init; }
        public long IdTareaWorkflow { get; init; }
        public int IdRutaWorkflow { get; init; }
        public string? NombreRuta { get; init; }
        public string? Radicado { get; init; }
        public long IdImagen { get; init; }
        public long IdGabinete { get; init; }
        public bool IsPrincipalDocument { get; init; }
        public bool HasReplacementCandidate { get; init; }
        public long ReplacementDocumentId { get; init; }
        public bool RequiresReplacementUpdate { get; init; }
        public WorkflowDeleteReplacementUpdate? ReplacementUpdate { get; init; }

        public static WorkflowDeleteRelationState NoTask()
        {
            return new WorkflowDeleteRelationState();
        }

        public static WorkflowDeleteRelationState RuntimeInvalid(
            long idTareaWorkflow,
            int idRutaWorkflow,
            string message)
        {
            return new WorkflowDeleteRelationState
            {
                HasWorkflowTaskHint = idTareaWorkflow > 0,
                IdTareaWorkflow = idTareaWorkflow,
                IdRutaWorkflow = idRutaWorkflow,
                IsRuntimeInvalid = true,
                RuntimeInvalidMessage = message
            };
        }
    }
}
