using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Application.Recipes.Commands.ToggleFavorite;
using System.Security.Claims;

namespace RecipeManager.API.Controllers;

[Authorize]
public class FavoritesController : ApiControllerBase
{
    private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
        ?? throw new InvalidOperationException("User ID not found in claims.");

    [HttpPost("{recipeId}")]
    public async Task<ActionResult<bool>> ToggleFavorite(string recipeId)
    {
        return await Mediator.Send(new ToggleFavoriteCommand(CurrentUserId, recipeId));
    }
}
