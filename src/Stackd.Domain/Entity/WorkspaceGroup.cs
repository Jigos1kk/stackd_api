namespace Stackd.Domain.Entity;

// Связь группы с рабочим пространством (table workspace_groups).
public class WorkspaceGroup
{
    public int Id { get; set; }

    public string Pid { get; set; } = string.Empty;
    public Guid Guid { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int WorkspaceId { get; set; }
    public int GroupId { get; set; }

    public Workspace Workspace { get; set; } = null!;
    public Group Group { get; set; } = null!;
}
