using MediatR;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Queries.GetRecipes;

public record GetRecipesQuery(
    string UserId, 
    int Page = 1, 
    int PageSize = 10, 
    string? SortBy = null) : IRequest<PaginatedList<RecipeDto>>;

public class GetRecipesQueryHandler : IRequestHandler<GetRecipesQuery, PaginatedList<RecipeDto>>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IApplicationDbContext _context;

    public GetRecipesQueryHandler(IRecipeRepository recipeRepository, IApplicationDbContext context)
    {
        _recipeRepository = recipeRepository;
        _context = context;
    }

    public async Task<PaginatedList<RecipeDto>> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
    {
        var (recipes, total) = await _recipeRepository.GetUserRecipesAsync(
            request.UserId, 
            request.Page, 
            request.PageSize, 
            request.SortBy, 
            cancellationToken);

        var favoriteIds = await RecipeFavoriteMapper.GetFavoriteRecipeIdsAsync(
            _context, request.UserId, cancellationToken);
        var dtos = recipes.ToDtos(favoriteIds);

        return new PaginatedList<RecipeDto>(dtos, total, request.Page, request.PageSize);
    }
}

public class PaginatedList<T>
{
    public List<T> Items { get; }
    public int PageIndex { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        PageIndex = pageIndex;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        TotalCount = count;
        Items = items;
    }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}
