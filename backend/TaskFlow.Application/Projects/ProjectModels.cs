using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Projects;

namespace TaskFlow.Application.Projects;

/// <summary>Creates a project in an organization.</summary>
public sealed record CreateProjectRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    public Guid? TeamId { get; init; }
    public Guid? ProjectManagerUserId { get; init; }
    public DateTimeOffset? Deadline { get; init; }
}

/// <summary>Updates editable project properties.</summary>
public sealed record UpdateProjectRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    public Guid? TeamId { get; init; }
    public Guid? ProjectManagerUserId { get; init; }
    public DateTimeOffset? Deadline { get; init; }
}

/// <summary>Represents a project returned to an API client.</summary>
public sealed record ProjectResponse(
    Guid Id,
    Guid OrganizationId,
    Guid? TeamId,
    Guid? ProjectManagerUserId,
    string Name,
    string? Description,
    DateTimeOffset? Deadline,
    ProjectStatus Status,
    DateTimeOffset CreatedAt);

/// <summary>Represents a project member.</summary>
public sealed record ProjectMemberResponse(
    Guid UserId,
    DateTimeOffset JoinedAt);
