using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Queries.List;

/// <summary>
/// Represents a user account displayed in the user management list.
/// </summary>
public sealed class ListUsersQueryDto
{
    public int Id { get; init; }

    public string Firstname { get; init; } = string.Empty;

    public string Lastname { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string? Address { get; init; }

    public string? City { get; init; }

    // Assigned business role.
    public UserRole Role { get; init; }

    // Indicates whether the user can access the system.
    public bool IsEnabled { get; init; }

    // Identifier of the associated driver profile, if one exists.
    public int? DriverId { get; init; }

    public DateTime CreatedAtUtc { get; init; }
}