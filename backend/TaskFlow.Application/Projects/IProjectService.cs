namespace TaskFlow.Application.Projects;

public interface IProjectService
{
    Task<ProjectResponse?> CreateAsync(
        Guid organizationId,
        Guid userId,
        CreateProjectRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ProjectResponse>> GetForOrganizationAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<ProjectResponse?> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<ProjectResponse?> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> SetArchivedAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        bool archived,
        CancellationToken cancellationToken = default);

    Task<bool> AddMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid actingUserId,
        Guid memberUserId,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid actingUserId,
        Guid memberUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ProjectMemberResponse>> GetMembersAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
