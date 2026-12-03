using Market.Application.Modules.Users.Common;

namespace Market.Application.Modules.Users.Queries.LinkableDrivers;

/// <summary>
/// Retrieves active and unassigned driver profiles
/// for user account management.
/// </summary>
public sealed class ListLinkableDriversQueryHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser)
    : IRequestHandler<
        ListLinkableDriversQuery,
        List<ListLinkableDriversQueryDto>>
{
    public async Task<List<ListLinkableDriversQueryDto>> Handle(
        ListLinkableDriversQuery request,
        CancellationToken ct)
    {
        // Ensure that only the owner can manage account associations.
        await UserManagementRules.EnsureOwnerAsync(
            ctx,
            currentUser,
            ct);

        // Retrieve active driver profiles without an associated user account.
        return await ctx.Drivers
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted
                && x.IsEnabled
                && x.UserId == null)

            // Apply consistent alphabetical sorting.
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Id)

            // Return only the fields required by the selection list.
            .Select(x => new ListLinkableDriversQueryDto
            {
                Id = x.Id,

                FullName = x.FirstName + " " + x.LastName
            })

            // Execute the database query asynchronously.
            .ToListAsync(ct);
    }
}