import { useEffect, useState } from 'react';
import { Heart } from 'lucide-react';
import { toggleFavorite } from '../services/api';

interface FavoriteButtonProps {
  recipeId: string;
  initialIsFavorite: boolean;
  className?: string;
}

export default function FavoriteButton({
  recipeId,
  initialIsFavorite,
  className = '',
}: FavoriteButtonProps) {
  const [isFavorite, setIsFavorite] = useState(initialIsFavorite);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    setIsFavorite(initialIsFavorite);
  }, [initialIsFavorite]);

  const handleToggle = async (e: React.MouseEvent) => {
    e.stopPropagation();
    if (loading) return;

    setLoading(true);
    try {
      const response = await toggleFavorite(recipeId);
      setIsFavorite(response.data);
    } catch {
      // keep previous state on error
    } finally {
      setLoading(false);
    }
  };

  return (
    <button
      type="button"
      onClick={handleToggle}
      disabled={loading}
      aria-label={isFavorite ? 'Remove from favorites' : 'Add to favorites'}
      className={`rounded-md p-1.5 transition-colors ${
        isFavorite ? 'text-red-400' : 'text-gray-400 hover:text-red-400'
      } ${className}`}
    >
      <Heart size={18} className={isFavorite ? 'fill-current' : ''} />
    </button>
  );
}
