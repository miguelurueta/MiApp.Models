namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental
{
    public sealed class WorkflowStorageLogBuildResult
    {
        public bool ShouldInsert { get; init; }
        public WorkflowStorageLogModel? Model { get; init; }
        public string Estado { get; init; } = string.Empty;
    }
}
