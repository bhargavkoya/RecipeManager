using RecipeManager.Domain.Entities;

namespace RecipeManager.Domain.Interfaces;

public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(string id, string userId, CancellationToken cancellationToken = default);
    Task<Recipe?> GetByIdWithVersionsAsync(string id, string userId, CancellationToken cancellationToken = default);
    Task<(List<Recipe> Recipes, int Total)> GetUserRecipesAsync(
        string userId, 
        int page, 
        int pageSize, 
        string? sortBy = null,
        CancellationToken cancellationToken = default);
    Task<List<Recipe>> SearchRecipesAsync(string userId, string query, CancellationToken cancellationToken = default);
    Task<List<Recipe>> GetRecipesByIngredientAsync(string userId, string ingredient, CancellationToken cancellationToken = default);
    Task<List<RecipeVersion>> GetVersionHistoryAsync(string recipeId, string userId, CancellationToken cancellationToken = default);
    Task<Recipe> AddAsync(Recipe recipe, CancellationToken cancellationToken = default);
    Task UpdateAsync(Recipe recipe, CancellationToken cancellationToken = default);
    Task DeleteAsync(Recipe recipe, CancellationToken cancellationToken = default);
}
