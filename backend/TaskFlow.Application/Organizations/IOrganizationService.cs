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
}
