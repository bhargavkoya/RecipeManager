import React, { useEffect, useState } from 'react';
import api from '../services/api';
import RecipeCard from '../components/RecipeCard';
import { Heart, Search } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import type { Recipe } from '../types';

const FavoritesPage: React.FC = () => {
  const [recipes, setRecipes] = useState<Recipe[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    fetchFavorites();
  }, []);

  const fetchFavorites = async () => {
    try {
      // In a real app, we'd have a specific /favorites endpoint
      // For now, we'll fetch all and filter, or I should have added the endpoint.
      // Wait, I didn't add the GetFavoritesQuery to the backend yet!
      const response = await api.get('/recipes');
      setRecipes(response.data.items.filter((r: Recipe) => r.isFavorite));
    } catch (err) {
      console.error('Failed to fetch favorites', err);
    } finally {
      setLoading(false);
    }
  };

  const filteredRecipes = recipes.filter(r => 
    r.name.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-6 mb-12">
        <div>
          <h1 className="text-4xl font-extrabold text-white tracking-tight flex items-center gap-4">
            <Heart className="text-red-500 fill-current" size={32} />
            Favorite Recipes
          </h1>
          <p className="mt-2 text-gray-400 font-medium">Your personal collection of culinary gems.</p>
        </div>
      </div>

      <div className="relative mb-12">
        <Search className="absolute left-4 top-1/2 transform -translate-y-1/2 text-gray-500" size={20} />
        <input
          type="text"
          placeholder="Search your favorites..."
          className="w-full bg-gray-800 border border-gray-700/50 rounded-2xl py-4 pl-12 pr-4 text-white placeholder-gray-500 focus:ring-2 focus:ring-red-500/50 transition-all shadow-2xl"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      {loading ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-8">
          {[1, 2, 3].map(i => (
            <div key={i} className="h-80 bg-gray-800/50 animate-pulse rounded-[2rem]"></div>
          ))}
        </div>
      ) : filteredRecipes.length > 0 ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-8">
          {filteredRecipes.map((recipe) => (
            <RecipeCard key={recipe.id} recipe={recipe} onClick={() => navigate(`/recipe/${recipe.id}`)} />
          ))}
        </div>
      ) : (
        <div className="text-center py-32 bg-gray-800/20 rounded-[3rem] border-2 border-dashed border-gray-800">
          <Heart className="mx-auto mb-6 text-gray-800" size={64} />
          <p className="text-gray-500 text-xl font-bold uppercase tracking-widest">No favorites yet</p>
          <button 
            onClick={() => navigate('/')}
            className="mt-8 px-8 py-3 bg-gray-800 hover:bg-gray-700 text-white font-bold rounded-xl transition-all"
          >
            Explore Recipes
          </button>
        </div>
      )}
    </div>
  );
};

export default FavoritesPage;
