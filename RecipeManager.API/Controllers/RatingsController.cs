using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Application.Recipes.Commands.RateRecipe;
using System.Security.Claims;

namespace RecipeManager.API.Controllers;

[Authorize]
public class RatingsController : ApiControllerBase
{
    private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
        ?? throw new InvalidOperationException("User ID not found in claims.");

    [HttpPost("{recipeId}")]
    public async Task<ActionResult<double>> RateRecipe(string recipeId, [FromBody] RateRequest request)
    {
        return await Mediator.Send(new RateRecipeCommand(
            CurrentUserId, 
            recipeId, 
            request.Score, 
            request.Comment));
    }

    public record RateRequest(int Score, string? Comment);
}
