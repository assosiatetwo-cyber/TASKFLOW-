namespace TaskFlow.Application.Tasks;

public interface ITaskCommentService
{
    Task<TaskCommentResponse?> CreateAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        CommentRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskCommentResponse>> GetForTaskAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<TaskCommentResponse?> UpdateAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid commentId,
        Guid userId,
        CommentRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid commentId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskActivityResponse>> GetActivityAsync(
        Guid organizationId,
        Guid projectId,
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
