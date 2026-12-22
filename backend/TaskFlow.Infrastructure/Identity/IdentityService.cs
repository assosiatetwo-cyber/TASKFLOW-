using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.Application.Authentication;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly TaskFlowDbContext _dbContext;
    private readonly JwtOptions _jwtOptions;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        TaskFlowDbContext dbContext,
        IOptions<JwtOptions> jwtOptions)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _jwtOptions = jwtOptions.Value;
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

    public async Task<LoginResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await Task.Delay(TimeSpan.FromMilliseconds(150), cancellationToken);
            return LoginResult.Failure("Invalid email or password.");
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return LoginResult.Failure("This account is locked.");
        }

        var accessTokenExpiresAt = DateTimeOffset.UtcNow
            .AddMinutes(_jwtOptions.AccessTokenMinutes);
        var accessToken = await CreateAccessTokenAsync(user, accessTokenExpiresAt);

        var refreshTokenExpiresAt = DateTimeOffset.UtcNow
            .AddDays(_jwtOptions.RefreshTokenDays);
        var refreshToken = await CreateRefreshTokenAsync(
            user.Id,
            refreshTokenExpiresAt,
            cancellationToken);

        return LoginResult.Success(
            accessToken,
            refreshToken,
            accessTokenExpiresAt,
            refreshTokenExpiresAt);
    }

    public async Task<AuthTokensResult> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var tokenHash = HashRefreshToken(refreshToken);
        var storedToken = await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            return AuthTokensResult.Failure("Refresh token is invalid.");
        }

        var now = DateTimeOffset.UtcNow;

        if (!storedToken.IsActive(now))
        {
            if (storedToken.RevokedAt is not null)
            {
                await RevokeUserTokenChainAsync(storedToken.UserId, now, cancellationToken);
            }

            return AuthTokensResult.Failure("Refresh token is expired or revoked.");
        }

        var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());
        if (user is null)
        {
            return AuthTokensResult.Failure("Refresh token is invalid.");
        }

        var accessTokenExpiresAt = now.AddMinutes(_jwtOptions.AccessTokenMinutes);
        var refreshTokenExpiresAt = now.AddDays(_jwtOptions.RefreshTokenDays);

        var replacementRawToken = GenerateRefreshToken();
        var replacementHash = HashRefreshToken(replacementRawToken);
        var replacement = new RefreshToken(
            user.Id,
            replacementHash,
            refreshTokenExpiresAt);

        storedToken.Revoke(now, replacement.Id);
        _dbContext.RefreshTokens.Add(replacement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var accessToken = await CreateAccessTokenAsync(user, accessTokenExpiresAt);

        return AuthTokensResult.Success(
            accessToken,
            replacementRawToken,
            accessTokenExpiresAt,
            refreshTokenExpiresAt);
    }

    public async Task<bool> LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var tokenHash = HashRefreshToken(refreshToken);
        var storedToken = await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            return false;
        }

        storedToken.Revoke(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<string> CreateAccessTokenAsync(
        ApplicationUser user,
        DateTimeOffset expiresAt)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? string.Empty),
            new("given_name", user.FirstName),
            new("family_name", user.LastName)
        };

        foreach (var role in await _userManager.GetRolesAsync(user))
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<string> CreateRefreshTokenAsync(
        Guid userId,
        DateTimeOffset expiresAt,
        CancellationToken cancellationToken)
    {
        var rawToken = GenerateRefreshToken();
        var token = new RefreshToken(userId, HashRefreshToken(rawToken), expiresAt);
        _dbContext.RefreshTokens.Add(token);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return rawToken;
    }

    private async Task RevokeUserTokenChainAsync(
        Guid userId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var activeTokens = await _dbContext.RefreshTokens
            .Where(token => token.UserId == userId && token.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.Revoke(now);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }

    private static string HashRefreshToken(string refreshToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
