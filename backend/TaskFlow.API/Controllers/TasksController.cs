using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Tasks;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/organizations/{organizationId:guid}/projects/{projectId:guid}/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> Create(Guid organizationId, Guid projectId, [FromBody] CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var task = await _taskService.CreateAsync(organizationId, projectId, GetUserId(), request, cancellationToken);
        return task is null ? NotFound() : Created($"api/organizations/{organizationId}/projects/{projectId}/tasks/{task.Id}", task);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<TaskResponse>>> GetForProject(Guid organizationId, Guid projectId, CancellationToken cancellationToken)
    {
        var tasks = await _taskService.GetForProjectAsync(organizationId, projectId, GetUserId(), cancellationToken);
        return tasks.Count == 0 ? NotFound() : Ok(tasks);
    }

    [HttpGet("{taskId:guid}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> GetById(Guid organizationId, Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _taskService.GetByIdAsync(organizationId, projectId, taskId, GetUserId(), cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPut("{taskId:guid}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> Update(Guid organizationId, Guid projectId, Guid taskId, [FromBody] UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        var task = await _taskService.UpdateAsync(organizationId, projectId, taskId, GetUserId(), request, cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPut("{taskId:guid}/status")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> ChangeStatus(Guid organizationId, Guid projectId, Guid taskId, [FromBody] ChangeTaskStatusRequest request, CancellationToken cancellationToken)
    {
        var task = await _taskService.ChangeStatusAsync(organizationId, projectId, taskId, GetUserId(), request, cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpDelete("{taskId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid organizationId, Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        var deleted = await _taskService.DeleteAsync(organizationId, projectId, taskId, GetUserId(), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(value, out var userId)) throw new InvalidOperationException("Authenticated user ID is missing or invalid.");
        return userId;
    }
}
