using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Tasks;

namespace TaskFlow.Application.Tasks;

/// <summary>Creates a task in a project.</summary>
public sealed record CreateTaskRequest
{
    [Required]
    [MaxLength(300)]
    public required string Title { get; init; }

    [MaxLength(5000)]
    public string? Description { get; init; }

    public Guid? AssigneeUserId { get; init; }
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
    public TaskFlow.Domain.Tasks.TaskStatus Status { get; init; } = TaskFlow.Domain.Tasks.TaskStatus.ToDo;
    public DateTimeOffset? DueDate { get; init; }
    public int Position { get; init; }
}

/// <summary>Updates editable task properties.</summary>
public sealed record UpdateTaskRequest
{
    [Required]
    [MaxLength(300)]
    public required string Title { get; init; }

    [MaxLength(5000)]
    public string? Description { get; init; }

    public Guid? AssigneeUserId { get; init; }
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
    public DateTimeOffset? DueDate { get; init; }
    public int Position { get; init; }
}

/// <summary>Moves a task to a status and position.</summary>
public sealed record ChangeTaskStatusRequest
{
    public TaskFlow.Domain.Tasks.TaskStatus Status { get; init; }
    public int Position { get; init; }
}

/// <summary>Represents a task returned to an API client.</summary>
public sealed record TaskResponse(
    Guid Id,
    Guid OrganizationId,
    Guid ProjectId,
    Guid? AssigneeUserId,
    string Title,
    string? Description,
    TaskPriority Priority,
    TaskFlow.Domain.Tasks.TaskStatus Status,
    DateTimeOffset? DueDate,
    int Position,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
