import React, { useState } from 'react';
import { Heart } from 'lucide-react';
import api from '../services/api';

interface FavoriteButtonProps {
  recipeId: string;
  initialIsFavorite: boolean;
  className?: string;
}

const FavoriteButton: React.FC<FavoriteButtonProps> = ({ 
  recipeId, 
  initialIsFavorite, 
  className = "" 
}) => {
  const [isFavorite, setIsFavorite] = useState(initialIsFavorite);
  const [loading, setLoading] = useState(false);

  const toggleFavorite = async (e: React.MouseEvent) => {
    e.stopPropagation();
    if (loading) return;

    setLoading(true);
    try {
      const response = await api.post(`/favorites/${recipeId}`);
      setIsFavorite(response.data);
    } catch (err) {
      console.error('Failed to toggle favorite', err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <button
      onClick={toggleFavorite}
      disabled={loading}
      className={`p-2 rounded-full transition-all ${
        isFavorite 
          ? 'bg-red-500/20 text-red-500' 
          : 'bg-gray-800/50 text-gray-400 hover:text-white'
      } ${className}`}
    >
      <Heart size={20} className={isFavorite ? 'fill-current' : ''} />
    </button>
  );
};

export default FavoriteButton;
