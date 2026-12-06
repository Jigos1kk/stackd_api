namespace Stackd.Domain.Entity;

// Связь пользователя с группой в рамках рабочего пространства
// (table workspace_group_users). В схеме нет guid и updatedAt.
public class WorkspaceGroupUser
{
    public int Id { get; set; }

    public string Pid { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int WorkspaceId { get; set; }
    public int UserId { get; set; }
    public int GroupId { get; set; }

    public Workspace Workspace { get; set; } = null!;
    public User User { get; set; } = null!;
    public Group Group { get; set; } = null!;
}
