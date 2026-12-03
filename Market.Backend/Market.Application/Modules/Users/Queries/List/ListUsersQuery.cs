using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Queries.List;

/// <summary>
/// Retrieves a paginated and optionally filtered list of user accounts.
/// </summary>
public sealed class ListUsersQuery
    : BasePagedQuery<ListUsersQueryDto>
{
    // Optional search by first name, last name or email.
    public string? Search { get; init; }

    // Optional filter by business role.
    public UserRole? Role { get; init; }

    // Optional filter by account status.
    public bool? IsEnabled { get; init; }
}