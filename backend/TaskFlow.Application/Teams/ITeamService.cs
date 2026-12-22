namespace TaskFlow.Application.Teams;

public interface ITeamService
{
    Task<TeamResponse?> CreateAsync(
        Guid organizationId,
        Guid userId,
        CreateTeamRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TeamResponse>> GetForOrganizationAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<TeamResponse?> GetByIdAsync(
        Guid organizationId,
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
