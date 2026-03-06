namespace RecipeManager.Infrastructure.Auth;

public class GoogleSettings
{
    public const string SectionName = "GoogleSettings";
    public string ClientId { get; init; } = null!;
    public string ClientSecret { get; init; } = null!;
}
