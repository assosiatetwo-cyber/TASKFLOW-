using TaskFlow.Domain.Tasks;

namespace TaskFlow.Application.Tasks;

/// <summary>Defines task search, filtering, sorting, and paging options.</summary>
public sealed record TaskQuery
{
    public string? Search { get; init; }
    public TaskFlow.Domain.Tasks.TaskStatus? Status { get; init; }
    public TaskPriority? Priority { get; init; }
    public Guid? AssigneeUserId { get; init; }
    public DateTimeOffset? DueBefore { get; init; }
    public string SortBy { get; init; } = "createdAt";
    public string SortDirection { get; init; } = "desc";
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
