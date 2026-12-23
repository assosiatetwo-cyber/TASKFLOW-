using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.Tasks;

/// <summary>Creates or updates a comment on a task.</summary>
public sealed record CommentRequest
{
    [Required]
    [MaxLength(4000)]
    public required string Content { get; init; }
}

/// <summary>Represents a task comment.</summary>
public sealed record TaskCommentResponse(
    Guid Id,
    Guid TaskId,
    Guid AuthorUserId,
    string Content,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

/// <summary>Represents immutable task activity.</summary>
public sealed record TaskActivityResponse(
    Guid Id,
    Guid TaskId,
    Guid ActorUserId,
    string Action,
    string? Details,
    DateTimeOffset CreatedAt);
