using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Organizations;

namespace TaskFlow.Application.Organizations;

/// <summary>Creates a TaskFlow organization.</summary>
public sealed record CreateOrganizationRequest
{
    [Required]
    [MaxLength(200)]
    public required string Name { get; init; }

    [Required]
    [MaxLength(100)]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Slug must contain lowercase letters, numbers, and hyphens.")]
    public required string Slug { get; init; }
}

/// <summary>Represents an organization visible to the current user.</summary>
public sealed record OrganizationResponse(Guid Id, string Name, string Slug, OrganizationRole Role);
