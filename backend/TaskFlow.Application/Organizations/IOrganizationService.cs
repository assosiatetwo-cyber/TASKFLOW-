namespace TaskFlow.Application.Organizations;

public interface IOrganizationService
{
    Task<OrganizationResponse?> CreateAsync(
        Guid userId,
        CreateOrganizationRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<OrganizationResponse>> GetForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<OrganizationResponse?> GetByIdAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<OrganizationInvitationResponse?> InviteMemberAsync(
        Guid organizationId,
        Guid invitedByUserId,
        InviteOrganizationMemberRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> AcceptInvitationAsync(
        Guid invitationId,
        Guid userId,
        string email,
        CancellationToken cancellationToken = default);

    Task<bool> RevokeInvitationAsync(
        Guid organizationId,
        Guid userId,
        Guid invitationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<OrganizationMemberResponse>> GetMembersAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> ChangeMemberRoleAsync(
        Guid organizationId,
        Guid userId,
        Guid memberUserId,
        TaskFlow.Domain.Organizations.OrganizationRole role,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveMemberAsync(
        Guid organizationId,
        Guid userId,
        Guid memberUserId,
        CancellationToken cancellationToken = default);
}
