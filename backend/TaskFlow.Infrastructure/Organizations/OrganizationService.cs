using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Organizations;
using TaskFlow.Domain.Organizations;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Organizations;

public sealed class OrganizationService : IOrganizationService
{
    private readonly TaskFlowDbContext _dbContext;

    public OrganizationService(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<OrganizationResponse?> CreateAsync(
        Guid userId,
        CreateOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        var slug = request.Slug.Trim().ToLowerInvariant();
        var duplicate = await _dbContext.Organizations
            .AnyAsync(organization => organization.Slug == slug, cancellationToken);

        if (duplicate)
        {
            return null;
        }

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        var organization = new Organization(request.Name, slug);
        var membership = new OrganizationMember(
            organization.Id,
            userId,
            OrganizationRole.OrganizationAdmin);

        _dbContext.Organizations.Add(organization);
        _dbContext.Set<OrganizationMember>().Add(membership);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new OrganizationResponse(
            organization.Id,
            organization.Name,
            organization.Slug,
            OrganizationRole.OrganizationAdmin);
    }

    public async Task<IReadOnlyCollection<OrganizationResponse>> GetForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<OrganizationMember>()
            .Where(member => member.UserId == userId)
            .Join(
                _dbContext.Organizations,
                member => member.OrganizationId,
                organization => organization.Id,
                (member, organization) => new OrganizationResponse(
                    organization.Id,
                    organization.Name,
                    organization.Slug,
                    member.Role))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<OrganizationResponse?> GetByIdAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<OrganizationMember>()
            .AsNoTracking()
            .Where(member => member.OrganizationId == organizationId && member.UserId == userId)
            .Join(
                _dbContext.Organizations,
                member => member.OrganizationId,
                organization => organization.Id,
                (member, organization) => new OrganizationResponse(
                    organization.Id,
                    organization.Name,
                    organization.Slug,
                    member.Role))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<OrganizationInvitationResponse?> InviteMemberAsync(
        Guid organizationId,
        Guid invitedByUserId,
        InviteOrganizationMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationAdminAsync(organizationId, invitedByUserId, cancellationToken))
        {
            return null;
        }

        if (request.Role == OrganizationRole.SuperAdmin)
        {
            return null;
        }

        var email = request.Email.Trim().ToLowerInvariant();

        var existingMember = await _dbContext.OrganizationMembers
            .Join(
                _dbContext.Users,
                member => member.UserId,
                user => user.Id,
                (member, user) => new { member, user.Email })
            .AnyAsync(value =>
                value.member.OrganizationId == organizationId
                && value.Email != null
                && value.Email.ToLower() == email,
                cancellationToken);

        if (existingMember)
        {
            return null;
        }

        var pendingInvite = await _dbContext.OrganizationInvitations
            .AnyAsync(invitation =>
                invitation.OrganizationId == organizationId
                && invitation.Email == email
                && invitation.AcceptedAt == null
                && invitation.RevokedAt == null
                && invitation.ExpiresAt > DateTimeOffset.UtcNow,
                cancellationToken);

        if (pendingInvite)
        {
            return null;
        }

        var invitation = new OrganizationInvitation(
            organizationId,
            email,
            request.Role,
            invitedByUserId,
            DateTimeOffset.UtcNow.AddDays(7));

        _dbContext.OrganizationInvitations.Add(invitation);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ToInvitationResponse(invitation);
    }

    public async Task<bool> AcceptInvitationAsync(
        Guid invitationId,
        Guid userId,
        string email,
        CancellationToken cancellationToken = default)
    {
        var invitation = await _dbContext.OrganizationInvitations
            .SingleOrDefaultAsync(value => value.Id == invitationId, cancellationToken);

        if (invitation is null
            || !invitation.IsPending(DateTimeOffset.UtcNow)
            || !string.Equals(invitation.Email, email.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var existing = await _dbContext.OrganizationMembers
            .AnyAsync(member =>
                member.OrganizationId == invitation.OrganizationId
                && member.UserId == userId,
                cancellationToken);

        if (existing)
        {
            return false;
        }

        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken);

        var membership = new OrganizationMember(
            invitation.OrganizationId,
            userId,
            invitation.Role);

        invitation.Accept(DateTimeOffset.UtcNow);
        _dbContext.OrganizationMembers.Add(membership);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RevokeInvitationAsync(
        Guid organizationId,
        Guid userId,
        Guid invitationId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationAdminAsync(organizationId, userId, cancellationToken))
        {
            return false;
        }

        var invitation = await _dbContext.OrganizationInvitations
            .SingleOrDefaultAsync(value =>
                value.Id == invitationId
                && value.OrganizationId == organizationId,
                cancellationToken);

        if (invitation is null || !invitation.IsPending(DateTimeOffset.UtcNow))
        {
            return false;
        }

        invitation.Revoke(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyCollection<OrganizationMemberResponse>> GetMembersAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var isMember = await _dbContext.OrganizationMembers
            .AnyAsync(member =>
                member.OrganizationId == organizationId
                && member.UserId == userId,
                cancellationToken);

        if (!isMember)
        {
            return Array.Empty<OrganizationMemberResponse>();
        }

        return await _dbContext.OrganizationMembers
            .AsNoTracking()
            .Where(member => member.OrganizationId == organizationId)
            .Select(member => new OrganizationMemberResponse(
                member.UserId,
                member.Role,
                member.JoinedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ChangeMemberRoleAsync(
        Guid organizationId,
        Guid userId,
        Guid memberUserId,
        OrganizationRole role,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationAdminAsync(organizationId, userId, cancellationToken)
            || role == OrganizationRole.SuperAdmin)
        {
            return false;
        }

        var member = await _dbContext.OrganizationMembers
            .SingleOrDefaultAsync(value =>
                value.OrganizationId == organizationId
                && value.UserId == memberUserId,
                cancellationToken);

        if (member is null)
        {
            return false;
        }

        if (member.Role == OrganizationRole.OrganizationAdmin
            && role != OrganizationRole.OrganizationAdmin
            && await CountOrganizationAdminsAsync(organizationId, cancellationToken) <= 1)
        {
            return false;
        }

        member.ChangeRole(role);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RemoveMemberAsync(
        Guid organizationId,
        Guid userId,
        Guid memberUserId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationAdminAsync(organizationId, userId, cancellationToken)
            || userId == memberUserId)
        {
            return false;
        }

        var member = await _dbContext.OrganizationMembers
            .SingleOrDefaultAsync(value =>
                value.OrganizationId == organizationId
                && value.UserId == memberUserId,
                cancellationToken);

        if (member is null)
        {
            return false;
        }

        if (member.Role == OrganizationRole.OrganizationAdmin
            && await CountOrganizationAdminsAsync(organizationId, cancellationToken) <= 1)
        {
            return false;
        }

        _dbContext.OrganizationMembers.Remove(member);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<bool> IsOrganizationAdminAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.OrganizationMembers.AnyAsync(member =>
            member.OrganizationId == organizationId
            && member.UserId == userId
            && member.Role == OrganizationRole.OrganizationAdmin,
            cancellationToken);
    }

    private async Task<int> CountOrganizationAdminsAsync(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.OrganizationMembers.CountAsync(member =>
            member.OrganizationId == organizationId
            && member.Role == OrganizationRole.OrganizationAdmin,
            cancellationToken);
    }

    private static OrganizationInvitationResponse ToInvitationResponse(
        OrganizationInvitation invitation)
    {
        return new OrganizationInvitationResponse(
            invitation.Id,
            invitation.OrganizationId,
            invitation.Email,
            invitation.Role,
            invitation.ExpiresAt,
            invitation.AcceptedAt,
            invitation.RevokedAt);
    }
}
