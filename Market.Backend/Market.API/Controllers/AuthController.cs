using Market.Application.Modules.Auth.Commands.ChangePassword;
using Market.Application.Modules.Auth.Commands.ForgotPassword;
using Market.Application.Modules.Auth.Commands.Login;
using Market.Application.Modules.Auth.Commands.Logout;
using Market.Application.Modules.Auth.Commands.Refresh;
using Market.Application.Modules.Auth.Commands.ResetPassword;
using Market.Application.Modules.Auth.Commands.UpdateMe;
using Market.Application.Modules.Auth.Queries.GetMe;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Handles user authentication, session management
/// and personal account operations.
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Authenticates an existing user and returns
    /// a new access and refresh token pair.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginCommandDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginCommandDto>> Login(
        [FromBody] LoginCommand command,
        CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }

    /// <summary>
    /// Exchanges a valid refresh token for a new token pair.
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RefreshTokenCommandDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RefreshTokenCommandDto>> Refresh(
        [FromBody] RefreshTokenCommand command,
        CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }

    /// <summary>
    /// Revokes the supplied refresh token and ends the user session.
    /// </summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task Logout(
        [FromBody] LogoutCommand command,
        CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }

    /// <summary>
    /// Initiates password recovery for an existing enabled account.
    /// Returns the same response regardless of whether the email exists.
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    public async Task ForgotPassword(
        [FromBody] ForgotPasswordCommand command,
        CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }

    /// <summary>
    /// Resets the user's password using a valid recovery token
    /// and invalidates existing sessions.
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    public async Task ResetPassword(
        [FromBody] ResetPasswordCommand command,
        CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }

    /// <summary>
    /// Returns the profile of the currently authenticated user.
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(GetMeQueryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<GetMeQueryDto> GetMe(CancellationToken ct)
    {
        return await mediator.Send(new GetMeQuery(), ct);
    }

    /// <summary>
    /// Updates the authenticated user's personal information.
    /// Email, role and account status cannot be modified here.
    /// </summary>
    [HttpPut("me")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task UpdateMe(
        [FromBody] UpdateMeCommand command,
        CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }

    /// <summary>
    /// Changes the authenticated user's password,
    /// revokes previous sessions and returns a new token pair.
    /// </summary>
    [HttpPost("change-password")]
    [ProducesResponseType(typeof(ChangePasswordCommandDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ChangePasswordCommandDto>> ChangePassword(
        [FromBody] ChangePasswordCommand command,
        CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }
}