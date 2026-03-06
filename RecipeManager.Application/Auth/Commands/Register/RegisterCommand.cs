using RecipeManager.Application.Common.Interfaces;
using MediatR;

namespace RecipeManager.Application.Auth.Commands.Register;

public record RegisterCommand(
    string Email, 
    string UserName, 
    string Password, 
    string? FirstName = null, 
    string? LastName = null) : IRequest<(bool Succeeded, string[] Errors)>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, (bool Succeeded, string[] Errors)>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<(bool Succeeded, string[] Errors)> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.RegisterAsync(
            request.Email, 
            request.UserName, 
            request.Password, 
            request.FirstName, 
            request.LastName);
    }
}
