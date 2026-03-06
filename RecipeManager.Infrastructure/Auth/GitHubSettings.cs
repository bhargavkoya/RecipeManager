namespace RecipeManager.Infrastructure.Auth;

public class GitHubSettings
{
    public const string SectionName = "GitHubSettings";
    public string ClientId { get; init; } = null!;
    public string ClientSecret { get; init; } = null!;
}
