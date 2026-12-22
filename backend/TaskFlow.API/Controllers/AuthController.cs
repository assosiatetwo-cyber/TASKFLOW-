using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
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

    /// <summary>Authenticates a TaskFlow account and returns a JWT access token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _identityService.LoginAsync(request, cancellationToken);

        if (!result.Succeeded)
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "Authentication failed",
                Detail = "Invalid email or password."
            });
        }

        return Ok(new LoginResponse(
            result.AccessToken!,
            result.RefreshToken!,
            result.ExpiresAt!.Value,
            result.RefreshTokenExpiresAt!.Value));
    }

    /// <summary>Rotates a refresh token and returns a new token pair.</summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthTokensResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthTokensResponse>> Refresh(
        [FromBody] RefreshRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _identityService.RefreshAsync(request.RefreshToken, cancellationToken);

        if (!result.Succeeded)
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "Refresh failed",
                Detail = "Refresh token is invalid, expired, or revoked."
            });
        }

        return Ok(new AuthTokensResponse(
            result.AccessToken!,
            result.RefreshToken!,
            result.AccessTokenExpiresAt!.Value,
            result.RefreshTokenExpiresAt!.Value));
    }

    /// <summary>Revokes a refresh token.</summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Logout(
        [FromBody] RefreshRequest request,
        CancellationToken cancellationToken)
    {
        var revoked = await _identityService.LogoutAsync(request.RefreshToken, cancellationToken);
        return revoked ? NoContent() : BadRequest("Refresh token is invalid.");
    }

    /// <summary>Returns the identity represented by the bearer token.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<CurrentUserResponse> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        var email = User.FindFirstValue(ClaimTypes.Email)
            ?? User.FindFirstValue("email");

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(email))
        {
            return Unauthorized();
        }

        return Ok(new CurrentUserResponse(Guid.Parse(userId), email));
    }
}

/// <summary>Represents a successfully registered account.</summary>
public sealed record RegistrationResponse(Guid UserId);

/// <summary>Represents a successful login response.</summary>
public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset ExpiresAt,
    DateTimeOffset RefreshTokenExpiresAt);

/// <summary>Represents a rotated access and refresh token pair.</summary>
public sealed record AuthTokensResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    DateTimeOffset RefreshTokenExpiresAt);

/// <summary>Represents the identity extracted from a bearer token.</summary>
public sealed record CurrentUserResponse(Guid UserId, string Email);
