export const googleClientId = import.meta.env.VITE_GOOGLE_CLIENT_ID ?? '';
export const githubClientId = import.meta.env.VITE_GITHUB_CLIENT_ID ?? '';

export const isGoogleOAuthConfigured = googleClientId.length > 0 && !googleClientId.startsWith('YOUR_');
export const isGitHubOAuthConfigured = githubClientId.length > 0 && !githubClientId.startsWith('YOUR_');

export function getGitHubRedirectUri() {
  return `${window.location.origin}/oauth/github/callback`;
}

export function getGitHubAuthorizeUrl() {
  const params = new URLSearchParams({
    client_id: githubClientId,
    redirect_uri: getGitHubRedirectUri(),
    scope: 'read:user user:email',
  });
  return `https://github.com/login/oauth/authorize?${params.toString()}`;
}
