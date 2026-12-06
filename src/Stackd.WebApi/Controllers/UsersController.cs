using Stackd.Application.Common;
using Stackd.Application.DTOs;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

public sealed class UsersController(IBaseService<User> service)
    : BaseController<User, UserResponse, CreateUserRequest, UpdateUserRequest>(service)
{
    protected override UserResponse MapToResponse(User e) => new(
        e.Guid,
        e.PubId,
        e.Username,
        e.Email,
        e.FirstName,
        e.LastName,
        e.CreatedAt,
        e.UpdatedAt
    );

    protected override User MapToEntity(CreateUserRequest r)
        => new()
        {
            PubId = r.PubId,
            Username = r.Username,
            Email = r.Email,
            FirstName = r.FirstName,
            LastName = r.LastName
        };

    protected override void ApplyUpdate(User e, UpdateUserRequest r)
    {
        e.Username = r.Username;
        e.Email = r.Email;
        e.FirstName = r.FirstName;
        e.LastName = r.LastName;
    }
}
