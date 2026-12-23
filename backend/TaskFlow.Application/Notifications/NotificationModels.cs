namespace TaskFlow.Application.Notifications;

/// <summary>Represents an in-app notification.</summary>
public sealed record NotificationResponse(
    Guid Id,
    Guid OrganizationId,
    Guid? ProjectId,
    Guid? TaskId,
    string Title,
    string Message,
    bool IsRead,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ReadAt);

/// <summary>Represents a notification summary for the current user.</summary>
public sealed record NotificationSummaryResponse(
    int UnreadCount,
    IReadOnlyCollection<NotificationResponse> Notifications);
