using RecipeManager.Domain.Enums;

namespace RecipeManager.Domain.Entities;

public class Recipe
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    
    // Recipe Information
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public List<string> Ingredients { get; set; } = new();
    public List<string> Steps { get; set; } = new();
    
    // Metadata
    public int CookingTimeMinutes { get; set; }
    public int ServingSize { get; set; }
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public double AverageRating { get; set; }
    public int RatingCount { get; set; }
    
    // Version Control
    public int CurrentVersion { get; set; } = 1;
    
    // Audit Trail
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    
    // Tags/Categories (for future expansion)
    public List<string> Tags { get; set; } = new();
    public string? Category { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<RecipeVersion> Versions { get; set; } = new List<RecipeVersion>();
}
