using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Notifications;

namespace TaskFlow.API.Controllers;

[Authorize]
[ApiController]
[Route("api/organizations/{organizationId:guid}/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(NotificationSummaryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<NotificationSummaryResponse>> GetForOrganization(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var summary = await _notificationService.GetForUserAsync(
            organizationId,
            GetUserId(),
            cancellationToken);

        return Ok(summary);
    }

    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> GetUnreadCount(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var count = await _notificationService.GetUnreadCountAsync(
            organizationId,
            GetUserId(),
            cancellationToken);

        return Ok(count);
    }

    [HttpPut("{notificationId:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkRead(
        Guid organizationId,
        Guid notificationId,
        CancellationToken cancellationToken)
    {
        var marked = await _notificationService.MarkReadAsync(
            organizationId,
            notificationId,
            GetUserId(),
            cancellationToken);

        return marked ? NoContent() : NotFound();
    }

    [HttpPut("read-all")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> MarkAllRead(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var count = await _notificationService.MarkAllReadAsync(
            organizationId,
            GetUserId(),
            cancellationToken);

        return Ok(count);
    }

    private Guid GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!Guid.TryParse(value, out var userId))
        {
            throw new InvalidOperationException("Authenticated user ID is missing or invalid.");
        }

        return userId;
    }
}
