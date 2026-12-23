using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.Tasks;

/// <summary>Creates a subtask under a task.</summary>
public sealed record CreateSubtaskRequest
{
    [Required]
    [MaxLength(300)]
    public required string Title { get; init; }

    public int Position { get; init; }
}

/// <summary>Updates a subtask.</summary>
public sealed record UpdateSubtaskRequest
{
    [Required]
    [MaxLength(300)]
    public required string Title { get; init; }

    public bool IsCompleted { get; init; }
    public int Position { get; init; }
}

/// <summary>Represents a subtask returned to an API client.</summary>
public sealed record SubtaskResponse(
    Guid Id,
    Guid TaskId,
    string Title,
    bool IsCompleted,
    int Position,
    DateTimeOffset CreatedAt);
