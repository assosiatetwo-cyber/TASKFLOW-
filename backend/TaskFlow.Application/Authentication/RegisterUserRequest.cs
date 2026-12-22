using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.Authentication;

/// <summary>Registers a new TaskFlow user.</summary>
public sealed record RegisterUserRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; init; }

    [Required]
    [MaxLength(100)]
    public required string FirstName { get; init; }

    [Required]
    [MaxLength(100)]
    public required string LastName { get; init; }

    [Required]
    [MinLength(12)]
    [MaxLength(128)]
    public required string Password { get; init; }
}

/// <summary>Describes the result of an account registration attempt.</summary>
public sealed record RegistrationResult(
    Guid? UserId,
    IReadOnlyCollection<string> Errors)
{
    public bool Succeeded => UserId.HasValue;

    public static RegistrationResult Success(Guid userId) =>
        new(userId, Array.Empty<string>());

    public static RegistrationResult Failure(IEnumerable<string> errors) =>
        new(null, errors.ToArray());
}

/// <summary>Authenticates a TaskFlow account.</summary>
public sealed record LoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; init; }

    [Required]
    [MaxLength(128)]
    public required string Password { get; init; }
}

/// <summary>Describes the result of a login attempt.</summary>
public sealed record LoginResult
{
    public string? AccessToken { get; init; }
    public string? RefreshToken { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
    public DateTimeOffset? RefreshTokenExpiresAt { get; init; }
    public string? Error { get; init; }

    public bool Succeeded => AccessToken is not null;

    public static LoginResult Success(
        string accessToken,
        string refreshToken,
        DateTimeOffset expiresAt,
        DateTimeOffset refreshTokenExpiresAt) =>
        new()
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };

    public static LoginResult Failure(string error) =>
        new()
        {
            Error = error
        };
}
