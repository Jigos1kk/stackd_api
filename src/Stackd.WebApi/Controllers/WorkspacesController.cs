using Stackd.Application.Common;
using Stackd.Application.DTOs;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

public sealed class WorkspacesController(IBaseService<Workspace> service)
    : BaseController<Workspace, WorkspaceResponse, CreateWorkspaceRequest, UpdateWorkspaceRequest>(service)
{
    protected override WorkspaceResponse MapToResponse(Workspace e)
        => new(e.Guid, e.Name, e.Slug, e.CreatedAt, e.UpdatedAt);

    protected override Workspace MapToEntity(CreateWorkspaceRequest r)
        => new() { Name = r.Name, Slug = r.Slug };

    protected override void ApplyUpdate(Workspace e, UpdateWorkspaceRequest r)
    {
        e.Name = r.Name;
        e.Slug = r.Slug;
    }
}
