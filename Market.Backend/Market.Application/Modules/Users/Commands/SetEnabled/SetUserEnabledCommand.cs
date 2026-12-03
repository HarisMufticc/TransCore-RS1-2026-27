using System.Text.Json.Serialization;

namespace Market.Application.Modules.Users.Commands.SetEnabled;

/// <summary>
/// Activates or deactivates an existing employee account.
/// </summary>
public sealed class SetUserEnabledCommand : IRequest<Unit>
{
    // Employee identifier supplied through the endpoint route.
    [JsonIgnore]
    public int Id { get; set; }

    // Desired account status.
    public required bool IsEnabled { get; init; }
}