namespace TaskFlow.Domain.Tasks;

public sealed class TaskActivity
{
    public Guid Id { get; private set; }
    public Guid TaskId { get; private set; }
    public Guid ActorUserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? Details { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private TaskActivity()
    {
    }

    public TaskActivity(Guid taskId, Guid actorUserId, string action, string? details)
    {
        if (taskId == Guid.Empty)
        {
            throw new ArgumentException("Task ID is required.", nameof(taskId));
        }

        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException("Actor user ID is required.", nameof(actorUserId));
        }

        if (string.IsNullOrWhiteSpace(action))
        {
            throw new ArgumentException("Activity action is required.", nameof(action));
        }

        Id = Guid.NewGuid();
        TaskId = taskId;
        ActorUserId = actorUserId;
        Action = action.Trim();
        Details = string.IsNullOrWhiteSpace(details) ? null : details.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
