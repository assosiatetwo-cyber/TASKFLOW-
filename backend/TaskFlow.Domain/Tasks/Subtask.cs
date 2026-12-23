namespace TaskFlow.Domain.Tasks;

public sealed class Subtask
{
    public Guid Id { get; private set; }
    public Guid TaskId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool IsCompleted { get; private set; }
    public int Position { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Subtask()
    {
    }

    public Subtask(Guid taskId, string title, int position)
    {
        if (taskId == Guid.Empty)
        {
            throw new ArgumentException("Task ID is required.", nameof(taskId));
        }

        SetTitle(title);
        Id = Guid.NewGuid();
        TaskId = taskId;
        IsCompleted = false;
        Position = position >= 0 ? position : 0;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Update(string title, int position)
    {
        SetTitle(title);
        Position = position >= 0 ? position : 0;
    }

    public void SetCompleted(bool isCompleted)
    {
        IsCompleted = isCompleted;
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Subtask title is required.", nameof(title));
        }

        if (title.Trim().Length > 300)
        {
            throw new ArgumentException("Subtask title cannot exceed 300 characters.", nameof(title));
        }

        Title = title.Trim();
    }
}
