namespace TaskFlow.Application.Notifications;

public interface INotificationService
{
    Task<NotificationSummaryResponse> GetForUserAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> MarkReadAsync(
        Guid organizationId,
        Guid notificationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<int> MarkAllReadAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
