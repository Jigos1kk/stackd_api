using Microsoft.EntityFrameworkCore;
using Stackd.Application.Common;
using Stackd.Application.Interfaces;
using Stackd.Domain.Common;
using Stackd.Domain.Entity;
using Stackd.Infrastructure.Persistence;

namespace Stackd.Infrastructure.Services;

// Реализации для связующих таблиц. Pid — детерминированный UUIDv5,
// вычисляемый сервером (namespace = назначаемая сущность, name = кому назначается).
// Assign проверяет существование всех сторон и отклоняет повторное назначение.
public sealed class WorkspaceUserService(AppDbContext context) : IWorkspaceUserService
{
    public async Task<IReadOnlyList<WorkspaceUser>> GetByWorkspaceGuidAsync(Guid workspaceGuid, CancellationToken ct = default)
    {
        var workspaceId = await context.Workspaces.AsNoTracking()
            .Where(w => w.Guid == workspaceGuid)
            .Select(w => (int?)w.Id)
            .FirstOrDefaultAsync(ct);

        if (workspaceId is null)
            throw new NotFoundException(nameof(Workspace), workspaceGuid);

        return await context.WorkspaceUsers.AsNoTracking()
            .Include(x => x.Workspace)
            .Include(x => x.User)
            .Where(x => x.WorkspaceId == workspaceId.Value)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<WorkspaceUser?> GetByPidAsync(string pid, CancellationToken ct = default)
        => await context.WorkspaceUsers.AsNoTracking()
            .Include(x => x.Workspace)
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Pid == pid, ct);

    public async Task<bool> IsAssignedAsync(Guid userGuid, Guid workspaceGuid, CancellationToken ct = default)
    {
        var pid = RelationPid.Compute(userGuid, workspaceGuid).ToString("D");
        return await context.WorkspaceUsers.AnyAsync(x => x.Pid == pid, ct);
    }

    public async Task<WorkspaceUser> AssignAsync(Guid userGuid, Guid workspaceGuid, CancellationToken ct = default)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Guid == userGuid, ct)
            ?? throw new NotFoundException(nameof(User), userGuid);

        var workspace = await context.Workspaces.FirstOrDefaultAsync(w => w.Guid == workspaceGuid, ct)
            ?? throw new NotFoundException(nameof(Workspace), workspaceGuid);

        var pid = RelationPid.Compute(userGuid, workspaceGuid).ToString("D");

        if (await context.WorkspaceUsers.AnyAsync(x => x.Pid == pid, ct))
            throw new RelationAlreadyExistsException(nameof(WorkspaceUser), pid);

        var entity = new WorkspaceUser
        {
            Pid = pid,
            WorkspaceId = workspace.Id,
            UserId = user.Id,
            Workspace = workspace,
            User = user
        };

        await context.WorkspaceUsers.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> DeleteByPidAsync(string pid, CancellationToken ct = default)
    {
        var entity = await context.WorkspaceUsers.FirstOrDefaultAsync(x => x.Pid == pid, ct);
        if (entity is null)
            return false;

        context.WorkspaceUsers.Remove(entity);
        await context.SaveChangesAsync(ct);
        return true;
    }
}

public sealed class WorkspaceGroupService(AppDbContext context) : IWorkspaceGroupService
{
    public async Task<IReadOnlyList<WorkspaceGroup>> GetByWorkspaceGuidAsync(Guid workspaceGuid, CancellationToken ct = default)
    {
        var workspaceId = await context.Workspaces.AsNoTracking()
            .Where(w => w.Guid == workspaceGuid)
            .Select(w => (int?)w.Id)
            .FirstOrDefaultAsync(ct);

        if (workspaceId is null)
            throw new NotFoundException(nameof(Workspace), workspaceGuid);

        return await context.WorkspaceGroups.AsNoTracking()
            .Include(x => x.Workspace)
            .Include(x => x.Group)
            .Where(x => x.WorkspaceId == workspaceId.Value)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<WorkspaceGroup?> GetByPidAsync(string pid, CancellationToken ct = default)
        => await context.WorkspaceGroups.AsNoTracking()
            .Include(x => x.Workspace)
            .Include(x => x.Group)
            .FirstOrDefaultAsync(x => x.Pid == pid, ct);

    public async Task<bool> IsAssignedAsync(Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default)
    {
        var pid = RelationPid.Compute(groupGuid, workspaceGuid).ToString("D");
        return await context.WorkspaceGroups.AnyAsync(x => x.Pid == pid, ct);
    }

    public async Task<WorkspaceGroup> AssignAsync(Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default)
    {
        var group = await context.Groups.FirstOrDefaultAsync(g => g.Guid == groupGuid, ct)
            ?? throw new NotFoundException(nameof(Group), groupGuid);

        var workspace = await context.Workspaces.FirstOrDefaultAsync(w => w.Guid == workspaceGuid, ct)
            ?? throw new NotFoundException(nameof(Workspace), workspaceGuid);

        var pid = RelationPid.Compute(groupGuid, workspaceGuid).ToString("D");

        if (await context.WorkspaceGroups.AnyAsync(x => x.Pid == pid, ct))
            throw new RelationAlreadyExistsException(nameof(WorkspaceGroup), pid);

        var entity = new WorkspaceGroup
        {
            Pid = pid,
            WorkspaceId = workspace.Id,
            GroupId = group.Id,
            Workspace = workspace,
            Group = group
        };

        await context.WorkspaceGroups.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> DeleteByPidAsync(string pid, CancellationToken ct = default)
    {
        var entity = await context.WorkspaceGroups.FirstOrDefaultAsync(x => x.Pid == pid, ct);
        if (entity is null)
            return false;

        context.WorkspaceGroups.Remove(entity);
        await context.SaveChangesAsync(ct);
        return true;
    }
}

public sealed class WorkspaceGroupUserService(AppDbContext context) : IWorkspaceGroupUserService
{
    public async Task<IReadOnlyList<WorkspaceGroupUser>> GetByWorkspaceGuidAsync(Guid workspaceGuid, CancellationToken ct = default)
    {
        var workspaceId = await context.Workspaces.AsNoTracking()
            .Where(w => w.Guid == workspaceGuid)
            .Select(w => (int?)w.Id)
            .FirstOrDefaultAsync(ct);

        if (workspaceId is null)
            throw new NotFoundException(nameof(Workspace), workspaceGuid);

        return await context.WorkspaceGroupUsers.AsNoTracking()
            .Include(x => x.Workspace)
            .Include(x => x.User)
            .Include(x => x.Group)
            .Where(x => x.WorkspaceId == workspaceId.Value)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<WorkspaceGroupUser?> GetByPidAsync(string pid, CancellationToken ct = default)
        => await context.WorkspaceGroupUsers.AsNoTracking()
            .Include(x => x.Workspace)
            .Include(x => x.User)
            .Include(x => x.Group)
            .FirstOrDefaultAsync(x => x.Pid == pid, ct);

    public async Task<bool> IsAssignedAsync(Guid userGuid, Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default)
    {
        var pid = RelationPid.Compute(userGuid, $"{groupGuid:D}:{workspaceGuid:D}").ToString("D");
        return await context.WorkspaceGroupUsers.AnyAsync(x => x.Pid == pid, ct);
    }

    public async Task<WorkspaceGroupUser> AssignAsync(Guid userGuid, Guid groupGuid, Guid workspaceGuid, CancellationToken ct = default)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Guid == userGuid, ct)
            ?? throw new NotFoundException(nameof(User), userGuid);

        var group = await context.Groups.FirstOrDefaultAsync(g => g.Guid == groupGuid, ct)
            ?? throw new NotFoundException(nameof(Group), groupGuid);

        var workspace = await context.Workspaces.FirstOrDefaultAsync(w => w.Guid == workspaceGuid, ct)
            ?? throw new NotFoundException(nameof(Workspace), workspaceGuid);

        var pid = RelationPid.Compute(userGuid, $"{groupGuid:D}:{workspaceGuid:D}").ToString("D");

        if (await context.WorkspaceGroupUsers.AnyAsync(x => x.Pid == pid, ct))
            throw new RelationAlreadyExistsException(nameof(WorkspaceGroupUser), pid);

        var entity = new WorkspaceGroupUser
        {
            Pid = pid,
            WorkspaceId = workspace.Id,
            UserId = user.Id,
            GroupId = group.Id,
            Workspace = workspace,
            User = user,
            Group = group
        };

        await context.WorkspaceGroupUsers.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<bool> DeleteByPidAsync(string pid, CancellationToken ct = default)
    {
        var entity = await context.WorkspaceGroupUsers.FirstOrDefaultAsync(x => x.Pid == pid, ct);
        if (entity is null)
            return false;

        context.WorkspaceGroupUsers.Remove(entity);
        await context.SaveChangesAsync(ct);
        return true;
    }
}
