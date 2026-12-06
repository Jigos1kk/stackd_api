using Stackd.Application.Common;
using Stackd.Application.DTOs;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

public sealed class GroupsController(IBaseService<Group> service)
    : BaseController<Group, GroupResponse, CreateGroupRequest, UpdateGroupRequest>(service)
{
    protected override GroupResponse MapToResponse(Group e)
        => new(e.Guid, e.Name, e.Description, e.Weight, e.IsSystemDefault, e.IsGlobalGroup, e.CreatedAt, e.UpdatedAt);

    protected override Group MapToEntity(CreateGroupRequest r)
        => new()
        {
            Name = r.Name,
            Description = r.Description,
            Weight = r.Weight,
            IsSystemDefault = r.IsSystemDefault,
            IsGlobalGroup = r.IsGlobalGroup
        };

    protected override void ApplyUpdate(Group e, UpdateGroupRequest r)
    {
        e.Name = r.Name;
        e.Description = r.Description;
        e.Weight = r.Weight;
        e.IsSystemDefault = r.IsSystemDefault;
        e.IsGlobalGroup = r.IsGlobalGroup;
    }
}
