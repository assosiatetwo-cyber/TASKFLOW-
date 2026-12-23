namespace TaskFlow.Domain.Projects;

public sealed class Project
{
    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Guid? TeamId { get; private set; }
    public Guid? ProjectManagerUserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTimeOffset? Deadline { get; private set; }
    public ProjectStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Project()
    {
    }

    public Project(
        Guid organizationId,
        Guid? teamId,
        Guid? projectManagerUserId,
        string name,
        string? description,
        DateTimeOffset? deadline)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization ID is required.", nameof(organizationId));
        }

        SetName(name);
        SetDescription(description);

        Id = Guid.NewGuid();
        OrganizationId = organizationId;
        TeamId = teamId;
        ProjectManagerUserId = projectManagerUserId;
        Deadline = deadline;
        Status = ProjectStatus.Active;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Update(
        Guid? teamId,
        Guid? projectManagerUserId,
        string name,
        string? description,
        DateTimeOffset? deadline)
    {
        SetName(name);
        SetDescription(description);
        TeamId = teamId;
        ProjectManagerUserId = projectManagerUserId;
        Deadline = deadline;
    }

    public void Archive()
    {
        Status = ProjectStatus.Archived;
    }

    public void Restore()
    {
        Status = ProjectStatus.Active;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name is required.", nameof(name));
        }

        if (name.Trim().Length > 200)
        {
            throw new ArgumentException("Project name cannot exceed 200 characters.", nameof(name));
        }

        Name = name.Trim();
    }

    private void SetDescription(string? description)
    {
        if (description?.Trim().Length > 2000)
        {
            throw new ArgumentException("Project description cannot exceed 2000 characters.", nameof(description));
        }

        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
