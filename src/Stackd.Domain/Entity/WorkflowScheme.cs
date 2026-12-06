namespace Stackd.Domain.Entity;

// Схема рабочего процесса (table workflow_schemes).
public class WorkflowScheme : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystemDefault { get; set; }
    public bool IsGlobalTemplate { get; set; }

    public ICollection<WorkflowStatus> Statuses { get; set; } = new List<WorkflowStatus>();
    public ICollection<WorkflowTransition> Transitions { get; set; } = new List<WorkflowTransition>();
}
