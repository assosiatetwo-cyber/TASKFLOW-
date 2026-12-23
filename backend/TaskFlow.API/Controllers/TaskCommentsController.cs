using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Tasks;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/organizations/{organizationId:guid}/projects/{projectId:guid}/tasks/{taskId:guid}")]
public sealed class TaskCommentsController : ControllerBase
{
    private readonly ITaskCommentService _commentService;

    public TaskCommentsController(ITaskCommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost("comments")]
    [ProducesResponseType(typeof(TaskCommentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskCommentResponse>> Create(Guid organizationId, Guid projectId, Guid taskId, [FromBody] CommentRequest request, CancellationToken cancellationToken)
    {
        var comment = await _commentService.CreateAsync(organizationId, projectId, taskId, GetUserId(), request, cancellationToken);
        return comment is null ? NotFound() : Created($"api/organizations/{organizationId}/projects/{projectId}/tasks/{taskId}/comments/{comment.Id}", comment);
    }

    [HttpGet("comments")]
    [ProducesResponseType(typeof(IReadOnlyCollection<TaskCommentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<TaskCommentResponse>>> GetComments(Guid organizationId, Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        var comments = await _commentService.GetForTaskAsync(organizationId, projectId, taskId, GetUserId(), cancellationToken);
        return comments.Count == 0 ? NotFound() : Ok(comments);
    }

    [HttpPut("comments/{commentId:guid}")]
    [ProducesResponseType(typeof(TaskCommentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskCommentResponse>> Update(Guid organizationId, Guid projectId, Guid taskId, Guid commentId, [FromBody] CommentRequest request, CancellationToken cancellationToken)
    {
        var comment = await _commentService.UpdateAsync(organizationId, projectId, taskId, commentId, GetUserId(), request, cancellationToken);
        return comment is null ? NotFound() : Ok(comment);
    }

    [HttpDelete("comments/{commentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid organizationId, Guid projectId, Guid taskId, Guid commentId, CancellationToken cancellationToken)
    {
        var deleted = await _commentService.DeleteAsync(organizationId, projectId, taskId, commentId, GetUserId(), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("activity")]
    [ProducesResponseType(typeof(IReadOnlyCollection<TaskActivityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyCollection<TaskActivityResponse>>> GetActivity(Guid organizationId, Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        var activity = await _commentService.GetActivityAsync(organizationId, projectId, taskId, GetUserId(), cancellationToken);
        return activity.Count == 0 ? NotFound() : Ok(activity);
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(value, out var userId)) throw new InvalidOperationException("Authenticated user ID is missing or invalid.");
        return userId;
    }
}
