namespace Stackd.Domain.Entity;

// Связь пользователя с рабочим пространством (table workspace_users).
public class WorkspaceUser
{
    public int Id { get; set; }

    // pid varchar unique — внешний публичный идентификатор записи.
    public string Pid { get; set; } = string.Empty;
    public Guid Guid { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int WorkspaceId { get; set; }
    public int UserId { get; set; }

    public Workspace Workspace { get; set; } = null!;
    public User User { get; set; } = null!;
}
