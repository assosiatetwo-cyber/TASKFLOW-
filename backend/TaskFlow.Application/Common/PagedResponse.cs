namespace TaskFlow.Application.Common;

/// <summary>Represents a paged collection returned by the API.</summary>
public sealed record PagedResponse<T>(
    IReadOnlyCollection<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
