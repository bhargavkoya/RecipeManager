using MediatR;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Application.Common.Interfaces;
using RecipeManager.Domain.Entities;

namespace RecipeManager.Application.Recipes.Commands.ToggleFavorite;

public record ToggleFavoriteCommand(string UserId, string RecipeId) : IRequest<bool>;

public class ToggleFavoriteCommandHandler : IRequestHandler<ToggleFavoriteCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public ToggleFavoriteCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(ToggleFavoriteCommand request, CancellationToken cancellationToken)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == request.UserId && f.RecipeId == request.RecipeId, cancellationToken);

        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync(cancellationToken);
            return false; // Unfavorited
        }

        var newFavorite = new Favorite
        {
            UserId = request.UserId,
            RecipeId = request.RecipeId
        };

        _context.Favorites.Add(newFavorite);
        await _context.SaveChangesAsync(cancellationToken);
        return true; // Favorited
    }
}
