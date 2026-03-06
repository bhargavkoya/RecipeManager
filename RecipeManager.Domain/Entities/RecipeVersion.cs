namespace RecipeManager.Domain.Entities;

public class RecipeVersion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string RecipeId { get; set; } = string.Empty;
    public int VersionNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Ingredients { get; set; } = new();
    public List<string> Steps { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ChangeNotes { get; set; }
    
    public Recipe Recipe { get; set; } = null!;
}
