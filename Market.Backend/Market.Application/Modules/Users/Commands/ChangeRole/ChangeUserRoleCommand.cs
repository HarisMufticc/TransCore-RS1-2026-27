using Market.Domain.Enums;
using System.Text.Json.Serialization;

namespace Market.Application.Modules.Users.Commands.ChangeRole;

/// <summary>
/// Changes the business role of an existing employee.
/// </summary>
public sealed class ChangeUserRoleCommand : IRequest<Unit>
{
    // Employee identifier supplied through the endpoint route.
    [JsonIgnore]
    public int Id { get; set; }

    // New business role assigned to the employee.
    public UserRole Role { get; init; }
}