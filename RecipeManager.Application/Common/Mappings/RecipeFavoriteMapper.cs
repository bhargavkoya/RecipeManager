using Microsoft.EntityFrameworkCore;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Entities;

namespace RecipeManager.Application.Common.Mappings;

public static class RecipeFavoriteMapper
{
    public static async Task<HashSet<string>> GetFavoriteRecipeIdsAsync(
        IApplicationDbContext context,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var ids = await context.Favorites
            .Where(f => f.UserId == userId)
            .Select(f => f.RecipeId)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }

    public static RecipeDto ToDto(this Recipe entity, HashSet<string> favoriteRecipeIds)
    {
        var dto = entity.ToDto();
        dto.IsFavorite = favoriteRecipeIds.Contains(entity.Id);
        return dto;
    }

    public static List<RecipeDto> ToDtos(this IEnumerable<Recipe> entities, HashSet<string> favoriteRecipeIds)
    {
        return entities.Select(r => r.ToDto(favoriteRecipeIds)).ToList();
    }
}
