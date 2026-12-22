using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Teams;
using TaskFlow.Domain.Organizations;
using TaskFlow.Domain.Teams;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Teams;

public sealed class TeamService : ITeamService
{
    private readonly TaskFlowDbContext _dbContext;

    public TeamService(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TeamResponse?> CreateAsync(
        Guid organizationId,
        Guid userId,
        CreateTeamRequest request,
        CancellationToken cancellationToken = default)
    {
        var membership = await _dbContext.OrganizationMembers
            .AsNoTracking()
            .SingleOrDefaultAsync(member =>
                member.OrganizationId == organizationId
                && member.UserId == userId,
                cancellationToken);

        if (membership is null
            || (membership.Role != OrganizationRole.OrganizationAdmin
                && membership.Role != OrganizationRole.ProjectManager))
        {
            return null;
        }

        var team = new Team(organizationId, request.Name, request.Description);
        _dbContext.Teams.Add(team);

        _dbContext.TeamMembers.Add(new TeamMember(team.Id, userId));
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ToResponse(team);
    }

    public async Task<IReadOnlyCollection<TeamResponse>> GetForOrganizationAsync(
        Guid organizationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var isMember = await _dbContext.OrganizationMembers
            .AsNoTracking()
            .AnyAsync(member =>
                member.OrganizationId == organizationId
                && member.UserId == userId,
                cancellationToken);

        if (!isMember)
        {
            return Array.Empty<TeamResponse>();
        }

        return await _dbContext.Teams
            .AsNoTracking()
            .Where(team => team.OrganizationId == organizationId)
            .Select(team => new TeamResponse(
                team.Id,
                team.OrganizationId,
                team.Name,
                team.Description,
                team.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<TeamResponse?> GetByIdAsync(
        Guid organizationId,
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var isMember = await _dbContext.OrganizationMembers
            .AsNoTracking()
            .AnyAsync(member =>
                member.OrganizationId == organizationId
                && member.UserId == userId,
                cancellationToken);

        if (!isMember)
        {
            return null;
        }

        return await _dbContext.Teams
            .AsNoTracking()
            .Where(team =>
                team.OrganizationId == organizationId
                && team.Id == teamId)
            .Select(team => new TeamResponse(
                team.Id,
                team.OrganizationId,
                team.Name,
                team.Description,
                team.CreatedAt))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private static TeamResponse ToResponse(Team team) =>
        new(team.Id, team.OrganizationId, team.Name, team.Description, team.CreatedAt);
}
