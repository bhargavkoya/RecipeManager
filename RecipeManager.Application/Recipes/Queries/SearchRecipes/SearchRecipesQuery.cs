using MediatR;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Queries.SearchRecipes;

public record SearchRecipesQuery(string UserId, string Query) : IRequest<List<RecipeDto>>;

public class SearchRecipesQueryHandler : IRequestHandler<SearchRecipesQuery, List<RecipeDto>>
{
    private readonly IRecipeRepository _recipeRepository;

    public SearchRecipesQueryHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<List<RecipeDto>> Handle(SearchRecipesQuery request, CancellationToken cancellationToken)
    {
        var recipes = await _recipeRepository.SearchRecipesAsync(request.UserId, request.Query, cancellationToken);
        return recipes.Select(r => r.ToDto()).ToList();
    }
}
