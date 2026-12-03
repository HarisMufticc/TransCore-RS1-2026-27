using Market.Application.Abstractions;
using Market.Domain.Entities.Identity;
using Market.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Hosting;
using Market.Application.Modules.Auth.Commands.Login;
using Market.Shared.Constants;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Market.Tests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<Program>
{
    // Public credentials for isolated InMemory tests only.
    public const string OwnerEmail = "owner@transcore.test";
    public const string OwnerPassword = "TestOnlyOwner123!";
    public const string DispatcherEmail = "dispatcher@transcore.test";
    public const string DispatcherPassword = "TestOnlyDispatcher123!";
    public const string DriverEmail = "driver@transcore.test";
    public const string DriverPassword = "TestOnlyDriver123!";

    /// <summary>
    /// JWT signing key used only by integration tests. appsettings.json has an empty key on purpose
    /// (the real key comes from appsettings.Development.json or the environment), so tests supply their own.
    /// </summary>
    private const string TestJwtKey = "INTEGRATION_TESTS_ONLY_KEY_0123456789_ABCDEFGHIJ";

    /// <summary>
    /// Frontend address for links in emails (appsettings.json has it empty; there is no appsettings.IntegrationTests.json).
    /// </summary>
    public const string FrontendBaseUrl = "http://localhost:4200";

    /// <summary>
    /// Every email the API "sends" during the tests (e.g. the password reset link).
    /// </summary>
    public CapturingEmailSender Emails { get; } = new();

    // Access token per account, so every test does not have to log in again
    private readonly Dictionary<string, string> _cachedTokens = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentNames.IntegrationTests);

        // UseSetting (not ConfigureAppConfiguration): the value is visible already while Program.cs
        // registers services, and AddAPI stops the startup when Jwt:Key is missing.
        builder.UseSetting("Jwt:Key", TestJwtKey);
        // Satisfy configuration validation without inheriting a real SQL connection.
        builder.UseSetting("ConnectionStrings:Main", "InMemory:IntegrationTests");
        builder.UseSetting("Frontend:BaseUrl", FrontendBaseUrl);

        // ConfigureTestServices runs after Program.cs registrations, so it replaces LoggingEmailSender.
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(Emails);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        var environment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        if (!environment.IsIntegrationTests() || !db.Database.IsInMemory())
            throw new InvalidOperationException("Test accounts require the IntegrationTests InMemory database.");

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<MarketUserEntity>>();
        foreach (var (email, password, role) in new[]
        {
            (OwnerEmail, OwnerPassword, UserRole.Owner),
            (DispatcherEmail, DispatcherPassword, UserRole.Dispatcher),
            (DriverEmail, DriverPassword, UserRole.Driver)
        })
        {
            if (db.Users.Any(x => x.Email == email)) continue;
            var user = new MarketUserEntity
            {
                Email = email, Firstname = "Test", Lastname = role.ToString(),
                Role = role, IsEnabled = true
            };
            user.PasswordHash = hasher.HashPassword(user, password);
            db.Users.Add(user);
        }
        db.SaveChanges();
        return host;
    }

    /// <summary>
    /// HTTP client with a Bearer token of the given isolated test account (owner by default).
    /// </summary>
    public async Task<HttpClient> GetAuthenticatedClientAsync(
        string email = OwnerEmail,
        string password = OwnerPassword)
    {
        var client = CreateClient();
        if (!_cachedTokens.TryGetValue(email, out var token))
        {
            var loginRequest = new
            {
                Email = email,
                Password = password
            };

            var response = await client.PostAsJsonAsync("api/auth/login", loginRequest);
            response.EnsureSuccessStatusCode();

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginCommandDto>()
                ?? throw new InvalidOperationException("Login response is empty.");

            token = loginResponse.AccessToken;
            _cachedTokens[email] = token;
        }
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
