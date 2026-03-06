using Microsoft.EntityFrameworkCore;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Interfaces;
using RecipeManager.Infrastructure.Data;

namespace RecipeManager.Infrastructure.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly ApplicationDbContext _context;

    public RecipeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Recipe?> GetByIdAsync(string id, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Recipes
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId && !r.IsDeleted, cancellationToken);
    }

    public async Task<Recipe?> GetByIdWithVersionsAsync(string id, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Recipes
            .Include(r => r.Versions)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId && !r.IsDeleted, cancellationToken);
    }

    public async Task<(List<Recipe> Recipes, int Total)> GetUserRecipesAsync(
        string userId, 
        int page, 
        int pageSize, 
        string? sortBy = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Recipes
            .Where(r => r.UserId == userId && !r.IsDeleted);

        // Basic sorting logic could be expanded
        query = sortBy?.ToLower() switch
        {
            "name" => query.OrderBy(r => r.Name),
            "createdat" => query.OrderByDescending(r => r.CreatedAt),
            _ => query.OrderByDescending(r => r.UpdatedAt)
        };

        var total = await query.CountAsync(cancellationToken);
        var recipes = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (recipes, total);
    }

    public async Task<List<Recipe>> SearchRecipesAsync(string userId, string query, CancellationToken cancellationToken = default)
    {
        return await _context.Recipes
            .Where(r => r.UserId == userId && !r.IsDeleted && 
                   (r.Name.Contains(query) || r.Description.Contains(query)))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Recipe>> GetRecipesByIngredientAsync(string userId, string ingredient, CancellationToken cancellationToken = default)
    {
        // Ingredients is a List<string>. EF Core 8 supports primitive collections.
        return await _context.Recipes
            .Where(r => r.UserId == userId && !r.IsDeleted && r.Ingredients.Contains(ingredient))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<RecipeVersion>> GetVersionHistoryAsync(string recipeId, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.RecipeVersions
            .Where(rv => rv.RecipeId == recipeId && rv.Recipe.UserId == userId)
            .OrderByDescending(rv => rv.VersionNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        await _context.Recipes.AddAsync(recipe, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return recipe;
    }

    public async Task UpdateAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        _context.Recipes.Update(recipe);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        recipe.IsDeleted = true;
        recipe.DeletedAt = DateTime.UtcNow;
        _context.Recipes.Update(recipe);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
