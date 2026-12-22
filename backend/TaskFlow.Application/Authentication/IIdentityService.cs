namespace TaskFlow.Application.Authentication;

public interface IIdentityService
{
    Task<RegistrationResult> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default);

    Task<LoginResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthTokensResult> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);

    Task<bool> LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);
}
