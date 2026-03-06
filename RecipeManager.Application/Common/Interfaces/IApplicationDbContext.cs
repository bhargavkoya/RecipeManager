using Microsoft.EntityFrameworkCore;
using RecipeManager.Domain.Entities;

namespace RecipeManager.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Recipe> Recipes { get; }
    DbSet<User> Users { get; }
    DbSet<Favorite> Favorites { get; }
    DbSet<Rating> Ratings { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
