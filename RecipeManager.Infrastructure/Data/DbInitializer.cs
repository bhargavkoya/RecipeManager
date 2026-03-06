using System.Text.Json;
using RecipeManager.Domain.Entities;
using RecipeManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace RecipeManager.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedData(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Users.AnyAsync())
        {
            return; // DB has been seeded
        }

        var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var usersJsonPath = Path.Combine(assemblyPath!, "Data", "SeedData", "users.json");
        var recipesJsonPath = Path.Combine(assemblyPath!, "Data", "SeedData", "recipes.json");

        // Fallback to source path if running in dev and files not copied to bin
        if (!File.Exists(usersJsonPath))
        {
            usersJsonPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "RecipeManager.Infrastructure", "Data", "SeedData", "users.json");
            recipesJsonPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "RecipeManager.Infrastructure", "Data", "SeedData", "recipes.json");
        }

        if (File.Exists(usersJsonPath))
        {
            var usersJson = await File.ReadAllTextAsync(usersJsonPath);
            var seedUsers = JsonSerializer.Deserialize<List<SeedUser>>(usersJson);

            if (seedUsers != null)
            {
                foreach (var seedUser in seedUsers)
                {
                    var user = new User
                    {
                        Email = seedUser.Email,
                        UserName = seedUser.UserName,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(seedUser.Password),
                        FirstName = seedUser.FirstName,
                        LastName = seedUser.LastName,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        IsActive = true,
                        UserRoles = seedUser.Roles.Select(r => new UserRole { Role = r }).ToList()
                    };
                    context.Users.Add(user);
                }
                await context.SaveChangesAsync();
            }
        }

        if (File.Exists(recipesJsonPath))
        {
            var recipesJson = await File.ReadAllTextAsync(recipesJsonPath);
            var seedRecipes = JsonSerializer.Deserialize<List<SeedRecipe>>(recipesJson);

            if (seedRecipes != null)
            {
                var users = await context.Users.ToListAsync();

                foreach (var seedRecipe in seedRecipes)
                {
                    var user = users.FirstOrDefault(u => u.Email == seedRecipe.UserEmail);
                    if (user != null)
                    {
                        var recipe = new Recipe
                        {
                            UserId = user.Id,
                            Name = seedRecipe.Name,
                            Description = seedRecipe.Description,
                            Ingredients = seedRecipe.Ingredients,
                            Steps = seedRecipe.Steps,
                            CookingTimeMinutes = seedRecipe.CookingTimeMinutes,
                            ServingSize = seedRecipe.ServingSize,
                            Category = seedRecipe.Category,
                            Tags = seedRecipe.Tags,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        context.Recipes.Add(recipe);
                    }
                }
                await context.SaveChangesAsync();
            }
        }
    }

    private class SeedUser
    {
        public string Email { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public List<string> Roles { get; set; } = new();
    }

    private class SeedRecipe
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public List<string> Ingredients { get; set; } = new();
        public List<string> Steps { get; set; } = new();
        public int CookingTimeMinutes { get; set; }
        public int ServingSize { get; set; }
        public string Category { get; set; } = null!;
        public List<string> Tags { get; set; } = new();
        public string UserEmail { get; set; } = null!;
    }
}
