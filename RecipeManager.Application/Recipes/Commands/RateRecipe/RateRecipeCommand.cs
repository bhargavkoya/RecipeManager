using MediatR;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Domain.Entities;

namespace RecipeManager.Application.Recipes.Commands.RateRecipe;

public record RateRecipeCommand(
    string UserId, 
    string RecipeId, 
    int Score, 
    string? Comment) : IRequest<double>;

public class RateRecipeCommandHandler : IRequestHandler<RateRecipeCommand, double>
{
    private readonly IApplicationDbContext _context;

    public RateRecipeCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<double> Handle(RateRecipeCommand request, CancellationToken cancellationToken)
    {
        var rating = await _context.Ratings
            .FirstOrDefaultAsync(r => r.UserId == request.UserId && r.RecipeId == request.RecipeId, cancellationToken);

        if (rating != null)
        {
            rating.Score = request.Score;
            rating.Comment = request.Comment;
            rating.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            rating = new Rating
            {
                UserId = request.UserId,
                RecipeId = request.RecipeId,
                Score = request.Score,
                Comment = request.Comment
            };
            _context.Ratings.Add(rating);
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Update Average Rating on Recipe
        var recipe = await _context.Recipes
            .FirstOrDefaultAsync(r => r.Id == request.RecipeId, cancellationToken);

        if (recipe != null)
        {
            var ratings = await _context.Ratings
                .Where(r => r.RecipeId == request.RecipeId)
                .ToListAsync(cancellationToken);

            recipe.AverageRating = ratings.Average(r => r.Score);
            recipe.RatingCount = ratings.Count;
            
            await _context.SaveChangesAsync(cancellationToken);
        }

        return recipe?.AverageRating ?? 0;
    }
}
