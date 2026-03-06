# Request Flow Documentation

## Table of Contents
1. [Overview](#overview)
2. [Complete Request Lifecycle](#complete-request-lifecycle)
3. [Command Flow (Write Operations)](#command-flow-write-operations)
4. [Query Flow (Read Operations)](#query-flow-read-operations)
5. [Validation Pipeline](#validation-pipeline)
6. [Error Handling](#error-handling)

---

## Overview

The Recipe Manager uses **CQRS (Command Query Responsibility Segregation)** pattern with **MediatR** to handle all requests. This ensures:

- Clear separation between read and write operations
- Consistent request handling pipeline
- Automatic validation before processing
- Easy to test and maintain

---

## Complete Request Lifecycle

### Sequence Diagram

```
User Browser
    ↓
React UI (TypeScript)
    ↓ HTTP Request (with JWT token)
API Controller (ASP.NET Core)
    ↓ Extract UserId from JWT Claims
    ↓ Send Command/Query via MediatR
MediatR Bus
    ↓ Route to ValidationBehavior
FluentValidation
    ↓ Validate Request
    ↓ Route to Handler
Command/Query Handler
    ↓ Execute Business Logic
    ↓ Call Repository
Repository (Infrastructure)
    ↓ Execute EF Core Query
PostgreSQL Database
    ↓ Return Data
    ↑
Repository returns Entity
    ↑
Handler maps Entity to DTO
    ↑
MediatR returns DTO
    ↑
Controller returns HTTP Response
    ↑
React UI updates state
    ↑
User sees result
```

---

## Command Flow (Write Operations)

### Example: Creating a Recipe

#### Step-by-Step Flow

1. **User Action**: User fills out recipe form in `CreateRecipePage.tsx`

2. **Frontend**: React form submission
   ```typescript
   const handleSubmit = async (formData) => {
     await api.post('/recipes', formData);
   };
   ```

3. **HTTP Request**: 
   ```
   POST /api/recipes
   Headers: Authorization: Bearer <JWT_TOKEN>
   Body: {
     name: "Pasta Carbonara",
     description: "...",
     ingredients: [...],
     steps: [...]
   }
   ```

4. **API Controller** (`RecipesController.cs`):
   ```csharp
   [HttpPost]
   public async Task<ActionResult<RecipeDto>> Create(CreateRecipeCommand command)
   {
       // Extract UserId from JWT claims
       var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
       
       // Send command via MediatR
       var recipe = await Mediator.Send(command with { UserId = userId });
       
       return CreatedAtAction(nameof(GetRecipe), new { id = recipe.Id }, recipe);
   }
   ```

5. **MediatR Pipeline**:
   - Receives `CreateRecipeCommand`
   - Routes through `ValidationBehavior`
   - Validates using `CreateRecipeCommandValidator`
   - Routes to `CreateRecipeCommandHandler`

6. **Validation** (`CreateRecipeCommandValidator.cs`):
   ```csharp
   public class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
   {
       public CreateRecipeCommandValidator()
       {
           RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
           RuleFor(x => x.Description).NotEmpty();
           RuleFor(x => x.Ingredients).NotEmpty();
           // ... more rules
       }
   }
   ```

7. **Command Handler** (`CreateRecipeCommandHandler.cs`):
   ```csharp
   public class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, RecipeDto>
   {
       private readonly IRecipeRepository _recipeRepository;
       
       public async Task<RecipeDto> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
       {
           // 1. Create domain entity
           var recipe = new Recipe
           {
               UserId = request.UserId,
               Name = request.Name,
               // ... map properties
           };
           
           // 2. Save via repository
           await _recipeRepository.AddAsync(recipe, cancellationToken);
           
           // 3. Map entity to DTO
           return recipe.ToDto();
       }
   }
   ```

8. **Repository** (`RecipeRepository.cs`):
   ```csharp
   public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken cancellationToken = default)
   {
       await _context.Recipes.AddAsync(recipe, cancellationToken);
       await _context.SaveChangesAsync(cancellationToken);
       return recipe;
   }
   ```

9. **Database**: EF Core executes SQL INSERT

10. **Response Chain**: DTO flows back through layers to frontend

11. **Frontend**: React updates UI, shows success message

---

## Query Flow (Read Operations)

### Example: Getting Recipe List

#### Step-by-Step Flow

1. **User Action**: User navigates to recipe list page

2. **Frontend**: React component mounts
   ```typescript
   useEffect(() => {
     fetchRecipes();
   }, []);
   
   const fetchRecipes = async () => {
     const response = await api.get('/recipes?page=1&pageSize=10');
     setRecipes(response.data.items);
   };
   ```

3. **HTTP Request**:
   ```
   GET /api/recipes?page=1&pageSize=10&sortBy=name
   Headers: Authorization: Bearer <JWT_TOKEN>
   ```

4. **API Controller** (`RecipesController.cs`):
   ```csharp
   [HttpGet]
   public async Task<ActionResult<PaginatedList<RecipeDto>>> GetRecipes(
       [FromQuery] int page = 1, 
       [FromQuery] int pageSize = 10, 
       [FromQuery] string? sortBy = null)
   {
       var userId = CurrentUserId; // From JWT claims
       return await Mediator.Send(new GetRecipesQuery(userId, page, pageSize, sortBy));
   }
   ```

5. **Query Handler** (`GetRecipesQueryHandler.cs`):
   ```csharp
   public class GetRecipesQueryHandler : IRequestHandler<GetRecipesQuery, PaginatedList<RecipeDto>>
   {
       private readonly IRecipeRepository _recipeRepository;
       
       public async Task<PaginatedList<RecipeDto>> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
       {
           // 1. Get data from repository
           var (recipes, total) = await _recipeRepository.GetUserRecipesAsync(
               request.UserId, 
               request.Page, 
               request.PageSize, 
               request.SortBy, 
               cancellationToken);
           
           // 2. Map entities to DTOs
           var dtos = recipes.Select(r => r.ToDto()).ToList();
           
           // 3. Return paginated result
           return new PaginatedList<RecipeDto>(dtos, total, request.Page, request.PageSize);
       }
   }
   ```

6. **Repository** (`RecipeRepository.cs`):
   ```csharp
   public async Task<(List<Recipe> Recipes, int Total)> GetUserRecipesAsync(
       string userId, int page, int pageSize, string? sortBy = null)
   {
       var query = _context.Recipes
           .Where(r => r.UserId == userId && !r.IsDeleted);
       
       // Apply sorting
       query = sortBy?.ToLower() switch
       {
           "name" => query.OrderBy(r => r.Name),
           "createdat" => query.OrderByDescending(r => r.CreatedAt),
           _ => query.OrderByDescending(r => r.UpdatedAt)
       };
       
       var total = await query.CountAsync(cancellationToken);
       var recipes = await query
           .Skip((page - 1) * pageSize)
           .Take(pageSize)
           .ToListAsync(cancellationToken);
       
       return (recipes, total);
   }
   ```

7. **Database**: EF Core executes SQL SELECT with pagination

8. **Response**: Paginated list of RecipeDto returned to frontend

---

## Validation Pipeline

### MediatR Pipeline Behavior

All commands/queries go through `ValidationBehavior` before reaching handlers:

```csharp
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Validate request
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            
            var failures = validationResults
                .Where(r => r.Errors.Any())
                .SelectMany(r => r.Errors)
                .ToList();
            
            if (failures.Any())
            {
                throw new ValidationException(failures);
            }
        }
        
        // Continue to handler if validation passes
        return await next();
    }
}
```

### Validation Flow

```
Request arrives
    ↓
ValidationBehavior intercepts
    ↓
FluentValidation validates
    ↓
Validation passes? ──No──→ Throw ValidationException → 400 Bad Request
    │
   Yes
    ↓
Continue to Handler
```

---

## Error Handling

### Error Flow

1. **Validation Errors**: Caught by `ValidationBehavior`, returns `400 Bad Request`

2. **Business Logic Errors**: Handled in handlers, return appropriate HTTP status:
   - `404 Not Found`: Resource doesn't exist
   - `401 Unauthorized`: Authentication failed
   - `403 Forbidden`: Authorization failed
   - `500 Internal Server Error`: Unexpected errors

3. **Exception Handling**: 
   - Currently handled in controllers
   - Can be improved with global exception middleware

### Example Error Response

```json
{
  "errors": {
    "Name": ["Recipe name is required"],
    "Ingredients": ["At least one ingredient is required"]
  }
}
```

---

## Key Components

### 1. MediatR Bus

**Purpose**: Routes commands/queries to appropriate handlers

**Registration** (`Application/DependencyInjection.cs`):
```csharp
services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
```

### 2. Validation Behavior

**Purpose**: Validates all requests before processing

**Registration**:
```csharp
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
```

### 3. Manual Mapping

**Purpose**: Convert entities to DTOs (no AutoMapper)

**Location**: `Application/Common/Mappings/MappingExtensions.cs`

**Example**:
```csharp
public static RecipeDto ToDto(this Recipe recipe)
{
    return new RecipeDto
    {
        Id = recipe.Id,
        Name = recipe.Name,
        Description = recipe.Description,
        // ... explicit mapping
    };
}
```

---

## Request Types

### Commands (Write Operations)

| Command | Endpoint | Method | Description |
|---------|----------|--------|-------------|
| `CreateRecipeCommand` | `/api/recipes` | POST | Create new recipe |
| `UpdateRecipeCommand` | `/api/recipes/{id}` | PUT | Update existing recipe |
| `DeleteRecipeCommand` | `/api/recipes/{id}` | DELETE | Soft delete recipe |
| `RateRecipeCommand` | `/api/ratings` | POST | Rate a recipe |
| `ToggleFavoriteCommand` | `/api/favorites` | POST | Toggle favorite status |

### Queries (Read Operations)

| Query | Endpoint | Method | Description |
|-------|----------|--------|-------------|
| `GetRecipesQuery` | `/api/recipes` | GET | Get paginated list |
| `GetRecipeByIdQuery` | `/api/recipes/{id}` | GET | Get single recipe |
| `SearchRecipesQuery` | `/api/recipes/search?q=...` | GET | Search recipes |

---

## Best Practices

1. **Thin Controllers**: Controllers only extract data and delegate to MediatR
2. **Rich Handlers**: Business logic lives in handlers
3. **Repository Abstraction**: Data access through interfaces
4. **Manual Mapping**: Explicit DTO mapping for clarity
5. **Validation First**: Always validate before processing
6. **Error Handling**: Return appropriate HTTP status codes

---

## Next Steps

- Read [AUTHENTICATION.md](./AUTHENTICATION.md) for authentication flows
- Read [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) for detailed API endpoints
- Read [DATABASE_SCHEMA.md](./DATABASE_SCHEMA.md) for database structure
