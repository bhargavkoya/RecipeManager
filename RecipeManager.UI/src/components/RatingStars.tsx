import React from 'react';
import { Star } from 'lucide-react';

interface RatingStarsProps {
  rating: number;
  max?: number;
  size?: number;
  className?: string;
  onRate?: (score: number) => void;
}

const RatingStars: React.FC<RatingStarsProps> = ({ 
  rating, 
  max = 5, 
  size = 18, 
  className = "", 
  onRate 
}) => {
  return (
    <div className={`flex items-center gap-1 ${className}`}>
      {[...Array(max)].map((_, i) => {
        const starValue = i + 1;
        const isFilled = starValue <= rating;
        
        return (
          <Star
            key={i}
            size={size}
            className={`${isFilled ? 'fill-yellow-400 text-yellow-400' : 'text-gray-600'} ${onRate ? 'cursor-pointer hover:scale-110 transition-transform' : ''}`}
            onClick={() => onRate && onRate(starValue)}
          />
        );
      })}
    </div>
  );
};

export default RatingStars;
