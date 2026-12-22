using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.Authentication;

/// <summary>Renews an access token using a refresh token.</summary>
public sealed record RefreshRequest
{
    [Required]
    public required string RefreshToken { get; init; }
}

/// <summary>Represents the result of a refresh-token operation.</summary>
public sealed record AuthTokensResult
{
    public string? AccessToken { get; init; }
    public string? RefreshToken { get; init; }
    public DateTimeOffset? AccessTokenExpiresAt { get; init; }
    public DateTimeOffset? RefreshTokenExpiresAt { get; init; }
    public string? Error { get; init; }

    public bool Succeeded => AccessToken is not null && RefreshToken is not null;

    public static AuthTokensResult Success(
        string accessToken,
        string refreshToken,
        DateTimeOffset accessTokenExpiresAt,
        DateTimeOffset refreshTokenExpiresAt) =>
        new()
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };

    public static AuthTokensResult Failure(string error) =>
        new() { Error = error };
}
