import { Clock, Users, ChevronRight } from 'lucide-react';
import FavoriteButton from './FavoriteButton';
import RatingStars from './RatingStars';
import type { Recipe } from '../types';

interface RecipeCardProps {
  recipe: Recipe;
  onClick: () => void;
}

const RecipeCard: React.FC<RecipeCardProps> = ({ recipe, onClick }) => {
  return (
    <div 
      onClick={onClick}
      className="bg-gray-800 rounded-2xl overflow-hidden shadow-lg hover:shadow-2xl transition-all duration-300 cursor-pointer border border-gray-700/50 hover:border-blue-500/50 group flex flex-col h-full"
    >
      <div className="relative h-48 overflow-hidden bg-gray-900">
        {recipe.imageUrl ? (
          <img 
            src={recipe.imageUrl} 
            alt={recipe.name} 
            className="w-full h-full object-cover group-hover:scale-110 transition-transform duration-500"
          />
        ) : (
          <div className="w-full h-full flex items-center justify-center text-gray-700 uppercase font-black text-4xl">
            {recipe.name.substring(0, 2)}
          </div>
        )}
        <div className="absolute top-3 right-3">
          <FavoriteButton recipeId={recipe.id} initialIsFavorite={recipe.isFavorite} />
        </div>
        <div className="absolute bottom-3 left-3 px-2 py-1 bg-black/60 backdrop-blur-md rounded text-[10px] font-bold text-white uppercase tracking-widest border border-white/10">
          {recipe.category || 'General'}
        </div>
      </div>

      <div className="p-6 flex flex-col flex-grow">
        <div className="flex justify-between items-center mb-3">
          <RatingStars rating={recipe.averageRating} size={14} />
          <span className="text-[10px] text-gray-500 font-bold uppercase tracking-tighter">
            {recipe.ratingCount} Ratings
          </span>
        </div>

        <h3 className="text-xl font-bold text-white mb-2 group-hover:text-blue-400 transition-colors line-clamp-1 uppercase tracking-tight">
          {recipe.name}
        </h3>
        <p className="text-gray-400 text-sm line-clamp-2 mb-6 flex-grow">
          {recipe.description}
        </p>

        <div className="flex items-center justify-between text-gray-500 text-xs pt-4 border-t border-gray-700/50">
          <div className="flex items-center gap-4">
            <div className="flex items-center gap-1.5">
              <Clock size={14} className="text-blue-400" />
              <span className="font-medium text-gray-300">{recipe.cookingTimeMinutes}m</span>
            </div>
            <div className="flex items-center gap-1.5">
              <Users size={14} className="text-green-400" />
              <span className="font-medium text-gray-300">{recipe.servingSize}</span>
            </div>
          </div>
          <ChevronRight size={18} className="text-gray-600 group-hover:text-blue-400 transform group-hover:translate-x-1 transition-all" />
        </div>
      </div>
    </div>
  );
};

export default RecipeCard;
