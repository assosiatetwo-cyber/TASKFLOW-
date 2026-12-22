using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Organizations;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/organizations")]
public sealed class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _organizationService;

    public OrganizationsController(IOrganizationService organizationService)
    {
        _organizationService = organizationService;
    }

    /// <summary>Creates an organization and assigns the current user as administrator.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrganizationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrganizationResponse>> Create(
        [FromBody] CreateOrganizationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var organization = await _organizationService.CreateAsync(
            userId,
            request,
            cancellationToken);

        if (organization is null)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Organization already exists",
                Detail = "An organization with this slug already exists."
            });
        }

        return Created($"api/organizations/{organization.Id}", organization);
    }

    /// <summary>Lists organizations where the current user is a member.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<OrganizationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<OrganizationResponse>>> GetMine(
        CancellationToken cancellationToken)
    {
        var organizations = await _organizationService.GetForUserAsync(
            GetUserId(),
            cancellationToken);

        return Ok(organizations);
    }

    /// <summary>Gets an organization only if the current user is a member.</summary>
    [HttpGet("{organizationId:guid}")]
    [ProducesResponseType(typeof(OrganizationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganizationResponse>> GetById(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var organization = await _organizationService.GetByIdAsync(
            organizationId,
            GetUserId(),
            cancellationToken);

        return organization is null ? NotFound() : Ok(organization);
    }

    /// <summary>Invites a user to join this organization.</summary>
    [HttpPost("{organizationId:guid}/invitations")]
    [ProducesResponseType(typeof(OrganizationInvitationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrganizationInvitationResponse>> InviteMember(
        Guid organizationId,
        [FromBody] InviteOrganizationMemberRequest request,
        CancellationToken cancellationToken)
    {
        var invitation = await _organizationService.InviteMemberAsync(
            organizationId,
            GetUserId(),
            request,
            cancellationToken);

        if (invitation is null)
        {
            var member = await _organizationService.GetByIdAsync(
                organizationId,
                GetUserId(),
                cancellationToken);

            return member is null || member.Role != TaskFlow.Domain.Organizations.OrganizationRole.OrganizationAdmin
                ? Forbid()
                : Conflict();
        }

        return Created($"api/organizations/{organizationId}/invitations/{invitation.Id}", invitation);
    }

    /// <summary>Accepts an organization invitation for the current user.</summary>
    [HttpPost("invitations/{invitationId:guid}/accept")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AcceptInvitation(
        Guid invitationId,
        CancellationToken cancellationToken)
    {
        var email = User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue("email");

        if (string.IsNullOrWhiteSpace(email))
        {
            return Unauthorized();
        }

        var accepted = await _organizationService.AcceptInvitationAsync(
            invitationId,
            GetUserId(),
            email,
            cancellationToken);

        return accepted ? NoContent() : NotFound();
    }

    /// <summary>Revokes a pending organization invitation.</summary>
    [HttpPost("{organizationId:guid}/invitations/{invitationId:guid}/revoke")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeInvitation(
        Guid organizationId,
        Guid invitationId,
        CancellationToken cancellationToken)
    {
        var revoked = await _organizationService.RevokeInvitationAsync(
            organizationId,
            GetUserId(),
            invitationId,
            cancellationToken);

        return revoked ? NoContent() : NotFound();
    }

    /// <summary>Lists members of an organization.</summary>
    [HttpGet("{organizationId:guid}/members")]
    [ProducesResponseType(typeof(IReadOnlyCollection<OrganizationMemberResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<OrganizationMemberResponse>>> GetMembers(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var members = await _organizationService.GetMembersAsync(
            organizationId,
            GetUserId(),
            cancellationToken);

        return members.Count == 0 ? NotFound() : Ok(members);
    }

    /// <summary>Changes an organization member role.</summary>
    [HttpPut("{organizationId:guid}/members/{memberUserId:guid}/role")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ChangeMemberRole(
        Guid organizationId,
        Guid memberUserId,
        [FromBody] ChangeOrganizationMemberRoleRequest request,
        CancellationToken cancellationToken)
    {
        var changed = await _organizationService.ChangeMemberRoleAsync(
            organizationId,
            GetUserId(),
            memberUserId,
            request.Role,
            cancellationToken);

        return changed ? NoContent() : NotFound();
    }

    /// <summary>Removes a member from an organization.</summary>
    [HttpDelete("{organizationId:guid}/members/{memberUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RemoveMember(
        Guid organizationId,
        Guid memberUserId,
        CancellationToken cancellationToken)
    {
        var removed = await _organizationService.RemoveMemberAsync(
            organizationId,
            GetUserId(),
            memberUserId,
            cancellationToken);

        return removed ? NoContent() : NotFound();
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(value, out var userId))
        {
            throw new InvalidOperationException("Authenticated user ID is missing or invalid.");
        }

        return userId;
    }
}
