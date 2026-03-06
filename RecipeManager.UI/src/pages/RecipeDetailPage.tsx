import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../services/api';
import { ArrowLeft, Clock, Users, Utensils, MessageSquare } from 'lucide-react';
import FavoriteButton from '../components/FavoriteButton';
import RatingStars from '../components/RatingStars';
import type { Recipe } from '../types';

const RecipeDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const [recipe, setRecipe] = useState<Recipe | null>(null);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    fetchRecipe();
  }, [id]);

  const fetchRecipe = async () => {
    try {
      const response = await api.get(`/recipes/${id}`);
      setRecipe(response.data);
    } catch (err) {
      console.error('Failed to fetch recipe', err);
    } finally {
      setLoading(false);
    }
  };

  const handleRate = async (score: number) => {
    if (!id) return;
    try {
      const response = await api.post(`/ratings/${id}`, { score });
      if (recipe) {
        setRecipe({ 
          ...recipe, 
          averageRating: response.data,
          ratingCount: recipe.ratingCount + 1 // Simplified update
        });
      }
    } catch (err) {
      console.error('Failed to rate recipe', err);
    }
  };

  if (loading) return <div className="min-h-screen bg-gray-900 flex items-center justify-center text-white">Loading...</div>;
  if (!recipe) return <div className="min-h-screen bg-gray-900 flex items-center justify-center text-white">Recipe not found</div>;

  return (
    <div className="max-w-5xl mx-auto px-4 py-12">
      <button 
        onClick={() => navigate('/')}
        className="flex items-center gap-2 text-gray-400 hover:text-white mb-8 transition-colors group"
      >
        <ArrowLeft size={20} className="group-hover:-translate-x-1 transition-transform" />
        Back to Dashboard
      </button>

      <div className="bg-gray-800 rounded-[2.5rem] overflow-hidden shadow-2xl border border-gray-700/50">
        <div className="relative h-[400px]">
          {recipe.imageUrl ? (
            <img src={recipe.imageUrl} alt={recipe.name} className="w-full h-full object-cover" />
          ) : (
            <div className="w-full h-full bg-gradient-to-br from-gray-800 to-gray-900 flex items-center justify-center text-gray-700 font-black text-6xl uppercase tracking-widest">
              {recipe.name.substring(0, 2)}
            </div>
          )}
          <div className="absolute inset-0 bg-gradient-to-t from-gray-900/80 via-transparent to-transparent"></div>
          <div className="absolute top-8 right-8 scale-150">
            <FavoriteButton recipeId={recipe.id} initialIsFavorite={recipe.isFavorite} />
          </div>
          <div className="absolute bottom-8 left-8 right-8">
            <div className="flex items-center gap-3 mb-4">
              <span className="px-4 py-1 bg-blue-600 text-white text-xs font-black rounded-full uppercase tracking-widest">
                {recipe.category || 'General'}
              </span>
              <RatingStars rating={recipe.averageRating} />
              <span className="text-gray-400 text-xs font-bold uppercase tracking-tight">
                {recipe.ratingCount} Ratings
              </span>
            </div>
            <h1 className="text-5xl font-black text-white uppercase tracking-tighter leading-none">
              {recipe.name}
            </h1>
          </div>
        </div>

        <div className="p-8 md:p-14">
          <div className="flex flex-col md:flex-row gap-12">
            <div className="flex-grow">
              <p className="text-xl text-gray-400 leading-relaxed mb-12 italic">
                "{recipe.description}"
              </p>

              <div className="grid grid-cols-3 gap-8 p-8 bg-gray-900/50 rounded-3xl border border-gray-700/50 mb-12">
                <div className="text-center">
                  <Clock className="text-blue-500 mx-auto mb-3" size={28} />
                  <div className="text-2xl font-black text-white">{recipe.cookingTimeMinutes}m</div>
                  <div className="text-[10px] text-gray-500 font-bold uppercase tracking-widest">Minutes</div>
                </div>
                <div className="text-center">
                  <Users className="text-green-500 mx-auto mb-3" size={28} />
                  <div className="text-2xl font-black text-white">{recipe.servingSize}</div>
                  <div className="text-[10px] text-gray-500 font-bold uppercase tracking-widest">Servings</div>
                </div>
                <div className="text-center">
                  <Utensils className="text-purple-500 mx-auto mb-3" size={28} />
                  <div className="text-2xl font-black text-white">{recipe.difficulty}</div>
                  <div className="text-[10px] text-gray-500 font-bold uppercase tracking-widest">Difficulty</div>
                </div>
              </div>

              <div className="space-y-16">
                <section>
                  <h3 className="flex items-center gap-4 text-3xl font-black text-white mb-8 group uppercase tracking-tight">
                    <span className="w-2 h-8 bg-blue-600 rounded-full"></span>
                    Ingredients
                  </h3>
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    {recipe.ingredients.map((ing, i) => (
                      <div key={i} className="flex items-center gap-4 text-gray-300 bg-gray-900/30 p-5 rounded-2xl border border-gray-700/30 hover:border-blue-500/30 transition-colors">
                        <div className="w-2 h-2 rounded-full bg-blue-500 shadow-[0_0_10px_rgba(59,130,246,0.5)]"></div>
                        <span className="font-medium">{ing}</span>
                      </div>
                    ))}
                  </div>
                </section>

                <section>
                  <h3 className="flex items-center gap-4 text-3xl font-black text-white mb-8 uppercase tracking-tight">
                    <span className="w-2 h-8 bg-green-600 rounded-full"></span>
                    Instructions
                  </h3>
                  <div className="space-y-8">
                    {recipe.steps.map((step, i) => (
                      <div key={i} className="flex gap-8 group">
                        <span className="flex-shrink-0 w-12 h-12 flex items-center justify-center bg-gray-900 text-white font-black rounded-2xl text-xl border border-gray-700 group-hover:bg-blue-600 group-hover:border-blue-500 transition-all duration-300 shadow-xl">
                          {i + 1}
                        </span>
                        <p className="text-gray-300 text-lg pt-2 leading-relaxed font-medium">
                          {step}
                        </p>
                      </div>
                    ))}
                  </div>
                </section>
              </div>
            </div>

            <aside className="md:w-72">
               <div className="bg-gray-900/80 p-6 rounded-[2rem] border border-gray-700 sticky top-12">
                  <h4 className="text-white font-black uppercase text-sm mb-6 flex items-center gap-2">
                    <MessageSquare size={16} className="text-blue-400" />
                    Rate this Recipe
                  </h4>
                  <p className="text-gray-500 text-xs mb-6 font-medium">How was your experience? Your feedback helps the community!</p>
                  <RatingStars rating={0} size={24} className="justify-center mb-8" onRate={handleRate} />
                  <div className="pt-6 border-t border-gray-800 text-center">
                    <div className="text-2xl font-black text-white mb-1">{recipe.averageRating.toFixed(1)}</div>
                    <div className="text-[10px] text-gray-500 font-bold uppercase tracking-widest">Average Score</div>
                  </div>
               </div>
            </aside>
          </div>
        </div>
      </div>
    </div>
  );
};

export default RecipeDetailPage;
