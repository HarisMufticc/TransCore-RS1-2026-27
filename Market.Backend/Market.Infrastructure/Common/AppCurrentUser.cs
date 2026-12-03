using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Market.Application.Abstractions;
using Market.Domain.Enums;

namespace Market.Infrastructure.Common;

public sealed class AppCurrentUser(
    IHttpContextAccessor httpContextAccessor)
    : IAppCurrentUser
{
    private ClaimsPrincipal? User =>
        httpContextAccessor.HttpContext?.User;

    public int? UserId =>
        int.TryParse(
            User?.FindFirstValue(ClaimTypes.NameIdentifier),
            out var id)
            ? id
            : null;

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email);

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated ?? false;

    public UserRole? Role =>
        Enum.TryParse<UserRole>(
            User?.FindFirstValue("transcore_role"),
            out var role)
        && Enum.IsDefined(role)
            ? role
            : null;

    public bool IsOwner =>
        Role == UserRole.Owner;

    public bool IsDispatcher =>
        Role == UserRole.Dispatcher;

    public bool IsDriver =>
        Role == UserRole.Driver;
}