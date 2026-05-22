import { useCallback, useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { ArrowLeft, Clock, Users } from 'lucide-react';
import { getRecipe, rateRecipe } from '../services/api';
import type { Recipe } from '../types';
import FavoriteButton from '../components/FavoriteButton';
import RatingStars from '../components/RatingStars';
import Button from '../components/Button';
import Spinner from '../components/Spinner';
import { getApiErrorMessage } from '../utils/apiError';

export default function RecipeDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [recipe, setRecipe] = useState<Recipe | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [ratingError, setRatingError] = useState('');
  const navigate = useNavigate();

  const fetchRecipe = useCallback(async () => {
    if (!id) return;
    setLoading(true);
    setError('');
    try {
      const response = await getRecipe(id);
      setRecipe(response.data);
    } catch (err) {
      setError(getApiErrorMessage(err, 'Recipe not found'));
      setRecipe(null);
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => {
    fetchRecipe();
  }, [fetchRecipe]);

  const handleRate = async (score: number) => {
    if (!id) return;
    setRatingError('');
    try {
      await rateRecipe(id, score);
      await fetchRecipe();
    } catch (err) {
      setRatingError(getApiErrorMessage(err, 'Failed to submit rating'));
    }
  };

  if (loading) return <Spinner />;
  if (error || !recipe) {
    return (
      <div>
        <Button variant="ghost" onClick={() => navigate('/')} className="mb-4">
          <ArrowLeft size={16} /> Back
        </Button>
        <p className="text-red-400">{error || 'Recipe not found'}</p>
      </div>
    );
  }

  return (
    <div>
      <Button variant="ghost" onClick={() => navigate('/')} className="mb-4">
        <ArrowLeft size={16} /> Back to recipes
      </Button>

      <div className="grid gap-8 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <div className="overflow-hidden rounded-lg border border-gray-700 bg-gray-800">
            <div className="relative h-56 bg-gray-900 sm:h-72">
              {recipe.imageUrl ? (
                <img src={recipe.imageUrl} alt={recipe.name} className="h-full w-full object-cover" />
              ) : (
                <div className="flex h-full items-center justify-center text-4xl text-gray-600">
                  {recipe.name.slice(0, 2).toUpperCase()}
                </div>
              )}
              <div className="absolute right-3 top-3">
                <FavoriteButton recipeId={recipe.id} initialIsFavorite={recipe.isFavorite} />
              </div>
            </div>

            <div className="p-6">
              <div className="flex flex-wrap items-center gap-3 text-sm text-gray-400">
                {recipe.category && (
                  <span className="rounded-md bg-gray-700 px-2 py-0.5">{recipe.category}</span>
                )}
                <span className="flex items-center gap-1">
                  <Clock size={14} />
                  {recipe.cookingTimeMinutes} min
                </span>
                <span className="flex items-center gap-1">
                  <Users size={14} />
                  {recipe.servingSize} servings
                </span>
              </div>

              <h1 className="mt-3 text-2xl font-semibold text-white">{recipe.name}</h1>
              <p className="mt-3 text-gray-300">{recipe.description}</p>

              <section className="mt-8">
                <h2 className="text-lg font-medium text-white">Ingredients</h2>
                <ul className="mt-3 list-inside list-disc space-y-1 text-gray-300">
                  {recipe.ingredients.map((ing, i) => (
                    <li key={i}>{ing}</li>
                  ))}
                </ul>
              </section>

              <section className="mt-8">
                <h2 className="text-lg font-medium text-white">Instructions</h2>
                <ol className="mt-3 list-decimal space-y-3 pl-5 text-gray-300">
                  {recipe.steps.map((step, i) => (
                    <li key={i}>{step}</li>
                  ))}
                </ol>
              </section>
            </div>
          </div>
        </div>

        <aside>
          <div className="rounded-lg border border-gray-700 bg-gray-800 p-4">
            <h2 className="text-sm font-medium text-white">Rate this recipe</h2>
            <p className="mt-1 text-sm text-gray-400">
              Average: {recipe.averageRating.toFixed(1)} ({recipe.ratingCount} ratings)
            </p>
            <div className="mt-4">
              <RatingStars rating={recipe.averageRating} size={24} onRate={handleRate} />
            </div>
            {ratingError && (
              <p className="mt-2 text-sm text-red-400">{ratingError}</p>
            )}
          </div>
        </aside>
      </div>
    </div>
  );
}
