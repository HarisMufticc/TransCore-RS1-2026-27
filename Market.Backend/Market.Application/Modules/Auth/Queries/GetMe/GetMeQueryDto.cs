using Market.Domain.Enums;

namespace Market.Application.Modules.Auth.Queries.GetMe;

/// <summary>
/// Represents the profile of the currently authenticated user.
/// </summary>
public sealed class GetMeQueryDto
{
    public required int Id { get; init; }

    public required string Email { get; init; }

    public required string Firstname { get; init; }

    public required string Lastname { get; init; }

    public required string? Address { get; init; }

    public required string? City { get; init; }

    // Represents the user's assigned business role.
    public required UserRole Role { get; init; }
}