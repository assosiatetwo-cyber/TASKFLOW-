using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Projects;
using TaskFlow.Domain.Organizations;
using TaskFlow.Domain.Projects;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Projects;

public sealed class ProjectService : IProjectService
{
    private readonly TaskFlowDbContext _dbContext;

    public ProjectService(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ProjectResponse?> CreateAsync(
        Guid organizationId,
        Guid userId,
        CreateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageProjectsAsync(organizationId, userId, cancellationToken)
            || !await AreReferencesValidAsync(
                organizationId,
                request.TeamId,
                request.ProjectManagerUserId,
                cancellationToken))
        {
            return null;
        }

        var project = new Project(
            organizationId,
            request.TeamId,
            request.ProjectManagerUserId,
            request.Name,
            request.Description,
            request.Deadline);

        _dbContext.Projects.Add(project);
        _dbContext.ProjectMembers.Add(new ProjectMember(project.Id, userId));

        if (request.ProjectManagerUserId is Guid projectManagerId
            && projectManagerId != userId)
        {
            var managerAlreadyMember = await _dbContext.ProjectMembers
                .AnyAsync(member =>
                    member.ProjectId == project.Id
                    && member.UserId == projectManagerId,
                    cancellationToken);

            if (!managerAlreadyMember)
            {
                _dbContext.ProjectMembers.Add(new ProjectMember(project.Id, projectManagerId));
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(project);
    }

    public async Task<IReadOnlyCollection<ProjectResponse>> GetForOrganizationAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationMemberAsync(organizationId, userId, cancellationToken))
        {
            return Array.Empty<ProjectResponse>();
        }

        return await _dbContext.Projects
            .AsNoTracking()
            .Where(project => project.OrganizationId == organizationId)
            .Select(project => new ProjectResponse(
                project.Id,
                project.OrganizationId,
                project.TeamId,
                project.ProjectManagerUserId,
                project.Name,
                project.Description,
                project.Deadline,
                project.Status,
                project.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectResponse?> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationMemberAsync(organizationId, userId, cancellationToken))
        {
            return null;
        }

        return await _dbContext.Projects
            .AsNoTracking()
            .Where(project =>
                project.OrganizationId == organizationId
                && project.Id == projectId)
            .Select(project => new ProjectResponse(
                project.Id,
                project.OrganizationId,
                project.TeamId,
                project.ProjectManagerUserId,
                project.Name,
                project.Description,
                project.Deadline,
                project.Status,
                project.CreatedAt))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<ProjectResponse?> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageProjectsAsync(organizationId, userId, cancellationToken)
            || !await AreReferencesValidAsync(
                organizationId,
                request.TeamId,
                request.ProjectManagerUserId,
                cancellationToken))
        {
            return null;
        }

        var project = await _dbContext.Projects
            .SingleOrDefaultAsync(value =>
                value.OrganizationId == organizationId
                && value.Id == projectId,
                cancellationToken);

        if (project is null)
        {
            return null;
        }

        project.Update(
            request.TeamId,
            request.ProjectManagerUserId,
            request.Name,
            request.Description,
            request.Deadline);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(project);
    }

    public async Task<bool> SetArchivedAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        bool archived,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageProjectsAsync(organizationId, userId, cancellationToken))
        {
            return false;
        }

        var project = await _dbContext.Projects
            .SingleOrDefaultAsync(value =>
                value.OrganizationId == organizationId
                && value.Id == projectId,
                cancellationToken);

        if (project is null)
        {
            return false;
        }

        if (archived)
        {
            project.Archive();
        }
        else
        {
            project.Restore();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> AddMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid actingUserId,
        Guid memberUserId,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageProjectsAsync(organizationId, actingUserId, cancellationToken)
            || !await IsOrganizationMemberAsync(organizationId, memberUserId, cancellationToken)
            || !await ProjectBelongsToOrganizationAsync(organizationId, projectId, cancellationToken))
        {
            return false;
        }

        var alreadyMember = await _dbContext.ProjectMembers
            .AnyAsync(member =>
                member.ProjectId == projectId
                && member.UserId == memberUserId,
                cancellationToken);

        if (alreadyMember)
        {
            return false;
        }

        _dbContext.ProjectMembers.Add(new ProjectMember(projectId, memberUserId));
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RemoveMemberAsync(
        Guid organizationId,
        Guid projectId,
        Guid actingUserId,
        Guid memberUserId,
        CancellationToken cancellationToken = default)
    {
        if (!await CanManageProjectsAsync(organizationId, actingUserId, cancellationToken)
            || !await ProjectBelongsToOrganizationAsync(organizationId, projectId, cancellationToken))
        {
            return false;
        }

        var member = await _dbContext.ProjectMembers
            .SingleOrDefaultAsync(value =>
                value.ProjectId == projectId
                && value.UserId == memberUserId,
                cancellationToken);

        if (member is null)
        {
            return false;
        }

        _dbContext.ProjectMembers.Remove(member);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyCollection<ProjectMemberResponse>> GetMembersAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (!await IsOrganizationMemberAsync(organizationId, userId, cancellationToken)
            || !await ProjectBelongsToOrganizationAsync(organizationId, projectId, cancellationToken))
        {
            return Array.Empty<ProjectMemberResponse>();
        }

        return await _dbContext.ProjectMembers
            .AsNoTracking()
            .Where(member => member.ProjectId == projectId)
            .Select(member => new ProjectMemberResponse(member.UserId, member.JoinedAt))
            .ToListAsync(cancellationToken);
    }

    private async Task<bool> CanManageProjectsAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var membership = await _dbContext.OrganizationMembers
            .AsNoTracking()
            .SingleOrDefaultAsync(member =>
                member.OrganizationId == organizationId
                && member.UserId == userId,
                cancellationToken);

        return membership is not null
            && (membership.Role == OrganizationRole.OrganizationAdmin
                || membership.Role == OrganizationRole.ProjectManager);
    }

    private async Task<bool> IsOrganizationMemberAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.OrganizationMembers
            .AsNoTracking()
            .AnyAsync(member =>
                member.OrganizationId == organizationId
                && member.UserId == userId,
                cancellationToken);
    }

    private async Task<bool> AreReferencesValidAsync(
        Guid organizationId,
        Guid? teamId,
        Guid? projectManagerUserId,
        CancellationToken cancellationToken)
    {
        if (teamId is Guid teamIdValue
            && !await _dbContext.Teams.AnyAsync(team =>
                team.Id == teamIdValue
                && team.OrganizationId == organizationId,
                cancellationToken))
        {
            return false;
        }

        if (projectManagerUserId is Guid managerId
            && !await IsOrganizationMemberAsync(organizationId, managerId, cancellationToken))
        {
            return false;
        }

        return true;
    }

    private async Task<bool> ProjectBelongsToOrganizationAsync(
        Guid organizationId,
        Guid projectId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Projects
            .AsNoTracking()
            .AnyAsync(project =>
                project.OrganizationId == organizationId
                && project.Id == projectId,
                cancellationToken);
    }

    private static ProjectResponse ToResponse(Project project) =>
        new(
            project.Id,
            project.OrganizationId,
            project.TeamId,
            project.ProjectManagerUserId,
            project.Name,
            project.Description,
            project.Deadline,
            project.Status,
            project.CreatedAt);
}
