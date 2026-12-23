namespace TaskFlow.Application.Tasks;

public interface ISubtaskService
{
    Task<SubtaskResponse?> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        CreateSubtaskRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<SubtaskResponse>> GetForTaskAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<SubtaskResponse?> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid subtaskId,
        Guid userId,
        UpdateSubtaskRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid subtaskId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
