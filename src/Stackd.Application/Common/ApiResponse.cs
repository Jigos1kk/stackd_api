namespace Stackd.Application.Common;

public sealed record ApiResponse<T>(
    bool Success,
    T? Data,
    ApiMeta Meta,
    ApiError? Error = null);

public sealed record ApiError(
    string Code,
    string Message,
    IDictionary<string, string[]>? Details = null);

public sealed record ApiMeta(
    DateTime Timestamp,
    string? TraceId = null,
    PaginationMeta? Pagination = null);

public sealed record PaginationMeta(
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages,
    bool HasNext,
    bool HasPrevious);
