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
