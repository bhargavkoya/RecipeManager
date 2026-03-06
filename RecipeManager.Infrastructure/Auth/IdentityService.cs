using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Infrastructure.Auth;

public class IdentityService : IIdentityService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtSettings _jwtSettings;
    private readonly GoogleSettings _googleSettings;
    private readonly GitHubSettings _githubSettings;

    public IdentityService(
        IUserRepository userRepository, 
        IOptions<JwtSettings> jwtSettings,
        IOptions<GoogleSettings> googleSettings,
        IOptions<GitHubSettings> githubSettings)
    {
        _userRepository = userRepository;
        _jwtSettings = jwtSettings.Value;
        _googleSettings = googleSettings.Value;
        _githubSettings = githubSettings.Value;
    }

    public async Task<(bool Succeeded, string? Token, UserDto? User)> LoginAsync(string email, string password)
    {
        var user = await _userRepository.GetByEmailAsync(email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return (false, null, null);
        }

        var token = GenerateJwtToken(user);
        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        return (true, token, user.ToDto());
    }

    public async Task<(bool Succeeded, string? Token, UserDto? User)> ExternalLoginAsync(string provider, string idToken)
    {
        string? email = null;
        string? externalId = null;
        string? firstName = null;
        string? lastName = null;
        string? userName = null;

        if (provider.ToLower() == "google")
        {
            try
            {
                var settings = new Google.Apis.Auth.GoogleJsonWebSignature.ValidationSettings()
                {
                    Audience = new List<string> { _googleSettings.ClientId }
                };
                var payload = await Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync(idToken, settings);
                email = payload.Email;
                externalId = payload.Subject;
                firstName = payload.GivenName;
                lastName = payload.FamilyName;
                userName = payload.Email;
            }
            catch
            {
                return (false, null, null);
            }
        }
        else if (provider.ToLower() == "github")
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "RecipeManager");
            client.DefaultRequestHeaders.Add("Authorization", $"token {idToken}");
            var response = await client.GetAsync("https://api.github.com/user");
            
            if (!response.IsSuccessStatusCode)
                return (false, null, null);

            var content = await response.Content.ReadAsStringAsync();
            var githubUser = System.Text.Json.JsonSerializer.Deserialize<GitHubUser>(content);
            
            if (githubUser == null)
                return (false, null, null);

            externalId = githubUser.id.ToString();
            userName = githubUser.login;
            email = githubUser.email ?? $"{githubUser.login}@github.com"; 
        }

        if (email == null || externalId == null)
            return (false, null, null);

        var user = await _userRepository.GetByOAuthAsync(provider, externalId);

        if (user == null)
        {
            user = new User
            {
                Email = email,
                UserName = userName ?? email,
                FirstName = firstName,
                LastName = lastName,
                OAuthProvider = provider,
                OAuthId = externalId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _userRepository.AddAsync(user);
        }

        var token = GenerateJwtToken(user);
        user.LastLoginAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        return (true, token, user.ToDto());
    }

    public async Task<(bool Succeeded, string[] Errors)> RegisterAsync(
        string email, 
        string userName, 
        string password, 
        string? firstName, 
        string? lastName)
    {
        if (await _userRepository.ExistsByEmailAsync(email))
        {
            return (false, new[] { "Email already exists." });
        }

        if (await _userRepository.ExistsByUserNameAsync(userName))
        {
            return (false, new[] { "Username already exists." });
        }

        var user = new User
        {
            Email = email,
            UserName = userName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            FirstName = firstName,
            LastName = lastName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _userRepository.AddAsync(user);

        return (true, Array.Empty<string>());
    }

    public Task<bool> IsInRoleAsync(string userId, string role)
    {
        return Task.FromResult(true); 
    }

    public Task<bool> AuthorizeAsync(string userId, string policyName)
    {
        return Task.FromResult(true);
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("username", user.UserName)
        };

        foreach (var userRole in user.UserRoles)
        {
            claims.Add(new Claim(ClaimTypes.Role, userRole.Role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private class GitHubUser
    {
        public int id { get; set; }
        public string login { get; set; } = null!;
        public string? email { get; set; }
    }
}
