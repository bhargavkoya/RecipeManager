using MediatR;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Entities;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Commands.CreateRecipe;

public record CreateRecipeCommand(
    string UserId,
    string Name,
    string Description,
    List<string> Ingredients,
    List<string> Steps,
    int CookingTimeMinutes,
    int ServingSize,
    string? Category,
    List<string>? Tags,
    string? ImageUrl = null) : IRequest<RecipeDto>;

public class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, RecipeDto>
{
    private readonly IRecipeRepository _recipeRepository;

    public CreateRecipeCommandHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<RecipeDto> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = new Recipe
        {
            UserId = request.UserId,
            Name = request.Name,
            Description = request.Description,
            Ingredients = request.Ingredients,
            Steps = request.Steps,
            CookingTimeMinutes = request.CookingTimeMinutes,
            ServingSize = request.ServingSize,
            Category = request.Category,
            Tags = request.Tags ?? new List<string>(),
            ImageUrl = request.ImageUrl,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _recipeRepository.AddAsync(recipe, cancellationToken);

        return recipe.ToDto();
    }
}
