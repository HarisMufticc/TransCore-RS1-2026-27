using Microsoft.Extensions.Caching.Memory;
using Market.Application.Abstractions;
using Market.Application.Common.Exceptions;
using Market.Shared.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Market.Infrastructure.Common;

/// <summary>
/// Calculates road routes using the openrouteservice Directions API.
/// </summary>
public sealed class OpenRouteServiceRoutingService(
    HttpClient httpClient,
    IOptions<RoutingOptions> options,
    ILogger<OpenRouteServiceRoutingService> logger,
    OpenRouteServiceRoutingService.RouteCache cache)
    : IRoutingService
{
    public bool IsEnabled =>
        options.Value.Provider == RoutingOptions.ProviderOpenRouteService
        && !string.IsNullOrWhiteSpace(options.Value.ApiKey);

    public async Task<RoutingResult> CalculateRouteAsync(
        GeoCoordinate origin,
        GeoCoordinate destination,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (!IsEnabled)
        {
            throw new MarketBusinessRuleException(
                "routing.provider.disabled",
                "Servis za izračun rute nije konfigurisan ili je isključen.");
        }

        if (!IsValid(origin) || !IsValid(destination))
            throw new MarketBusinessRuleException("routing.request.invalid", "Koordinate rute nisu ispravne.");

        origin = Normalize(origin);
        destination = Normalize(destination);
        var key = new RouteKey(options.Value.Provider, options.Value.Profile, origin, destination);
        if (cache.Entries.TryGetValue(key, out RoutingResult? cached))
            return cached!;

        // Build the provider-specific request.
        var requestBody = new
        {
            coordinates = new[]
            {
                new[] { origin.Longitude, origin.Latitude },
                new[] { destination.Longitude, destination.Latitude }
            },
            units = "m",
            instructions = false
        };

        var endpoint =
            $"v2/directions/{options.Value.Profile}/geojson";

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            endpoint);

        // ORS uses a raw API key, not an HTTP authentication scheme or a Bearer token.
        // Reject control characters without including the credential in an exception.
        var apiKey = options.Value.ApiKey!;
        if (apiKey.Any(character => character < 33 || character > 126))
            throw new MarketBusinessRuleException("routing.request.invalid",
                "Konfiguracija routing API ključa nije ispravna.");
        request.Headers.TryAddWithoutValidation("Authorization", apiKey);

        request.Headers.Accept.ParseAdd(
            "application/geo+json");

        request.Content = JsonContent.Create(requestBody);

        try
        {
            using var response = await httpClient.SendAsync(
                request,
                ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Routing provider returned HTTP {StatusCode}.",
                    (int)response.StatusCode);

                throw CreateProviderException(response.StatusCode, await ReadErrorCodeAsync(response, ct));
            }

            await using var stream =
                await response.Content.ReadAsStreamAsync(ct);

            using var document = await JsonDocument.ParseAsync(
                stream,
                cancellationToken: ct);

            var result = ParseRoute(document.RootElement);
            ct.ThrowIfCancellationRequested();
            cache.Entries.Set(key, result, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                Size = result.Geometry.Count
            });
            return result;
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException)
        {
            logger.LogWarning(
                "Routing provider communication failed.");

            throw new MarketBusinessRuleException(
                "routing.provider.unavailable",
                "Servis za izračun rute trenutno nije dostupan.",
                ex);
        }
        catch (OperationCanceledException ex)
            when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(
                "Routing provider request timed out.");

            throw new MarketBusinessRuleException(
                "routing.provider.timeout",
                "Isteklo je vrijeme čekanja na izračun rute.",
                ex);
        }
        catch (JsonException ex)
        {
            logger.LogWarning(
                "Routing provider returned invalid JSON.");

            throw new MarketBusinessRuleException(
                "routing.response.invalid",
                "Servis je vratio neispravan odgovor za rutu.",
                ex);
        }
    }

    private static RoutingResult ParseRoute(JsonElement root)
    {
        // Validate the GeoJSON feature collection.
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("type", out var type) || type.ValueKind != JsonValueKind.String || type.GetString() != "FeatureCollection" ||
            !root.TryGetProperty("features", out var features) ||
            features.ValueKind != JsonValueKind.Array ||
            features.GetArrayLength() == 0)
        {
            throw InvalidResponse();
        }

        var feature = features[0];

        // Extract the route summary.
        if (feature.ValueKind != JsonValueKind.Object ||
            !feature.TryGetProperty("properties", out var properties) ||
            properties.ValueKind != JsonValueKind.Object ||
            !properties.TryGetProperty("summary", out var summary) ||
            summary.ValueKind != JsonValueKind.Object)
        {
            throw InvalidResponse();
        }

        if (!summary.TryGetProperty("distance", out var distance) ||
            distance.ValueKind != JsonValueKind.Number ||
            !distance.TryGetDecimal(out var distanceMeters) ||
            distanceMeters < 0)
        {
            throw InvalidResponse();
        }

        if (!summary.TryGetProperty("duration", out var duration) ||
            duration.ValueKind != JsonValueKind.Number ||
            !duration.TryGetDouble(out var durationSeconds) ||
            !double.IsFinite(durationSeconds) ||
            durationSeconds < 0)
        {
            throw InvalidResponse();
        }

        // Convert meters to kilometers.
        var distanceKm = Math.Round(
            distanceMeters / 1000m,
            2,
            MidpointRounding.AwayFromZero);

        if (distanceKm > 99999999.99m)
            throw InvalidResponse();

        // Extract the route geometry.
        if (!feature.TryGetProperty("geometry", out var geometry) ||
            geometry.ValueKind != JsonValueKind.Object ||
            !geometry.TryGetProperty("type", out var geometryType) ||
            geometryType.ValueKind != JsonValueKind.String ||
            geometryType.GetString() != "LineString" ||
            !geometry.TryGetProperty("coordinates", out var coordinates) ||
            coordinates.ValueKind != JsonValueKind.Array)
        {
            throw InvalidResponse();
        }

        var routePoints = new List<GeoCoordinate>();

        foreach (var coordinate in coordinates.EnumerateArray())
        {
            if (coordinate.ValueKind != JsonValueKind.Array ||
                coordinate.GetArrayLength() < 2 ||
                coordinate[0].ValueKind != JsonValueKind.Number ||
                coordinate[1].ValueKind != JsonValueKind.Number ||
                !coordinate[0].TryGetDecimal(out var longitude) ||
                !coordinate[1].TryGetDecimal(out var latitude) ||
                latitude < -90m ||
                latitude > 90m ||
                longitude < -180m ||
                longitude > 180m)
            {
                throw InvalidResponse();
            }

            routePoints.Add(
                new GeoCoordinate(latitude, longitude));
        }

        if (routePoints.Count < 2)
        {
            throw InvalidResponse();
        }

        return new RoutingResult(
            distanceKm,
            durationSeconds,
            routePoints.AsReadOnly());
    }

    private static MarketBusinessRuleException InvalidResponse()
    {
        return new MarketBusinessRuleException(
            "routing.response.invalid",
            "Servis nije vratio ispravne podatke o cestovnoj ruti.");
    }

    private static MarketBusinessRuleException CreateProviderException(
        HttpStatusCode statusCode, int? providerCode)
    {
        return statusCode switch
        {
            HttpStatusCode.Unauthorized or
            HttpStatusCode.Forbidden =>
                new MarketBusinessRuleException(
                    "routing.provider.unauthorized",
                    "Servis za izračun rute nije pravilno autorizovan."),

            HttpStatusCode.TooManyRequests =>
                new MarketBusinessRuleException(
                    "routing.provider.rateLimit",
                    "Dostignuto je ograničenje zahtjeva za izračun rute."),

            HttpStatusCode.BadRequest or HttpStatusCode.NotFound
                when providerCode is 2009 or 2010 =>
                new MarketBusinessRuleException("routing.route.unavailable",
                    "Nije moguće pronaći cestovnu rutu za odabrane lokacije."),

            HttpStatusCode.BadRequest or HttpStatusCode.NotFound =>
                new MarketBusinessRuleException("routing.request.invalid",
                    "Routing servis nije prihvatio zahtjev ili konfiguraciju endpointa."),

            _ => new MarketBusinessRuleException(
                "routing.provider.unavailable",
                "Servis za izračun rute trenutno nije dostupan.")
        };
    }
    private static bool IsValid(GeoCoordinate point)
        => point.Latitude is >= -90 and <= 90 && point.Longitude is >= -180 and <= 180;

    private static GeoCoordinate Normalize(GeoCoordinate point)
        => new(Math.Round(point.Latitude, 6, MidpointRounding.AwayFromZero),
            Math.Round(point.Longitude, 6, MidpointRounding.AwayFromZero));

    private static async Task<int?> ReadErrorCodeAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object &&
                error.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.Number &&
                code.TryGetInt32(out var value))
                return value;
        }
        catch (JsonException)
        {
            // An HTML gateway error must not be mistaken for a missing route.
        }
        return null;
    }

    private sealed record RouteKey(string Provider, string Profile, GeoCoordinate Origin, GeoCoordinate Destination);

    /// <summary>
    /// A dedicated, DI-owned cache limited to 50,000 geometry points, independent of shared caches.
    /// </summary>
    public sealed class RouteCache : IDisposable
    {
        internal MemoryCache Entries { get; } = new(new MemoryCacheOptions { SizeLimit = 50_000 });
        public void Dispose() => Entries.Dispose();
    }

}
