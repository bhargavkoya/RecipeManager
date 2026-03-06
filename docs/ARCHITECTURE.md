# Recipe Manager - Architecture Documentation

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Layer Structure](#layer-structure)
3. [Design Patterns](#design-patterns)
4. [Technology Stack](#technology-stack)
5. [Dependency Flow](#dependency-flow)

---

## Architecture Overview

The Recipe Manager application follows **Clean Architecture** principles combined with **Domain-Driven Design (DDD)** and **CQRS (Command Query Responsibility Segregation)** patterns. This ensures:

- **Maintainability**: Clear separation of concerns
- **Testability**: Easy to unit test each layer independently
- **Scalability**: Can swap implementations without affecting other layers
- **Security**: Proper authentication and authorization at every layer

### Architecture Diagram

```
┌─────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                     │
│  ┌──────────────────┐  ┌─────────────────────────────┐ │
│  │  React UI        │  │  API Controllers             │ │
│  │  (TypeScript)    │  │  (ASP.NET Core)              │ │
│  └──────────────────┘  └─────────────────────────────┘ │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│                 APPLICATION LAYER                        │
│  ┌───────────────────────────────────────────────────┐  │
│  │  CQRS Commands & Queries (MediatR)                │  │
│  │  • CreateRecipeCommand                            │  │
│  │  • GetRecipesQuery                                │  │
│  │  • FluentValidation                               │  │
│  │  • Manual DTO Mapping                             │  │
│  └───────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│                    DOMAIN LAYER                          │
│  ┌───────────────────────────────────────────────────┐  │
│  │  Entities: User, Recipe, RecipeVersion           │  │
│  │  Interfaces: IUserRepository, IRecipeRepository   │  │
│  │  Enums: Difficulty, PermissionType                │  │
│  │  (No dependencies on other layers)                 │  │
│  └───────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│              INFRASTRUCTURE LAYER                        │
│  ┌───────────────────────────────────────────────────┐  │
│  │  • EF Core + PostgreSQL                            │  │
│  │  • Repository Implementations                      │  │
│  │  • IdentityService (JWT + OAuth)                   │  │
│  │  • CloudinaryService (Image Upload)                │  │
│  └───────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
```

---

## Layer Structure

### 1. Domain Layer (`RecipeManager.Domain`)

**Purpose**: Contains core business logic and entities. Has **zero dependencies** on other layers.

**Components**:
- **Entities**: `User`, `Recipe`, `RecipeVersion`, `Favorite`, `Rating`, `UserRole`
- **Interfaces**: `IUserRepository`, `IRecipeRepository`
- **Enums**: `Difficulty`, `PermissionType`

**Key Principles**:
- Pure C# classes with no framework dependencies
- Contains business rules and validation logic
- Defines contracts (interfaces) that other layers implement

**Example**:
```csharp
public class Recipe
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string Name { get; set; }
    public List<string> Ingredients { get; set; }
    // ... business properties
}
```

---

### 2. Application Layer (`RecipeManager.Application`)

**Purpose**: Contains use cases, business logic orchestration, and application-specific rules.

**Components**:
- **Commands**: Write operations (Create, Update, Delete)
- **Queries**: Read operations (Get, Search, List)
- **DTOs**: Data Transfer Objects for API communication
- **Validators**: FluentValidation rules
- **Mappings**: Manual mapping methods (Entity ↔ DTO)

**Key Principles**:
- Uses MediatR for CQRS pattern
- Depends only on Domain layer
- Contains no infrastructure concerns

**Example**:
```csharp
public record CreateRecipeCommand(...) : IRequest<RecipeDto>;

public class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, RecipeDto>
{
    // Business logic here
}
```

---

### 3. Infrastructure Layer (`RecipeManager.Infrastructure`)

**Purpose**: Implements technical concerns and external integrations.

**Components**:
- **Data Access**: EF Core DbContext, Repositories
- **Authentication**: JWT token generation, OAuth validation
- **External Services**: Cloudinary integration
- **Database**: PostgreSQL connection

**Key Principles**:
- Implements Domain interfaces
- Handles all external dependencies
- Can be swapped without affecting other layers

**Example**:
```csharp
public class RecipeRepository : IRecipeRepository
{
    private readonly ApplicationDbContext _context;
    // Implementation using EF Core
}
```

---

### 4. API Layer (`RecipeManager.API`)

**Purpose**: HTTP endpoints and request/response handling.

**Components**:
- **Controllers**: Thin controllers that delegate to MediatR
- **Middleware**: Authentication, error handling
- **Configuration**: Startup, dependency injection

**Key Principles**:
- Controllers are thin (no business logic)
- Uses MediatR to send commands/queries
- Handles HTTP concerns only

**Example**:
```csharp
[HttpPost]
public async Task<ActionResult<RecipeDto>> Create(CreateRecipeCommand command)
{
    return await Mediator.Send(command with { UserId = CurrentUserId });
}
```

---

### 5. Presentation Layer (`RecipeManager.UI`)

**Purpose**: User interface built with React and TypeScript.

**Components**:
- **Pages**: Route components
- **Components**: Reusable UI components
- **Services**: API client (Axios)
- **Context**: State management (AuthContext)

**Key Principles**:
- Component-driven design
- Minimalistic UI with Tailwind CSS
- Type-safe with TypeScript

---

## Design Patterns

### 1. CQRS (Command Query Responsibility Segregation)

**Commands** (Write Operations):
- `CreateRecipeCommand`
- `UpdateRecipeCommand`
- `DeleteRecipeCommand`
- `RateRecipeCommand`
- `ToggleFavoriteCommand`

**Queries** (Read Operations):
- `GetRecipesQuery`
- `GetRecipeByIdQuery`
- `SearchRecipesQuery`

**Benefits**:
- Separation of read and write models
- Optimized for different use cases
- Easier to scale independently

---

### 2. Repository Pattern

**Interface** (Domain Layer):
```csharp
public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(string id, string userId);
    Task<Recipe> AddAsync(Recipe recipe);
    // ...
}
```

**Implementation** (Infrastructure Layer):
```csharp
public class RecipeRepository : IRecipeRepository
{
    // EF Core implementation
}
```

**Benefits**:
- Abstraction over data access
- Easy to test (mock interfaces)
- Can swap implementations

---

### 3. Dependency Injection

All dependencies are registered in:
- `Application/DependencyInjection.cs`
- `Infrastructure/DependencyInjection.cs`
- `API/Program.cs`

**Example**:
```csharp
services.AddScoped<IRecipeRepository, RecipeRepository>();
services.AddScoped<IIdentityService, IdentityService>();
```

---

### 4. Manual Mapping (No AutoMapper)

**Why**: Explicit control, no magic, easier to debug.

**Example**:
```csharp
public static RecipeDto ToDto(this Recipe recipe)
{
    return new RecipeDto
    {
        Id = recipe.Id,
        Name = recipe.Name,
        // ... explicit mapping
    };
}
```

---

## Technology Stack

### Backend
- **.NET 8.0**: Runtime and framework
- **ASP.NET Core Web API**: HTTP API framework
- **Entity Framework Core 8.0**: ORM
- **PostgreSQL**: Database (via Npgsql)
- **MediatR 12.1.1**: CQRS implementation
- **FluentValidation**: Request validation
- **JWT Bearer**: Authentication
- **BCrypt.Net**: Password hashing
- **Serilog**: Logging

### Frontend
- **React 18**: UI library
- **TypeScript**: Type safety
- **Vite**: Build tool
- **React Router**: Routing
- **Axios**: HTTP client
- **Tailwind CSS**: Styling
- **Context API**: State management

### External Services
- **Cloudinary**: Image upload and storage
- **Google OAuth**: Authentication provider
- **GitHub OAuth**: Authentication provider

---

## Dependency Flow

### Dependency Rule

```
API Layer
    ↓ depends on
Application Layer
    ↓ depends on
Domain Layer ← (No dependencies)

Infrastructure Layer
    ↓ depends on
Application Layer + Domain Layer
```

**Key Rule**: Dependencies point **inward** toward the Domain layer. Domain has **zero dependencies**.

### Visual Dependency Graph

```
┌─────────────┐
│     API      │
└──────┬───────┘
       │
       ↓
┌─────────────┐      ┌──────────────┐
│ Application │ ←─── │ Infrastructure│
└──────┬───────┘      └──────┬───────┘
       │                     │
       └──────────┬─────────┘
                  ↓
           ┌─────────────┐
           │   Domain    │
           └─────────────┘
```

---

## Key Architectural Principles

### 1. SOLID Principles

- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Open for extension, closed for modification
- **Liskov Substitution**: Interfaces can be swapped
- **Interface Segregation**: Focused, specific interfaces
- **Dependency Inversion**: Depend on abstractions, not concretions

### 2. Clean Architecture Benefits

- **Testability**: Easy to unit test each layer
- **Maintainability**: Clear separation of concerns
- **Flexibility**: Can swap implementations
- **Independence**: Business logic independent of frameworks

### 3. Domain-Driven Design

- **Rich Domain Models**: Entities contain business logic
- **Ubiquitous Language**: Domain terms used consistently
- **Bounded Context**: Clear boundaries between domains

---

## File Organization

### Backend Structure
```
RecipeManager.Domain/
  ├── Entities/          # Core business objects
  ├── Interfaces/        # Repository contracts
  └── Enums/            # Domain enums

RecipeManager.Application/
  ├── Recipes/
  │   ├── Commands/     # Write operations
  │   └── Queries/      # Read operations
  ├── Auth/
  │   └── Commands/     # Authentication commands
  ├── Common/
  │   ├── Behaviors/    # MediatR pipeline behaviors
  │   ├── Interfaces/   # Application interfaces
  │   └── Mappings/     # Manual DTO mappings
  └── Dtos/            # Data Transfer Objects

RecipeManager.Infrastructure/
  ├── Data/            # EF Core DbContext
  ├── Repositories/     # Repository implementations
  ├── Auth/            # JWT & OAuth services
  └── Services/        # External service integrations

RecipeManager.API/
  ├── Controllers/      # API endpoints
  └── Program.cs        # Startup configuration
```

### Frontend Structure
```
RecipeManager.UI/src/
  ├── pages/           # Route components
  ├── components/      # Reusable components
  ├── context/         # React Context (Auth)
  ├── services/        # API client
  └── types/           # TypeScript interfaces
```

---

## Next Steps

- Read [REQUEST_FLOW.md](./REQUEST_FLOW.md) to understand how requests are processed
- Read [AUTHENTICATION.md](./AUTHENTICATION.md) to understand auth flows
- Read [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) for API endpoints
- Read [DATABASE_SCHEMA.md](./DATABASE_SCHEMA.md) for database structure
