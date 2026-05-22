using MediatR;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Queries.GetRecipeById;

public record GetRecipeByIdQuery(string Id, string UserId) : IRequest<RecipeDto?>;

public class GetRecipeByIdQueryHandler : IRequestHandler<GetRecipeByIdQuery, RecipeDto?>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IApplicationDbContext _context;

    public GetRecipeByIdQueryHandler(IRecipeRepository recipeRepository, IApplicationDbContext context)
    {
        _recipeRepository = recipeRepository;
        _context = context;
    }

    public async Task<RecipeDto?> Handle(GetRecipeByIdQuery request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.Id, request.UserId, cancellationToken);
        if (recipe == null)
        {
            return null;
        }

        var favoriteIds = await RecipeFavoriteMapper.GetFavoriteRecipeIdsAsync(
            _context, request.UserId, cancellationToken);
        return recipe.ToDto(favoriteIds);
    }
}
