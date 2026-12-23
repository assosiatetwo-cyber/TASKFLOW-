using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.Tasks;
using TaskFlow.Domain.Notifications;
using TaskFlow.Domain.Organizations;
using TaskFlow.Domain.Tasks;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Tasks;

public sealed class TaskService : ITaskService
{
    private readonly TaskFlowDbContext _dbContext;

    public TaskService(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TaskResponse?> CreateAsync(Guid organizationId, Guid projectId, Guid userId, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        if (!await CanManageTasksAsync(organizationId, projectId, userId, cancellationToken)
            || !await AssigneeIsValidAsync(organizationId, projectId, request.AssigneeUserId, cancellationToken))
        {
            return null;
        }

        var task = new TaskItem(organizationId, projectId, request.AssigneeUserId, request.Title, request.Description, request.Priority, request.Status, request.DueDate, request.Position);
        _dbContext.Tasks.Add(task);

        if (request.AssigneeUserId is Guid assigneeUserId)
        {
            _dbContext.Notifications.Add(new Notification(
                organizationId,
                assigneeUserId,
                projectId,
                task.Id,
                "Task assigned",
                $"You were assigned to task '{task.Title}'."));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(task);
    }

    public async Task<PagedResponse<TaskResponse>> GetPagedAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        TaskQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!await CanReadProjectAsync(organizationId, projectId, userId, cancellationToken))
        {
            return new PagedResponse<TaskResponse>(
                Array.Empty<TaskResponse>(),
                query.Page,
                query.PageSize,
                0,
                0);
        }

        var tasks = _dbContext.Tasks
            .AsNoTracking()
            .Where(task => task.OrganizationId == organizationId && task.ProjectId == projectId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            tasks = tasks.Where(task =>
                task.Title.Contains(search)
                || (task.Description != null && task.Description.Contains(search)));
        }

        if (query.Status is { } status)
        {
            tasks = tasks.Where(task => task.Status == status);
        }

        if (query.Priority is { } priority)
        {
            tasks = tasks.Where(task => task.Priority == priority);
        }

        if (query.AssigneeUserId is { } assigneeUserId)
        {
            tasks = tasks.Where(task => task.AssigneeUserId == assigneeUserId);
        }

        if (query.DueBefore is { } dueBefore)
        {
            tasks = tasks.Where(task => task.DueDate != null && task.DueDate <= dueBefore);
        }

        var totalCount = await tasks.CountAsync(cancellationToken);

        tasks = (query.SortBy.ToLowerInvariant(), query.SortDirection.ToLowerInvariant()) switch
        {
            ("title", "asc") => tasks.OrderBy(task => task.Title),
            ("title", _) => tasks.OrderByDescending(task => task.Title),
            ("dueDate", "asc") => tasks.OrderBy(task => task.DueDate),
            ("dueDate", _) => tasks.OrderByDescending(task => task.DueDate),
            ("priority", "asc") => tasks.OrderBy(task => task.Priority),
            ("priority", _) => tasks.OrderByDescending(task => task.Priority),
            ("status", "asc") => tasks.OrderBy(task => task.Status),
            ("status", _) => tasks.OrderByDescending(task => task.Status),
            ("updatedAt", "asc") => tasks.OrderBy(task => task.UpdatedAt),
            ("updatedAt", _) => tasks.OrderByDescending(task => task.UpdatedAt),
            (_, "asc") => tasks.OrderBy(task => task.CreatedAt),
            _ => tasks.OrderByDescending(task => task.CreatedAt)
        };

        var items = await tasks
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(task => new TaskResponse(
                task.Id,
                task.OrganizationId,
                task.ProjectId,
                task.AssigneeUserId,
                task.Title,
                task.Description,
                task.Priority,
                task.Status,
                task.DueDate,
                task.Position,
                task.CreatedAt,
                task.UpdatedAt))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new PagedResponse<TaskResponse>(
            items,
            query.Page,
            query.PageSize,
            totalCount,
            totalPages);
    }

    public async Task<IReadOnlyCollection<TaskResponse>> GetForProjectAsync(Guid organizationId, Guid projectId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanReadProjectAsync(organizationId, projectId, userId, cancellationToken))
        {
            return Array.Empty<TaskResponse>();
        }

        return await _dbContext.Tasks.AsNoTracking()
            .Where(task => task.OrganizationId == organizationId && task.ProjectId == projectId)
            .OrderBy(task => task.Status).ThenBy(task => task.Position).ThenBy(task => task.CreatedAt)
            .Select(task => new TaskResponse(task.Id, task.OrganizationId, task.ProjectId, task.AssigneeUserId, task.Title, task.Description, task.Priority, task.Status, task.DueDate, task.Position, task.CreatedAt, task.UpdatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanReadProjectAsync(organizationId, projectId, userId, cancellationToken))
        {
            return null;
        }

        return await _dbContext.Tasks.AsNoTracking()
            .Where(task => task.OrganizationId == organizationId && task.ProjectId == projectId && task.Id == taskId)
            .Select(task => new TaskResponse(task.Id, task.OrganizationId, task.ProjectId, task.AssigneeUserId, task.Title, task.Description, task.Priority, task.Status, task.DueDate, task.Position, task.CreatedAt, task.UpdatedAt))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<TaskResponse?> UpdateAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        if (!await CanManageTasksAsync(organizationId, projectId, userId, cancellationToken)
            || !await AssigneeIsValidAsync(organizationId, projectId, request.AssigneeUserId, cancellationToken))
        {
            return null;
        }

        var task = await _dbContext.Tasks.SingleOrDefaultAsync(value => value.OrganizationId == organizationId && value.ProjectId == projectId && value.Id == taskId, cancellationToken);
        if (task is null) return null;

        var previousAssigneeUserId = task.AssigneeUserId;
        task.Update(request.AssigneeUserId, request.Title, request.Description, request.Priority, request.DueDate, request.Position);

        if (request.AssigneeUserId is Guid assigneeUserId
            && assigneeUserId != previousAssigneeUserId)
        {
            _dbContext.Notifications.Add(new Notification(
                organizationId,
                assigneeUserId,
                projectId,
                task.Id,
                "Task assigned",
                $"You were assigned to task '{task.Title}'."));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(task);
    }

    public async Task<TaskResponse?> ChangeStatusAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, ChangeTaskStatusRequest request, CancellationToken cancellationToken = default)
    {
        if (!await CanManageTasksAsync(organizationId, projectId, userId, cancellationToken))
        {
            return null;
        }

        var task = await _dbContext.Tasks.SingleOrDefaultAsync(value => value.OrganizationId == organizationId && value.ProjectId == projectId && value.Id == taskId, cancellationToken);
        if (task is null) return null;

        task.ChangeStatus(request.Status, request.Position);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(task);
    }

    public async Task<bool> DeleteAsync(Guid organizationId, Guid projectId, Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await CanManageTasksAsync(organizationId, projectId, userId, cancellationToken))
        {
            return false;
        }

        var task = await _dbContext.Tasks.SingleOrDefaultAsync(value => value.OrganizationId == organizationId && value.ProjectId == projectId && value.Id == taskId, cancellationToken);
        if (task is null) return false;

        _dbContext.Tasks.Remove(task);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<bool> CanManageTasksAsync(Guid organizationId, Guid projectId, Guid userId, CancellationToken cancellationToken)
    {
        var project = await _dbContext.Projects.AsNoTracking().SingleOrDefaultAsync(value => value.OrganizationId == organizationId && value.Id == projectId, cancellationToken);
        if (project is null) return false;

        var membership = await _dbContext.OrganizationMembers.AsNoTracking().SingleOrDefaultAsync(member => member.OrganizationId == organizationId && member.UserId == userId, cancellationToken);
        if (membership is not null && (membership.Role == OrganizationRole.OrganizationAdmin || membership.Role == OrganizationRole.ProjectManager)) return true;

        return await _dbContext.ProjectMembers.AsNoTracking().AnyAsync(member => member.ProjectId == projectId && member.UserId == userId, cancellationToken);
    }

    private async Task<bool> CanReadProjectAsync(Guid organizationId, Guid projectId, Guid userId, CancellationToken cancellationToken)
    {
        var project = await _dbContext.Projects.AsNoTracking().SingleOrDefaultAsync(value => value.OrganizationId == organizationId && value.Id == projectId, cancellationToken);
        if (project is null) return false;

        var organizationMember = await _dbContext.OrganizationMembers.AsNoTracking().AnyAsync(member => member.OrganizationId == organizationId && member.UserId == userId, cancellationToken);
        if (!organizationMember) return false;

        return await _dbContext.ProjectMembers.AsNoTracking().AnyAsync(member => member.ProjectId == projectId && member.UserId == userId, cancellationToken)
            || await _dbContext.OrganizationMembers.AsNoTracking().AnyAsync(member => member.OrganizationId == organizationId && member.UserId == userId && (member.Role == OrganizationRole.OrganizationAdmin || member.Role == OrganizationRole.ProjectManager), cancellationToken);
    }

    private async Task<bool> AssigneeIsValidAsync(Guid organizationId, Guid projectId, Guid? assigneeUserId, CancellationToken cancellationToken)
    {
        if (assigneeUserId is null) return true;

        var project = await _dbContext.Projects.AsNoTracking().SingleOrDefaultAsync(value => value.OrganizationId == organizationId && value.Id == projectId, cancellationToken);
        if (project is null) return false;

        return await _dbContext.ProjectMembers.AsNoTracking().AnyAsync(member => member.ProjectId == projectId && member.UserId == assigneeUserId.Value, cancellationToken);
    }

    private static TaskResponse ToResponse(TaskItem task) =>
        new(task.Id, task.OrganizationId, task.ProjectId, task.AssigneeUserId, task.Title, task.Description, task.Priority, task.Status, task.DueDate, task.Position, task.CreatedAt, task.UpdatedAt);
}
