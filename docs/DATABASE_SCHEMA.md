# Database Schema Documentation

## Table of Contents
1. [Overview](#overview)
2. [Entity Relationship Diagram](#entity-relationship-diagram)
3. [Tables](#tables)
4. [Relationships](#relationships)
5. [Indexes](#indexes)
6. [Migrations](#migrations)

---

## Overview

The Recipe Manager uses **PostgreSQL** as the database with **Entity Framework Core** as the ORM. The database follows a relational model with proper foreign key relationships and indexes for performance.

---

## Entity Relationship Diagram

```
┌─────────────┐
│    User     │
└──────┬──────┘
       │
       ├──────────────┬──────────────┬──────────────┐
       │              │              │              │
       │              │              │              │
┌──────▼──────┐ ┌────▼─────┐ ┌─────▼─────┐ ┌─────▼─────┐
│   Recipe    │ │ UserRole  │ │ Favorite  │ │  Rating   │
└──────┬──────┘ └───────────┘ └─────┬─────┘ └─────┬─────┘
       │                            │              │
       │                            │              │
       │                            │              │
       └────────────────────────────┴──────────────┘
                                    │
                           ┌────────▼────────┐
                           │  RecipeVersion   │
                           └──────────────────┘
```

---

## Tables

### Users Table

Stores user account information.

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | string (PK) | Primary Key | Unique user identifier (GUID) |
| `Email` | string | Unique, Required, MaxLength(256) | User email address |
| `UserName` | string | Unique, Required, MaxLength(256) | Username |
| `PasswordHash` | string | Required | BCrypt hashed password |
| `FirstName` | string | Nullable | User's first name |
| `LastName` | string | Nullable | User's last name |
| `ProfilePictureUrl` | string | Nullable | URL to profile picture |
| `OAuthProvider` | string | Nullable | OAuth provider ("google", "github", null) |
| `OAuthId` | string | Nullable | External OAuth identifier |
| `CreatedAt` | DateTime | Required | Account creation timestamp |
| `UpdatedAt` | DateTime | Required | Last update timestamp |
| `IsActive` | bool | Required, Default: true | Account active status |
| `LastLoginAt` | DateTime | Nullable | Last login timestamp |

**Indexes**:
- Unique index on `Email`
- Unique index on `UserName`
- Index on `OAuthProvider` + `OAuthId` (for OAuth lookups)

---

### Recipes Table

Stores recipe information.

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | string (PK) | Primary Key | Unique recipe identifier (GUID) |
| `UserId` | string (FK) | Required, Foreign Key → Users.Id | Recipe owner |
| `Name` | string | Required, MaxLength(500) | Recipe name |
| `Description` | string | Required | Recipe description |
| `ImageUrl` | string | Nullable | Recipe image URL (Cloudinary) |
| `Ingredients` | List<string> | Required | List of ingredients (stored as JSON/array) |
| `Steps` | List<string> | Required | Cooking steps (stored as JSON/array) |
| `CookingTimeMinutes` | int | Required | Cooking time in minutes |
| `ServingSize` | int | Required | Number of servings |
| `Difficulty` | enum | Required, Default: Medium | Difficulty level (Easy, Medium, Hard) |
| `AverageRating` | double | Default: 0 | Average rating (1-5) |
| `RatingCount` | int | Default: 0 | Number of ratings |
| `CurrentVersion` | int | Required, Default: 1 | Current version number |
| `Category` | string | Nullable | Recipe category |
| `Tags` | List<string> | Nullable | Recipe tags (stored as JSON/array) |
| `CreatedAt` | DateTime | Required | Creation timestamp |
| `UpdatedAt` | DateTime | Required | Last update timestamp |
| `IsDeleted` | bool | Required, Default: false | Soft delete flag |
| `DeletedAt` | DateTime | Nullable | Deletion timestamp |

**Indexes**:
- Index on `UserId`
- Index on `UserId` + `IsDeleted` (for user recipe queries)
| Index on `CreatedAt` (for sorting)
| Index on `IsDeleted` (for filtering)

**Relationships**:
- Many-to-One with `Users` (UserId → Users.Id)
- One-to-Many with `RecipeVersions` (Id → RecipeVersions.RecipeId)

---

### RecipeVersions Table

Stores version history for recipes (version control).

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | string (PK) | Primary Key | Unique version identifier (GUID) |
| `RecipeId` | string (FK) | Required, Foreign Key → Recipes.Id | Parent recipe |
| `VersionNumber` | int | Required | Version number (1, 2, 3, ...) |
| `Name` | string | Required, MaxLength(500) | Recipe name at this version |
| `Description` | string | Required | Recipe description at this version |
| `Ingredients` | List<string> | Required | Ingredients at this version |
| `Steps` | List<string> | Required | Steps at this version |
| `CreatedAt` | DateTime | Required | Version creation timestamp |
| `ChangeNotes` | string | Nullable, MaxLength(500) | Notes about changes |

**Indexes**:
- Unique index on `RecipeId` + `VersionNumber`
- Index on `RecipeId` (for version history queries)

**Relationships**:
- Many-to-One with `Recipes` (RecipeId → Recipes.Id)

---

### UserRoles Table

Stores user roles for authorization.

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | string (PK) | Primary Key | Unique role identifier (GUID) |
| `UserId` | string (FK) | Required, Foreign Key → Users.Id | User who has the role |
| `Role` | string | Required, MaxLength(50) | Role name ("user", "admin") |

**Indexes**:
- Unique index on `UserId` + `Role`
- Index on `UserId` (for user role queries)

**Relationships**:
- Many-to-One with `Users` (UserId → Users.Id)

---

### Favorites Table

Stores user favorite recipes.

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | string (PK) | Primary Key | Unique favorite identifier (GUID) |
| `UserId` | string (FK) | Required, Foreign Key → Users.Id | User who favorited |
| `RecipeId` | string (FK) | Required, Foreign Key → Recipes.Id | Favorited recipe |
| `CreatedAt` | DateTime | Required | Favorite creation timestamp |

**Indexes**:
- Unique index on `UserId` + `RecipeId` (prevent duplicates)
- Index on `UserId` (for user favorites queries)
- Index on `RecipeId` (for recipe favorites queries)

**Relationships**:
- Many-to-One with `Users` (UserId → Users.Id)
- Many-to-One with `Recipes` (RecipeId → Recipes.Id)

---

### Ratings Table

Stores recipe ratings.

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `Id` | string (PK) | Primary Key | Unique rating identifier (GUID) |
| `UserId` | string (FK) | Required, Foreign Key → Users.Id | User who rated |
| `RecipeId` | string (FK) | Required, Foreign Key → Recipes.Id | Rated recipe |
| `Value` | int | Required | Rating value (1-5) |
| `CreatedAt` | DateTime | Required | Rating creation timestamp |
| `UpdatedAt` | DateTime | Required | Last update timestamp |

**Indexes**:
- Unique index on `UserId` + `RecipeId` (one rating per user per recipe)
- Index on `RecipeId` (for recipe rating queries)
- Index on `UserId` (for user rating queries)

**Relationships**:
- Many-to-One with `Users` (UserId → Users.Id)
- Many-to-One with `Recipes` (RecipeId → Recipes.Id)

---

## Relationships

### User → Recipes (One-to-Many)

- One user can have many recipes
- Foreign key: `Recipes.UserId` → `Users.Id`
- Cascade delete: When user is deleted, recipes are deleted

### User → UserRoles (One-to-Many)

- One user can have multiple roles
- Foreign key: `UserRoles.UserId` → `Users.Id`
- Cascade delete: When user is deleted, roles are deleted

### User → Favorites (One-to-Many)

- One user can favorite many recipes
- Foreign key: `Favorites.UserId` → `Users.Id`
- Cascade delete: When user is deleted, favorites are deleted

### User → Ratings (One-to-Many)

- One user can rate many recipes
- Foreign key: `Ratings.UserId` → `Users.Id`
- Cascade delete: When user is deleted, ratings are deleted

### Recipe → RecipeVersions (One-to-Many)

- One recipe can have many versions
- Foreign key: `RecipeVersions.RecipeId` → `Recipes.Id`
- Cascade delete: When recipe is deleted, versions are deleted

### Recipe → Favorites (One-to-Many)

- One recipe can be favorited by many users
- Foreign key: `Favorites.RecipeId` → `Recipes.Id`
- Cascade delete: When recipe is deleted, favorites are deleted

### Recipe → Ratings (One-to-Many)

- One recipe can be rated by many users
- Foreign key: `Ratings.RecipeId` → `Recipes.Id`
- Cascade delete: When recipe is deleted, ratings are deleted

---

## Indexes

### Performance Indexes

1. **Users.Email** (Unique): Fast email lookups for login
2. **Users.UserName** (Unique): Fast username lookups
3. **Users.OAuthProvider + OAuthId**: Fast OAuth user lookups
4. **Recipes.UserId**: Fast user recipe queries
5. **Recipes.UserId + IsDeleted**: Optimized for active recipe queries
6. **Recipes.CreatedAt**: Fast sorting by creation date
7. **RecipeVersions.RecipeId + VersionNumber** (Unique): Fast version lookups
8. **Favorites.UserId + RecipeId** (Unique): Prevent duplicate favorites
9. **Ratings.UserId + RecipeId** (Unique): One rating per user per recipe

---

## Data Types

### String Collections

`Ingredients`, `Steps`, and `Tags` are stored as JSON arrays in PostgreSQL:

```json
["Ingredient 1", "Ingredient 2", "Ingredient 3"]
```

EF Core 8 handles primitive collections automatically.

### Enums

`Difficulty` is stored as an integer:
- `1` = Easy
- `2` = Medium
- `3` = Hard

---

## Soft Delete Pattern

Recipes use **soft delete** pattern:
- `IsDeleted` flag marks deleted recipes
- `DeletedAt` timestamp records deletion time
- Queries filter out deleted recipes: `WHERE IsDeleted = false`

Benefits:
- Can restore deleted recipes
- Maintains referential integrity
- Preserves audit trail

---

## Database Configuration

### Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=recipe_manager_db;Username=admin;Password=admin123"
  }
}
```

### EF Core Configuration

Located in `Infrastructure/Data/ApplicationDbContext.cs`:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    
    // Configure relationships
    modelBuilder.Entity<Recipe>()
        .HasOne(r => r.User)
        .WithMany(u => u.Recipes)
        .HasForeignKey(r => r.UserId);
    
    // Configure indexes
    modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();
    
    // ... more configurations
}
```

---

## Migrations

### Creating Migrations

```bash
cd RecipeManager.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../RecipeManager.API
```

### Applying Migrations

```bash
dotnet ef database update --startup-project RecipeManager.API
```

### Migration Files

Migrations are stored in `Infrastructure/Migrations/` directory.

---

## Seed Data

Development environment automatically seeds data:

- Sample users (for testing)
- Sample recipes (for testing)

Located in `Infrastructure/Data/SeedData/`:
- `users.json`
- `recipes.json`

Seed data is loaded in `Program.cs` during development:

```csharp
if (app.Environment.IsDevelopment())
{
    await DbInitializer.SeedData(context);
}
```

---

## Database Schema Evolution

### Version Control

- Recipe versions are stored in `RecipeVersions` table
- Each update creates a new version
- Can rollback to previous versions

### Audit Trail

- `CreatedAt`: Record creation time
- `UpdatedAt`: Last modification time
- `DeletedAt`: Deletion time (soft delete)
- `LastLoginAt`: User last login time

---

## Best Practices

1. **Always use soft delete** for recipes (preserves data)
2. **Index foreign keys** for performance
3. **Use transactions** for multi-step operations
4. **Validate data** before saving
5. **Use UTC timestamps** for consistency
6. **Normalize data** to avoid redundancy

---

## Next Steps

- Read [ARCHITECTURE.md](./ARCHITECTURE.md) for overall architecture
- Read [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) for API endpoints
- Read [SETUP_GUIDE.md](./SETUP_GUIDE.md) for database setup
