using Stackd.Domain.Entity;

namespace Stackd.Application.Interfaces;

// Связи адресуются по Pid, участники связи — по публичным Guid.
public interface IWorkspaceUserService
{
    Task<IReadOnlyList<WorkspaceUser>> GetByWorkspaceGuidAsync(Guid workspaceGuid, CancellationToken ct = default);
    Task<WorkspaceUser?> GetByPidAsync(string pid, CancellationToken ct = default);
    Task<bool> IsAssignedAsync(Guid userGuid, Guid workspaceGuid, CancellationToken ct = default);
    Task<WorkspaceUser> AssignAsync(Guid userGuid, Guid workspaceGuid, CancellationToken ct = default);
    Task<bool> DeleteByPidAsync(string pid, CancellationToken ct = default);
}

public interface IWorkspaceGroupService
{
    Task<IReadOnlyList<WorkspaceGroup>> GetByWorkspaceGuidAsync(Guid workspaceGuid, CancellationToken ct = default);
    Task<WorkspaceGroup?> GetByPidAsync(string pid, CancellationToken ct = default);
    Task<bool> IsAssignedAsync(Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default);
    Task<WorkspaceGroup> AssignAsync(Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default);
    Task<bool> DeleteByPidAsync(string pid, CancellationToken ct = default);
}

public interface IWorkspaceGroupUserService
{
    Task<IReadOnlyList<WorkspaceGroupUser>> GetByWorkspaceGuidAsync(Guid workspaceGuid, CancellationToken ct = default);
    Task<WorkspaceGroupUser?> GetByPidAsync(string pid, CancellationToken ct = default);
    Task<bool> IsAssignedAsync(Guid userGuid, Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default);
    Task<WorkspaceGroupUser> AssignAsync(Guid userGuid, Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default);
    Task<bool> DeleteByPidAsync(string pid, CancellationToken ct = default);
}
