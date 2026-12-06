using Microsoft.AspNetCore.Mvc;
using Stackd.Application.Common;
using Stackd.Application.DTOs;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

public sealed class WorkflowTransitionsController(IBaseService<WorkflowTransition> service, IGuidResolver guidResolver)
    : BaseController<WorkflowTransition, WorkflowTransitionResponse, CreateWorkflowTransitionRequest, UpdateWorkflowTransitionRequest>(service)
{
    protected override WorkflowTransitionResponse MapToResponse(WorkflowTransition e)
        => new(e.Guid, e.Workspace.Guid, e.Scheme.Guid, e.FromStatus.Guid, e.ToStatus.Guid, e.CreatedAt, e.UpdatedAt);

    protected override WorkflowTransition MapToEntity(CreateWorkflowTransitionRequest r) => throw new NotSupportedException();

    protected override void ApplyUpdate(WorkflowTransition e, UpdateWorkflowTransitionRequest r)
        => throw new NotSupportedException("Для обновления перехода необходимо асинхронно разрешить внешние ключи.");

    [HttpPost]
    public override async Task<ActionResult<WorkflowTransitionResponse>> Create([FromBody] CreateWorkflowTransitionRequest request, CancellationToken ct)
    {
        var entity = new WorkflowTransition
        {
            WorkspaceId = await guidResolver.GetIdAsync<Workspace>(request.WorkspaceGuid, ct),
            SchemeId = await guidResolver.GetIdAsync<WorkflowScheme>(request.SchemeGuid, ct),
            FromStatusId = await guidResolver.GetIdAsync<WorkflowStatus>(request.FromStatusGuid, ct),
            ToStatusId = await guidResolver.GetIdAsync<WorkflowStatus>(request.ToStatusGuid, ct)
        };
        var created = await Service.CreateAsync(entity, ct);
        return CreatedAtAction(nameof(GetByGuid), new { guid = created.Guid }, MapToResponse(created));
    }

    [HttpPut("guid/{guid:guid}")]
    public override async Task<ActionResult<WorkflowTransitionResponse>> Update(Guid guid, [FromBody] UpdateWorkflowTransitionRequest request, CancellationToken ct)
    {
        var entity = await Service.GetByGuidAsync(guid, ct)
            ?? throw new NotFoundException(nameof(WorkflowTransition), guid);
        entity.FromStatusId = await guidResolver.GetIdAsync<WorkflowStatus>(request.FromStatusGuid, ct);
        entity.ToStatusId = await guidResolver.GetIdAsync<WorkflowStatus>(request.ToStatusGuid, ct);
        return Ok(MapToResponse(await Service.UpdateAsync(entity, ct)));
    }
}
