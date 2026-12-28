using Market.Infrastructure.Database;
using Market.Infrastructure.Database.Seeders;
using Market.Shared.Constants;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace Market.Infrastructure;

public static class DatabaseInitializer
{
    /// <summary>
    /// Centralized migration and seeding.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, IHostEnvironment env)
    {
        await using var scope = services.CreateAsyncScope();
        var ctx = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        if (env.IsIntegrationTests())
        {
            // In-memory database: no migrations, the schema is created from the model
            await ctx.Database.EnsureCreatedAsync();
            await DynamicDataSeeder.SeedAsync(ctx);
            return;
        }

        // SQL Server: applies pending migrations (same as "dotnet ef database update")
        await ctx.Database.MigrateAsync();

        if (!env.IsDevelopment() && !env.IsTesting())
            return;

        // Demo credentials must never come from tracked application settings.
        var builder = new ConfigurationBuilder();
        if (env.IsDevelopment())
            builder.AddUserSecrets(Assembly.Load(env.ApplicationName), optional: true);
        var secrets = builder.AddEnvironmentVariables().Build();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<MarketUserEntity>>();
        await DynamicDataSeeder.SeedOwnerAsync(ctx, env, secrets, hasher);
        await DynamicDataSeeder.SeedAsync(ctx);
        await DemoTransportSeeder.SeedAsync(ctx, secrets, hasher,
            scope.ServiceProvider.GetRequiredService<Market.Application.Abstractions.ICmrFileStorage>());
    }
}
