namespace TaskFlow.Domain.Projects;

public sealed class ProjectMember
{
    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    private ProjectMember()
    {
    }

    public ProjectMember(Guid projectId, Guid userId)
    {
        if (projectId == Guid.Empty)
        {
            throw new ArgumentException("Project ID is required.", nameof(projectId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User ID is required.", nameof(userId));
        }

        ProjectId = projectId;
        UserId = userId;
        JoinedAt = DateTimeOffset.UtcNow;
    }
}
