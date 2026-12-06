using Stackd.Domain.Enums;

namespace Stackd.Domain.Entity;

// Статус рабочего процесса (table workflow_statuses).
public class WorkflowStatus : BaseEntity
{
    public int WorkspaceId { get; set; }
    public int SchemeId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Маппится на PG enum status_category (см. конфигурацию).
    public StatusCategory Category { get; set; }
    public string? Color { get; set; }
    public int SortOrder { get; set; }
    public bool IsHidden { get; set; }
    public bool IsInit { get; set; }

    public Workspace Workspace { get; set; } = null!;
    public WorkflowScheme Scheme { get; set; } = null!;
}
