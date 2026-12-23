using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Tasks;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/organizations/{organizationId:guid}/projects/{projectId:guid}/tasks/{taskId:guid}/subtasks")]
public sealed class SubtasksController : ControllerBase
{
    private readonly ISubtaskService _subtaskService;

    public SubtasksController(ISubtaskService subtaskService)
    {
        _subtaskService = subtaskService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(SubtaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubtaskResponse>> Create(Guid organizationId, Guid projectId, Guid taskId, [FromBody] CreateSubtaskRequest request, CancellationToken cancellationToken)
    {
        var subtask = await _subtaskService.CreateAsync(organizationId, projectId, taskId, GetUserId(), request, cancellationToken);
        return subtask is null ? NotFound() : Created($"api/organizations/{organizationId}/projects/{projectId}/tasks/{taskId}/subtasks/{subtask.Id}", subtask);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<SubtaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<SubtaskResponse>>> GetForTask(Guid organizationId, Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        var subtasks = await _subtaskService.GetForTaskAsync(organizationId, projectId, taskId, GetUserId(), cancellationToken);
        return subtasks.Count == 0 ? NotFound() : Ok(subtasks);
    }

    [HttpPut("{subtaskId:guid}")]
    [ProducesResponseType(typeof(SubtaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubtaskResponse>> Update(Guid organizationId, Guid projectId, Guid taskId, Guid subtaskId, [FromBody] UpdateSubtaskRequest request, CancellationToken cancellationToken)
    {
        var subtask = await _subtaskService.UpdateAsync(organizationId, projectId, taskId, subtaskId, GetUserId(), request, cancellationToken);
        return subtask is null ? NotFound() : Ok(subtask);
    }

    [HttpDelete("{subtaskId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid organizationId, Guid projectId, Guid taskId, Guid subtaskId, CancellationToken cancellationToken)
    {
        var deleted = await _subtaskService.DeleteAsync(organizationId, projectId, taskId, subtaskId, GetUserId(), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(value, out var userId)) throw new InvalidOperationException("Authenticated user ID is missing or invalid.");
        return userId;
    }
}
