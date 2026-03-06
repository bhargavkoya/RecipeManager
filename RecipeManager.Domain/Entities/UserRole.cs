namespace RecipeManager.Domain.Entities;

public class UserRole
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // "admin", "user"
    
    public User User { get; set; } = null!;
}
