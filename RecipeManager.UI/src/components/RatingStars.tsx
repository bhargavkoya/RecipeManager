import { Star } from 'lucide-react';

interface RatingStarsProps {
  rating: number;
  max?: number;
  size?: number;
  className?: string;
  onRate?: (score: number) => void;
}

export default function RatingStars({
  rating,
  max = 5,
  size = 18,
  className = '',
  onRate,
}: RatingStarsProps) {
  return (
    <div className={`flex items-center gap-0.5 ${className}`}>
      {[...Array(max)].map((_, i) => {
        const starValue = i + 1;
        const isFilled = starValue <= Math.round(rating);

        return (
          <button
            key={i}
            type="button"
            disabled={!onRate}
            onClick={() => onRate?.(starValue)}
            className={onRate ? 'cursor-pointer hover:opacity-80' : 'cursor-default'}
            aria-label={onRate ? `Rate ${starValue} stars` : undefined}
          >
            <Star
              size={size}
              className={isFilled ? 'fill-amber-400 text-amber-400' : 'text-gray-600'}
            />
          </button>
        );
      })}
    </div>
  );
}
