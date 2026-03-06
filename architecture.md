# System Architecture

The Recipe Manager application follows **Clean Architecture** and **Domain-Driven Design (DDD)** principles to ensure maintainability, scalability, and testability.

## 🏛️ Layers

- **Entities**: Core business objects (`Recipe`, `User`, `Favorite`, `Rating`).
- **Interfaces**: Contracts for repositories and core services (e.g., `IImageService`).
- **Enums**: Domain-specific constants.
- **Rules**: Contains no dependencies on other layers.

### 2. Application Layer (`RecipeManager.Application`)
- **CQRS**: Implements Commands and Queries using **MediatR**.
- **DTOs**: Data Transfer Objects for API communication.
- **Mappings**: Manual extension methods to map Entities ↔ DTOs.
- **Validation**: Request validation using **FluentValidation**.
- **Interfaces**: Defines `IIdentityService` for auth abstraction.

### 3. Infrastructure Layer (`RecipeManager.Infrastructure`)
- **Data Access**: **EF Core** implementation with **PostgreSQL**.
- **Repositories**: Concrete implementations of Domain interfaces.
- **Identity**: **JWT** token generation and **BCrypt** password hashing.
- **External Auth**: Google and GitHub OAuth validation.

### 4. API Layer (`RecipeManager.API`)
- **Controllers**: Thin controllers that delegate logic to MediatR.
- **Middleware**: Authentication and Authorization filters.
- **Configuration**: `Program.cs` and `appsettings.json`.

## 🔄 Technical Workflows

### Request Flow (CQRS)
```mermaid
sequenceDiagram
    participant User as User / UI
    participant API as API Controller
    participant MediatR as MediatR Bus
    participant Handler as Command/Query Handler
    participant Repo as Repository
    participant DB as Database

    User->>API: HTTP Request (e.g., POST /recipes)
    API->>MediatR: Send Command/Query
    MediatR->>Handler: Route to Handler
    Handler->>Repo: Data Operation
    Repo->>DB: SQL Query
    DB-->>Repo: Data Result
    Repo-->>Handler: Entity
    Handler-->>MediatR: DTO (Manual Mapping)
    MediatR-->>API: Response
    API-->>User: HTTP JSON Response
```

### Authentication Flow (JWT + OAuth)
```mermaid
graph TD
    A[UI: Login Page] -->|Credentials| B(API: AuthController)
    B -->|MediatR| C[Application: LoginCommand]
    C -->|IdentityService| D{Validate}
    D -->|Local| E[Infrastructure: BCrypt Check]
    D -->|OAuth| F[Infrastructure: Provider Verification]
    E --> G[Generate JWT]
    F --> G
    G --> H[Return Token + UserDto]
```
