using MediatR;
using RecipeManager.Domain.Interfaces;

namespace RecipeManager.Application.Recipes.Commands.DeleteRecipe;

public record DeleteRecipeCommand(string Id, string UserId) : IRequest<bool>;

public class DeleteRecipeCommandHandler : IRequestHandler<DeleteRecipeCommand, bool>
{
    private readonly IRecipeRepository _recipeRepository;

    public DeleteRecipeCommandHandler(IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<bool> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.Id, request.UserId, cancellationToken);

        if (recipe == null)
        {
            return false;
        }

        await _recipeRepository.DeleteAsync(recipe, cancellationToken);

        return true;
    }
}
