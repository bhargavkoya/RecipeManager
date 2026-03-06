export interface Recipe {
  id: string;
  userId: string;
  name: string;
  description: string;
  ingredients: string[];
  steps: string[];
  cookingTimeMinutes: number;
  servingSize: number;
  difficulty: number;
  category?: string;
  tags: string[];
  imageUrl?: string;
  averageRating: number;
  ratingCount: number;
  isFavorite: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface PaginatedList<T> {
  items: T[];
  pageNumber: number;
  totalPages: number;
  totalCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
