using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Organizations;

namespace TaskFlow.Application.Organizations;

/// <summary>Creates an organization invitation.</summary>
public sealed record InviteOrganizationMemberRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; init; }

    public OrganizationRole Role { get; init; } = OrganizationRole.Member;
}

/// <summary>Represents an organization invitation.</summary>
public sealed record OrganizationInvitationResponse(
    Guid Id,
    Guid OrganizationId,
    string Email,
    OrganizationRole Role,
    DateTimeOffset ExpiresAt,
    DateTimeOffset? AcceptedAt,
    DateTimeOffset? RevokedAt);

/// <summary>Represents an organization member.</summary>
public sealed record OrganizationMemberResponse(
    Guid UserId,
    OrganizationRole Role,
    DateTimeOffset JoinedAt);

/// <summary>Changes an organization member role.</summary>
public sealed record ChangeOrganizationMemberRoleRequest
{
    public OrganizationRole Role { get; init; }
}
