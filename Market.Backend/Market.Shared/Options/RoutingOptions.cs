using System.ComponentModel.DataAnnotations;

namespace Market.Shared.Options;

/// <summary>
/// Configuration settings for the external routing provider.
/// </summary>
public sealed class RoutingOptions
{
    public const string SectionName = "Routing";

    public const string ProviderNone = "None";

    public const string ProviderOpenRouteService = "OpenRouteService";

    [Required]
    [AllowedValues(ProviderNone, ProviderOpenRouteService)]
    public string Provider { get; set; } = ProviderNone;

    [Required]
    [Url]
    public string BaseUrl { get; set; } =
        "https://api.heigit.org/openrouteservice/";

    public string? ApiKey { get; set; }

    [Required]
    [AllowedValues("driving-hgv")]
    public string Profile { get; set; } = "driving-hgv";

    [Range(1, 60)]
    public int TimeoutSeconds { get; set; } = 15;
}