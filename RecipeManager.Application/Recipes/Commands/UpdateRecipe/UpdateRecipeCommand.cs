using MediatR;
using RecipeManager.Application.Common.Mappings;
using RecipeManager.Application.Dtos;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Commands.UpdateRecipe;

public record UpdateRecipeCommand(
    string Id,
    string UserId,
    string Name,
    string Description,
    List<string> Ingredients,
    List<string> Steps,
    int CookingTimeMinutes,
    int ServingSize,
    string? Category,
    List<string>? Tags) : IRequest<RecipeDto?>;

public class UpdateRecipeCommandHandler : IRequestHandler<UpdateRecipeCommand, RecipeDto?>
{
    private readonly IRecipeRepository _recipeRepository;

    public UpdateRecipeCommandHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<RecipeDto?> Handle(UpdateRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.Id, request.UserId, cancellationToken);

        if (recipe == null)
        {
            return null;
        }

        recipe.Name = request.Name;
        recipe.Description = request.Description;
        recipe.Ingredients = request.Ingredients;
        recipe.Steps = request.Steps;
        recipe.CookingTimeMinutes = request.CookingTimeMinutes;
        recipe.ServingSize = request.ServingSize;
        recipe.Category = request.Category;
        recipe.Tags = request.Tags ?? new List<string>();
        recipe.UpdatedAt = DateTime.UtcNow;

        await _recipeRepository.UpdateAsync(recipe, cancellationToken);

        return recipe.ToDto();
    }
}
