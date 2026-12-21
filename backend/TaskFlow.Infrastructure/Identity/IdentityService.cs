using Microsoft.AspNetCore.Identity;
using TaskFlow.Application.Authentication;

namespace TaskFlow.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<RegistrationResult> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var existingUser = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (existingUser is not null)
        {
            return RegistrationResult.Failure(["An account with this email already exists."]);
        }

        var user = new ApplicationUser(
            request.Email,
            request.FirstName,
            request.LastName);

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return RegistrationResult.Failure(
                result.Errors.Select(error => error.Description));
        }

        return RegistrationResult.Success(user.Id);
    }
}
