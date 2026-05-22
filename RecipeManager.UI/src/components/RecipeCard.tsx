import { Clock, Users } from 'lucide-react';
import FavoriteButton from './FavoriteButton';
import RatingStars from './RatingStars';
import type { Recipe } from '../types';

interface RecipeCardProps {
  recipe: Recipe;
  onClick: () => void;
}

export default function RecipeCard({ recipe, onClick }: RecipeCardProps) {
  return (
    <article
      onClick={onClick}
      className="flex cursor-pointer flex-col overflow-hidden rounded-lg border border-gray-700 bg-gray-800 transition-colors hover:border-gray-600"
    >
      <div className="relative h-40 bg-gray-900">
        {recipe.imageUrl ? (
          <img src={recipe.imageUrl} alt={recipe.name} className="h-full w-full object-cover" />
        ) : (
          <div className="flex h-full items-center justify-center text-2xl font-medium text-gray-600">
            {recipe.name.slice(0, 2).toUpperCase()}
          </div>
        )}
        <div className="absolute right-2 top-2" onClick={(e) => e.stopPropagation()}>
          <FavoriteButton recipeId={recipe.id} initialIsFavorite={recipe.isFavorite} />
        </div>
      </div>

      <div className="flex flex-1 flex-col p-4">
        <div className="mb-2 flex items-center justify-between gap-2">
          <RatingStars rating={recipe.averageRating} size={14} />
          <span className="text-xs text-gray-500">{recipe.ratingCount} ratings</span>
        </div>
        <h3 className="line-clamp-1 font-medium text-white">{recipe.name}</h3>
        <p className="mt-1 line-clamp-2 flex-1 text-sm text-gray-400">{recipe.description}</p>
        <div className="mt-3 flex items-center gap-4 border-t border-gray-700 pt-3 text-xs text-gray-500">
          <span className="flex items-center gap-1">
            <Clock size={14} />
            {recipe.cookingTimeMinutes} min
          </span>
          <span className="flex items-center gap-1">
            <Users size={14} />
            {recipe.servingSize} servings
          </span>
          {recipe.category && <span className="ml-auto text-gray-400">{recipe.category}</span>}
        </div>
      </div>
    </article>
  );
}
