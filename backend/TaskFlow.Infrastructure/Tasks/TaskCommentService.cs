using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Tasks;
using TaskFlow.Domain.Notifications;
using TaskFlow.Domain.Organizations;
using TaskFlow.Domain.Tasks;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Tasks;

public sealed class TaskCommentService : ITaskCommentService
{
    private readonly TaskFlowDbContext _dbContext;

    public TaskCommentService(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TaskCommentResponse?> CreateAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CommentRequest request, CancellationToken cancellationToken = default)
    {
        if (!await CanReadAsync(organizationId, projectId, taskId, userId, cancellationToken)) return null;

        var comment = new TaskComment(taskId, userId, request.Content);
        var activity = new TaskActivity(taskId, userId, "CommentAdded", "A comment was added to the task.");

        _dbContext.TaskComments.Add(comment);
        _dbContext.TaskActivities.Add(activity);

        var task = await _dbContext.Tasks.AsNoTracking()
            .SingleOrDefaultAsync(value => value.Id == taskId, cancellationToken);

        if (task?.AssigneeUserId is Guid assigneeUserId
            && assigneeUserId != userId)
        {
            _dbContext.Notifications.Add(new Notification(
                organizationId,
                assigneeUserId,
                projectId,
                taskId,
                "New task comment",
                $"A comment was added to task '{task.Title}'."));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return ToCommentResponse(comment);
    }

    public async Task<IReadOnlyCollection<TaskCommentResponse>> GetForTaskAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanReadAsync(organizationId, projectId, taskId, userId, cancellationToken))
        {
            return Array.Empty<TaskCommentResponse>();
        }

        return await _dbContext.TaskComments.AsNoTracking()
            .Where(comment => comment.TaskId == taskId)
            .OrderBy(comment => comment.CreatedAt)
            .Select(comment => new TaskCommentResponse(comment.Id, comment.TaskId, comment.AuthorUserId, comment.Content, comment.CreatedAt, comment.UpdatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskCommentResponse?> UpdateAsync(Guid organizationId, Guid projectId, Guid taskId, Guid commentId, Guid userId, CommentRequest request, CancellationToken cancellationToken = default)
    {
        if (!await CanReadAsync(organizationId, projectId, taskId, userId, cancellationToken)) return null;

        var comment = await _dbContext.TaskComments.SingleOrDefaultAsync(value => value.Id == commentId && value.TaskId == taskId, cancellationToken);
        if (comment is null) return null;

        var isOrganizationAdmin = await IsOrganizationAdminAsync(organizationId, userId, cancellationToken);
        if (comment.AuthorUserId != userId && !isOrganizationAdmin) return null;

        comment.Update(request.Content);
        _dbContext.TaskActivities.Add(new TaskActivity(taskId, userId, "CommentUpdated", "A comment was updated."));
        await _dbContext.SaveChangesAsync(cancellationToken);

        return ToCommentResponse(comment);
    }

    public async Task<bool> DeleteAsync(Guid organizationId, Guid projectId, Guid taskId, Guid commentId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanReadAsync(organizationId, projectId, taskId, userId, cancellationToken)) return false;

        var comment = await _dbContext.TaskComments.SingleOrDefaultAsync(value => value.Id == commentId && value.TaskId == taskId, cancellationToken);
        if (comment is null) return false;

        var isOrganizationAdmin = await IsOrganizationAdminAsync(organizationId, userId, cancellationToken);
        if (comment.AuthorUserId != userId && !isOrganizationAdmin) return false;

        _dbContext.TaskComments.Remove(comment);
        _dbContext.TaskActivities.Add(new TaskActivity(taskId, userId, "CommentDeleted", "A comment was deleted."));
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyCollection<TaskActivityResponse>> GetActivityAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanReadAsync(organizationId, projectId, taskId, userId, cancellationToken))
        {
            return Array.Empty<TaskActivityResponse>();
        }

        return await _dbContext.TaskActivities.AsNoTracking()
            .Where(activity => activity.TaskId == taskId)
            .OrderByDescending(activity => activity.CreatedAt)
            .Select(activity => new TaskActivityResponse(activity.Id, activity.TaskId, activity.ActorUserId, activity.Action, activity.Details, activity.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    private async Task<bool> CanReadAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken)
    {
        var taskBelongs = await _dbContext.Tasks.AsNoTracking()
            .AnyAsync(task => task.Id == taskId && task.ProjectId == projectId && task.OrganizationId == organizationId, cancellationToken);

        if (!taskBelongs) return false;

        var organizationMember = await _dbContext.OrganizationMembers.AsNoTracking()
            .AnyAsync(member => member.OrganizationId == organizationId && member.UserId == userId, cancellationToken);

        if (!organizationMember) return false;

        if (await IsOrganizationAdminAsync(organizationId, userId, cancellationToken)) return true;

        var projectManager = await _dbContext.OrganizationMembers.AsNoTracking()
            .AnyAsync(member => member.OrganizationId == organizationId && member.UserId == userId && member.Role == OrganizationRole.ProjectManager, cancellationToken);

        if (projectManager)
        {
            return true;
        }

        return await _dbContext.ProjectMembers.AsNoTracking()
            .AnyAsync(member => member.ProjectId == projectId && member.UserId == userId, cancellationToken);
    }

    private async Task<bool> IsOrganizationAdminAsync(Guid organizationId, Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.OrganizationMembers.AsNoTracking()
            .AnyAsync(member => member.OrganizationId == organizationId && member.UserId == userId && member.Role == OrganizationRole.OrganizationAdmin, cancellationToken);
    }

    private static TaskCommentResponse ToCommentResponse(TaskComment comment) =>
        new(comment.Id, comment.TaskId, comment.AuthorUserId, comment.Content, comment.CreatedAt, comment.UpdatedAt);
}
