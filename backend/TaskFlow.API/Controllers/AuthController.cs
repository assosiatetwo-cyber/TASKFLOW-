using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Authentication;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public AuthController(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    /// <summary>Registers a new TaskFlow account.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegistrationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegistrationResponse>> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _identityService.RegisterAsync(request, cancellationToken);

        if (!result.Succeeded)
        {
            if (result.Errors.Any(error => error.Contains("already exists", StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Account already exists",
                    Detail = result.Errors.First()
                });
            }

            ModelState.AddModelError("Password", result.Errors.FirstOrDefault() ?? "Registration failed.");
            return ValidationProblem(ModelState);
        }

        return Created($"api/auth/users/{result.UserId}",
            new RegistrationResponse(result.UserId!.Value));
    }
}

/// <summary>Represents a successfully registered account.</summary>
public sealed record RegistrationResponse(Guid UserId);
