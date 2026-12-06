namespace Stackd.Domain.Entity;

public class Workspace : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public ICollection<WorkspaceUser> WorkspaceUsers { get; set; } = new List<WorkspaceUser>();
    public ICollection<WorkspaceGroup> WorkspaceGroups { get; set; } = new List<WorkspaceGroup>();
    public ICollection<WorkspaceGroupUser> WorkspaceGroupUsers { get; set; } = new List<WorkspaceGroupUser>();
    public ICollection<WorkflowStatus> WorkflowStatuses { get; set; } = new List<WorkflowStatus>();
    public ICollection<WorkflowTransition> WorkflowTransitions { get; set; } = new List<WorkflowTransition>();
}
