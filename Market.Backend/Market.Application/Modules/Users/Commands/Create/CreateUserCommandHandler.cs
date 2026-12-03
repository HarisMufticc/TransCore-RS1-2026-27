using Market.Application.Modules.Users.Common;
using Market.Domain.Enums;

namespace Market.Application.Modules.Users.Commands.Create;

/// <summary>
/// Creates an employee account after validating authorization
/// and business rules.
/// </summary>
public sealed class CreateUserCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IPasswordHasher<MarketUserEntity> hasher)
    : IRequestHandler<CreateUserCommand, int>
{
    public async Task<int> Handle(
        CreateUserCommand request,
        CancellationToken ct)
    {
        // Ensure that the operation is performed by an active owner.
        await UserManagementRules.EnsureOwnerAsync(
            ctx,
            currentUser,
            ct);

        // Prevent the creation of additional owner accounts.
        if (request.Role != UserRole.Dispatcher
            && request.Role != UserRole.Driver)
        {
            throw new MarketConflictException(
                "Dozvoljeno je kreiranje samo dispečera i vozača.");
        }

        // Normalize the email address before storing it.
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        // Ensure that the email address is not already registered.
        await UserManagementRules.EnsureEmailAvailableAsync(
            ctx,
            email,
            null,
            ct);

        // Create a new active employee account.
        var user = new MarketUserEntity
        {
            Firstname = request.Firstname.Trim(),

            Lastname = request.Lastname.Trim(),

            Email = email,

            Address = string.IsNullOrWhiteSpace(request.Address)
                ? null
                : request.Address.Trim(),

            City = string.IsNullOrWhiteSpace(request.City)
                ? null
                : request.City.Trim(),

            Role = request.Role,

            IsEnabled = true,

            TokenVersion = 0
        };

        // Securely hash the initial password.
        user.PasswordHash = hasher.HashPassword(
            user,
            request.Password);

        // Add the new employee account to the database context.
        ctx.Users.Add(user);

        // Persist the account and generate its identifier.
        await ctx.SaveChangesAsync(ct);

        // Return the identifier of the newly created account.
        return user.Id;
    }
}