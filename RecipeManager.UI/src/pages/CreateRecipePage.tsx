import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../services/api';
import { Save, X, Plus, Trash2 } from 'lucide-react';

const CreateRecipePage: React.FC = () => {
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
      reader.onloadend = () => {
        setImagePreview(reader.result as string);
      };
      reader.readAsDataURL(file);
    }
  };

  const handleAddIngredient = () => setIngredients([...ingredients, '']);
  const handleRemoveIngredient = (index: number) => setIngredients(ingredients.filter((_, i) => i !== index));
  const handleIngredientChange = (index: number, value: string) => {
    const newIngredients = [...ingredients];
    newIngredients[index] = value;
    setIngredients(newIngredients);
  };

  const handleAddStep = () => setSteps([...steps, '']);
  const handleRemoveStep = (index: number) => setSteps(steps.filter((_, i) => i !== index));
  const handleStepChange = (index: number, value: string) => {
    const newSteps = [...steps];
    newSteps[index] = value;
    setSteps(newSteps);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    try {
      let imageUrl = null;
      if (imageFile) {
        const formData = new FormData();
        formData.append('file', imageFile);
        const uploadRes = await api.post('/media/upload', formData, {
          headers: { 'Content-Type': 'multipart/form-data' }
        });
        imageUrl = uploadRes.data.url;
      }

      await api.post('/recipes', {
        name,
        description,
        cookingTimeMinutes: cookingTime,
        servingSize: servings,
        category,
        ingredients: ingredients.filter(i => i.trim() !== ''),
        steps: steps.filter(s => s.trim() !== ''),
        imageUrl
      });
      navigate('/');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create recipe');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-4xl mx-auto px-4 py-12">
      <div className="flex items-center justify-between mb-8">
        <h1 className="text-3xl font-bold text-white">Create New Recipe</h1>
        <button onClick={() => navigate('/')} className="p-2 text-gray-400 hover:text-white">
          <X size={24} />
        </button>
      </div>

      <form onSubmit={handleSubmit} className="space-y-8 bg-gray-800 p-8 rounded-2xl shadow-xl border border-gray-700">
        {error && <div className="bg-red-500/10 border border-red-500 text-red-500 p-4 rounded-lg">{error}</div>}

        <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
          <div className="md:col-span-2">
            <label className="block text-sm font-black text-gray-400 mb-4 uppercase tracking-widest">Recipe Image</label>
            <div className="flex flex-col md:flex-row gap-6 items-center">
              <div className="w-full md:w-64 h-48 bg-gray-900 rounded-[2rem] border-2 border-dashed border-gray-700 overflow-hidden flex items-center justify-center group relative">
                {imagePreview ? (
                  <img src={imagePreview} alt="Preview" className="w-full h-full object-cover" />
                ) : (
                  <div className="text-gray-600 text-center p-4">
                    <Plus className="mx-auto mb-2 opacity-20" size={32} />
                    <span className="text-[10px] font-bold uppercase tracking-widest">Preview</span>
                  </div>
                )}
              </div>
              <div className="flex-1 w-full">
                <input
                  type="file"
                  accept="image/*"
                  onChange={handleImageChange}
                  className="block w-full text-sm text-gray-400 file:mr-4 file:py-3 file:px-6 file:rounded-xl file:border-0 file:text-sm file:font-black file:bg-blue-600 file:text-white hover:file:bg-blue-700 transition-all cursor-pointer"
                />
                <p className="mt-4 text-[10px] text-gray-500 font-medium uppercase tracking-widest">JPG, PNG or WEBP. Max 5MB.</p>
              </div>
            </div>
          </div>

          <div className="md:col-span-2">
            <label className="block text-sm font-medium text-gray-400 mb-2">Recipe Name</label>
            <input
              type="text"
              required
              className="w-full bg-gray-700 border-none rounded-lg p-3 text-white focus:ring-2 focus:ring-blue-500"
              value={name}
              onChange={(e) => setName(e.target.value)}
            />
          </div>
          <div className="md:col-span-2">
            <label className="block text-sm font-medium text-gray-400 mb-2">Description</label>
            <textarea
              required
              rows={3}
              className="w-full bg-gray-700 border-none rounded-lg p-3 text-white focus:ring-2 focus:ring-blue-500"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-400 mb-2">Cooking Time (minutes)</label>
            <input
              type="number"
              className="w-full bg-gray-700 border-none rounded-lg p-3 text-white focus:ring-2 focus:ring-blue-500"
              value={cookingTime}
              onChange={(e) => setCookingTime(parseInt(e.target.value))}
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-400 mb-2">Serving Size</label>
            <input
              type="number"
              className="w-full bg-gray-700 border-none rounded-lg p-3 text-white focus:ring-2 focus:ring-blue-500"
              value={servings}
              onChange={(e) => setServings(parseInt(e.target.value))}
            />
          </div>
          <div className="md:col-span-2">
            <label className="block text-sm font-medium text-gray-400 mb-2">Category (e.g. Italian, Breakfast)</label>
            <input
              type="text"
              className="w-full bg-gray-700 border-none rounded-lg p-3 text-white focus:ring-2 focus:ring-blue-500"
              value={category}
              onChange={(e) => setCategory(e.target.value)}
            />
          </div>
        </div>

        <div>
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-lg font-semibold text-white">Ingredients</h3>
            <button type="button" onClick={handleAddIngredient} className="text-blue-400 hover:text-blue-300 flex items-center gap-1 text-sm">
              <Plus size={16} /> Add Ingredient
            </button>
          </div>
          <div className="space-y-3">
            {ingredients.map((ing, index) => (
              <div key={index} className="flex gap-2">
                <input
                  type="text"
                  className="flex-1 bg-gray-700 border-none rounded-lg p-2 text-sm text-white focus:ring-2 focus:ring-blue-500"
                  value={ing}
                  onChange={(e) => handleIngredientChange(index, e.target.value)}
                  placeholder={`Ingredient ${index + 1}`}
                />
                <button type="button" onClick={() => handleRemoveIngredient(index)} className="p-2 text-gray-500 hover:text-red-400">
                  <Trash2 size={18} />
                </button>
              </div>
            ))}
          </div>
        </div>

        <div>
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-lg font-semibold text-white">Steps</h3>
            <button type="button" onClick={handleAddStep} className="text-blue-400 hover:text-blue-300 flex items-center gap-1 text-sm">
              <Plus size={16} /> Add Step
            </button>
          </div>
          <div className="space-y-3">
            {steps.map((step, index) => (
              <div key={index} className="flex gap-2">
                <textarea
                  className="flex-1 bg-gray-700 border-none rounded-lg p-2 text-sm text-white focus:ring-2 focus:ring-blue-500"
                  value={step}
                  onChange={(e) => handleStepChange(index, e.target.value)}
                  placeholder={`Step ${index + 1}`}
                  rows={2}
                />
                <button type="button" onClick={() => handleRemoveStep(index)} className="p-2 text-gray-500 hover:text-red-400">
                  <Trash2 size={18} />
                </button>
              </div>
            ))}
          </div>
        </div>

        <div className="flex justify-end gap-4 pt-4">
          <button
            type="button"
            onClick={() => navigate('/')}
            className="px-6 py-2 rounded-lg text-gray-400 hover:text-white border border-gray-600 hover:border-white transition-all"
          >
            Cancel
          </button>
          <button
            type="submit"
            disabled={loading}
            className="flex items-center gap-2 px-8 py-2 bg-blue-600 hover:bg-blue-700 text-white font-bold rounded-lg transition-all shadow-lg shadow-blue-500/20 disabled:opacity-50"
          >
            <Save size={18} />
            {loading ? 'Saving...' : 'Save Recipe'}
          </button>
        </div>
      </form>
    </div>
  );
};

export default CreateRecipePage;
