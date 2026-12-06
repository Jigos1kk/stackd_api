using Stackd.Application.Common;
using Stackd.Application.DTOs;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

public sealed class WorkflowSchemesController(IBaseService<WorkflowScheme> service)
    : BaseController<WorkflowScheme, WorkflowSchemeResponse, CreateWorkflowSchemeRequest, UpdateWorkflowSchemeRequest>(service)
{
    protected override WorkflowSchemeResponse MapToResponse(WorkflowScheme e)
        => new(e.Guid, e.Name, e.Description, e.IsSystemDefault, e.IsGlobalTemplate, e.CreatedAt, e.UpdatedAt);

    protected override WorkflowScheme MapToEntity(CreateWorkflowSchemeRequest r)
        => new()
        {
            Name = r.Name,
            Description = r.Description,
            IsSystemDefault = r.IsSystemDefault,
            IsGlobalTemplate = r.IsGlobalTemplate
        };

    protected override void ApplyUpdate(WorkflowScheme e, UpdateWorkflowSchemeRequest r)
    {
        e.Name = r.Name;
        e.Description = r.Description;
        e.IsSystemDefault = r.IsSystemDefault;
        e.IsGlobalTemplate = r.IsGlobalTemplate;
    }
}
