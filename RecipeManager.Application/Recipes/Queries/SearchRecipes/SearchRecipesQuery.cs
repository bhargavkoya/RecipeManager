using MediatR;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Queries.SearchRecipes;

public record SearchRecipesQuery(string UserId, string Query) : IRequest<List<RecipeDto>>;

public class SearchRecipesQueryHandler : IRequestHandler<SearchRecipesQuery, List<RecipeDto>>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IApplicationDbContext _context;

    public SearchRecipesQueryHandler(IRecipeRepository recipeRepository, IApplicationDbContext context)
    {
        _recipeRepository = recipeRepository;
        _context = context;
    }

    public async Task<List<RecipeDto>> Handle(SearchRecipesQuery request, CancellationToken cancellationToken)
    {
        var recipes = await _recipeRepository.SearchRecipesAsync(request.UserId, request.Query, cancellationToken);
        var favoriteIds = await RecipeFavoriteMapper.GetFavoriteRecipeIdsAsync(
            _context, request.UserId, cancellationToken);
        return recipes.ToDtos(favoriteIds);
    }
}
