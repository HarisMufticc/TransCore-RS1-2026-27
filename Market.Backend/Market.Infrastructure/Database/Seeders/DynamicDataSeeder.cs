using Market.Domain.Entities.Finance;
using Market.Domain.Enums;
using Market.Application.Common;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>Initializes development reference data and the optional owner account.</summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        await SeedCategoriesAsync(context);
        await SeedExchangeRatesAsync(context);
    }

    /// <summary>
    /// Creates an explicitly configured initial owner in Development only.
    /// Existing owners, including disabled or deleted accounts, are never replaced.
    /// </summary>
    public static async Task SeedOwnerAsync(
        DatabaseContext context,
        IHostEnvironment environment,
        IConfiguration configuration,
        IPasswordHasher<MarketUserEntity> hasher)
    {
        if (!environment.IsDevelopment())
            return;

        var email = configuration["SeedOwner:Email"]?.Trim().ToLowerInvariant();
        var password = configuration["SeedOwner:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            return;

        // Serialize bootstrap checks so concurrent startup cannot create multiple owners.
        await using var transaction = await context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);

        if (await context.Users.IgnoreQueryFilters().AnyAsync(x => x.Role == UserRole.Owner))
            return;

        var validator = new InlineValidator<(string Email, string Password)>();
        validator.RuleFor(x => x.Email).NotEmpty().EmailAddress()
            .MaximumLength(MarketUserEntity.Constraints.EmailMaxLength);
        validator.RuleFor(x => x.Password).ValidPassword();
        if (!validator.Validate((email ?? string.Empty, password ?? string.Empty)).IsValid)
            throw new InvalidOperationException(
                "SeedOwner requires a valid email and a password matching the application password policy.");

        // Never promote a legacy account or reuse a soft-deleted account's email.
        if (await context.Users.IgnoreQueryFilters().AnyAsync(x => x.Email.ToLower() == email))
            throw new InvalidOperationException(
                "SeedOwner email is already assigned to an existing account. No account was changed.");

        var owner = new MarketUserEntity
        {
            Firstname = "TransCore",
            Lastname = "Owner",
            Email = email!,
            Role = UserRole.Owner,
            IsEnabled = true,
            TokenVersion = 0
        };
        owner.PasswordHash = hasher.HashPassword(owner, password!);
        context.Users.Add(owner);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task SeedCategoriesAsync(DatabaseContext context)
    {
        var names = await context.ExpenseCategories.IgnoreQueryFilters().Select(x => x.Name).ToListAsync();
        foreach (var name in new[] { "Gorivo", "Putarina", "Parking", "Dnevnica", "Servis", "Ostalo" })
        {
            if (!names.Contains(name, StringComparer.OrdinalIgnoreCase))
                context.ExpenseCategories.Add(new ExpenseCategoryEntity { Name = name, IsEnabled = true });
        }
        await context.SaveChangesAsync();
    }

    private static async Task SeedExchangeRatesAsync(DatabaseContext context)
    {
        const string source = "Seed (približno)";

        if (await context.ExchangeRates.IgnoreQueryFilters().AnyAsync(r => r.Source == source))
            return;

        // KM za 1 jedinicu valute, redom za 01.01, 01.04, 01.07. i 01.10.2026.
        var approximateRates = new Dictionary<string, decimal[]>
        {
            ["USD"] = [1.6650m, 1.6800m, 1.6600m, 1.6750m],
            ["CHF"] = [2.0900m, 2.1000m, 2.0850m, 2.0950m],
            ["GBP"] = [2.2400m, 2.2550m, 2.2300m, 2.2450m],
            ["RSD"] = [0.016690m, 0.016685m, 0.016692m, 0.016688m]
        };

        DateTime[] validFromDates =
        [
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc)
        ];

        var codes = approximateRates.Keys.ToList();
        var currencyIdsByCode = await context.Currencies
            .Where(c => codes.Contains(c.Code))
            .ToDictionaryAsync(c => c.Code, c => c.Id);

        var existing = await context.ExchangeRates.IgnoreQueryFilters().Where(x => validFromDates.Contains(x.ValidFromUtc)).Select(x => new { x.CurrencyId, x.ValidFromUtc }).ToListAsync();
        var rates = new List<ExchangeRateEntity>();
        foreach (var (code, values) in approximateRates)
        {
            if (!currencyIdsByCode.TryGetValue(code, out var currencyId))
                continue;

            for (var i = 0; i < validFromDates.Length; i++)
            {
                if (existing.Any(x => x.CurrencyId == currencyId && x.ValidFromUtc == validFromDates[i]))
                    continue;

                rates.Add(new ExchangeRateEntity
                {
                    CurrencyId = currencyId,
                    RateToBase = values[i],
                    ValidFromUtc = validFromDates[i],
                    Source = source,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        context.ExchangeRates.AddRange(rates);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {rates.Count} approximate exchange rates added.");
    }
}
