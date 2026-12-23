using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Notifications;
using TaskFlow.Domain.Notifications;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Notifications;

public sealed class NotificationService : INotificationService
{
    private readonly TaskFlowDbContext _dbContext;

    public NotificationService(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<NotificationSummaryResponse> GetForUserAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationMemberAsync(organizationId, userId, cancellationToken))
        {
            return new NotificationSummaryResponse(0, Array.Empty<NotificationResponse>());
        }

        var notifications = await _dbContext.Notifications
            .AsNoTracking()
            .Where(notification =>
                notification.OrganizationId == organizationId
                && notification.RecipientUserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .Take(100)
            .Select(notification => new NotificationResponse(
                notification.Id,
                notification.OrganizationId,
                notification.ProjectId,
                notification.TaskId,
                notification.Title,
                notification.Message,
                notification.IsRead,
                notification.CreatedAt,
                notification.ReadAt))
            .ToListAsync(cancellationToken);

        var unreadCount = notifications.Count(notification => !notification.IsRead);
        return new NotificationSummaryResponse(unreadCount, notifications);
    }

    public async Task<int> GetUnreadCountAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationMemberAsync(organizationId, userId, cancellationToken))
        {
            return 0;
        }

        return await _dbContext.Notifications
            .AsNoTracking()
            .CountAsync(notification =>
                notification.OrganizationId == organizationId
                && notification.RecipientUserId == userId
                && !notification.IsRead,
                cancellationToken);
    }

    public async Task<bool> MarkReadAsync(
        Guid organizationId,
        Guid notificationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var notification = await _dbContext.Notifications
            .SingleOrDefaultAsync(value =>
                value.Id == notificationId
                && value.OrganizationId == organizationId
                && value.RecipientUserId == userId,
                cancellationToken);

        if (notification is null)
        {
            return false;
        }

        notification.MarkRead(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<int> MarkAllReadAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var unread = await _dbContext.Notifications
            .Where(notification =>
                notification.OrganizationId == organizationId
                && notification.RecipientUserId == userId
                && !notification.IsRead)
            .ToListAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        foreach (var notification in unread)
        {
            notification.MarkRead(now);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return unread.Count;
    }

    private async Task<bool> IsOrganizationMemberAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.OrganizationMembers
            .AsNoTracking()
            .AnyAsync(member =>
                member.OrganizationId == organizationId
                && member.UserId == userId,
                cancellationToken);
    }
}
