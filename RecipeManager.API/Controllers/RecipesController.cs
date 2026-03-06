using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Application.Dtos;
using RecipeManager.Application.Recipes.Commands.CreateRecipe;
using RecipeManager.Application.Recipes.Commands.DeleteRecipe;
using RecipeManager.Application.Recipes.Commands.UpdateRecipe;
using RecipeManager.Application.Recipes.Queries.GetRecipeById;
using RecipeManager.Application.Recipes.Queries.GetRecipes;
using RecipeManager.Application.Recipes.Queries.SearchRecipes;
using System.Security.Claims;

namespace RecipeManager.API.Controllers;

[Authorize]
public class RecipesController : ApiControllerBase
{
    private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
        ?? throw new InvalidOperationException("User ID not found in claims.");

    [HttpGet]
    public async Task<ActionResult<PaginatedList<RecipeDto>>> GetRecipes(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10, 
        [FromQuery] string? sortBy = null)
    {
        return await Mediator.Send(new GetRecipesQuery(CurrentUserId, page, pageSize, sortBy));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RecipeDto>> GetRecipe(string id)
    {
        var recipe = await Mediator.Send(new GetRecipeByIdQuery(id, CurrentUserId));

        if (recipe == null)
        {
            return NotFound();
        }

        return recipe;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<RecipeDto>>> SearchRecipes([FromQuery] string q)
    {
        return await Mediator.Send(new SearchRecipesQuery(CurrentUserId, q));
    }

    [HttpPost]
    public async Task<ActionResult<RecipeDto>> Create(CreateRecipeCommand command)
    {
        var recipe = await Mediator.Send(command with { UserId = CurrentUserId });

        return CreatedAtAction(nameof(GetRecipe), new { id = recipe.Id }, recipe);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RecipeDto>> Update(string id, UpdateRecipeCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        var recipe = await Mediator.Send(command with { UserId = CurrentUserId });

        if (recipe == null)
        {
            return NotFound();
        }

        return Ok(recipe);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var result = await Mediator.Send(new DeleteRecipeCommand(id, CurrentUserId));

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}
