using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Commands.Create;

/// <summary>
/// Creates a new employee account with an assigned business role.
/// </summary>
public sealed class CreateUserCommand : IRequest<int>
{
    public string Firstname { get; init; } = string.Empty;

    public string Lastname { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    // Initial password provided by the owner.
    public string Password { get; init; } = string.Empty;

    public string? Address { get; init; }

    public string? City { get; init; }

    // Business role assigned to the new employee.
    public UserRole Role { get; init; }
}