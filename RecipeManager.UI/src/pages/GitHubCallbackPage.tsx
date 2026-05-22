import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { exchangeGitHubCode } from '../services/api';
import Spinner from '../components/Spinner';
import { getApiErrorMessage } from '../utils/apiError';

export default function GitHubCallbackPage() {
  const [error, setError] = useState('');
  const { login } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    const code = params.get('code');
    const errorParam = params.get('error');

    if (errorParam) {
      setError('GitHub sign-in was cancelled or denied.');
      return;
    }

    if (!code) {
      setError('Missing authorization code from GitHub.');
      return;
    }

    const redirectUri = `${window.location.origin}/oauth/github/callback`;

    exchangeGitHubCode(code, redirectUri)
      .then((response) => {
        login(response.data.token, response.data.user);
        navigate('/', { replace: true });
      })
      .catch((err) => {
        setError(getApiErrorMessage(err, 'GitHub sign-in failed'));
      });
  }, [login, navigate]);

  if (error) {
    return (
      <div className="flex min-h-full flex-col items-center justify-center px-4">
        <p className="text-red-400">{error}</p>
        <button
          type="button"
          onClick={() => navigate('/login', { replace: true })}
          className="mt-4 text-sm text-blue-400 hover:text-blue-300"
        >
          Back to sign in
        </button>
      </div>
    );
  }

  return <Spinner label="Completing GitHub sign-in..." />;
}
