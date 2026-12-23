using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Projects;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/organizations/{organizationId:guid}/projects")]
public sealed class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>Creates a project in an organization.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectResponse>> Create(
        Guid organizationId,
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var project = await _projectService.CreateAsync(
            organizationId,
            GetUserId(),
            request,
            cancellationToken);

        if (project is null)
        {
            return NotFound();
        }

        return Created($"api/organizations/{organizationId}/projects/{project.Id}", project);
    }

    /// <summary>Lists projects in an organization.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<ProjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<ProjectResponse>>> GetForOrganization(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var projects = await _projectService.GetForOrganizationAsync(
            organizationId,
            GetUserId(),
            cancellationToken);

        return projects.Count == 0 ? NotFound() : Ok(projects);
    }

    /// <summary>Gets a project by ID inside an organization.</summary>
    [HttpGet("{projectId:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectResponse>> GetById(
        Guid organizationId,
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var project = await _projectService.GetByIdAsync(
            organizationId,
            projectId,
            GetUserId(),
            cancellationToken);

        return project is null ? NotFound() : Ok(project);
    }

    /// <summary>Updates editable project properties.</summary>
    [HttpPut("{projectId:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectResponse>> Update(
        Guid organizationId,
        Guid projectId,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var project = await _projectService.UpdateAsync(
            organizationId,
            projectId,
            GetUserId(),
            request,
            cancellationToken);

        return project is null ? NotFound() : Ok(project);
    }

    /// <summary>Archives or restores a project.</summary>
    [HttpPut("{projectId:guid}/archive")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Archive(
        Guid organizationId,
        Guid projectId,
        [FromQuery] bool value = true,
        CancellationToken cancellationToken = default)
    {
        var changed = await _projectService.SetArchivedAsync(
            organizationId,
            projectId,
            GetUserId(),
            value,
            cancellationToken);

        return changed ? NoContent() : NotFound();
    }

    /// <summary>Lists project members.</summary>
    [HttpGet("{projectId:guid}/members")]
    [ProducesResponseType(typeof(IReadOnlyCollection<ProjectMemberResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<ProjectMemberResponse>>> GetMembers(
        Guid organizationId,
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var members = await _projectService.GetMembersAsync(
            organizationId,
            projectId,
            GetUserId(),
            cancellationToken);

        return members.Count == 0 ? NotFound() : Ok(members);
    }

    /// <summary>Adds an organization member to a project.</summary>
    [HttpPost("{projectId:guid}/members/{memberUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddMember(
        Guid organizationId,
        Guid projectId,
        Guid memberUserId,
        CancellationToken cancellationToken)
    {
        var added = await _projectService.AddMemberAsync(
            organizationId,
            projectId,
            GetUserId(),
            memberUserId,
            cancellationToken);

        return added ? NoContent() : NotFound();
    }

    /// <summary>Removes a member from a project.</summary>
    [HttpDelete("{projectId:guid}/members/{memberUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMember(
        Guid organizationId,
        Guid projectId,
        Guid memberUserId,
        CancellationToken cancellationToken)
    {
        var removed = await _projectService.RemoveMemberAsync(
            organizationId,
            projectId,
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
