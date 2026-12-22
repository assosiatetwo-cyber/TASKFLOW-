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
}
