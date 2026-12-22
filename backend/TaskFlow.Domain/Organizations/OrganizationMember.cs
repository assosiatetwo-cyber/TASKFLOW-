namespace TaskFlow.Domain.Organizations;

public sealed class OrganizationMember
{
    public Guid OrganizationId { get; private set; }
    public Guid UserId { get; private set; }
    public OrganizationRole Role { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    private OrganizationMember()
    {
    }

    public OrganizationMember(Guid organizationId, Guid userId, OrganizationRole role)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization ID is required.", nameof(organizationId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User ID is required.", nameof(userId));
        }

        OrganizationId = organizationId;
        UserId = userId;
        Role = role;
        JoinedAt = DateTimeOffset.UtcNow;
    }

    public void ChangeRole(OrganizationRole role)
    {
        Role = role;
    }
}
