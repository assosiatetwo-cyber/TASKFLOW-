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
