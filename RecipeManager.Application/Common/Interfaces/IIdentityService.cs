using RecipeManager.Application.Dtos;

namespace RecipeManager.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<(bool Succeeded, string? Token, UserDto? User)> LoginAsync(string email, string password);
    Task<(bool Succeeded, string? Token, UserDto? User)> ExternalLoginAsync(string provider, string idToken);
    Task<(bool Succeeded, string[] Errors)> RegisterAsync(string email, string userName, string password, string? firstName, string? lastName);
    Task<bool> IsInRoleAsync(string userId, string role);
    Task<bool> AuthorizeAsync(string userId, string policyName);
}
