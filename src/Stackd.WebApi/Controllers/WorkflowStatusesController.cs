using Microsoft.AspNetCore.Mvc;
using Stackd.Application.Common;
using Stackd.Application.DTOs;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

public sealed class WorkflowStatusesController(IBaseService<WorkflowStatus> service, IGuidResolver guidResolver)
    : BaseController<WorkflowStatus, WorkflowStatusResponse, CreateWorkflowStatusRequest, UpdateWorkflowStatusRequest>(service)
{
    protected override WorkflowStatusResponse MapToResponse(WorkflowStatus e)
        => new(e.Guid, e.Workspace.Guid, e.Scheme.Guid, e.Name, e.Category, e.Color, e.SortOrder, e.IsHidden, e.IsInit, e.CreatedAt, e.UpdatedAt);

    protected override WorkflowStatus MapToEntity(CreateWorkflowStatusRequest r)
        => throw new NotSupportedException();

    protected override void ApplyUpdate(WorkflowStatus e, UpdateWorkflowStatusRequest r)
    {
        e.Name = r.Name;
        e.Category = r.Category;
        e.Color = r.Color;
        e.SortOrder = r.SortOrder;
        e.IsHidden = r.IsHidden;
        e.IsInit = r.IsInit;
    }

    [HttpPost]
    public override async Task<ActionResult<WorkflowStatusResponse>> Create([FromBody] CreateWorkflowStatusRequest request, CancellationToken ct)
    {
        var entity = new WorkflowStatus
        {
            WorkspaceId = await guidResolver.GetIdAsync<Workspace>(request.WorkspaceGuid, ct),
            SchemeId = await guidResolver.GetIdAsync<WorkflowScheme>(request.SchemeGuid, ct),
            Name = request.Name, Category = request.Category, Color = request.Color,
            SortOrder = request.SortOrder, IsHidden = request.IsHidden, IsInit = request.IsInit
        };
        var created = await service.CreateAsync(entity, ct);
        return CreatedAtAction(nameof(GetByGuid), new { guid = created.Guid }, MapToResponse(created));
    }
}
