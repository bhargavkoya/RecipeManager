using MediatR;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Dtos;

namespace RecipeManager.Application.Auth.Commands.ExternalLogin;

public record ExternalLoginCommand(string Provider, string IdToken) : IRequest<(bool Succeeded, string? Token, UserDto? User)>;

public class ExternalLoginCommandHandler : IRequestHandler<ExternalLoginCommand, (bool Succeeded, string? Token, UserDto? User)>
{
    private readonly IIdentityService _identityService;

    public ExternalLoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<(bool Succeeded, string? Token, UserDto? User)> Handle(ExternalLoginCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.ExternalLoginAsync(request.Provider, request.IdToken);
    }
}
