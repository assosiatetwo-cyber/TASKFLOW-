using TaskFlow.Application.Common;

namespace TaskFlow.Application.Tasks;

public interface ITaskService
{
    Task<TaskResponse?> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<TaskResponse>> GetPagedAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        TaskQuery query,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskResponse>> GetForProjectAsync(
        Guid organizationId,
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> GetByIdAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> ChangeStatusAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        ChangeTaskStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
