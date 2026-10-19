namespace MiApp.Models.Models.Workflow.Terminar;

public sealed class WorkflowPreviewIdentityRow
{
    public int WorkflowUserId { get; set; }
    public int WorkflowGroupId { get; set; }
    public int WorkflowRouteId { get; set; }
}

public sealed class WorkflowPreviewTaskRow
{
    public long StateId { get; set; }
    public long TaskId { get; set; }
    public int RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public int? WorkflowUserId { get; set; }
    public int? FlowId { get; set; }
    public int FlowActivityId { get; set; }
    public int FlowWorkflowUserId { get; set; }
}

public sealed class WorkflowPreviewSourceRow
{
    public int? FlowId { get; set; }
}

public sealed class WorkflowFlowActivityRow
{
    public int? FlowActivityId { get; set; }
    public int? FlowId { get; set; }
    public int? ActivityId { get; set; }
}

public abstract class WorkflowPreviewConnectorRow
{
    public long ConnectorId { get; set; }
    public int DestinationActivityId { get; set; }
    public string DestinationActivityName { get; set; } = string.Empty;
    public int SendsEmail { get; set; }
    public int RequiresAuthorization { get; set; }
    public int RequiresDigitalSignatureAuthorization { get; set; }
    public int CopiesStructure { get; set; }
    public int AssignsCaseFile { get; set; }
    public int RequiresDigitalSignature { get; set; }
    public int ValidatesBalancing { get; set; }
}

public sealed class WorkflowPreviewRouteConnectorRow : WorkflowPreviewConnectorRow;

public sealed class WorkflowPreviewFlowConnectorRow : WorkflowPreviewConnectorRow
{
    public int CopiesCompleteStructure { get; set; }
}

public sealed record WorkflowPreviewIdentity(
    int ManagementUserId,
    int WorkflowUserId,
    int WorkflowGroupId,
    int WorkflowRouteId,
    string WorkflowAlias);

public sealed record WorkflowPreviewRequirement(string Code, string Description);

public sealed record WorkflowPreviewConnector(
    long ConnectorId,
    ConnectorSource Source,
    int DestinationActivityId,
    string DestinationActivityName,
    IReadOnlyList<WorkflowPreviewRequirement> Requirements);
