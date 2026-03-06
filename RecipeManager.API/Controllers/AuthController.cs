using Microsoft.AspNetCore.Mvc;
using RecipeManager.Application.Auth.Commands.ExternalLogin;
using RecipeManager.Application.Auth.Commands.Login;
using RecipeManager.Application.Auth.Commands.Register;
using RecipeManager.Application.Dtos;

namespace RecipeManager.API.Controllers;

public class AuthController : ApiControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginCommand command)
    {
        var (succeeded, token, user) = await Mediator.Send(command);

        if (!succeeded)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        return Ok(new AuthResponse(token!, user!));
    }

    [HttpPost("external-login")]
    public async Task<ActionResult<AuthResponse>> ExternalLogin(ExternalLoginCommand command)
    {
        var (succeeded, token, user) = await Mediator.Send(command);

        if (!succeeded)
        {
            return Unauthorized(new { message = "External authentication failed." });
        }

        return Ok(new AuthResponse(token!, user!));
    }

    [HttpPost("register")]

    public async Task<ActionResult> Register(RegisterCommand command)
    {
        var (succeeded, errors) = await Mediator.Send(command);

        if (!succeeded)
        {
            return BadRequest(new { errors });
        }

        return Ok(new { message = "Registration successful." });
    }
}

public record AuthResponse(string Token, UserDto User);
