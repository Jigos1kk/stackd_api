namespace Stackd.Domain.Entity;

// Справочная группа (table groups).
public class Group : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Weight { get; set; }
    public bool IsSystemDefault { get; set; }
    public bool IsGlobalGroup { get; set; }

    public ICollection<WorkspaceGroup> WorkspaceGroups { get; set; } = new List<WorkspaceGroup>();
    public ICollection<WorkspaceGroupUser> WorkspaceGroupUsers { get; set; } = new List<WorkspaceGroupUser>();
}
