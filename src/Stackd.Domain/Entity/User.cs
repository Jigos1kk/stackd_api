namespace Stackd.Domain.Entity;

public class User : BaseEntity
{
    // pubId varchar unique — внешний публичный идентификатор.
    public string PubId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }

    public ICollection<WorkspaceUser> WorkspaceUsers { get; set; } = new List<WorkspaceUser>();
    public ICollection<WorkspaceGroupUser> WorkspaceGroupUsers { get; set; } = new List<WorkspaceGroupUser>();
}
