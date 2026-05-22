import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { GoogleLogin, type CredentialResponse } from '@react-oauth/google';
import { useAuth } from '../context/AuthContext';
import api, { externalLogin } from '../services/api';
import FormField from '../components/FormField';
import Button from '../components/Button';
import { getApiErrorMessage } from '../utils/apiError';
import {
  getGitHubAuthorizeUrl,
  isGitHubOAuthConfigured,
  isGoogleOAuthConfigured,
} from '../config/oauth';

export default function LoginPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    try {
      const response = await api.post('/auth/login', { email, password });
      login(response.data.token, response.data.user);
      navigate('/');
    } catch (err) {
      setError(getApiErrorMessage(err, 'Login failed'));
    } finally {
      setLoading(false);
    }
  };

  const handleGoogleSuccess = async (response: CredentialResponse) => {
    if (!response.credential) {
      setError('Google sign-in did not return a credential.');
      return;
    }
    setLoading(true);
    setError('');
    try {
      const result = await externalLogin('google', response.credential);
      login(result.data.token, result.data.user);
      navigate('/');
    } catch (err) {
      setError(getApiErrorMessage(err, 'Google sign-in failed'));
    } finally {
      setLoading(false);
    }
  };

  const handleGitHubLogin = () => {
    window.location.href = getGitHubAuthorizeUrl();
  };

  const showOAuth = isGoogleOAuthConfigured || isGitHubOAuthConfigured;

  return (
    <div className="flex min-h-full items-center justify-center px-4 py-12">
      <div className="w-full max-w-sm rounded-lg border border-gray-700 bg-gray-800 p-6">
        <h1 className="text-xl font-semibold text-white">Sign in</h1>
        <p className="mt-1 text-sm text-gray-400">
          No account?{' '}
          <Link to="/register" className="text-blue-400 hover:text-blue-300">
            Register
          </Link>
        </p>

        {error && (
          <div className="mt-4 rounded-md border border-red-800 bg-red-950/50 px-3 py-2 text-sm text-red-300">
            {error}
          </div>
        )}

        <form className="mt-6 space-y-4" onSubmit={handleSubmit}>
          <FormField
            label="Email"
            type="email"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
          <FormField
            label="Password"
            type="password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
          <Button type="submit" disabled={loading} className="w-full">
            {loading ? 'Signing in...' : 'Sign in'}
          </Button>
        </form>

        {showOAuth && (
          <>
            <div className="relative my-6">
              <div className="absolute inset-0 flex items-center">
                <div className="w-full border-t border-gray-600" />
              </div>
              <div className="relative flex justify-center text-sm">
                <span className="bg-gray-800 px-2 text-gray-400">Or continue with</span>
              </div>
            </div>

            <div className="flex flex-col gap-3">
              {isGoogleOAuthConfigured && (
                <div className="flex justify-center">
                  <GoogleLogin
                    onSuccess={handleGoogleSuccess}
                    onError={() => setError('Google sign-in failed.')}
                    theme="outline"
                    size="large"
                    text="continue_with"
                    shape="rectangular"
                    width="280"
                  />
                </div>
              )}
              {isGitHubOAuthConfigured && (
                <Button
                  type="button"
                  variant="secondary"
                  className="w-full"
                  onClick={handleGitHubLogin}
                  disabled={loading}
                >
                  Continue with GitHub
                </Button>
              )}
            </div>
          </>
        )}

        {!showOAuth && (
          <p className="mt-4 text-xs text-gray-500">
            OAuth: set VITE_GOOGLE_CLIENT_ID and/or VITE_GITHUB_CLIENT_ID in .env (and matching API
            appsettings).
          </p>
        )}

        <p className="mt-4 text-xs text-gray-500">
          Seed user: admin@recipe.com / AdminPassword123!
        </p>
      </div>
    </div>
  );
}
