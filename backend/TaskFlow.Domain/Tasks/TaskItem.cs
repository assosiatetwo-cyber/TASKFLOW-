namespace TaskFlow.Domain.Tasks;

public sealed class TaskItem
{
    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Guid ProjectId { get; private set; }
    public Guid? AssigneeUserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public TaskStatus Status { get; private set; }
    public DateTimeOffset? DueDate { get; private set; }
    public int Position { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private TaskItem()
    {
    }

    public TaskItem(
        Guid organizationId,
        Guid projectId,
        Guid? assigneeUserId,
        string title,
        string? description,
        TaskPriority priority,
        TaskStatus status,
        DateTimeOffset? dueDate,
        int position)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization ID is required.", nameof(organizationId));
        }

        if (projectId == Guid.Empty)
        {
            throw new ArgumentException("Project ID is required.", nameof(projectId));
        }

        SetTitle(title);
        SetDescription(description);
        Id = Guid.NewGuid();
        OrganizationId = organizationId;
        ProjectId = projectId;
        AssigneeUserId = assigneeUserId;
        Priority = priority;
        Status = status;
        DueDate = dueDate;
        Position = position >= 0 ? position : 0;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(
        Guid? assigneeUserId,
        string title,
        string? description,
        TaskPriority priority,
        DateTimeOffset? dueDate,
        int position)
    {
        SetTitle(title);
        SetDescription(description);
        AssigneeUserId = assigneeUserId;
        Priority = priority;
        DueDate = dueDate;
        Position = position >= 0 ? position : 0;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void ChangeStatus(TaskStatus status, int position)
    {
        Status = status;
        Position = position >= 0 ? position : 0;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title is required.", nameof(title));
        }

        if (title.Trim().Length > 300)
        {
            throw new ArgumentException("Task title cannot exceed 300 characters.", nameof(title));
        }

        Title = title.Trim();
    }

    private void SetDescription(string? description)
    {
        if (description?.Trim().Length > 5000)
        {
            throw new ArgumentException("Task description cannot exceed 5000 characters.", nameof(description));
        }

        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
