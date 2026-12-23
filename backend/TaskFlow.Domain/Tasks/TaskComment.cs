namespace TaskFlow.Domain.Tasks;

public sealed class TaskComment
{
    public Guid Id { get; private set; }
    public Guid TaskId { get; private set; }
    public Guid AuthorUserId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    private TaskComment()
    {
    }

    public TaskComment(Guid taskId, Guid authorUserId, string content)
    {
        if (taskId == Guid.Empty)
        {
            throw new ArgumentException("Task ID is required.", nameof(taskId));
        }

        if (authorUserId == Guid.Empty)
        {
            throw new ArgumentException("Author user ID is required.", nameof(authorUserId));
        }

        SetContent(content);
        Id = Guid.NewGuid();
        TaskId = taskId;
        AuthorUserId = authorUserId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Update(string content)
    {
        SetContent(content);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void SetContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Comment content is required.", nameof(content));
        }

        if (content.Trim().Length > 4000)
        {
            throw new ArgumentException("Comment content cannot exceed 4000 characters.", nameof(content));
        }

        Content = content.Trim();
    }
}
