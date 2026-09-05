namespace MiApp.Models.Models.Workflow.Terminar;

/// <summary>
/// Normalized server identity shared by all supported database providers.
/// Credentials and database names are intentionally excluded.
/// </summary>
public record WorkflowDatabaseEndpointIdentity(
    string Host,
    uint Port,
    string Engine)
{
    public bool IsSameInstance(WorkflowDatabaseEndpointIdentity other) =>
        string.Equals(Host, other.Host, StringComparison.OrdinalIgnoreCase)
        && Port == other.Port
        && string.Equals(Engine, other.Engine, StringComparison.OrdinalIgnoreCase);
}
