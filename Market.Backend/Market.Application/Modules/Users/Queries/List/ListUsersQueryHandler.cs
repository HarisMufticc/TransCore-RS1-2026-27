using Market.Application.Modules.Users.Common;

namespace Market.Application.Modules.Users.Queries.List;

/// <summary>
/// Retrieves user accounts with search, filtering,
/// sorting and server-side pagination.
/// </summary>
public sealed class ListUsersQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<
        ListUsersQuery,
        PageResult<ListUsersQueryDto>>
{
    public async Task<PageResult<ListUsersQueryDto>> Handle(
        ListUsersQuery request,
        CancellationToken ct)
    {
        // Ensure that only the owner can access user management.
        await UserManagementRules.EnsureOwnerAsync(
            ctx,
            currentUser,
            ct);

        // Retrieve user accounts with assigned business roles.
        // Tracking is unnecessary because this operation is read-only.
        var query = ctx.Users
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted
                && x.Role != null);

        // Apply the search filter when a search term is provided.
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search
                .Trim()
                .ToLowerInvariant();

            query = query.Where(x =>
                x.Firstname.ToLower().Contains(search)
                || x.Lastname.ToLower().Contains(search)
                || x.Email.ToLower().Contains(search)
                || (x.Firstname + " " + x.Lastname)
                    .ToLower().Contains(search));
        }

        // Filter user accounts by the selected business role.
        if (request.Role.HasValue)
        {
            query = query.Where(x =>
                x.Role == request.Role.Value);
        }

        // Filter active or inactive user accounts.
        if (request.IsEnabled.HasValue)
        {
            query = query.Where(x =>
                x.IsEnabled == request.IsEnabled.Value);
        }

        // Apply consistent sorting and project entities into DTOs.
        var projectedQuery = query
            .OrderBy(x => x.Lastname)
            .ThenBy(x => x.Firstname)
            .ThenBy(x => x.Id)
            .Select(x => new ListUsersQueryDto
            {
                Id = x.Id,

                Firstname = x.Firstname,

                Lastname = x.Lastname,

                Email = x.Email,

                Address = x.Address,

                City = x.City,

                Role = x.Role!.Value,

                IsEnabled = x.IsEnabled,

                DriverId = x.DriverProfile != null
                    ? x.DriverProfile.Id
                    : (int?)null,

                CreatedAtUtc = x.CreatedAtUtc
            });

        // Execute the query using the existing pagination mechanism.
        return await PageResult<ListUsersQueryDto>
            .FromQueryableAsync(
                projectedQuery,
                request.Paging,
                ct);
    }
}