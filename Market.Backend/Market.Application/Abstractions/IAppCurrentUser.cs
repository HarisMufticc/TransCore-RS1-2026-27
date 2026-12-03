using Market.Domain.Enums;

namespace Market.Application.Abstractions;

public interface IAppCurrentUser
{
    int? UserId { get; }

    string? Email { get; }

    bool IsAuthenticated { get; }

    UserRole? Role { get; }

    bool IsOwner { get; }

    bool IsDispatcher { get; }

    bool IsDriver { get; }
}