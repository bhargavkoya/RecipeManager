import { useCallback, useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Plus, Search } from 'lucide-react';
import { getRecipes, searchRecipes } from '../services/api';
import type { Recipe } from '../types';
import RecipeCard from '../components/RecipeCard';
import PageHeader from '../components/PageHeader';
import Button from '../components/Button';
import EmptyState from '../components/EmptyState';
import Spinner from '../components/Spinner';
import { getApiErrorMessage } from '../utils/apiError';

export default function RecipeListPage() {
  const [recipes, setRecipes] = useState<Recipe[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const navigate = useNavigate();

  const fetchRecipes = useCallback(async (query: string, pageNum: number) => {
    setLoading(true);
    setError('');
    try {
      if (query.trim()) {
        const response = await searchRecipes(query.trim());
        setRecipes(response.data);
        setTotalPages(1);
      } else {
        const response = await getRecipes(pageNum, 12);
        setRecipes(response.data.items);
        setTotalPages(response.data.totalPages);
      }
    } catch (err) {
      setError(getApiErrorMessage(err, 'Failed to load recipes'));
      setRecipes([]);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    const timer = setTimeout(() => {
      fetchRecipes(search, page);
    }, 300);
    return () => clearTimeout(timer);
  }, [search, page, fetchRecipes]);

  useEffect(() => {
    setPage(1);
  }, [search]);

  return (
    <div>
      <PageHeader
        title="Recipes"
        description="Browse and manage your recipes"
        action={
          <Link to="/create">
            <Button>
              <Plus size={16} />
              New recipe
            </Button>
          </Link>
        }
      />

      <div className="relative mb-6">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500" size={18} />
        <input
          type="text"
          placeholder="Search recipes..."
          className="w-full rounded-md border border-gray-700 bg-gray-800 py-2.5 pl-10 pr-4 text-sm text-white placeholder-gray-500 focus:border-blue-500 focus:outline-none focus:ring-1 focus:ring-blue-500"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>

      {error && (
        <div className="mb-4 rounded-md border border-red-800 bg-red-950/50 px-3 py-2 text-sm text-red-300">
          {error}
        </div>
      )}

      {loading ? (
        <Spinner />
      ) : recipes.length > 0 ? (
        <>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {recipes.map((recipe) => (
              <RecipeCard
                key={recipe.id}
                recipe={recipe}
                onClick={() => navigate(`/recipe/${recipe.id}`)}
              />
            ))}
          </div>
          {!search.trim() && totalPages > 1 && (
            <div className="mt-6 flex items-center justify-center gap-4">
              <Button
                variant="secondary"
                disabled={page <= 1}
                onClick={() => setPage((p) => p - 1)}
              >
                Previous
              </Button>
              <span className="text-sm text-gray-400">
                Page {page} of {totalPages}
              </span>
              <Button
                variant="secondary"
                disabled={page >= totalPages}
                onClick={() => setPage((p) => p + 1)}
              >
                Next
              </Button>
            </div>
          )}
        </>
      ) : (
        <EmptyState
          title="No recipes found"
          description={search ? 'Try a different search term' : 'Create your first recipe to get started'}
          action={
            !search ? (
              <Link to="/create">
                <Button>New recipe</Button>
              </Link>
            ) : undefined
          }
        />
      )}
    </div>
  );
}
