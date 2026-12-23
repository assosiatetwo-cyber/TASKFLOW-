namespace TaskFlow.Domain.Notifications;

public sealed class Notification
{
    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Guid RecipientUserId { get; private set; }
    public Guid? ProjectId { get; private set; }
    public Guid? TaskId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }

    private Notification()
    {
    }

    public Notification(
        Guid organizationId,
        Guid recipientUserId,
        Guid? projectId,
        Guid? taskId,
        string title,
        string message)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization ID is required.", nameof(organizationId));
        }

        if (recipientUserId == Guid.Empty)
        {
            throw new ArgumentException("Recipient user ID is required.", nameof(recipientUserId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Notification title is required.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Notification message is required.", nameof(message));
        }

        Id = Guid.NewGuid();
        OrganizationId = organizationId;
        RecipientUserId = recipientUserId;
        ProjectId = projectId;
        TaskId = taskId;
        Title = title.Trim();
        Message = message.Trim();
        IsRead = false;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkRead(DateTimeOffset now)
    {
        if (!IsRead)
        {
            IsRead = true;
            ReadAt = now;
        }
    }
}
