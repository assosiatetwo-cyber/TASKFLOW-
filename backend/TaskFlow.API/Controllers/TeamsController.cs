using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Teams;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/organizations/{organizationId:guid}/teams")]
public sealed class TeamsController : ControllerBase
{
    private readonly ITeamService _teamService;

    public TeamsController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    /// <summary>Creates a team inside an organization.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TeamResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TeamResponse>> Create(
        Guid organizationId,
        [FromBody] CreateTeamRequest request,
        CancellationToken cancellationToken)
    {
        var team = await _teamService.CreateAsync(
            organizationId,
            GetUserId(),
            request,
            cancellationToken);

        if (team is null)
        {
            return Forbid();
        }

        return Created($"api/organizations/{organizationId}/teams/{team.Id}", team);
    }

    /// <summary>Lists teams in an organization.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<TeamResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<TeamResponse>>> GetForOrganization(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var teams = await _teamService.GetForOrganizationAsync(
            organizationId,
            GetUserId(),
            cancellationToken);

        return teams.Count == 0
            ? NotFound()
            : Ok(teams);
    }

    /// <summary>Gets a team by ID inside an organization.</summary>
    [HttpGet("{teamId:guid}")]
    [ProducesResponseType(typeof(TeamResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TeamResponse>> GetById(
        Guid organizationId,
        Guid teamId,
        CancellationToken cancellationToken)
    {
        var team = await _teamService.GetByIdAsync(
            organizationId,
            teamId,
            GetUserId(),
            cancellationToken);

        return team is null ? NotFound() : Ok(team);
    }

    /// <summary>Lists users assigned to a team.</summary>
    [HttpGet("{teamId:guid}/members")]
    [ProducesResponseType(typeof(IReadOnlyCollection<TeamMemberResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<TeamMemberResponse>>> GetMembers(
        Guid organizationId,
        Guid teamId,
        CancellationToken cancellationToken)
    {
        var members = await _teamService.GetMembersAsync(
            organizationId,
            teamId,
            GetUserId(),
            cancellationToken);

        return members.Count == 0 ? NotFound() : Ok(members);
    }

    /// <summary>Adds an organization member to a team.</summary>
    [HttpPost("{teamId:guid}/members/{memberUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddMember(
        Guid organizationId,
        Guid teamId,
        Guid memberUserId,
        CancellationToken cancellationToken)
    {
        var added = await _teamService.AddMemberAsync(
            organizationId,
            teamId,
            GetUserId(),
            memberUserId,
            cancellationToken);

        return added ? NoContent() : NotFound();
    }

    /// <summary>Removes a member from a team.</summary>
    [HttpDelete("{teamId:guid}/members/{memberUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMember(
        Guid organizationId,
        Guid teamId,
        Guid memberUserId,
        CancellationToken cancellationToken)
    {
        var removed = await _teamService.RemoveMemberAsync(
            organizationId,
            teamId,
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
