# Quick Reference Guide

## Table of Contents
1. [Common Commands](#common-commands)
2. [File Locations](#file-locations)
3. [Key Classes](#key-classes)
4. [API Endpoints Quick Reference](#api-endpoints-quick-reference)
5. [Configuration Quick Reference](#configuration-quick-reference)

---

## Common Commands

### Backend

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run API
cd RecipeManager.API
dotnet run

# Watch mode (auto-reload)
dotnet watch run

# Run tests
dotnet test

# Create migration
dotnet ef migrations add MigrationName --project RecipeManager.Infrastructure --startup-project RecipeManager.API

# Apply migrations
dotnet ef database update --project RecipeManager.Infrastructure --startup-project RecipeManager.API
```

### Frontend

```bash
# Install dependencies
npm install

# Run dev server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview

# Run tests
npm test
```

### Docker

```bash
# Build and run all services
docker-compose up --build

# Run in background
docker-compose up -d

# Stop services
docker-compose down

# View logs
docker-compose logs -f
```

---

## File Locations

### Backend Key Files

| File | Purpose |
|------|---------|
| `RecipeManager.API/Program.cs` | Application startup and configuration |
| `RecipeManager.API/Controllers/*.cs` | API endpoints |
| `RecipeManager.Application/DependencyInjection.cs` | Application layer DI registration |
| `RecipeManager.Infrastructure/DependencyInjection.cs` | Infrastructure layer DI registration |
| `RecipeManager.Infrastructure/Data/ApplicationDbContext.cs` | EF Core DbContext |
| `RecipeManager.Infrastructure/Repositories/*.cs` | Repository implementations |
| `RecipeManager.Infrastructure/Auth/IdentityService.cs` | Authentication service |
| `RecipeManager.Domain/Entities/*.cs` | Domain entities |
| `RecipeManager.Domain/Interfaces/*.cs` | Repository interfaces |

### Frontend Key Files

| File | Purpose |
|------|---------|
| `RecipeManager.UI/src/App.tsx` | Main app component with routing |
| `RecipeManager.UI/src/context/AuthContext.tsx` | Authentication state management |
| `RecipeManager.UI/src/services/api.ts` | Axios API client |
| `RecipeManager.UI/src/pages/*.tsx` | Page components |
| `RecipeManager.UI/src/components/*.tsx` | Reusable components |

---

## Key Classes

### Domain Layer

- **`User`**: User entity
- **`Recipe`**: Recipe entity
- **`RecipeVersion`**: Recipe version history
- **`Favorite`**: User favorites
- **`Rating`**: Recipe ratings
- **`IUserRepository`**: User repository interface
- **`IRecipeRepository`**: Recipe repository interface

### Application Layer

- **`CreateRecipeCommand`**: Command to create recipe
- **`GetRecipesQuery`**: Query to get recipes
- **`LoginCommand`**: Command to login
- **`RegisterCommand`**: Command to register
- **`RecipeDto`**: Recipe data transfer object
- **`UserDto`**: User data transfer object

### Infrastructure Layer

- **`RecipeRepository`**: Recipe repository implementation
- **`UserRepository`**: User repository implementation
- **`IdentityService`**: Authentication service
- **`CloudinaryService`**: Image upload service
- **`ApplicationDbContext`**: EF Core database context

### API Layer

- **`RecipesController`**: Recipe endpoints
- **`AuthController`**: Authentication endpoints
- **`FavoritesController`**: Favorite endpoints
- **`RatingsController`**: Rating endpoints
- **`ApiControllerBase`**: Base controller with MediatR

---

## API Endpoints Quick Reference

### Authentication

```
POST   /api/auth/register          Register new user
POST   /api/auth/login             Login with email/password
POST   /api/auth/external-login    OAuth login (Google/GitHub)
```

### Recipes

```
GET    /api/recipes                Get paginated recipes
GET    /api/recipes/{id}           Get recipe by ID
GET    /api/recipes/search?q=...   Search recipes
POST   /api/recipes                 Create recipe
PUT    /api/recipes/{id}            Update recipe
DELETE /api/recipes/{id}            Delete recipe
```

### Favorites

```
GET    /api/favorites               Get user favorites
POST   /api/favorites                Toggle favorite
```

### Ratings

```
POST   /api/ratings                 Rate a recipe
```

### Media

```
POST   /api/media/upload           Upload image
```

**All endpoints (except auth) require**: `Authorization: Bearer <TOKEN>`

---

## Configuration Quick Reference

### Backend (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=recipe_manager_db;Username=admin;Password=admin123"
  },
  "JwtSettings": {
    "Secret": "your-secret-key-min-32-characters",
    "Issuer": "RecipeManager",
    "Audience": "RecipeManagerClient",
    "ExpiryMinutes": 60
  },
  "GoogleSettings": {
    "ClientId": "your-google-client-id"
  },
  "GitHubSettings": {
    "ClientId": "your-github-client-id"
  }
}
```

### Frontend (`.env`)

```env
VITE_API_URL=http://localhost:5000/api
```

---

## Architecture Quick Reference

```
Request Flow:
User → React UI → API Controller → MediatR → Handler → Repository → Database

Authentication Flow:
User → Login → IdentityService → JWT Token → Store in localStorage

CQRS Pattern:
Commands (Write) → CreateRecipeCommand, UpdateRecipeCommand, DeleteRecipeCommand
Queries (Read) → GetRecipesQuery, GetRecipeByIdQuery, SearchRecipesQuery
```

---

## Common Patterns

### Adding a New Command

1. Create command in `Application/Features/[Feature]/Commands/[CommandName]/`
2. Create handler implementing `IRequestHandler<Command, Response>`
3. Create validator (optional) using FluentValidation
4. Add endpoint in controller

### Adding a New Query

1. Create query in `Application/Features/[Feature]/Queries/[QueryName]/`
2. Create handler implementing `IRequestHandler<Query, Response>`
3. Add endpoint in controller

### Adding a New Entity

1. Create entity in `Domain/Entities/`
2. Create repository interface in `Domain/Interfaces/`
3. Implement repository in `Infrastructure/Repositories/`
4. Add DbSet in `ApplicationDbContext`
5. Create migration

---

## Troubleshooting Quick Reference

| Issue | Solution |
|-------|----------|
| Database connection failed | Check PostgreSQL is running, verify connection string |
| JWT token invalid | Check secret in appsettings.json, verify token expiration |
| CORS errors | Check CORS configuration in Program.cs |
| Migration errors | Run `dotnet ef database update` |
| Frontend can't connect | Verify VITE_API_URL in .env file |

---

## Next Steps

- Read full [ARCHITECTURE.md](./ARCHITECTURE.md) for detailed architecture
- Read [SETUP_GUIDE.md](./SETUP_GUIDE.md) for complete setup instructions
- Read [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) for detailed API reference
