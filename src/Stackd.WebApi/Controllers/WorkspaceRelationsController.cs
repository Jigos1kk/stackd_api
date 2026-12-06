using Microsoft.AspNetCore.Mvc;
using Stackd.Application.Common;
using Stackd.Application.DTOs;
using Stackd.Application.Interfaces;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

[ApiController]
[Route("api/workspace-users")]
public sealed class WorkspaceUsersController(IWorkspaceUserService service) : ControllerBase
{
    [HttpGet("workspace/{workspaceGuid:guid}")]
    public async Task<ActionResult<IReadOnlyList<WorkspaceUserResponse>>> GetByWorkspace(Guid workspaceGuid, CancellationToken ct)
        => Ok((await service.GetByWorkspaceGuidAsync(workspaceGuid, ct)).Select(Map).ToList());

    [HttpGet("{pid}")]
    public async Task<ActionResult<WorkspaceUserResponse>> GetByPid(string pid, CancellationToken ct)
        => Ok(Map(await service.GetByPidAsync(pid, ct) ?? throw new NotFoundException(nameof(WorkspaceUser), pid)));

    [HttpGet("exists")]
    public async Task<ActionResult<object>> IsAssigned([FromQuery] Guid userGuid, [FromQuery] Guid workspaceGuid, CancellationToken ct)
        => Ok(new { userGuid, workspaceGuid, assigned = await service.IsAssignedAsync(userGuid, workspaceGuid, ct) });

    [HttpPost]
    public async Task<ActionResult<WorkspaceUserResponse>> Assign([FromBody] CreateWorkspaceUserRequest request, CancellationToken ct)
    {
        var created = await service.AssignAsync(request.UserGuid, request.WorkspaceGuid, ct);
        return CreatedAtAction(nameof(GetByPid), new { pid = created.Pid }, Map(created));
    }

    [HttpDelete("{pid}")]
    public async Task<IActionResult> Delete(string pid, CancellationToken ct)
    {
        if (!await service.DeleteByPidAsync(pid, ct)) throw new NotFoundException(nameof(WorkspaceUser), pid);
        return NoContent();
    }

    private static WorkspaceUserResponse Map(WorkspaceUser x) => new(x.Pid, x.Guid, x.Workspace.Guid, x.User.Guid, x.CreatedAt);
}

[ApiController]
[Route("api/workspace-groups")]
public sealed class WorkspaceGroupsController(IWorkspaceGroupService service) : ControllerBase
{
    [HttpGet("workspace/{workspaceGuid:guid}")]
    public async Task<ActionResult<IReadOnlyList<WorkspaceGroupResponse>>> GetByWorkspace(Guid workspaceGuid, CancellationToken ct)
        => Ok((await service.GetByWorkspaceGuidAsync(workspaceGuid, ct)).Select(Map).ToList());

    [HttpGet("{pid}")]
    public async Task<ActionResult<WorkspaceGroupResponse>> GetByPid(string pid, CancellationToken ct)
        => Ok(Map(await service.GetByPidAsync(pid, ct) ?? throw new NotFoundException(nameof(WorkspaceGroup), pid)));

    [HttpGet("exists")]
    public async Task<ActionResult<object>> IsAssigned([FromQuery] Guid groupGuid, [FromQuery] Guid workspaceGuid, CancellationToken ct)
        => Ok(new { groupGuid, workspaceGuid, assigned = await service.IsAssignedAsync(groupGuid, workspaceGuid, ct) });

    [HttpPost]
    public async Task<ActionResult<WorkspaceGroupResponse>> Assign([FromBody] CreateWorkspaceGroupRequest request, CancellationToken ct)
    {
        var created = await service.AssignAsync(request.GroupGuid, request.WorkspaceGuid, ct);
        return CreatedAtAction(nameof(GetByPid), new { pid = created.Pid }, Map(created));
    }

    [HttpDelete("{pid}")]
    public async Task<IActionResult> Delete(string pid, CancellationToken ct)
    {
        if (!await service.DeleteByPidAsync(pid, ct)) throw new NotFoundException(nameof(WorkspaceGroup), pid);
        return NoContent();
    }

    private static WorkspaceGroupResponse Map(WorkspaceGroup x) => new(x.Pid, x.Guid, x.Workspace.Guid, x.Group.Guid, x.CreatedAt);
}

[ApiController]
[Route("api/workspace-group-users")]
public sealed class WorkspaceGroupUsersController(IWorkspaceGroupUserService service) : ControllerBase
{
    [HttpGet("workspace/{workspaceGuid:guid}")]
    public async Task<ActionResult<IReadOnlyList<WorkspaceGroupUserResponse>>> GetByWorkspace(Guid workspaceGuid, CancellationToken ct)
        => Ok((await service.GetByWorkspaceGuidAsync(workspaceGuid, ct)).Select(Map).ToList());

    [HttpGet("{pid}")]
    public async Task<ActionResult<WorkspaceGroupUserResponse>> GetByPid(string pid, CancellationToken ct)
        => Ok(Map(await service.GetByPidAsync(pid, ct) ?? throw new NotFoundException(nameof(WorkspaceGroupUser), pid)));

    [HttpGet("exists")]
    public async Task<ActionResult<object>> IsAssigned([FromQuery] Guid userGuid, [FromQuery] Guid groupGuid, [FromQuery] Guid workspaceGuid, CancellationToken ct)
        => Ok(new { userGuid, groupGuid, workspaceGuid, assigned = await service.IsAssignedAsync(userGuid, groupGuid, workspaceGuid, ct) });

    [HttpPost]
    public async Task<ActionResult<WorkspaceGroupUserResponse>> Assign([FromBody] CreateWorkspaceGroupUserRequest request, CancellationToken ct)
    {
        var created = await service.AssignAsync(request.UserGuid, request.GroupGuid, request.WorkspaceGuid, ct);
        return CreatedAtAction(nameof(GetByPid), new { pid = created.Pid }, Map(created));
    }

    [HttpDelete("{pid}")]
    public async Task<IActionResult> Delete(string pid, CancellationToken ct)
    {
        if (!await service.DeleteByPidAsync(pid, ct)) throw new NotFoundException(nameof(WorkspaceGroupUser), pid);
        return NoContent();
    }

    private static WorkspaceGroupUserResponse Map(WorkspaceGroupUser x) => new(x.Pid, x.Workspace.Guid, x.User.Guid, x.Group.Guid, x.CreatedAt);
}
