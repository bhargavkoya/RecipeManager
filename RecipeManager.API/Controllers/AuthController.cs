using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RecipeManager.Application.Auth.Commands.ExternalLogin;
using RecipeManager.Application.Auth.Commands.Login;
using RecipeManager.Application.Auth.Commands.Register;
using RecipeManager.Application.Dtos;
using RecipeManager.Infrastructure.Auth;

namespace RecipeManager.API.Controllers;

public class AuthController : ApiControllerBase
{
    private readonly GitHubSettings _githubSettings;

    public AuthController(IOptions<GitHubSettings> githubSettings)
    {
        _githubSettings = githubSettings.Value;
    }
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

    [HttpPost("github/exchange")]
    public async Task<ActionResult<AuthResponse>> GitHubExchange([FromBody] GitHubExchangeRequest request)
    {
        using var client = new HttpClient();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var tokenResponse = await client.PostAsync(
            "https://github.com/login/oauth/access_token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = _githubSettings.ClientId,
                ["client_secret"] = _githubSettings.ClientSecret,
                ["code"] = request.Code,
                ["redirect_uri"] = request.RedirectUri,
            }));

        if (!tokenResponse.IsSuccessStatusCode)
        {
            return Unauthorized(new { message = "Failed to exchange GitHub authorization code." });
        }

        var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
        var tokenData = JsonSerializer.Deserialize<GitHubTokenResponse>(
            tokenJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (string.IsNullOrEmpty(tokenData?.AccessToken))
        {
            return Unauthorized(new { message = "GitHub did not return an access token." });
        }

        var (succeeded, token, user) = await Mediator.Send(
            new ExternalLoginCommand("github", tokenData.AccessToken));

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

public record GitHubExchangeRequest(string Code, string RedirectUri);

internal sealed class GitHubTokenResponse
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }
}
