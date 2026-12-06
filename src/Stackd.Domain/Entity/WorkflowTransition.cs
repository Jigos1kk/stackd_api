namespace Stackd.Domain.Entity;

// Переход между статусами (table workflow_transitions).
public class WorkflowTransition : BaseEntity
{
    public int WorkspaceId { get; set; }
    public int SchemeId { get; set; }
    public int FromStatusId { get; set; }
    public int ToStatusId { get; set; }

    public Workspace Workspace { get; set; } = null!;
    public WorkflowScheme Scheme { get; set; } = null!;

    public WorkflowStatus FromStatus { get; set; } = null!;
    public WorkflowStatus ToStatus { get; set; } = null!;
}
