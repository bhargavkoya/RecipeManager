import axios from 'axios';
import type { PaginatedList, Recipe } from '../types';
import type { User } from '../context/AuthContext';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'https://localhost/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export interface AuthResponse {
  token: string;
  user: User;
}

export interface CreateRecipePayload {
  name: string;
  description: string;
  cookingTimeMinutes: number;
  servingSize: number;
  category?: string;
  ingredients: string[];
  steps: string[];
  imageUrl?: string | null;
}

export const externalLogin = (provider: string, idToken: string) =>
  api.post<AuthResponse>('/auth/external-login', { provider, idToken });

export const exchangeGitHubCode = (code: string, redirectUri: string) =>
  api.post<AuthResponse>('/auth/github/exchange', { code, redirectUri });

export const getRecipes = (page = 1, pageSize = 12, sortBy?: string) =>
  api.get<PaginatedList<Recipe>>('/recipes', { params: { page, pageSize, sortBy } });

export const searchRecipes = (q: string) =>
  api.get<Recipe[]>('/recipes/search', { params: { q } });

export const getRecipe = (id: string) => api.get<Recipe>(`/recipes/${id}`);

export const createRecipe = (payload: CreateRecipePayload) =>
  api.post<Recipe>('/recipes', payload);

export const uploadImage = (file: File) => {
  const formData = new FormData();
  formData.append('file', file);
  return api.post<{ url: string }>('/media/upload', formData, {
    headers: { 'Content-Type': 'multipart/form-data' },
  });
};

export const toggleFavorite = (recipeId: string) =>
  api.post<boolean>(`/favorites/${recipeId}`);

export const rateRecipe = (recipeId: string, score: number, comment?: string) =>
  api.post<number>(`/ratings/${recipeId}`, { score, comment });

export default api;
