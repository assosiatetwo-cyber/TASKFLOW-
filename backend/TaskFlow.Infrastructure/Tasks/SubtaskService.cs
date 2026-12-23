using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Tasks;
using TaskFlow.Domain.Organizations;
using TaskFlow.Domain.Tasks;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Tasks;

public sealed class SubtaskService : ISubtaskService
{
    private readonly TaskFlowDbContext _dbContext;

    public SubtaskService(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SubtaskResponse?> CreateAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CreateSubtaskRequest request, CancellationToken cancellationToken = default)
    {
        if (!await CanManageAsync(organizationId, projectId, taskId, userId, cancellationToken)) return null;

        var subtask = new Subtask(taskId, request.Title, request.Position);
        _dbContext.Subtasks.Add(subtask);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(subtask);
    }

    public async Task<IReadOnlyCollection<SubtaskResponse>> GetForTaskAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanReadAsync(organizationId, projectId, taskId, userId, cancellationToken))
        {
            return Array.Empty<SubtaskResponse>();
        }

        return await _dbContext.Subtasks.AsNoTracking()
            .Where(subtask => subtask.TaskId == taskId)
            .OrderBy(subtask => subtask.Position).ThenBy(subtask => subtask.CreatedAt)
            .Select(subtask => new SubtaskResponse(subtask.Id, subtask.TaskId, subtask.Title, subtask.IsCompleted, subtask.Position, subtask.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<SubtaskResponse?> UpdateAsync(Guid organizationId, Guid projectId, Guid taskId, Guid subtaskId, Guid userId, UpdateSubtaskRequest request, CancellationToken cancellationToken = default)
    {
        if (!await CanManageAsync(organizationId, projectId, taskId, userId, cancellationToken)) return null;

        var subtask = await _dbContext.Subtasks.SingleOrDefaultAsync(value => value.Id == subtaskId && value.TaskId == taskId, cancellationToken);
        if (subtask is null) return null;

        subtask.Update(request.Title, request.Position);
        subtask.SetCompleted(request.IsCompleted);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(subtask);
    }

    public async Task<bool> DeleteAsync(Guid organizationId, Guid projectId, Guid taskId, Guid subtaskId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanManageAsync(organizationId, projectId, taskId, userId, cancellationToken)) return false;

        var subtask = await _dbContext.Subtasks.SingleOrDefaultAsync(value => value.Id == subtaskId && value.TaskId == taskId, cancellationToken);
        if (subtask is null) return false;

        _dbContext.Subtasks.Remove(subtask);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<bool> CanManageAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken)
    {
        if (!await TaskBelongsAsync(organizationId, projectId, taskId, cancellationToken)) return false;

        var membership = await _dbContext.OrganizationMembers.AsNoTracking()
            .SingleOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == userId, cancellationToken);

        if (membership is not null && (membership.Role == OrganizationRole.OrganizationAdmin || membership.Role == OrganizationRole.ProjectManager)) return true;

        return await _dbContext.ProjectMembers.AsNoTracking().AnyAsync(member => member.ProjectId == projectId && member.UserId == userId, cancellationToken);
    }

    private async Task<bool> CanReadAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken)
    {
        if (!await TaskBelongsAsync(organizationId, projectId, taskId, cancellationToken)) return false;

        var organizationMember = await _dbContext.OrganizationMembers.AsNoTracking()
            .AnyAsync(member => member.OrganizationId == organizationId && member.UserId == userId, cancellationToken);

        if (!organizationMember) return false;

        var manager = await _dbContext.OrganizationMembers.AsNoTracking()
            .AnyAsync(member => member.OrganizationId == organizationId && member.UserId == userId && (member.Role == OrganizationRole.OrganizationAdmin || member.Role == OrganizationRole.ProjectManager), cancellationToken);

        return manager || await _dbContext.ProjectMembers.AsNoTracking().AnyAsync(member => member.ProjectId == projectId && member.UserId == userId, cancellationToken);
    }

    private async Task<bool> TaskBelongsAsync(Guid organizationId, Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        return await _dbContext.Tasks.AsNoTracking()
            .AnyAsync(task => task.Id == taskId && task.ProjectId == projectId && task.OrganizationId == organizationId, cancellationToken);
    }

    private static SubtaskResponse ToResponse(Subtask subtask) =>
        new(subtask.Id, subtask.TaskId, subtask.Title, subtask.IsCompleted, subtask.Position, subtask.CreatedAt);
}
