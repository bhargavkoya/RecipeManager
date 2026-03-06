using MediatR;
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

    public GetRecipesQueryHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<PaginatedList<RecipeDto>> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
    {
        var (recipes, total) = await _recipeRepository.GetUserRecipesAsync(
            request.UserId, 
            request.Page, 
            request.PageSize, 
            request.SortBy, 
            cancellationToken);

        var dtos = recipes.Select(r => r.ToDto()).ToList();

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
