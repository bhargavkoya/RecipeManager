using MediatR;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Queries.GetRecipeById;

public record GetRecipeByIdQuery(string Id, string UserId) : IRequest<RecipeDto?>;

public class GetRecipeByIdQueryHandler : IRequestHandler<GetRecipeByIdQuery, RecipeDto?>
{
    private readonly IRecipeRepository _recipeRepository;

    public GetRecipeByIdQueryHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<RecipeDto?> Handle(GetRecipeByIdQuery request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.Id, request.UserId, cancellationToken);
        return recipe?.ToDto();
    }
}
