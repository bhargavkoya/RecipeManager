# Authentication & Authorization Documentation

## Table of Contents
1. [Overview](#overview)
2. [Authentication Methods](#authentication-methods)
3. [JWT Token Flow](#jwt-token-flow)
4. [Local Login Flow](#local-login-flow)
5. [OAuth Login Flow](#oauth-login-flow)
6. [Registration Flow](#registration-flow)
7. [Authorization](#authorization)
8. [Security Considerations](#security-considerations)

---

## Overview

The Recipe Manager supports multiple authentication methods:

- **Local Authentication**: Email/password with BCrypt hashing
- **Google OAuth**: Sign in with Google account
- **GitHub OAuth**: Sign in with GitHub account

All authentication methods return **JWT (JSON Web Tokens)** for stateless authentication.

---

## Authentication Methods

### 1. Local Authentication (Email/Password)

**Flow**: User provides email and password → System validates → Returns JWT token

**Security**: Passwords are hashed using **BCrypt** algorithm

### 2. Google OAuth

**Flow**: User clicks "Login with Google" → Redirects to Google → Google returns idToken → System validates → Returns JWT token

### 3. GitHub OAuth

**Flow**: User clicks "Login with GitHub" → Redirects to GitHub → GitHub returns access token → System validates → Returns JWT token

---

## JWT Token Flow

### Token Generation

When a user successfully authenticates, the system generates a JWT token containing:

```json
{
  "sub": "user-id-123",
  "email": "user@example.com",
  "username": "johndoe",
  "jti": "unique-token-id",
  "role": "user",
  "exp": 1234567890,
  "iss": "RecipeManager",
  "aud": "RecipeManagerClient"
}
```

### Token Structure

- **Header**: Algorithm and token type
- **Payload**: User claims (ID, email, roles)
- **Signature**: HMAC SHA256 signature

### Token Validation

Every API request includes the token in the Authorization header:
```
Authorization: Bearer <JWT_TOKEN>
```

The API validates:
- Token signature
- Token expiration
- Issuer and audience
- User claims

---

## Local Login Flow

### Sequence Diagram

```
User
  ↓ Enters email/password
React UI (LoginPage.tsx)
  ↓ POST /api/auth/login
API (AuthController)
  ↓ Send LoginCommand via MediatR
LoginCommandHandler
  ↓ Call IdentityService.LoginAsync()
IdentityService
  ↓ Get user by email
UserRepository
  ↓ Query database
PostgreSQL
  ↑ Return User entity
  ↑
IdentityService
  ↓ Verify password with BCrypt
  ↓ Generate JWT token
  ↓ Update LastLoginAt
  ↑ Return (Success, Token, UserDto)
  ↑
LoginCommandHandler
  ↑ Return AuthResponse
  ↑
API Controller
  ↑ Return 200 OK {token, user}
  ↑
React UI
  ↓ Store token in localStorage
  ↓ Update AuthContext
User is authenticated
```

### Step-by-Step Process

1. **User Input**: User enters email and password in login form

2. **Frontend Request** (`LoginPage.tsx`):
   ```typescript
   const handleLogin = async (email: string, password: string) => {
     const response = await api.post('/auth/login', { email, password });
     const { token, user } = response.data;
     login(token, user); // Store in AuthContext
   };
   ```

3. **API Endpoint** (`AuthController.cs`):
   ```csharp
   [HttpPost("login")]
   public async Task<ActionResult<AuthResponse>> Login(LoginCommand command)
   {
       var (succeeded, token, user) = await Mediator.Send(command);
       
       if (!succeeded)
           return Unauthorized(new { message = "Invalid email or password." });
       
       return Ok(new AuthResponse(token!, user!));
   }
   ```

4. **Command Handler** (`LoginCommandHandler.cs`):
   ```csharp
   public class LoginCommandHandler : IRequestHandler<LoginCommand, (bool, string?, UserDto?)>
   {
       private readonly IIdentityService _identityService;
       
       public async Task<(bool, string?, UserDto?)> Handle(LoginCommand request, CancellationToken cancellationToken)
       {
           return await _identityService.LoginAsync(request.Email, request.Password);
       }
   }
   ```

5. **Identity Service** (`IdentityService.cs`):
   ```csharp
   public async Task<(bool Succeeded, string? Token, UserDto? User)> LoginAsync(string email, string password)
   {
       // 1. Get user by email
       var user = await _userRepository.GetByEmailAsync(email);
       
       // 2. Verify password
       if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
       {
           return (false, null, null);
       }
       
       // 3. Generate JWT token
       var token = GenerateJwtToken(user);
       
       // 4. Update last login
       user.LastLoginAt = DateTime.UtcNow;
       await _userRepository.UpdateAsync(user);
       
       // 5. Return token and user
       return (true, token, user.ToDto());
   }
   ```

6. **JWT Token Generation**:
   ```csharp
   private string GenerateJwtToken(User user)
   {
       var tokenHandler = new JwtSecurityTokenHandler();
       var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);
       
       var claims = new List<Claim>
       {
           new Claim(JwtRegisteredClaimNames.Sub, user.Id),
           new Claim(JwtRegisteredClaimNames.Email, user.Email),
           new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
           new Claim("username", user.UserName)
       };
       
       // Add roles
       foreach (var userRole in user.UserRoles)
       {
           claims.Add(new Claim(ClaimTypes.Role, userRole.Role));
       }
       
       var tokenDescriptor = new SecurityTokenDescriptor
       {
           Subject = new ClaimsIdentity(claims),
           Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
           Issuer = _jwtSettings.Issuer,
           Audience = _jwtSettings.Audience,
           SigningCredentials = new SigningCredentials(
               new SymmetricSecurityKey(key), 
               SecurityAlgorithms.HmacSha256Signature)
       };
       
       var token = tokenHandler.CreateToken(tokenDescriptor);
       return tokenHandler.WriteToken(token);
   }
   ```

7. **Frontend Storage**: Token stored in `localStorage` and `AuthContext`

---

## OAuth Login Flow

### Google OAuth Flow

```
User clicks "Login with Google"
  ↓
React redirects to Google OAuth
  ↓
User authorizes on Google
  ↓
Google redirects back with idToken
  ↓
React sends idToken to API
  ↓
API validates Google token
  ↓
Create/Get user account
  ↓
Generate JWT token
  ↓
Return token to frontend
```

### Step-by-Step: Google OAuth

1. **Frontend**: User clicks "Login with Google" button

2. **OAuth Redirect**: Redirects to Google OAuth consent screen

3. **Google Authorization**: User authorizes the application

4. **Callback**: Google redirects back with `idToken` in URL hash

5. **Frontend Request**:
   ```typescript
   const handleGoogleLogin = async (idToken: string) => {
     const response = await api.post('/auth/external-login', {
       provider: 'google',
       idToken: idToken
     });
     const { token, user } = response.data;
     login(token, user);
   };
   ```

6. **API Endpoint** (`AuthController.cs`):
   ```csharp
   [HttpPost("external-login")]
   public async Task<ActionResult<AuthResponse>> ExternalLogin(ExternalLoginCommand command)
   {
       var (succeeded, token, user) = await Mediator.Send(command);
       
       if (!succeeded)
           return Unauthorized(new { message = "External authentication failed." });
       
       return Ok(new AuthResponse(token!, user!));
   }
   ```

7. **Identity Service** (`IdentityService.cs`):
   ```csharp
   public async Task<(bool Succeeded, string? Token, UserDto? User)> ExternalLoginAsync(string provider, string idToken)
   {
       if (provider.ToLower() == "google")
       {
           // Validate Google token
           var settings = new Google.Apis.Auth.GoogleJsonWebSignature.ValidationSettings()
           {
               Audience = new List<string> { _googleSettings.ClientId }
           };
           var payload = await Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync(idToken, settings);
           
           // Extract user info
           var email = payload.Email;
           var externalId = payload.Subject;
           var firstName = payload.GivenName;
           var lastName = payload.FamilyName;
           
           // Check if user exists
           var user = await _userRepository.GetByOAuthAsync(provider, externalId);
           
           // Create new user if doesn't exist
           if (user == null)
           {
               user = new User
               {
                   Email = email,
                   UserName = email,
                   FirstName = firstName,
                   LastName = lastName,
                   OAuthProvider = provider,
                   OAuthId = externalId,
                   IsActive = true
               };
               await _userRepository.AddAsync(user);
           }
           
           // Generate JWT token
           var token = GenerateJwtToken(user);
           return (true, token, user.ToDto());
       }
       // ... GitHub OAuth similar flow
   }
   ```

### GitHub OAuth Flow

Similar to Google, but uses GitHub API:

```csharp
else if (provider.ToLower() == "github")
{
    using var client = new HttpClient();
    client.DefaultRequestHeaders.Add("User-Agent", "RecipeManager");
    client.DefaultRequestHeaders.Add("Authorization", $"token {idToken}");
    
    var response = await client.GetAsync("https://api.github.com/user");
    var githubUser = await response.Content.ReadFromJsonAsync<GitHubUser>();
    
    // Process similar to Google...
}
```

---

## Registration Flow

### Step-by-Step Process

1. **User Input**: User fills registration form (email, username, password, name)

2. **Frontend Request**:
   ```typescript
   const handleRegister = async (formData) => {
     await api.post('/auth/register', formData);
     // Redirect to login
   };
   ```

3. **API Endpoint** (`AuthController.cs`):
   ```csharp
   [HttpPost("register")]
   public async Task<ActionResult> Register(RegisterCommand command)
   {
       var (succeeded, errors) = await Mediator.Send(command);
       
       if (!succeeded)
           return BadRequest(new { errors });
       
       return Ok(new { message = "Registration successful." });
   }
   ```

4. **Identity Service** (`IdentityService.cs`):
   ```csharp
   public async Task<(bool Succeeded, string[] Errors)> RegisterAsync(
       string email, string userName, string password, 
       string? firstName, string? lastName)
   {
       // 1. Check if email exists
       if (await _userRepository.ExistsByEmailAsync(email))
       {
           return (false, new[] { "Email already exists." });
       }
       
       // 2. Check if username exists
       if (await _userRepository.ExistsByUserNameAsync(userName))
       {
           return (false, new[] { "Username already exists." });
       }
       
       // 3. Hash password
       var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
       
       // 4. Create user
       var user = new User
       {
           Email = email,
           UserName = userName,
           PasswordHash = passwordHash,
           FirstName = firstName,
           LastName = lastName,
           IsActive = true
       };
       
       // 5. Add default role
       user.UserRoles.Add(new UserRole { Role = "user" });
       
       // 6. Save user
       await _userRepository.AddAsync(user);
       
       return (true, Array.Empty<string>());
   }
   ```

---

## Authorization

### JWT Token Validation

Every protected endpoint validates the JWT token:

```csharp
[Authorize] // Requires valid JWT token
public class RecipesController : ApiControllerBase
{
    private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
        ?? throw new InvalidOperationException("User ID not found in claims.");
    
    // All endpoints automatically have access to User claims
}
```

### Authorization Configuration

JWT validation is configured in `Infrastructure/DependencyInjection.cs`:

```csharp
services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
    };
});
```

### Role-Based Authorization

Users can have roles (currently "user" and "admin"):

```csharp
// Future implementation
[Authorize(Roles = "admin")]
public class AdminController : ControllerBase
{
    // Admin-only endpoints
}
```

---

## Security Considerations

### Password Security

- **BCrypt Hashing**: Passwords are hashed using BCrypt with salt
- **Never Store Plaintext**: Passwords are never stored in plaintext
- **Password Verification**: Uses `BCrypt.Verify()` to check passwords

### Token Security

- **HTTPS Only**: Tokens should only be sent over HTTPS in production
- **Token Expiration**: Tokens expire after configured time (default: 60 minutes)
- **Secure Storage**: Frontend stores tokens in `localStorage` (consider `httpOnly` cookies for production)

### OAuth Security

- **Token Validation**: Google/GitHub tokens are validated before accepting
- **Client ID Validation**: OAuth tokens are validated against configured client IDs
- **User Creation**: New OAuth users are created automatically but can be reviewed

### Best Practices

1. **Never Log Tokens**: Don't log JWT tokens in production
2. **Token Refresh**: Consider implementing refresh tokens for better security
3. **Rate Limiting**: Implement rate limiting on authentication endpoints
4. **Account Lockout**: Consider account lockout after failed login attempts
5. **Email Verification**: Consider email verification for new registrations

---

## Configuration

### JWT Settings (`appsettings.json`)

```json
{
  "JwtSettings": {
    "Secret": "your-secret-key-min-32-characters",
    "Issuer": "RecipeManager",
    "Audience": "RecipeManagerClient",
    "ExpiryMinutes": 60
  }
}
```

### OAuth Settings

```json
{
  "GoogleSettings": {
    "ClientId": "your-google-client-id"
  },
  "GitHubSettings": {
    "ClientId": "your-github-client-id"
  }
}
```

---

## Frontend Authentication

### AuthContext (`src/context/AuthContext.tsx`)

Manages authentication state:

```typescript
interface AuthContextType {
  user: User | null;
  token: string | null;
  login: (token: string, user: User) => void;
  logout: () => void;
  isAuthenticated: boolean;
}
```

### Token Storage

- **localStorage**: Token stored in `localStorage.getItem('token')`
- **Automatic Injection**: Axios interceptor adds token to all requests
- **Logout**: Clears token and redirects to login

### Protected Routes

```typescript
const ProtectedRoute: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { isAuthenticated } = useAuth();
  return isAuthenticated ? <>{children}</> : <Navigate to="/login" />;
};
```

---

## Next Steps

- Read [REQUEST_FLOW.md](./REQUEST_FLOW.md) to understand request processing
- Read [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) for API endpoints
- Read [SETUP_GUIDE.md](./SETUP_GUIDE.md) for configuration instructions
