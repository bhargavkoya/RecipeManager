# Implementation Guide

Follow these steps to replicate the Recipe Manager application from scratch.

## Step 1: Solutions and Projects
1. Create a new Solution: `dotnet new slnx -n RecipeManager`.
2. Create Class Libraries:
   - `dotnet new classlib -n RecipeManager.Domain`
   - `dotnet new classlib -n RecipeManager.Application`
   - `dotnet new classlib -n RecipeManager.Infrastructure`
3. Create Web API: `dotnet new webapi -n RecipeManager.API`.
4. Create Test Project: `dotnet new xunit -n RecipeManager.UnitTests`.

## Step 2: Domain Layer
1. Define Entities: `Recipe.cs`, `User.cs`, `UserRole.cs` in `Entities/`.
2. Define Interfaces: `IRecipeRepository.cs`, `IUserRepository.cs` in `Interfaces/`.
3. Keep this layer free of external dependencies.

## Step 3: Application Layer
1. Add references to `Domain`.
2. Install NuGet packages: `MediatR`, `FluentValidation`.
3. Create DTOs: `RecipeDto.cs`, `UserDto.cs` in `Dtos/`.
4. Implement Mappings: Create `MappingExtensions.cs` with manual `ToDto()` methods.
5. Implement CQRS:
   - Create `Queries/` and `Commands/` folders per entity.
   - Implement Handlers that use Repositories to return DTOs.
6. Add `DependencyInjection.cs` to register MediatR and Validators.

## Step 4: Infrastructure Layer
1. Add references to `Domain` and `Application`.
2. Install NuGet packages: `Microsoft.EntityFrameworkCore.PostgreSQL`, `BCrypt.Net-Next`, `Microsoft.AspNetCore.Authentication.JwtBearer`.
3. Implement `ApplicationDbContext.cs` in `Data/`.
4. Implement repositories in `Repositories/`.
5. Implement `IdentityService.cs` in `Auth/` for JWT and OAuth logic.
6. Implement `CloudinaryService.cs` in `Services/` for image uploads.
7. Add `DependencyInjection.cs` to configure EF Core, JWT Authentication, and Media services.

## Step 5: API Layer
1. Add references to `Application` and `Infrastructure`.
2. Configure `Program.cs`:
   - Register Application and Infrastructure services.
   - Add `app.UseAuthentication()` and `app.UseAuthorization()`.
3. Implement `ApiControllerBase.cs` and entity controllers (e.g., `RecipesController.cs`).

## Step 6: Frontend (React)
1. Scaffold: `npx create-vite@latest RecipeManager.UI --template react-ts`.
2. Install: `tailwind-css`, `axios`, `react-router-dom`, `lucide-react`.
3. Setup `AuthContext.tsx` for state management.
4. Build Components: `RecipeCard.tsx`, `RatingStars.tsx`, `FavoriteButton.tsx`, `Sidebar.tsx`.
5. Build Pages: `LoginPage.tsx`, `RecipeListPage.tsx`, `RecipeDetailPage.tsx`, `CreateRecipePage.tsx`, `FavoritesPage.tsx`.

## Step 7: Containerization
1. Create `Dockerfile` for Backend and Frontend.
2. Create `nginx.conf` for Frontend SPA support.
3. Configure `docker-compose.yml` for unified orchestration.

## Step 8: Verification
1. Implement unit tests in `RecipeManager.UnitTests` using `Moq` and `FluentAssertions`.
2. Setup GitHub Actions at `.github/workflows/dotnet-ci.yml`.
