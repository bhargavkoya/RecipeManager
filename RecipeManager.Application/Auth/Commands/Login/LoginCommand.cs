using MediatR;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Dtos;

namespace RecipeManager.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<(bool Succeeded, string? Token, UserDto? User)>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, (bool Succeeded, string? Token, UserDto? User)>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<(bool Succeeded, string? Token, UserDto? User)> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.LoginAsync(request.Email, request.Password);
    }
}
