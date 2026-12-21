namespace TaskFlow.Application.Authentication;

public interface IIdentityService
{
    Task<RegistrationResult> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default);
}
