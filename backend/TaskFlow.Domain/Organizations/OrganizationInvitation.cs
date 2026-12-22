namespace TaskFlow.Domain.Organizations;

public sealed class OrganizationInvitation
{
    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public OrganizationRole Role { get; private set; }
    public Guid InvitedByUserId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? AcceptedAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }

    private OrganizationInvitation()
    {
    }

    public OrganizationInvitation(
        Guid organizationId,
        string email,
        OrganizationRole role,
        Guid invitedByUserId,
        DateTimeOffset expiresAt)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization ID is required.", nameof(organizationId));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (invitedByUserId == Guid.Empty)
        {
            throw new ArgumentException("Inviting user ID is required.", nameof(invitedByUserId));
        }

        Id = Guid.NewGuid();
        OrganizationId = organizationId;
        Email = email.Trim().ToLowerInvariant();
        Role = role;
        InvitedByUserId = invitedByUserId;
        CreatedAt = DateTimeOffset.UtcNow;
        ExpiresAt = expiresAt;
    }

    public bool IsPending(DateTimeOffset now) =>
        AcceptedAt is null && RevokedAt is null && ExpiresAt > now;

    public void Accept(DateTimeOffset now)
    {
        AcceptedAt = now;
    }

    public void Revoke(DateTimeOffset now)
    {
        RevokedAt = now;
    }
}
