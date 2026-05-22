import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Plus, Trash2 } from 'lucide-react';
import { createRecipe, uploadImage } from '../services/api';
import FormField from '../components/FormField';
import Button from '../components/Button';
import PageHeader from '../components/PageHeader';
import { getApiErrorMessage } from '../utils/apiError';

export default function CreateRecipePage() {
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [cookingTime, setCookingTime] = useState(30);
  const [servings, setServings] = useState(2);
  const [category, setCategory] = useState('');
  const [ingredients, setIngredients] = useState<string[]>(['']);
  const [steps, setSteps] = useState<string[]>(['']);
  const [imageFile, setImageFile] = useState<File | null>(null);
  const [imagePreview, setImagePreview] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const handleImageChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      setImageFile(file);
      const reader = new FileReader();
      reader.onloadend = () => setImagePreview(reader.result as string);
      reader.readAsDataURL(file);
    }
  };

  const updateList = (
    list: string[],
    setList: (v: string[]) => void,
    index: number,
    value: string
  ) => {
    const next = [...list];
    next[index] = value;
    setList(next);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    try {
      let imageUrl: string | null = null;
      if (imageFile) {
        const uploadRes = await uploadImage(imageFile);
        imageUrl = uploadRes.data.url;
      }

      await createRecipe({
        name,
        description,
        cookingTimeMinutes: cookingTime,
        servingSize: servings,
        category: category || undefined,
        ingredients: ingredients.filter((i) => i.trim() !== ''),
        steps: steps.filter((s) => s.trim() !== ''),
        imageUrl,
      });
      navigate('/');
    } catch (err) {
      setError(getApiErrorMessage(err, 'Failed to create recipe'));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <PageHeader title="New recipe" description="Add a recipe to your collection" />

      <form onSubmit={handleSubmit} className="space-y-6">
        {error && (
          <div className="rounded-md border border-red-800 bg-red-950/50 px-3 py-2 text-sm text-red-300">
            {error}
          </div>
        )}

        <div className="rounded-lg border border-gray-700 bg-gray-800 p-4">
          <label className="block text-sm font-medium text-gray-300">Image (optional)</label>
          <div className="mt-2 flex flex-col gap-4 sm:flex-row sm:items-start">
            <div className="flex h-32 w-full shrink-0 items-center justify-center overflow-hidden rounded-md border border-dashed border-gray-600 bg-gray-900 sm:w-40">
              {imagePreview ? (
                <img src={imagePreview} alt="Preview" className="h-full w-full object-cover" />
              ) : (
                <span className="text-sm text-gray-500">No image</span>
              )}
            </div>
            <input
              type="file"
              accept="image/*"
              onChange={handleImageChange}
              className="block w-full text-sm text-gray-400 file:mr-3 file:rounded-md file:border-0 file:bg-gray-700 file:px-3 file:py-2 file:text-sm file:text-white hover:file:bg-gray-600"
            />
          </div>
        </div>

        <div className="space-y-4 rounded-lg border border-gray-700 bg-gray-800 p-4">
          <FormField label="Name" required value={name} onChange={(e) => setName(e.target.value)} />
          <FormField
            label="Description"
            as="textarea"
            required
            rows={3}
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <FormField
              label="Cooking time (minutes)"
              type="number"
              min={1}
              value={cookingTime}
              onChange={(e) => setCookingTime(parseInt(e.target.value, 10) || 0)}
            />
            <FormField
              label="Servings"
              type="number"
              min={1}
              value={servings}
              onChange={(e) => setServings(parseInt(e.target.value, 10) || 0)}
            />
          </div>
          <FormField
            label="Category"
            placeholder="e.g. Italian, Breakfast"
            value={category}
            onChange={(e) => setCategory(e.target.value)}
          />
        </div>

        <div className="rounded-lg border border-gray-700 bg-gray-800 p-4">
          <div className="mb-3 flex items-center justify-between">
            <h2 className="text-sm font-medium text-white">Ingredients</h2>
            <Button type="button" variant="ghost" onClick={() => setIngredients([...ingredients, ''])}>
              <Plus size={16} /> Add
            </Button>
          </div>
          <div className="space-y-2">
            {ingredients.map((ing, index) => (
              <div key={index} className="flex gap-2">
                <input
                  className="flex-1 rounded-md border border-gray-600 bg-gray-900 px-3 py-2 text-sm text-white focus:border-blue-500 focus:outline-none"
                  value={ing}
                  onChange={(e) => updateList(ingredients, setIngredients, index, e.target.value)}
                  placeholder={`Ingredient ${index + 1}`}
                />
                <button
                  type="button"
                  onClick={() => setIngredients(ingredients.filter((_, i) => i !== index))}
                  className="rounded-md p-2 text-gray-500 hover:text-red-400"
                  aria-label="Remove ingredient"
                >
                  <Trash2 size={16} />
                </button>
              </div>
            ))}
          </div>
        </div>

        <div className="rounded-lg border border-gray-700 bg-gray-800 p-4">
          <div className="mb-3 flex items-center justify-between">
            <h2 className="text-sm font-medium text-white">Steps</h2>
            <Button type="button" variant="ghost" onClick={() => setSteps([...steps, ''])}>
              <Plus size={16} /> Add
            </Button>
          </div>
          <div className="space-y-2">
            {steps.map((step, index) => (
              <div key={index} className="flex gap-2">
                <textarea
                  className="flex-1 rounded-md border border-gray-600 bg-gray-900 px-3 py-2 text-sm text-white focus:border-blue-500 focus:outline-none"
                  value={step}
                  onChange={(e) => updateList(steps, setSteps, index, e.target.value)}
                  placeholder={`Step ${index + 1}`}
                  rows={2}
                />
                <button
                  type="button"
                  onClick={() => setSteps(steps.filter((_, i) => i !== index))}
                  className="rounded-md p-2 text-gray-500 hover:text-red-400"
                  aria-label="Remove step"
                >
                  <Trash2 size={16} />
                </button>
              </div>
            ))}
          </div>
        </div>

        <div className="flex justify-end gap-3">
          <Button type="button" variant="secondary" onClick={() => navigate('/')}>
            Cancel
          </Button>
          <Button type="submit" disabled={loading}>
            {loading ? 'Saving...' : 'Save recipe'}
          </Button>
        </div>
      </form>
    </div>
  );
}
