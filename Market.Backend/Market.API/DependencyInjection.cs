using Market.API.Filters;
using Market.Application.Abstractions;
using Market.Domain.Enums;
using Market.Infrastructure.Common;
using Market.Shared.Constants;
using Market.Shared.Dtos;
using Market.Shared.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;

namespace Market.API;

/// <summary>
/// Registers API services, authentication, authorization,
/// Swagger and centralized exception handling.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Public development JWT key prefix.
    /// Allowed only in Development and IntegrationTests.
    /// </summary>
    private const string DevOnlyJwtKeyPrefix = "DEV_ONLY";

    /// <summary>
    /// Public testing JWT key prefix.
    /// Allowed only in the Testing environment.
    /// </summary>
    private const string TestingOnlyJwtKeyPrefix = "TESTING_ONLY_";

    private const string SwaggerBearerSchemeId = "Bearer";

    public static IServiceCollection AddAPI(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment env)
    {
        // Prevent the use of public development keys in production.
        EnsureJwtKeyIsAllowed(configuration, env);

        // Register controllers and configure a consistent validation error response.
        services.AddControllers(options =>
                options.Filters.Add<EmptyResultToNoContentFilter>())
            .ConfigureApiBehaviorOptions(opts =>
            {
                opts.InvalidModelStateResponseFactory = ctx =>
                {
                    var errors = ctx.ModelState
                        .Where(kv => kv.Value is not null
                            && kv.Value.Errors.Count > 0)
                        .SelectMany(kv => kv.Value!.Errors.Select(e =>
                            new FieldErrorDto
                            {
                                Field = FieldErrorDto.ToCamelCasePath(kv.Key),

                                Message = kv.Key switch
                                {
                                    "$" or "" => "Provjerite format zahtjeva i obavezna polja.",
                                    _ when kv.Key.StartsWith("$.") || e.Exception is not null ||
                                        string.IsNullOrWhiteSpace(e.ErrorMessage) ||
                                        e.ErrorMessage.StartsWith("The ", StringComparison.Ordinal)
                                        => $"Neispravna ili nedostajuća vrijednost za polje {FieldErrorDto.ToCamelCasePath(kv.Key)}.",
                                    _ => e.ErrorMessage
                                }
                            }))
                        .ToList();

                    return new BadRequestObjectResult(new ErrorDto
                    {
                        Code = "validation.error",

                        Message = string.Join(" ",
                            errors.Select(e => e.Message).Distinct()),

                        TraceId = Activity.Current?.Id
                            ?? ctx.HttpContext.TraceIdentifier,

                        Errors = errors
                    });
                };
            });

        // Bind JWT configuration and validate it during application startup.
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Configure JWT Bearer authentication.
        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            o.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            var jwt = configuration
                .GetSection(JwtOptions.SectionName)
                .Get<JwtOptions>()!;

            // Validate token issuer, audience, signature and expiration.
            o.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,

                ValidateAudience = true,
                ValidAudience = jwt.Audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwt.Key)),

                ValidateLifetime = true,

                ClockSkew = TimeSpan.Zero
            };

            // Check the current user after standard JWT validation succeeds.
            o.Events = new JwtBearerEvents
            {
                OnTokenValidated = ValidateUserAndTokenVersionAsync
            };
        });

        // Configure authorization based on TransCore business roles.
        services.AddAuthorization(options =>
        {
            // Require authentication by default.
            // Public endpoints must explicitly use AllowAnonymous.
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            // Restrict employee account management to the owner.
            options.AddPolicy(PolicyNames.Owner, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(
                    "transcore_role",
                    nameof(UserRole.Owner)));

            // Restrict dispatcher-specific operations.
            options.AddPolicy(PolicyNames.Dispatcher, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(
                    "transcore_role",
                    nameof(UserRole.Dispatcher)));

            // Restrict driver-specific operations.
            options.AddPolicy(PolicyNames.Driver, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(
                    "transcore_role",
                    nameof(UserRole.Driver)));

            // Allow owners and dispatchers to manage transport operations.
            options.AddPolicy(
                PolicyNames.TransportManagement,
                policy => policy
                    .RequireAuthenticatedUser()
                    .RequireClaim(
                        "transcore_role",
                        nameof(UserRole.Owner),
                        nameof(UserRole.Dispatcher)));
        });

        // Register Swagger and configure JWT Bearer authentication.
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TransCore API",
                Version = "v1"
            });

            // Include XML documentation when available.
            var xml = Path.Combine(
                AppContext.BaseDirectory,
                "Market.API.xml");

            if (File.Exists(xml))
            {
                c.IncludeXmlComments(
                    xml,
                    includeControllerXmlComments: true);
            }

            // Enable JWT authorization directly from Swagger UI.
            c.AddSecurityDefinition(
                SwaggerBearerSchemeId,
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Unesi JWT token. Format: **Bearer {token}**",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

            c.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        SwaggerBearerSchemeId, document)] = []
                });
        });

        // Register centralized exception handling.
        services.AddExceptionHandler<MarketExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }

    /// <summary>
    /// Validates the authenticated user against the current database state.
    /// Rejects tokens belonging to inactive users, outdated sessions
    /// or users whose business role has changed.
    /// </summary>
    private static async Task ValidateUserAndTokenVersionAsync(
        TokenValidatedContext context)
    {
        var principal = context.Principal;

        // Extract and validate the required JWT claims.
        if (!int.TryParse(
                principal?.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId)
            ||
            !int.TryParse(
                principal?.FindFirstValue("ver"),
                out var tokenVersion)
            ||
            !Enum.TryParse<UserRole>(
                principal?.FindFirstValue("transcore_role"),
                out var role)
            ||
            !Enum.IsDefined(role))
        {
            context.Fail(
                "Token ne sadrži ispravne podatke o korisniku.");

            return;
        }

        // Resolve the database context from the current HTTP request scope.
        var db = context.HttpContext.RequestServices
            .GetRequiredService<IAppDbContext>();

        // Retrieve only the fields required for security validation.
        var user = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.TokenVersion,
                u.IsEnabled,
                u.IsDeleted,
                u.Role
            })
            .FirstOrDefaultAsync(
                context.HttpContext.RequestAborted);

        // Reject access when the user no longer exists,
        // is inactive or has outdated permissions.
        if (user is null
            || !user.IsEnabled
            || user.IsDeleted
            || user.TokenVersion != tokenVersion
            || user.Role != role)
        {
            context.Fail("Token više nije važeći.");
        }
    }

    /// <summary>
    /// Ensures that a JWT signing key is configured and that
    /// public development or testing keys are used only
    /// in their intended environments.
    /// </summary>
    private static void EnsureJwtKeyIsAllowed(
        IConfiguration configuration,
        IHostEnvironment env)
    {
        var key = configuration[
            $"{JwtOptions.SectionName}:{nameof(JwtOptions.Key)}"];

        // A JWT signing key must be configured before startup.
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException(
                $"Jwt:Key nije postavljen u okruženju '{env.EnvironmentName}'. " +
                $"Postavite tajni ključ od najmanje 32 znaka (npr. varijabla okruženja Jwt__Key). / " +
                $"Jwt:Key is not set in the '{env.EnvironmentName}' environment. " +
                $"Configure a secret key of at least 32 characters (e.g. environment variable Jwt__Key).");
        }

        // Public development keys must not be used outside development.
        if (key.StartsWith(
                DevOnlyJwtKeyPrefix,
                StringComparison.Ordinal)
            && !(env.IsDevelopment() || env.IsIntegrationTests()))
        {
            throw PublicJwtKeyNotAllowed(
                DevOnlyJwtKeyPrefix, env);
        }

        // Public testing keys are restricted to the Testing environment.
        if (key.StartsWith(
                TestingOnlyJwtKeyPrefix,
                StringComparison.Ordinal)
            && !env.IsTesting())
        {
            throw PublicJwtKeyNotAllowed(
                TestingOnlyJwtKeyPrefix, env);
        }
    }

    /// <summary>
    /// Creates an exception when a public JWT key is used
    /// outside its permitted environment.
    /// </summary>
    private static InvalidOperationException PublicJwtKeyNotAllowed(
        string prefix,
        IHostEnvironment env) => new(
            $"Jwt:Key je javni ključ iz repozitorija ({prefix}...) i ne smije se koristiti u okruženju '{env.EnvironmentName}'. " +
            $"Postavite pravi tajni ključ (npr. varijabla okruženja Jwt__Key). / " +
            $"Jwt:Key is a public key from the repository ({prefix}...) and must not be used in the '{env.EnvironmentName}' environment. " +
            $"Configure a real secret (e.g. environment variable Jwt__Key).");
}