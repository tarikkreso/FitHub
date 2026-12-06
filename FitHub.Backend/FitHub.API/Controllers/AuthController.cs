using FitHub.Application.Modules.Auth.AccountTokens.Commands.ForgotPassword;
using FitHub.Application.Modules.Auth.AccountTokens.Commands.ResetPassword;
using FitHub.Application.Modules.Auth.Commands.ChangePassword;
using FitHub.Application.Modules.Auth.Commands.ExternalLogin;
using FitHub.Application.Modules.Auth.Commands.Login;
using FitHub.Application.Modules.Auth.Commands.Logout;
using FitHub.Application.Modules.Auth.Commands.Refresh;
using FitHub.Application.Modules.Auth.Commands.Registration;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("registration")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginCommandDto>> Register([FromBody] RegistrationCommand command, CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginCommandDto>> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginCommandDto>> Refresh([FromBody] RefreshTokenCommand command, CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task Logout([FromBody] LogoutCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return NoContent();
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return Ok();
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return NoContent();
    }

    [HttpPost("external-login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginCommandDto>> ExternalLogin([FromBody] ExternalLoginCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(result);
    }
}
