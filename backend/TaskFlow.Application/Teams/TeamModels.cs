using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.Teams;

/// <summary>Creates a team inside an organization.</summary>
public sealed record CreateTeamRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; init; }

    [MaxLength(1000)]
    public string? Description { get; init; }
}

/// <summary>Represents a team in an organization.</summary>
public sealed record TeamResponse(
    Guid Id,
    Guid OrganizationId,
    string Name,
    string? Description,
    DateTimeOffset CreatedAt);

/// <summary>Represents a member assigned to a team.</summary>
public sealed record TeamMemberResponse(
    Guid UserId,
    DateTimeOffset JoinedAt);
