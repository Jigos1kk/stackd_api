using Stackd.Domain.Enums;

namespace Stackd.Application.DTOs;

// --- User ---
public sealed record UserResponse(Guid Guid, string PubId, string Username, string Email, string FirstName, string? LastName, DateTime CreatedAt, DateTime? UpdatedAt);
public sealed record CreateUserRequest(string PubId, string Username, string Email, string FirstName, string? LastName);
public sealed record UpdateUserRequest(string Username, string Email, string FirstName, string? LastName);

// --- Workspace ---
public sealed record WorkspaceResponse(Guid Guid, string Name, string Slug, DateTime CreatedAt, DateTime? UpdatedAt);
public sealed record CreateWorkspaceRequest(string Name, string Slug);
public sealed record UpdateWorkspaceRequest(string Name, string Slug);

// --- Group ---
public sealed record GroupResponse(Guid Guid, string Name, string? Description, int Weight, bool IsSystemDefault, bool IsGlobalGroup, DateTime CreatedAt, DateTime? UpdatedAt);
public sealed record CreateGroupRequest(string Name, string? Description, int Weight, bool IsSystemDefault, bool IsGlobalGroup);
public sealed record UpdateGroupRequest(string Name, string? Description, int Weight, bool IsSystemDefault, bool IsGlobalGroup);

// --- WorkflowScheme ---
public sealed record WorkflowSchemeResponse(Guid Guid, string Name, string? Description, bool IsSystemDefault, bool IsGlobalTemplate, DateTime CreatedAt, DateTime? UpdatedAt);
public sealed record CreateWorkflowSchemeRequest(string Name, string? Description, bool IsSystemDefault, bool IsGlobalTemplate);
public sealed record UpdateWorkflowSchemeRequest(string Name, string? Description, bool IsSystemDefault, bool IsGlobalTemplate);

// --- WorkflowStatus ---
public sealed record WorkflowStatusResponse(Guid Guid, Guid WorkspaceGuid, Guid SchemeGuid, string Name, StatusCategory Category, string? Color, int SortOrder, bool IsHidden, bool IsInit, DateTime CreatedAt, DateTime? UpdatedAt);
public sealed record CreateWorkflowStatusRequest(Guid WorkspaceGuid, Guid SchemeGuid, string Name, StatusCategory Category, string? Color, int SortOrder, bool IsHidden, bool IsInit);
public sealed record UpdateWorkflowStatusRequest(string Name, StatusCategory Category, string? Color, int SortOrder, bool IsHidden, bool IsInit);

// --- WorkflowTransition ---
public sealed record WorkflowTransitionResponse(Guid Guid, Guid WorkspaceGuid, Guid SchemeGuid, Guid FromStatusGuid, Guid ToStatusGuid, DateTime CreatedAt, DateTime? UpdatedAt);
public sealed record CreateWorkflowTransitionRequest(Guid WorkspaceGuid, Guid SchemeGuid, Guid FromStatusGuid, Guid ToStatusGuid);
public sealed record UpdateWorkflowTransitionRequest(Guid FromStatusGuid, Guid ToStatusGuid);

// --- Relations (WorkspaceUser / WorkspaceGroup / WorkspaceGroupUser) ---
// Pid вычисляется сервером из Guid назначаемых сущностей.
public sealed record WorkspaceUserResponse(string Pid, Guid Guid, Guid WorkspaceGuid, Guid UserGuid, DateTime CreatedAt);
public sealed record CreateWorkspaceUserRequest(Guid WorkspaceGuid, Guid UserGuid);
public sealed record WorkspaceUserAssignmentResponse(Guid UserGuid, Guid WorkspaceGuid, bool Assigned);

public sealed record WorkspaceGroupResponse(string Pid, Guid Guid, Guid WorkspaceGuid, Guid GroupGuid, DateTime CreatedAt);
public sealed record CreateWorkspaceGroupRequest(Guid WorkspaceGuid, Guid GroupGuid);
public sealed record WorkspaceGroupAssignmentResponse(Guid GroupGuid, Guid WorkspaceGuid, bool Assigned);

public sealed record WorkspaceGroupUserResponse(string Pid, Guid WorkspaceGuid, Guid UserGuid, Guid GroupGuid, DateTime CreatedAt);
public sealed record CreateWorkspaceGroupUserRequest(Guid WorkspaceGuid, Guid UserGuid, Guid GroupGuid);
public sealed record WorkspaceGroupUserAssignmentResponse(Guid UserGuid, Guid GroupGuid, Guid WorkspaceGuid, bool Assigned);
